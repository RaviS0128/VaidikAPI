using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.Caching;
using System.Security.Cryptography;
using System.Text;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace APIS.DataClass
{
    /// Small SQL helper; values always go in as parameters.
    public static class Db
    {
        public static DataTable Query(string sql, params object[] values)
        {
            var cnn = new DataConnection();
            using (var cmd = new SqlCommand(sql, cnn.con))
            {
                for (int i = 0; i < values.Length; i++) cmd.Parameters.AddWithValue("@p" + i, values[i] ?? DBNull.Value);
                var table = new DataTable();
                using (var da = new SqlDataAdapter(cmd)) da.Fill(table);
                return table;
            }
        }
    }

    public static class AppTokens
    {
        public static string Create(string userName)
        {
            var bytes = new byte[32];
            using (var random = RandomNumberGenerator.Create()) random.GetBytes(bytes);
            string token = Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
            Db.Query("DELETE dbo.App_Token WHERE ExpiresOn < GETDATE(); INSERT dbo.App_Token VALUES (@p0, @p1, DATEADD(day, 60, GETDATE()))",
                     Hash(token), userName);
            return token;
        }

        /// The user this token belongs to, or null.
        public static string User(string token)
        {
            if (string.IsNullOrEmpty(token)) return null;
            DataTable t = Db.Query("SELECT UserName FROM dbo.App_Token WHERE TokenHash = @p0 AND ExpiresOn > GETDATE()", Hash(token));
            return t.Rows.Count == 0 ? null : Convert.ToString(t.Rows[0][0]);
        }

        public static void RemoveAll(string userName, string exceptToken = null)
        {
            Db.Query("DELETE dbo.App_Token WHERE UserName = @p0 AND TokenHash <> @p1", userName, exceptToken == null ? "" : Hash(exceptToken));
        }

        public static string FromRequest(HttpRequestMessage request)
        {
            var header = request.Headers.Authorization;
            return header != null && header.Scheme == "Bearer" ? header.Parameter : null;
        }

        private static string Hash(string token)
        {
            using (var sha = SHA256.Create())
                return BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(token))).Replace("-", "");
        }
    }

    /// 10 wrong passwords for one mobile number block it for 15 minutes.
    public static class LoginLimit
    {
        private static readonly object Sync = new object();
        private static string Key(string user) { return "login-fail:" + (user ?? "").Trim().ToLowerInvariant(); }

        public static bool IsBlocked(string user)
        {
            object count = MemoryCache.Default.Get(Key(user));
            return count != null && (int)count >= 10;
        }

        public static void Failed(string user)
        {
            lock (Sync)
            {
                object count = MemoryCache.Default.Get(Key(user));
                MemoryCache.Default.Set(Key(user), count == null ? 1 : (int)count + 1, DateTimeOffset.Now.AddMinutes(15));
            }
        }

        public static void Succeeded(string user) { MemoryCache.Default.Remove(Key(user)); }
    }

    /// Every action of the controller needs "Authorization: Bearer token" unless it is listed here.
    /// The user name always comes from the token, so nobody can read or change another user's data.
    public class AppAuthAttribute : ActionFilterAttribute
    {
        private static readonly HashSet<string> Public = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "register", "islogin", "getcategory", "getreviewlist", "getofferslider", "pincode", "schedule",
            "coupancode", "makepayment"
        };

        // browsing without login is allowed; the user name is only used to show quantities already in the cart
        private static readonly HashSet<string> Optional = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "productbycatId", "productbyproId", "productbystatusId", "productbysearch"
        };

        public override void OnActionExecuting(HttpActionContext context)
        {
            string action = context.ActionDescriptor.ActionName;
            if (Public.Contains(action)) return;

            string user = AppTokens.User(AppTokens.FromRequest(context.Request));
            if (user == null && !Optional.Contains(action))
            {
                Deny(context, HttpStatusCode.Unauthorized, "Please login again");
                return;
            }

            foreach (JObject body in context.ActionArguments.Values.OfType<JObject>())
            {
                foreach (JProperty p in body.Properties().ToList())
                {
                    if (string.Equals(p.Name, "username", StringComparison.OrdinalIgnoreCase))
                    {
                        if (user != null && p.Value.Type != JTokenType.Null && ((string)p.Value).Length > 0
                            && !string.Equals((string)p.Value, user, StringComparison.OrdinalIgnoreCase))
                        {
                            Deny(context, HttpStatusCode.Forbidden, "Not allowed");
                            return;
                        }
                        p.Value = user ?? "";
                    }
                    else if (user != null && string.Equals(p.Name, "orderGUID", StringComparison.OrdinalIgnoreCase))
                    {
                        Guid order;
                        if (p.Value.Type == JTokenType.Null || ((string)p.Value).Length == 0) continue;
                        if (!Guid.TryParse((string)p.Value, out order) ||
                            Db.Query("SELECT TOP 1 1 FROM dbo.Order_Basic WHERE OrderGUID = @p0 AND UserName <> @p1", order, user).Rows.Count > 0)
                        {
                            Deny(context, HttpStatusCode.Forbidden, "Not allowed");
                            return;
                        }
                    }
                }
            }
        }

        private static void Deny(HttpActionContext context, HttpStatusCode status, string message)
        {
            context.Response = context.Request.CreateResponse(status, new Dictionary<string, object>
            {
                { "responseCode", "100" }, { "message", message }, { "responseData", message }
            });
        }
    }
}
