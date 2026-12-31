using APIS.DataClass;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web.Http;

namespace API.Controllers
{
    /// Support tickets of the logged-in customer. The user always comes from the login token.
    [AppAuth]
    public class TicketController : ApiController
    {
        [HttpPost]
        [Route("app/ticketlist/")]
        public Dictionary<string, object> ticketlist([FromBody] JObject JObjData)
        {
            return Run(user => List("", Rows(Db.Query(
                @"SELECT TicketId AS ticketId, Subject AS subject, Status AS status,
                         CONVERT(varchar(11), UpdatedOn, 106) AS [date]
                  FROM dbo.Support_Ticket WHERE UserName = @p0 ORDER BY UpdatedOn DESC", user))));
        }

        [HttpPost]
        [Route("app/ticketdetail/")]
        public Dictionary<string, object> ticketdetail([FromBody] JObject JObjData)
        {
            return Run(user => List("", Rows(Db.Query(
                @"SELECT m.FromAdmin AS fromAdmin, m.Message AS message,
                         CONCAT(CONVERT(varchar(11), m.CreatedOn, 106), ' ', CONVERT(varchar(5), m.CreatedOn, 108)) AS [date]
                  FROM dbo.Support_Message m INNER JOIN dbo.Support_Ticket t ON t.TicketId = m.TicketId
                  WHERE t.TicketId = @p0 AND t.UserName = @p1 ORDER BY m.MessageId", Number(JObjData, "ticketId"), user))));
        }

        [HttpPost]
        [Route("app/ticketcreate/")]
        public Dictionary<string, object> ticketcreate([FromBody] JObject JObjData)
        {
            return Run(user =>
            {
                string subject = Text(JObjData, "subject", 150);
                string message = Text(JObjData, "message", 2000);
                if (subject.Length == 0 || message.Length == 0) return Reply("100", "Please write the subject and the message");
                int id = Convert.ToInt32(Db.Query("EXEC dbo.Ticket_Create @p0, @p1, @p2", user, subject, message).Rows[0][0]);
                return id > 0 ? Reply("200", "Ticket sent. We will reply soon.")
                              : Reply("100", "You already have 5 open tickets. Please reply in one of them.");
            });
        }

        [HttpPost]
        [Route("app/ticketreply/")]
        public Dictionary<string, object> ticketreply([FromBody] JObject JObjData)
        {
            return Run(user =>
            {
                string message = Text(JObjData, "message", 2000);
                if (message.Length == 0) return Reply("100", "Please write the message");
                string result = Convert.ToString(Db.Query("EXEC dbo.Ticket_Reply @p0, @p1, @p2",
                                                          Number(JObjData, "ticketId"), user, message).Rows[0][0]);
                return result == "OK" ? Reply("200", "Message sent")
                     : Reply("100", result == "TooMany" ? "Too many messages. Please wait for some time." : "Ticket not found");
            });
        }

        private Dictionary<string, object> Run(Func<string, Dictionary<string, object>> action)
        {
            try
            {
                string user = AppTokens.User(AppTokens.FromRequest(Request));
                return user == null ? Reply("100", "Please login again") : action(user);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Trace.TraceError("Support ticket failed: " + ex);
                return Reply("100", "Something went wrong. Please try again.");
            }
        }

        private static string Text(JObject body, string name, int max)
        {
            string value = body == null ? "" : ((string)body[name] ?? "").Trim();
            return value.Length > max ? value.Substring(0, max) : value;
        }

        private static int Number(JObject body, string name)
        {
            int value;
            return int.TryParse(Text(body, name, 10), out value) ? value : 0;
        }

        private static List<Dictionary<string, object>> Rows(DataTable table)
        {
            return table.Rows.Cast<DataRow>()
                .Select(r => table.Columns.Cast<DataColumn>().ToDictionary(c => c.ColumnName, c => r[c]))
                .ToList();
        }

        private static Dictionary<string, object> List(string message, object data)
        {
            return new Dictionary<string, object> { { "responseCode", "200" }, { "message", message }, { "responseData", data } };
        }

        private static Dictionary<string, object> Reply(string code, string message)
        {
            return new Dictionary<string, object> { { "responseCode", code }, { "message", message }, { "responseData", null } };
        }
    }
}
