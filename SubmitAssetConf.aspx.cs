using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Data.OracleClient;
using System.Text;
using System.Web.Configuration;
using System.IO;
using System.Xml;

namespace LGAMCTCR
{
    public partial class SubmitAssetConf : System.Web.UI.Page
    {
        OracleConnection conn;

        String LoginId;
        String Password;
        string data = "";
        string TokenValue = "";
        DateTime CurrentDate;
        bool PageResponce = false;
        int TimeZoneMinutes;
        String g_XMLMessageResponse;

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
                    File.AppendAllText(Server.MapPath("~/Logger/SubmitRecordsError(Page_Load)_" + FormatDate(CurrentDate) + "_" + CurrentDate.Hour + "_" + CurrentDate.Minute + "_" + CurrentDate.Second + ".txt"), "\r\nError : " + ex.Message.ToString() + "\nRecord : " + Request.QueryString.ToString());
                }
                catch { }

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

                Page.Response.ContentType = "text/xml";
                StreamReader reader = new StreamReader(Page.Request.InputStream);
                String xmlData = reader.ReadToEnd();

                data = xmlData.Substring(xmlData.IndexOf("data=") + 5);
                Request.InputStream.Close();
                data = Uri.UnescapeDataString(data);

                try
                {
                    File.AppendAllText(Server.MapPath("~/Logs/SubmitRecords_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\n" + Request.QueryString.ToString());
                }
                catch { }
                #endregion

                bool valid = ValidateLogin(LoginId, Password, conn);

                if (valid)
                {
                    ProcessXML(data, conn);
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
                return;
            }
            finally
            {
                conn.Close();
                conn.Dispose();
            }

            Response.Write(g_XMLMessageResponse);
        }

        bool ProcessXML(String XmlData, OracleConnection conn)
        {
            try
            {
                bool resultSuccess = false;
                String LeaveXMLData = "";

                String startElement = "<AssetConfirmation>";
                String endElement = "</AssetConfirmation>";

                int startElementIndex = XmlData.IndexOf(startElement) + startElement.Length;

                LeaveXMLData = XmlData.Substring(startElementIndex, XmlData.Length - startElementIndex);
                int endElementIndex = LeaveXMLData.IndexOf(endElement);

                if (endElementIndex < 0)
                    return false;

                LeaveXMLData = LeaveXMLData.Substring(0, endElementIndex);
                LeaveXMLData = UnEscapeXmlReservedChar(LeaveXMLData);

                if (LeaveXMLData == "")
                    return false;
                XmlDocument doc = new XmlDocument();
                doc.Load(new StringReader(LeaveXMLData));

                XmlElement root = doc.DocumentElement;

                if (root.Name.ToUpper() == "AssetConf".ToUpper())
                {
                    XmlNodeList nodes = root.ChildNodes;

                    DataSet dataSetMyDay = new DataSet();
                    dataSetMyDay.ReadXml(new StringReader(LeaveXMLData));

                    resultSuccess = ProcessOperation(dataSetMyDay, conn);
                }

                return resultSuccess;
            }
            catch (Exception ex)
            {
                if (PageResponce)
                {
                    ErrorMessageXML("Input value is invalid.", PageResponce);
                }
                else
                {
                    ErrorMessageXML("Input value is invalid.", PageResponce);
                }
                return false;
            }
        }

        string UnEscapeXmlReservedChar(string str)
        {
            return str.Replace("\\\\", "\\").Replace("\\\"", "\"").Replace("&apos;", "'").Replace("&amp;", "&").Replace("&lt;", "<").Replace("&gt;", ">").Replace("&quot;", "\"");//
        }

        private bool ProcessOperation(DataSet data, OracleConnection conn)
        {
            int flag = 0;
            try
            {
                if (data != null && data.Tables.Count > 0)
                {
                    for (int i = 0; i < data.Tables[0].Rows.Count; i++)
                    {
                        StringBuilder sb = new StringBuilder();
                        string[] resourceProfile = new string[2];
                        //resourceProfile = getProfile(LoginId, conn);

                        string rec_id = data.Tables[0].Rows[i]["rec_id"].ToString();
                        string ok_qty = data.Tables[0].Rows[i]["ok_qty"].ToString();
                        string defect_qty = data.Tables[0].Rows[i]["defect_qty"].ToString();
                        string app_process_flag = "Y";
                        DateTime app_process_date = DateTime.Now;
                        string last_updated_by = LoginId.ToString();
                        DateTime last_update_date = DateTime.Now;

                        OracleCommand cmd = new OracleCommand();

                        cmd.Parameters.AddWithValue(":ok_qty", OracleType.Number).Value = Convert.ToInt32(ok_qty);
                        cmd.Parameters.AddWithValue(":defect_qty", OracleType.Number).Value = Convert.ToInt32(defect_qty);
                        cmd.Parameters.AddWithValue(":app_process_flag", OracleType.VarChar).Value = Convert.ToString(app_process_flag);
                        cmd.Parameters.AddWithValue(":app_process_date", OracleType.DateTime).Value = Convert.ToDateTime(app_process_date);
                        cmd.Parameters.AddWithValue(":last_updated_by", OracleType.VarChar).Value = Convert.ToString(last_updated_by);
                        cmd.Parameters.AddWithValue(":last_update_date", OracleType.DateTime).Value = Convert.ToDateTime(last_update_date);
                        cmd.Parameters.AddWithValue(":rec_id", OracleType.Number).Value = Convert.ToInt32(rec_id);

                        cmd.Connection = conn;

                        cmd.CommandText = "update CSNET_LGC_ASSET_CNFM_v lac set lac.ok_qty=:ok_qty," +
                                          " lac.defect_qty=:defect_qty," +
                                          " lac.app_process_flag=:app_process_flag," +
                                          " lac.app_process_date=:app_process_date," +
                                          " lac.last_updated_by=:last_updated_by," +
                                          " lac.last_update_date=:last_update_date" +
                                          " Where lac.rec_id=:rec_id";

                        cmd.ExecuteNonQuery();


                    }
                }
            }
            catch (Exception ex)
            {
                flag = 1;
                File.AppendAllText(Server.MapPath("~/Logs/AssetConf.txt"), "\nException : " + ex.Message.ToString() + "\nRecord : " + LoginId);
            }

            if (flag == 0)
            {
                g_XMLMessageResponse = "<MESSAGE>Data submitted successfully.</MESSAGE>";
                return true;
            }
            else
            {
                g_XMLMessageResponse = "<MESSAGE>Problem while submiting data.</MESSAGE>";
                return false;
            }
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
                //OracleCommand command1 = new OracleCommand();

                //command1.Parameters.AddWithValue(":LOGINID", OracleType.VarChar).Value = LoginId.ToUpper();
                //command1.Parameters.AddWithValue(":PASSWORD", OracleType.VarChar).Value = Password.ToUpper();
                //command1.CommandText = "Select * From LG_AMC_UPDATEDPASSWORD Where Upper(LOGINID) = :LOGINID and Upper(NEWPASSWORD) = :PASSWORD";

                //DataTable table1 = DataClass.GetData(command1, Conn);

                //if (table1.Rows.Count > 0)
                //{
                //    return true;
                //}
                //else
                //{
                OracleCommand command = new OracleCommand();

                command.Parameters.AddWithValue(":LOGINID", OracleType.VarChar).Value = LoginId.ToUpper();
                command.Parameters.AddWithValue(":PASSWORD", OracleType.VarChar).Value = Password.ToUpper();
                command.CommandText = "Select * From csnet_mobile_user_master_v Where Upper(EMPLOYEE_NO) = :LOGINID and Upper(PASSWORD) = :PASSWORD and Upper(DELETE_FLAG)='F' and Upper(DISABLE_FLAG)='F'";

                DataTable table = DataClass.GetData(command, Conn);

                if (table.Rows.Count > 0)
                    return true;
                else
                    return false;
                //}
            }
            catch
            {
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

        private string[] getProfile(string LoginId, OracleConnection Conn)
        {
            try
            {
                OracleCommand command = new OracleCommand(" Select USERTYPE from SSEMS_AM_LOGIN_VIEW Where Upper(resourceuserId) = :resourceid");
                command.Parameters.AddWithValue(":resourceid", OracleType.VarChar).Value = LoginId;

                DataTable table1 = DataClass.GetData(command, Conn);
                string[] Data = new String[2];

                if (table1.Rows.Count > 0)
                {
                    Data[0] = LoginId;
                    Data[1] = table1.Rows[0]["USERTYPE"].ToString();
                }
                return Data;
            }
            catch (Exception e)
            {
                ErrorMessageXML(e.Message.ToString());
                return null;
            }
        }

        private void ErrorMessageXML(String Message)
        {
            g_XMLMessageResponse = "<ERROR>" + Message + "</ERROR>";
        }

        private string getAMBM_ID(string Resourceuserid, string User, OracleConnection conn)
        {
            string AMBM_ID = "0";
            try
            {
                OracleCommand command = new OracleCommand();

                if (User.ToUpper() == "am".ToUpper())
                {
                    command.CommandText = "Select AMBM.AM_ID AMBM_ID from tb_sse_am_bm_rm_rsc_map_v AMBM Where AMBM.RESOURCEID=:RESOURCEID";
                    command.Parameters.AddWithValue(":RESOURCEID", OracleType.Number).Value = Resourceuserid;
                }
                else if (User.ToUpper() == "bm".ToUpper())
                {
                    command.CommandText = "Select AMBM.BM_ID AMBM_ID from tb_sse_am_bm_rm_rsc_map_v AMBM Where AMBM.RESOURCEID=:RESOURCEID";
                    command.Parameters.AddWithValue(":RESOURCEID", OracleType.Number).Value = Resourceuserid;
                }

                DataTable dt = DataClass.GetData(command, conn);

                if (dt != null && dt.Rows.Count > 0)
                {
                    AMBM_ID = dt.Rows[0]["AMBM_ID"].ToString();
                }
            }
            catch (Exception e)
            {
                ErrorMessageXML(e.Message.ToString());
                return null;
            }

            return AMBM_ID;
        }

        string Get_TL_GCMClientID(string AMBM_ID, OracleConnection Connection)
        {
            try
            {
                OracleCommand command = new OracleCommand();
                string query = "Select GCM_Client_ID from RESOURCE_GCM_CLIENT_ID_TB" +
                               " Where RESOURCEID =:RESOURCEID";

                command.CommandText = query;
                command.Parameters.Add(":RESOURCEID", OracleType.VarChar).Value = AMBM_ID;

                DataTable table = DataClass.GetData(command, Connection);
                if (table.Rows.Count > 0)
                {
                    return table.Rows[0]["GCM_Client_ID"].ToString();
                }
                else
                    return "";
            }
            catch (Exception ex)
            {
                File.WriteAllText(Server.MapPath("~/Logger/ErrorLog_" + AMBM_ID + ".txt"), ex.ToString());
                return "";
            }
        }

        string Get_Resource_Name(string resourceId, OracleConnection conn)
        {
            string Resource_Name = "";
            try
            {
                OracleCommand command = new OracleCommand();
                string query = "Select u.resourcename from tb_resource_mobile_v u where u.RESOURCEID=:RESOURCEID";

                command.CommandText = query;
                command.Parameters.Add(":RESOURCEID", OracleType.VarChar).Value = resourceId;

                DataTable dt = DataClass.GetData(command, conn);
                if (dt.Rows.Count > 0)
                {
                    Resource_Name = dt.Rows[0]["resourcename"].ToString();
                }
            }
            catch (Exception ex)
            {
                File.WriteAllText(Server.MapPath("~/Logs/ErrorLog_" + resourceId + ".txt"), ex.ToString());
            }

            return Resource_Name;
        }

        string Get_BM_Name(string bmId, OracleConnection conn)
        {
            string BMNAME = "";
            try
            {
                OracleCommand command = new OracleCommand();
                string query = "Select U.AMNAME From SSEMS_AM_LOGIN_VIEW u Where U.RESOURCEUSERID=:RESOURCEID";

                command.CommandText = query;
                command.Parameters.Add(":RESOURCEID", OracleType.VarChar).Value = bmId;

                DataTable dt = DataClass.GetData(command, conn);
                if (dt.Rows.Count > 0)
                {
                    BMNAME = dt.Rows[0]["AMNAME"].ToString();
                }
            }
            catch (Exception ex)
            {
                File.WriteAllText(Server.MapPath("~/Logger/ErrorLog_" + bmId + ".txt"), ex.ToString());
            }

            return BMNAME;
        }
    }
}
