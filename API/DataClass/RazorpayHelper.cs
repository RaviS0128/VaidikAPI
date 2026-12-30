using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Web.Script.Serialization;

namespace APIS.DataClass
{
    /// Web.config appSettings: Razorpay.KeyId and Razorpay.KeySecret. Online payment stays off until both are real keys.
    public class RazorpayHelper
    {
        private readonly DataConnection cnn = new DataConnection();

        public static string KeyId { get { return ConfigurationManager.AppSettings["Razorpay.KeyId"] ?? ""; } }
        private static string Secret { get { return ConfigurationManager.AppSettings["Razorpay.KeySecret"] ?? ""; } }

        public static bool IsConfigured
        {
            get { return KeyId.StartsWith("rzp_") && !KeyId.Contains("xxxx") && Secret.Length > 0 && !Secret.Contains("xxxx"); }
        }

        public static string CreateOrder(long amountPaise, string receipt)
        {
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            var json = new JavaScriptSerializer();
            byte[] body = Encoding.UTF8.GetBytes(json.Serialize(new Dictionary<string, object>
            {
                { "amount", amountPaise }, { "currency", "INR" }, { "receipt", receipt }, { "payment_capture", 1 }
            }));
            var req = (HttpWebRequest)WebRequest.Create("https://api.razorpay.com/v1/orders");
            req.Method = "POST";
            req.ContentType = "application/json";
            req.Timeout = 20000;
            req.Headers["Authorization"] = "Basic " + Convert.ToBase64String(Encoding.ASCII.GetBytes(KeyId + ":" + Secret));
            using (var stream = req.GetRequestStream()) stream.Write(body, 0, body.Length);
            using (var res = req.GetResponse())
            using (var reader = new StreamReader(res.GetResponseStream()))
                return Convert.ToString(json.Deserialize<Dictionary<string, object>>(reader.ReadToEnd())["id"]);
        }

        public static bool IsValidSignature(string razorpayOrderId, string paymentId, string signature)
        {
            if (!IsConfigured || string.IsNullOrEmpty(razorpayOrderId) || string.IsNullOrEmpty(paymentId) || string.IsNullOrEmpty(signature))
                return false;
            using (var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(Secret)))
            {
                byte[] hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(razorpayOrderId + "|" + paymentId));
                string expected = BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
                if (expected.Length != signature.Length) return false;
                int diff = 0;
                for (int i = 0; i < expected.Length; i++) diff |= expected[i] ^ signature[i];
                return diff == 0;
            }
        }

        /// Items, GST, delivery, coupon discount and total, all calculated in the database.
        public DataRow CartAmount(string orderGUID, string userName, string pincode, string coupon)
        {
            var cmd = new SqlCommand("Mob_CartAmount", cnn.con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@orderGUID", orderGUID ?? "");
            cmd.Parameters.AddWithValue("@UserName", userName ?? "");
            cmd.Parameters.AddWithValue("@Pincode", pincode ?? "");
            cmd.Parameters.AddWithValue("@Code", coupon ?? "");
            var dt = new DataTable();
            using (var da = new SqlDataAdapter(cmd)) da.Fill(dt);
            return dt.Rows[0];
        }

        public void SaveNew(string razorpayOrderId, string orderGUID, string userName, long paise, string cartKey, string coupon, decimal discount)
        {
            Execute(@"INSERT dbo.Razorpay_Payment (RazorpayOrderId, OrderGUID, UserName, AmountPaise, CartKey, CouponCode, Discount, Status)
                      VALUES (@Id, @Order, @User, @Amount, @Cart, @Coupon, @Discount, 'Created')",
                new SqlParameter("@Id", razorpayOrderId), new SqlParameter("@Order", orderGUID), new SqlParameter("@User", userName),
                new SqlParameter("@Amount", paise), new SqlParameter("@Cart", cartKey), new SqlParameter("@Coupon", coupon ?? ""),
                new SqlParameter("@Discount", discount));
        }

        /// Marks the payment as used. False if it does not belong to this order / amount / cart, or was already used.
        public bool Claim(string razorpayOrderId, string paymentId, string orderGUID, string userName, long paise, string cartKey)
        {
            return Execute(@"UPDATE dbo.Razorpay_Payment SET Status = 'Paid', PaymentId = @Payment
                      WHERE RazorpayOrderId = @Id AND Status = 'Created' AND OrderGUID = @Order AND UserName = @User
                        AND AmountPaise = @Amount AND CartKey = @Cart",
                new SqlParameter("@Id", razorpayOrderId), new SqlParameter("@Payment", paymentId), new SqlParameter("@Order", orderGUID),
                new SqlParameter("@User", userName), new SqlParameter("@Amount", paise), new SqlParameter("@Cart", cartKey)) == 1;
        }

        /// Keeps a paid but unmatched payment for a manual check or refund.
        public void MarkForReview(string razorpayOrderId, string paymentId)
        {
            Execute("UPDATE dbo.Razorpay_Payment SET Status = 'Review', PaymentId = @Payment WHERE RazorpayOrderId = @Id AND Status = 'Created'",
                new SqlParameter("@Id", razorpayOrderId), new SqlParameter("@Payment", paymentId));
        }

        private int Execute(string sql, params SqlParameter[] parameters)
        {
            using (var cmd = new SqlCommand(sql, cnn.con))
            {
                cmd.Parameters.AddRange(parameters);
                bool opened = cnn.con.State != ConnectionState.Open;
                if (opened) cnn.con.Open();
                try { return cmd.ExecuteNonQuery(); }
                finally { if (opened) cnn.con.Close(); }
            }
        }
    }
}
