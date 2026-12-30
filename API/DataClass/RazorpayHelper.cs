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
            return SameSignature(Secret, Encoding.UTF8.GetBytes(razorpayOrderId + "|" + paymentId), signature);
        }

        /// Webhook calls are signed with the webhook secret over the raw request body.
        public static bool IsValidWebhook(byte[] body, string signature)
        {
            string secret = ConfigurationManager.AppSettings["Razorpay.WebhookSecret"] ?? "";
            if (secret.Length == 0 || secret.Contains("xxxx") || string.IsNullOrEmpty(signature)) return false;
            return SameSignature(secret, body, signature);
        }

        private static bool SameSignature(string secret, byte[] data, string signature)
        {
            using (var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret)))
            {
                string expected = BitConverter.ToString(hmac.ComputeHash(data)).Replace("-", "").ToLowerInvariant();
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

        public void SaveNew(string razorpayOrderId, string orderGUID, string userName, long paise, string coupon, decimal discount)
        {
            Execute(@"INSERT dbo.Razorpay_Payment (RazorpayOrderId, OrderGUID, UserName, AmountPaise, CartKey, CouponCode, Discount, Status)
                      VALUES (@Id, @Order, @User, @Amount, dbo.Razorpay_CartKey(CONVERT(uniqueidentifier, @Order)), @Coupon, @Discount, 'Created')",
                new SqlParameter("@Id", razorpayOrderId), new SqlParameter("@Order", orderGUID), new SqlParameter("@User", userName),
                new SqlParameter("@Amount", paise), new SqlParameter("@Coupon", coupon ?? ""), new SqlParameter("@Discount", discount));
        }

        /// Turns the paid cart into an order. Returns Confirmed, Already, Review or Unknown. Safe to call twice.
        public string Confirm(string razorpayOrderId, string paymentId, long? paise = null, string orderGUID = null, string userName = null)
        {
            var cmd = new SqlCommand("Razorpay_Confirm", cnn.con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@RazorpayOrderId", razorpayOrderId ?? "");
            cmd.Parameters.AddWithValue("@PaymentId", paymentId ?? "");
            cmd.Parameters.AddWithValue("@AmountPaise", (object)paise ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@OrderGUID", (object)orderGUID ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@UserName", (object)userName ?? DBNull.Value);
            var dt = new DataTable();
            using (var da = new SqlDataAdapter(cmd)) da.Fill(dt);
            return Convert.ToString(dt.Rows[0]["Result"]);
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
