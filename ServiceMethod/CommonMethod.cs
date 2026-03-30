using LG_CustomerModel.ServiceManagementModel;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Web.Script.Serialization;

namespace LGAMCTCR.ServiceMethod
{
    public class CommonMethod
    {

        public static string FormatDate(DateTime dateValue)
        {
            string[] month = new string[] { "JAN ", "FEB ", "MAR ", "APR ", "MAY ", "JUN ", "JUL ", "AUG ", "SEP ", "OCT ", "NOV ", "DEC " };
            DateTime dt = (DateTime)dateValue;
            return month[dt.Month - 1] + dt.Day + " - " + dt.Year;
        }

        public static List<T> ConvertTo<T>(DataTable dtTmp) where T : new()
        {
            var dataList = new List<T>();
            const BindingFlags flags = BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic;
            var objFieldNames = (from PropertyInfo aProp in typeof(T).GetProperties(flags)
                                 select new
                                 {
                                     Name = aProp.Name,
                                     Type = Nullable.GetUnderlyingType(aProp.PropertyType) ?? aProp.PropertyType
                                 }).ToList();
            var dataTblFieldNames = (from DataColumn aHeader in dtTmp.Columns
                                     select new { Name = aHeader.ColumnName, Type = aHeader.DataType }).ToList();
            var commonFields = objFieldNames.Intersect(dataTblFieldNames).ToList();
            foreach (DataRow dataRow in dtTmp.AsEnumerable().ToList())
            {
                var aTSource = new T();
                foreach (var aField in commonFields)
                {
                    try
                    {
                        PropertyInfo propertyInfos = aTSource.GetType().GetProperty(aField.Name);
                        propertyInfos.SetValue(aTSource, dataRow[aField.Name], null);
                    }
                    catch (Exception ex)
                    {
                        string exec = ex.Message;
                    }
                }
                dataList.Add(aTSource);
            }
            return dataList;
        }

        /// <summary>
        /// here we calling pielab apis.
        /// </summary>
        /// <param name="bytes"></param>
        /// <param name="APIUrl"></param>
        /// <returns></returns>
        public static string CallPinelab(byte[] bytes, string APIUrl)
        {
            string result = string.Empty;
            try
            {
                HttpWebRequest httpRequest = (HttpWebRequest)WebRequest.Create(APIUrl);
                httpRequest.Method = "POST";
                httpRequest.ContentType = "application/x-www-form-urlencoded";
                httpRequest.ContentLength = bytes.Length;
                //System.Net.ServicePointManager.SecurityProtocol = (SecurityProtocolType).,;
                Stream reqStream = httpRequest.GetRequestStream();
                reqStream.Write(bytes, 0, bytes.Length);
                reqStream.Close();
                WebResponse response = httpRequest.GetResponse();
                Stream resStream = response.GetResponseStream();
                StreamReader reader = new StreamReader(resStream);
                result = reader.ReadToEnd();
                resStream.Dispose();
                reader.Dispose();

            }
            catch (Exception ex)
            {
                System.IO.File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/CallPinelab.txt"), "\nCallPinelab:" + ex.Message + "------" + ex.TargetSite + "----------------------" + ex.Source);
                //new LogError().ServiceError(ex.Message, ex.StackTrace.ToString());                   
            }
            return result;
        }

        /// <summary>
        /// An asynchoronuos task to call API using HTTPClient.
        /// </summary>
        /// <returns></returns>

        public static string CallApiPineLab(byte[] bytes, string APIUrl)
        {
            string json = string.Empty;
            string output = string.Empty;
            try
            {
                string apiUrl = ConfigurationManager.AppSettings["WebAPiUrl"].ToString();// "http://localhost:55894/api/PineLab";
                object input = new
                {
                    APIUrl = APIUrl,
                    data=bytes
                };
                string inputJson = (new JavaScriptSerializer()).Serialize(input);
                WebClient client = new WebClient();
                client.Headers["Content-type"] = "application/json";
                client.Encoding = Encoding.UTF8;
                json = client.UploadString(apiUrl, inputJson);
                output = Convert.ToString(JsonConvert.DeserializeObject(json));

            }
            catch (Exception ex)
            {
                System.IO.File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/CallApiPineLab_"+Convert.ToString(DateTime.Now.Day)+Convert.ToString(DateTime.Now.Month)+Convert.ToString(DateTime.Now.Year)+".txt"), "\nCallApiPineLab :-\n" + ex.Message + "------" + ex.TargetSite + "----------------------" + ex.Source);
                //new LogError().ServiceError(ex.Message, ex.StackTrace.ToString());                   
            }
            return output;
        }
        public static string CallApihdfc(string data, string APIUrl, string groupid,string PINE_PAYMENT)
        {
            string json = string.Empty;
            string output = string.Empty;
            try
            {
                string apiUrl = ConfigurationManager.AppSettings["WebAPiUrlDigt"].ToString();// 
                object input = new
                {
                    APIUrl = APIUrl,
                    data = data,
                    groupid= groupid,
                    PINE_PAYMENT= PINE_PAYMENT
                };
                string inputJson = (new JavaScriptSerializer()).Serialize(input);
                WebClient client = new WebClient();
                client.Headers["Content-type"] = "application/json";
                client.Encoding = Encoding.UTF8;
                json = client.UploadString(apiUrl, inputJson);
                output = Convert.ToString(JsonConvert.DeserializeObject(json));

            }
            catch (Exception ex)
            {
                System.IO.File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/CallApiPineLab_" + Convert.ToString(DateTime.Now.Day) + Convert.ToString(DateTime.Now.Month) + Convert.ToString(DateTime.Now.Year) + ".txt"), "\nCallApiPineLab :-\n" + ex.Message + "------" + ex.TargetSite + "----------------------" + ex.Source);
                //new LogError().ServiceError(ex.Message, ex.StackTrace.ToString());                   
            }
            return output;
        }
        public static string CallApihdfcqrcode(string amount, string orderid, string HLPNO, string PRODUCT, string MODEL, string SERIALNUMBER, string groupid)
        {
            string json = string.Empty;
            string output = string.Empty;
            try
            {
                string apiUrl = ConfigurationManager.AppSettings["WebAPiUrlQrCode"].ToString();// 
                object input = new
                {
                    amount = amount,
                    orderid = orderid,
                    HLPNO= HLPNO,
                    PRODUCT= PRODUCT,
                    MODEL= MODEL,
                    SERIALNUMBER= SERIALNUMBER,
                    groupid= groupid
                };
                string inputJson = (new JavaScriptSerializer()).Serialize(input);
                WebClient client = new WebClient();
                client.Headers["Content-type"] = "application/json";
                client.Encoding = Encoding.UTF8;
                json = client.UploadString(apiUrl, inputJson);
                output = Convert.ToString(JsonConvert.DeserializeObject(json));

            }
            catch (Exception ex)
            {
                System.IO.File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/CallApiPineLab_" + Convert.ToString(DateTime.Now.Day) + Convert.ToString(DateTime.Now.Month) + Convert.ToString(DateTime.Now.Year) + ".txt"), "\nCallApiPineLab :-\n" + ex.Message + "------" + ex.TargetSite + "----------------------" + ex.Source);
                //new LogError().ServiceError(ex.Message, ex.StackTrace.ToString());                   
            }
            return output;
        }
        public static string CallApihdfcstatus(string data, string APIUrl)
        {
            string json = string.Empty;
            string output = string.Empty;
            try
            {
                string apiUrl = ConfigurationManager.AppSettings["WebAPiSMSStattus"].ToString();// 
                object input = new
                {
                    APIUrl = APIUrl,
                    data = data
                };
                string inputJson = (new JavaScriptSerializer()).Serialize(input);
                WebClient client = new WebClient();
                client.Headers["Content-type"] = "application/json";
                client.Encoding = Encoding.UTF8;
                json = client.UploadString(apiUrl, inputJson);
                output = Convert.ToString(JsonConvert.DeserializeObject(json));

            }
            catch (Exception ex)
            {
                System.IO.File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/CallApiPineLab_" + Convert.ToString(DateTime.Now.Day) + Convert.ToString(DateTime.Now.Month) + Convert.ToString(DateTime.Now.Year) + ".txt"), "\nCallApiPineLab :-\n" + ex.Message + "------" + ex.TargetSite + "----------------------" + ex.Source);
                //new LogError().ServiceError(ex.Message, ex.StackTrace.ToString());                   
            }
            return output;
        }
        public static string QrPaymentStatus(string data, string APIUrl)
        {
            string json = string.Empty;
            string output = string.Empty;
            try
            {
                string apiUrl = ConfigurationManager.AppSettings["WebAPiQrPaymentStatus"].ToString();// 
                object input = new
                {
                    APIUrl = APIUrl,
                    data = data
                };
                string inputJson = (new JavaScriptSerializer()).Serialize(input);
                WebClient client = new WebClient();
                client.Headers["Content-type"] = "application/json";
                client.Encoding = Encoding.UTF8;
                json = client.UploadString(apiUrl, inputJson);
                output = Convert.ToString(JsonConvert.DeserializeObject(json));

            }
            catch (Exception ex)
            {
                System.IO.File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/CallApiPineLab_" + Convert.ToString(DateTime.Now.Day) + Convert.ToString(DateTime.Now.Month) + Convert.ToString(DateTime.Now.Year) + ".txt"), "\nCallApiPineLab :-\n" + ex.Message + "------" + ex.TargetSite + "----------------------" + ex.Source);
                //new LogError().ServiceError(ex.Message, ex.StackTrace.ToString());                   
            }
            return output;
        }
        public static string DcriptLoginid(string loginid, string CHAIR)
        {
            CryptLib _crypt = new CryptLib();
            string output = ConfigurationManager.AppSettings["output"].ToString();
            string chair = CHAIR;//ConfigurationManager.AppSettings["chair"].ToString();           
            String iv = chair;//CryptLib.GenerateRandomIV(32); //16 bytes = 128 bits
            string key = CryptLib.getHashSha256(output, 32); //32 bytes = 256 bits            
            var dicrpt = _crypt.decrypt(loginid, key, iv);

            return dicrpt;
        }
        public static string DcriptPassword(string passwoed, string CHAIR)
        {
            CryptLib _crypt = new CryptLib();
            string output = ConfigurationManager.AppSettings["output"].ToString();
            string chair = CHAIR;//ConfigurationManager.AppSettings["chair"].ToString();
            String iv = chair;//CryptLib.GenerateRandomIV(32); //16 bytes = 128 bits
            string key = CryptLib.getHashSha256(output, 32); //32 bytes = 256 bits            
            var dicrpt = _crypt.decrypt(passwoed, key, iv);
            return dicrpt;
        }

    }
}