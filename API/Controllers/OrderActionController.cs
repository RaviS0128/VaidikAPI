using APIS.DataClass;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Web.Http;

namespace API.Controllers
{
    /// Cancel and return from the app. The user name is set by AppAuth from the login token.
    [AppAuth]
    public class OrderActionController : ApiController
    {
        [HttpPost]
        [Route("app/ordercancel/")]
        public Dictionary<string, object> ordercancel([FromBody] JObject JObjData)
        {
            return Run(JObjData, "EXEC dbo.Order_Cancel @p0, @p1, @p2", true);
        }

        [HttpPost]
        [Route("app/orderreturn/")]
        public Dictionary<string, object> orderreturn([FromBody] JObject JObjData)
        {
            return Run(JObjData, "EXEC dbo.Order_Return @p0, @p1, @p2", false);
        }

        private Dictionary<string, object> Run(JObject body, string sql, bool cancel)
        {
            try
            {
                Guid order;
                string user = body == null ? null : (string)body["username"];
                string reason = body == null ? "" : ((string)body["reason"] ?? "").Trim();
                if (string.IsNullOrEmpty(user) || !Guid.TryParse((string)body["orderGUID"], out order))
                    return Reply("100", "Wrong request");
                if (reason.Length == 0) return Reply("100", "Please enter the reason");
                if (reason.Length > 500) reason = reason.Substring(0, 500);

                DataRow row = Db.Query(sql, order, user, reason).Rows[0];
                if (Convert.ToString(row["Result"]) != "OK")
                    return Reply("100", cancel ? "This order can no longer be cancelled" : "This order cannot be returned");

                if (!cancel) return Reply("200", "Return request sent");
                // the order is cancelled already; if the refund fails now the admin can retry it
                string refund = new RazorpayHelper().Refund(Convert.ToInt32(row["RequestId"]));
                return Reply("200", refund == "Refunded" ? "Order cancelled. Refund started."
                                  : refund == "Nothing" ? "Order cancelled"
                                  : "Order cancelled. Your refund will be processed soon.");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Order action failed: " + ex);
                return Reply("100", "Something went wrong. Please try again.");
            }
        }

        private static Dictionary<string, object> Reply(string code, string message)
        {
            return new Dictionary<string, object> { { "responseCode", code }, { "message", message }, { "responseData", message } };
        }
    }
}
