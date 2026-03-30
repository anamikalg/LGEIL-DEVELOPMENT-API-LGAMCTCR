using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data.OracleClient;
using System.Data;
using System.IO;
using System.Xml;

namespace LGAMCTCR
{
    public partial class SubmitWaterQualityInformation : System.Web.UI.Page
    {
        OracleConnection conn;

        String LoginId;
        String Password;
        int TimeZoneMinutes;
        DateTime CurrentDate;
        string TokenValue = "";
        String g_XMLMessageResponse;
        bool PageResponce = false;
        string data = "";

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                string ConnectionString = ConfigurationManager.AppSettings["ConnectionString"];
                conn = new OracleConnection(ConnectionString);
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                TimeZoneMinutes = Convert.ToInt32(ConfigurationManager.AppSettings["TIMEZONEMINUTES"]);
                CurrentDate = DateTime.UtcNow.AddMinutes(TimeZoneMinutes);
            }
            catch (Exception ex)
            {
                ResponseMessageLogging(TokenValue, "<ERROR>Error in creating connection.</ERROR>", "N", LoginId, conn);
                Response.Write("<ERROR>Error in creating connection.</ERROR>");

                try
                {
                    //File.AppendAllText(Server.MapPath("~/Logger/SubmitWaterQualityInformation(Page_Load)_" + FormatDate(CurrentDate) + "_" + CurrentDate.Hour + "_" + CurrentDate.Minute + "_" + CurrentDate.Second + ".txt"), "\r\nError : " + ex.Message.ToString() + "\nRecord : " + Request.QueryString.ToString());
                }
                catch { }

                File.AppendAllText(Server.MapPath("~/Logs/SubmitWaterQualityInformation.txt"), "\nException : " + ex.Message.ToString() + "\nRecord : " + LoginId);

                return;
            }

            try
            {
                #region Submitted data validation
                if (Request.QueryString["LoginId"] != null)
                {
                    LoginId = Request.QueryString["LoginId"];
                }
                else
                {
                    ResponseMessageLogging(TokenValue, "<ERROR>Parameter \"Loginid\" is missing.</ERROR>", "N", LoginId, conn);
                    Response.Write("<ERROR>Parameter \"Loginid\" is missing.</ERROR>");
                    return;
                }

                if (Request.QueryString["Password"] != null)
                {
                    Password = Request.QueryString["Password"];
                }
                else
                {
                    ResponseMessageLogging(TokenValue, "<ERROR>Parameter \"Password\" is missing.</ERROR>", "N", LoginId, conn);
                    Response.Write("<ERROR>Parameter \"Password\" is missing.</ERROR>");
                    return;
                }
                #endregion

                bool valid = ValidateLogin(LoginId, Password, conn);

                if (valid)
                {
                    Page.Response.ContentType = "text/xml";
                    StreamReader reader = new StreamReader(Page.Request.InputStream);
                    String xmlData = reader.ReadToEnd();

                   
                   
                   data = xmlData.Substring(xmlData.IndexOf("data=") + 5);
                   Request.InputStream.Close();
                    data = Uri.UnescapeDataString(data);

                   

                    ProcessData(data, conn);
                }
                else
                {
                    ResponseMessageLogging(TokenValue, "Invalid username and/or password. Please enter again.", "N", LoginId, conn);
                    ErrorMessageXML("Invalid username and/or password. Please enter again.", PageResponce);
                }

                ResponseMessageLogging(TokenValue, g_XMLMessageResponse, "Y", LoginId, conn);
            }
            catch (Exception ex)
            {
                ResponseMessageLogging(TokenValue, "<ERROR>Input value is invalid.</ERROR>", "N", LoginId, conn);
                Response.Write("<ERROR>Input value is invalid.</ERROR>");
                File.AppendAllText(Server.MapPath("~/Logs/SubmitWaterQualityInformation.txt"), "\nException : " + ex.Message.ToString() + "\nRecord : " + LoginId);
                return;
            }
            finally
            {
                //conn.Close();
                //conn.Dispose();
            }

            Response.Write(g_XMLMessageResponse);
        }

        public bool ResponseMessageLogging(string uuid, string message, string status, string createdby, OracleConnection Conn)
        {
            try
            {
                if (uuid != null)
                {
                    if (uuid.Trim() != "")
                    {
                        OracleCommand cmd = new OracleCommand();
                        cmd.CommandText = "insert into ResponseMessageLog(UUID,MESSAGE,STATUS,CREATEDBY,CREATIONTIME)values(:UUID,:MESSAGE,:STATUS,:CREATEDBY,:CREATIONTIME) ";
                        cmd.Parameters.AddWithValue(":UUID", OracleType.VarChar).Value = uuid;
                        cmd.Parameters.AddWithValue(":MESSAGE", OracleType.VarChar).Value = message;
                        cmd.Parameters.AddWithValue(":STATUS", OracleType.VarChar).Value = status;
                        cmd.Parameters.AddWithValue(":CREATEDBY", OracleType.VarChar).Value = createdby;
                        cmd.Parameters.AddWithValue(":CREATIONTIME", OracleType.DateTime).Value = DateTime.UtcNow.AddMinutes(TimeZoneMinutes);

                        cmd.Connection = Conn;
                        cmd.ExecuteNonQuery();

                        return true;
                    }
                    return false;
                }
                else { return false; }
            }
            catch (Exception ex)
            {
                File.AppendAllText(Server.MapPath("~/Logs/SaveSMS.txt"), "\nException : " + ex.Message.ToString() + "\nRecord : " + uuid + "," + message + "," + status + "," + createdby);
                return false;
            }
        }

        protected string FormatDate(DateTime dateValue)
        {
            string[] month = new string[] { "JAN ", "FEB ", "MAR ", "APR ", "MAY ", "JUN ", "JUL ", "AUG ", "SEP ", "OCT ", "NOV ", "DEC " };
            DateTime dt = (DateTime)dateValue;
            return month[dt.Month - 1] + dt.Day + " - " + dt.Year;
        }

        bool ValidateLogin(String LoginId, String Password, OracleConnection Conn)
        {
            try
            {
                OracleCommand command = new OracleCommand();

                command.Parameters.AddWithValue(":LOGINID", OracleType.VarChar).Value = LoginId.ToUpper();
                command.Parameters.AddWithValue(":PASSWORD", OracleType.VarChar).Value = Password.ToUpper();
                command.CommandText = "Select * From csnet_mobile_user_master_v Where Upper(EMPLOYEE_NO) = :LOGINID and Upper(PASSWORD) = :PASSWORD and Upper(DELETE_FLAG)='F' and Upper(DISABLE_FLAG)='F'";

                DataTable table = DataClass.GetData(command, Conn);

                if (table.Rows.Count > 0)
                    return true;
                else
                    return false;
            }
            catch (Exception ex)
            {
                File.AppendAllText(Server.MapPath("~/Logs/SubmitWaterQualityInformation.txt"), "\nException : " + ex.Message.ToString() + "\nRecord : " + LoginId);
                return false;
            }
        }

        private void ErrorMessageXML(String Message, bool PageResponce)
        {
            if (PageResponce)
            {
                g_XMLMessageResponse = "" + Message + "";
            }
            else
            {
                g_XMLMessageResponse = "<ERROR>" + Message + "</ERROR>";
            }
        }

        protected bool ProcessData(string data, OracleConnection Conn)
        {
            try
            {
                bool resultSuccess = false;
                String ProcessData = "";

                data = UnEscapeXmlReservedChar(data);

                String startElement = "<SubmitWaterQualityInformation>";
                String endElement = "</SubmitWaterQualityInformation>";

                int startElementIndex = data.IndexOf(startElement) + startElement.Length;

                ProcessData = data.Substring(startElementIndex, data.Length - startElementIndex);
                int endElementIndex = ProcessData.IndexOf(endElement);

                if (endElementIndex < 0)
                {
                    return false;
                }

                ProcessData = ProcessData.Substring(0, endElementIndex);

                if (ProcessData == "")
                {
                    return false;
                }

                XmlDocument doc = new XmlDocument();
                doc.Load(new StringReader(ProcessData));

                XmlElement root = doc.DocumentElement;
                XmlNodeList nodes = root.ChildNodes;

                DataSet ds = new DataSet();
                ds.ReadXml(new StringReader(ProcessData));

                if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    resultSuccess = SubmitWaterQualityInformationData(ds, Conn);
                    return resultSuccess;
                }
                else
                {
                    g_XMLMessageResponse = "Input value is invalid.";
                    return false;
                }
            }
            catch (Exception ex)
            {
                g_XMLMessageResponse = "Input value is invalid.";
                File.AppendAllText(Server.MapPath("~/Logs/SubmitWaterQualityInformation.txt"), "\nException : " + ex.Message.ToString() + "\nRecord : " + LoginId);
                return false;
            }
        }

        public bool SubmitWaterQualityInformationData(DataSet ds, OracleConnection Conn)
        {
            try
            {
                OracleCommand cmd = new OracleCommand();

                cmd.CommandText = "Insert into WATERQUALITYINFO_TB(CLAIM_NO, TDS, IN_PRESSURE, PPM, OTHER_INFO, ATTRIBUTE1, CREATED_BY)" +
                                     " Values(:ClaimNo,:TDS,:Pressure,:PPM,:OtherInfo,:ServiceType,:created_by)";

                cmd.Parameters.AddWithValue(":ClaimNo", OracleType.VarChar).Value = ds.Tables[0].Rows[0]["ClaimNo"];
                cmd.Parameters.AddWithValue(":TDS", OracleType.Number).Value = ds.Tables[0].Rows[0]["TDS"];
                cmd.Parameters.AddWithValue(":Pressure", OracleType.Number).Value = ds.Tables[0].Rows[0]["Pressure"];
                cmd.Parameters.AddWithValue(":PPM", OracleType.VarChar).Value = ds.Tables[0].Rows[0]["PPM"];
                cmd.Parameters.AddWithValue(":OtherInfo", OracleType.VarChar).Value = ds.Tables[0].Rows[0]["OtherInfo"];
                cmd.Parameters.AddWithValue(":ServiceType", OracleType.VarChar).Value = ds.Tables[0].Rows[0]["ServiceType"];
                cmd.Parameters.AddWithValue(":created_by", OracleType.Number).Value = LoginId;

                cmd.Connection = Conn;
                cmd.ExecuteNonQuery();

                g_XMLMessageResponse = "<MESSAGE>Data submitted successfully.</MESSAGE>";
                return true;
            }
            catch (Exception ex)
            {
                File.AppendAllText(Server.MapPath("~/Logs/SubmitWaterQualityInformation.txt"), "\nException : " + ex.Message.ToString() + "\nRecord : " + LoginId);
                g_XMLMessageResponse = "<MESSAGE>Problem while submiting data.</MESSAGE>";
                return false;
            }
        }

        string UnEscapeXmlReservedChar(string str)
        {
            return str.Replace("\\\\", "\\").Replace("\\\"", "\"").Replace("&apos;", "'").Replace("&amp;", "&").Replace("&lt;", "<").Replace("&gt;", ">").Replace("&quot;", "\"");//
        }
    }
}