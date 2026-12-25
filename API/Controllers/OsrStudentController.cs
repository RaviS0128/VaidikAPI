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
using System.IO;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Text;
using Newtonsoft.Json;


namespace API.Controllers
{
    public class OsrStudentController : APIController
    {
        string basePath = System.Configuration.ConfigurationManager.AppSettings["baseurl"].ToString();


        #region "Get Default Message for send sms or mail"
        [HttpPost]
        [Route("app/getteacherdefaultmessage/")]
        public Dictionary<string, object> getteacherdefaultmessage([FromBody] JObject JObjData)
        {
            Dictionary<string, object> rowresult = new Dictionary<string, object>();
            DataManager dm = new DataManager();
            dynamic json = JObjData;
            string username = json.username;

            List<teacherdefaultmessage> Objdmessage = new List<teacherdefaultmessage>();

            try
            {
                if (json != null)
                {
                    if (json.username == null)
                    {
                        rowresult.Clear();
                        rowresult.Add("responseCode", "100");
                        rowresult.Add("responseData", "Requested param is null or empty!!");
                        dm = null;
                        return rowresult;
                    }
                    DataTable dtmessage = dm.GetDefaultMessage();

                    if (dtmessage != null && dtmessage.Rows.Count > 0)
                    {
                        foreach (DataRow dr in dtmessage.Rows)
                        {
                            teacherdefaultmessage objtmessage = new teacherdefaultmessage();
                            objtmessage.mid = Convert.ToInt32(dr["mid"]);
                            objtmessage.message = Convert.ToString(dr["message"]);
                            Objdmessage.Add(objtmessage);
                        }
                        rowresult.Clear();
                        rowresult.Add("responseCode", "200");
                        rowresult.Add("responseData", Objdmessage);
                        dm = null;
                        return rowresult;
                    }
                    else
                    {
                        rowresult.Clear();
                        rowresult.Add("responseCode", "100");
                        rowresult.Add("responseData", "No Data Available!!");
                        dm = null;
                        return rowresult;
                    }
                }
                else
                {
                    rowresult.Clear();
                    rowresult.Add("responseCode", "100");
                    rowresult.Add("responseData", "Requested param is null or empty!!");
                    dm = null;
                    return rowresult;
                }

            }
            catch (Exception ex)
            {
                dm = null;
                rowresult.Clear();
                rowresult.Add("responseCode", "100");
                rowresult.Add("responseData", ex.Message.ToString());
                return rowresult;
            }
        }
        #endregion

      
        #region Save File
        protected string savefile(string fileex, string filename, string base64encode)
        {
            string location = "";
            try
            {

                fileex = fileex.Contains(".") ? fileex : "." + fileex;

                if (filename == "DownLoadData")
                    location = "/DownLoadData/";

                if (filename == "StdImages")
                    location = "/StdImages/";

                if (string.IsNullOrEmpty(location) == false)
                {
                    string filepath = System.Configuration.ConfigurationManager.AppSettings["uploadpath"].ToString() + location;
                    // filepath = @"G:\PleskVhosts\bluebellsschoolbpl.com\app.osrstudentcare.com\DownLoadData\";
                    bool isExists = Directory.Exists(filepath);
                    //bool isExists = Directory.Exists(@"G:\PleskVhosts\bluebellsschoolbpl.com\app.osrstudentcare.com\DownLoadData\");
                    if (!isExists)
                        Directory.CreateDirectory(filepath);
                    filename = Regex.Replace("file_", @"[^0-9a-zA-Z]+", "");
                    string fname = "";
                    fname = filename.Trim() + "_" + DateTime.Now.ToString("yyyyMMddTHHmmss") + DateTime.Now.ToFileTime() + fileex;
                    string savedFileName = Path.Combine(filepath, fname);
                    DeSerialize(savedFileName, base64encode);
                    return fname;
                }
                else
                {
                    return "400";//image is not save in directory.
                }
            }
            catch
            {
                return "500";
            }
        }
        #endregion

        

        #region "base64string to file convert"
        public static void DeSerialize(string fileName, string serializedFile)
        {
            using (System.IO.FileStream reader = System.IO.File.Create(fileName))
            {
                byte[] buffer = Convert.FromBase64String(serializedFile);
                reader.Write(buffer, 0, buffer.Length);
            }
        }
        #endregion

        

      

        

       

        

        

        

      

        #region "Send SMS"
        [HttpPost]
        [Route("app/sendsms/")]
        public async Task<Dictionary<string, object>> sendsms([FromBody] JObject jobjdata)
        {
            dynamic json = jobjdata;
            Dictionary<string, object> rowresult = new Dictionary<string, object>();
            try
            {
                if (json != null)
                {
                    if (json.message == null || json.mobilenumbers == null)
                    {
                        rowresult.Clear();
                        rowresult.Add("responseCode", "100");
                        rowresult.Add("responseData", "Request param is null or empty!");
                        return rowresult;
                    }

                    string smsUrl = "";
                    string msg = json.message;
                    string mob = json.mobilenumbers;

                    if (string.IsNullOrEmpty(msg) == true || string.IsNullOrEmpty(mob) == true)
                    {
                        rowresult.Clear();
                        rowresult.Add("responseCode", "100");
                        rowresult.Add("responseData", "Mobile Number or message should not be blank !!");
                        return rowresult;
                    }

                    smsUrl = "http://sms.osrinfotech.in/rest/services/sendSMS/sendGroupSms?AUTH_KEY=ab3f47f8841d64f7eb45ed2553d3628&message=" + msg + "&senderId=OSRBPL&routeId=1&mobileNos=" + mob + "&smsContentType=english";

                    //smsUrl = "ht tp://sms.osrinfotech.in/rest/services/sendSMS/sendGroupSms?AUTH_KEY=ab3f47f8841d64f7eb45ed2553d3628&message=Test%20Message&senderId=OSRBPL&routeId=1&mobileNos=8878183536,9755367558,8462007875,8839747802&smsContentType=english";

                    //Task<byte[]> task1 = DownLoadData("Url1");
                    //Task<byte[]> task2 =   DownLoadData("Url2");
                    //Task<byte[]> task3 =   DownLoadData("Url3");
                    //await Task.WhenAll(task1, task2, task3);
                    Task<byte[]> task1 = DownLoadData(smsUrl);
                    await Task.WhenAll(task1);

                    rowresult.Clear();
                    rowresult.Add("responseCode", "200");
                    rowresult.Add("responseData", "SMS has been sended successfully !!");
                    return rowresult;
                }
                else
                {
                    rowresult.Clear();
                    rowresult.Add("responseCode", "100");
                    rowresult.Add("responseData", "Something is wrong please try again!!");
                    return rowresult;
                }
            }
            catch
            {
                rowresult.Clear();
                rowresult.Add("responseCode", "100");
                rowresult.Add("responseData", "Requested param is null or empty.");
                return rowresult;
            }
        }
        private async Task<byte[]> DownLoadData(string url)
        {
            using (WebClient client = new WebClient())
            {
                Task<byte[]> task = client.DownloadDataTaskAsync(url);
                return await task;
            }
        }
        #endregion

        #region delete file from physical location
        private void deletefile(string filename)
        {
            string path = System.Configuration.ConfigurationManager.AppSettings["uploadpath"].ToString() + "DownLoadData";
            if (Directory.Exists(path))
            {
                string fname = path + "/" + filename;
                if (File.Exists(fname))
                {
                    try
                    {
                        File.Delete(fname);
                    }
                    catch
                    {

                    }
                }
            }
        }
        #endregion
        /***Send Notification test payload***/

        #region "Notification Test API"
        [HttpPost]
        [Route("app/notification/")]
        public void notification([FromBody] JObject jobjdata)
        {

            dynamic jsonparam = jobjdata;

            string deviceidtoken = jsonparam.deviceidtoken;
            string xmessage = jsonparam.xmessage;
            string xtitle = jsonparam.xtitle;
            string ServerApiKey = jsonparam.serverapikey;
            string SenderId = jsonparam.senderid;

            List<string> deviceidtoken_android = new List<string>();
            deviceidtoken_android.Add(deviceidtoken);
            string notitype = jsonparam.notitype;

            //notitype
            //circular
            //assignment
            //myquestion
            //classtest
            //attendance
            //inbox


            string android_ServerApiKey = ServerApiKey;//System.Configuration.ConfigurationManager.AppSettings["android_ServerApiKey"].ToString();
            string android_SenderId = SenderId;//System.Configuration.ConfigurationManager.AppSettings["android_SenderId"].ToString();
            string firebaseGoogleUrl = System.Configuration.ConfigurationManager.AppSettings["firebaseUrl"].ToString();
            try
            {

                var httpClient = new WebClient();
                httpClient.Headers.Add("Content-Type", "application/json");
                httpClient.Headers.Add(HttpRequestHeader.Authorization, "key=" + android_ServerApiKey);
                httpClient.Headers.Add("SenderId", android_SenderId);
                var timeToLiveInSecond = 24 * 60; // 1 day

                var data = new
                {
                    registration_ids = deviceidtoken_android,
                    data = new
                    {
                        notification = new
                        {
                            body = xmessage,
                            title = xtitle,
                            notitype = notitype,
                            time = System.DateTime.Now.ToString(),
                            sound = "default",

                        }
                    },
                    time_to_live = timeToLiveInSecond,
                    delay_while_idle = true,
                    collapse_key = "OSR Notification"
                };


                var json = JsonConvert.SerializeObject(data);
                Byte[] byteArray = Encoding.UTF8.GetBytes(json);
                var responsebytes = httpClient.UploadData(firebaseGoogleUrl, "POST", byteArray);
                string responsebody = Encoding.UTF8.GetString(responsebytes);
                dynamic responseObject = JsonConvert.DeserializeObject(responsebody);
                //fle.writeToLog("Android Send Notification Status : success : " + responseObject.success + "\r\n: failure : " + responseObject.failure + "\r\n: Result : " + responseObject.results[0].error + "\r\n");

            }
            catch (System.Security.Authentication.AuthenticationException ex)
            {
                //fle.writeToLog("android Send request error : " + ex.Message + "\r\n" + ex.StackTrace);
            }
            catch (Exception ex)
            {
                //fle.writeToLog("android Send request error : " + ex.Message + "\r\n" + ex.StackTrace);
            }

        }
        #endregion

        
    }
}
