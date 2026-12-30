using APIS.DataClass;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace API.Controllers
{
    /// Razorpay calls this after a payment, for both website and app orders.
    public class RazorpayWebhookController : ApiController
    {
        [HttpPost]
        [Route("app/razorpay/webhook/")]
        public async Task<HttpResponseMessage> Webhook()
        {
            byte[] body = await Request.Content.ReadAsByteArrayAsync();
            IEnumerable<string> values;
            string signature = Request.Headers.TryGetValues("X-Razorpay-Signature", out values) ? values.FirstOrDefault() : null;
            if (!RazorpayHelper.IsValidWebhook(body, signature))
                return Request.CreateResponse(HttpStatusCode.BadRequest);

            try
            {
                JObject data = JObject.Parse(Encoding.UTF8.GetString(body));
                string name = (string)data["event"];
                JToken payment = data.SelectToken("payload.payment.entity");
                if ((name != "payment.captured" && name != "order.paid") || payment == null)
                    return Request.CreateResponse(HttpStatusCode.OK);

                string outcome = new RazorpayHelper().Confirm((string)payment["order_id"], (string)payment["id"], (long)payment["amount"]);
                System.Diagnostics.Trace.TraceInformation("Razorpay webhook " + (string)payment["id"] + ": " + outcome);
                return Request.CreateResponse(HttpStatusCode.OK);
            }
            catch (Exception ex)
            {
                // a 500 makes Razorpay send the event again later
                System.Diagnostics.Trace.TraceError("Razorpay webhook failed: " + ex);
                return Request.CreateResponse(HttpStatusCode.InternalServerError);
            }
        }
    }
}
