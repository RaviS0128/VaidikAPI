using APIS.DataClass;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using API.Models;
using PushSharp.Apple;

namespace API.Controllers
{
    public class APIController : ApiController
    {

        //string basePath = System.Configuration.ConfigurationManager.AppSettings["baseurl"].ToString();

        [HttpPost]
        [Route("app/ios/")]
        public Dictionary<string, object> ios([FromBody] JObject jobjct)
        {
            var value = "\"title\" : \"hello\",\"recognition_id\" : \"1\",\"message\" : \"RAM\",\"NotificationTypeId\" : \"1\",\"is_story_status\" : \"0\",\"id\" : \"1\",\"count\" : \"12\""; //message text box                
            var xmessage = "RAM Text";

            Dictionary<string, object> rowresult = new Dictionary<string, object>();
            DataManager dm = new DataManager();
            dynamic json = jobjct;
            List<string> objobjUserModelList = new List<string>();

            List<string> my_device_tokens = new List<string>();
            my_device_tokens.Add("78a2e0dd3327d668d527ce549a8a37aec940651671d79113d4afdced611a7b7f");

            // Configuration (NOTE: .pfx can also be used here)
            //var config = new ApnsConfiguration(ApnsConfiguration.ApnsServerEnvironment.Sandbox,
            //    "push-cert.p12", "push-cert-pwd");


            var config = new ApnsConfiguration(ApnsConfiguration.ApnsServerEnvironment.Sandbox,
               System.Web.Hosting.HostingEnvironment.MapPath("~/ios_certificate/Xpressions_Dev.p12"), "indian");

            // Create a new broker
            var apnsBroker = new ApnsServiceBroker(config);

            // Wire up events
            apnsBroker.OnNotificationFailed += (notification, aggregateEx) =>
            {

                aggregateEx.Handle(ex =>
                {

                    // See what kind of exception it was to further diagnose
                    if (ex is ApnsNotificationException)
                    {
                        var notificationException = (ApnsNotificationException)ex;

                        // Deal with the failed notification
                        var apnsNotification = notificationException.Notification;
                        var statusCode = notificationException.ErrorStatusCode;

                        // Console.WriteLine("Apple Notification Failed: ID={apnsNotification.Identifier}, Code={statusCode}");
                        objobjUserModelList.Add("Apple Notification Failed: ID={apnsNotification.Identifier}, Code={statusCode}");

                    }
                    else
                    {
                        // Inner exception might hold more useful information like an ApnsConnectionException			
                        // Console.WriteLine("Apple Notification Failed for some unknown reason : {ex.InnerException}");
                        objobjUserModelList.Add("Apple Notification Failed for some unknown reason : {ex.InnerException}");
                    }

                    // Mark it as handled
                    return true;
                });
            };

            apnsBroker.OnNotificationSucceeded += (notification) =>
            {
                // Console.WriteLine("Apple Notification Sent!");
                objobjUserModelList.Add("Apple Notification Sent!");
            };

            // Start the broker
            apnsBroker.Start();

            foreach (var devicetoken in my_device_tokens)
            {
                apnsBroker.QueueNotification(new ApnsNotification
                {
                    DeviceToken = devicetoken,
                    Payload = JObject.Parse("{\"aps\" : {\"alert\" :\"" + xmessage + "\"," + value + ",\"badge\":1,\"sound\":\"default\"}}")

                });
            }

            // Stop the broker, wait for it to finish   
            // This isn't done after every message, but after you're
            // done with the broker
            apnsBroker.Stop();



            var fbs = new FeedbackService(config);
            fbs.FeedbackReceived += (string deviceToken, DateTime timestamp) =>
            {
                // Remove the deviceToken from your database
                // timestamp is the time the token was reported as expired
            };
            fbs.Check();

            rowresult.Add("responseCode", "100");
            rowresult.Add("responseData", objobjUserModelList);
            return rowresult;

        }

    }
}