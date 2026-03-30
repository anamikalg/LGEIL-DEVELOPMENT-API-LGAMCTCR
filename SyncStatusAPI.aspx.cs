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
using LGAMCTCR.ServiceMethod;
using Newtonsoft.Json.Linq;

namespace LGAMCTCR
{
    public partial class SyncStatusAPI : System.Web.UI.Page
    {
        String g_XMLMessageResponse;
        String LoginId;
        String Password;
        string json = "";
        OracleConnection conn;
        String CHAIR;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {

                if (HttpContext.Current.Request.InputStream.Length > 0)
                {
                    HttpContext.Current.Request.InputStream.Position = 0;
                    using (var inputStream = new StreamReader(HttpContext.Current.Request.InputStream))
                    {
                        json = inputStream.ReadToEnd();
                    }
                }
                JObject jsond = JObject.Parse(json);
                LoginId = (string)jsond["loginid"];
                Password = (string)jsond["password"];
                CHAIR = (string)jsond["CHAIR"];
                string ConnectionString = ConfigurationManager.AppSettings["ConnectionString"];
                conn = new OracleConnection(ConnectionString);

                if (conn.State != ConnectionState.Open)
                    conn.Open();
            }
            catch (Exception ex)
            {
                Response.Write("<ERROR>Error in creating connection.</ERROR>");
                return;
            }

            try
            {
                LoginId = CommonMethod.DcriptLoginid(LoginId, CHAIR);
                Password = CommonMethod.DcriptLoginid(Password, CHAIR);
                if (LoginId == null)
                {
                    Response.Write("<ERROR>Parameter \"Loginid\" is missing.</ERROR>");
                    return;
                }

                if (Password == null)
                {
                    Response.Write("<ERROR>Parameter \"Password\" is missing.</ERROR>");
                    return;
                }
                try
                {
                    //File.AppendAllText(Server.MapPath("~/XMLFiles/Submit_" + LoginId + ".txt"), "\nRequest : " + Request.QueryString.ToString());
                }
                catch { }

                bool valid = ValidateLogin(LoginId, Password, conn);

                if (!valid)
                    Response.Write("<ERROR>Invalid username and/or password. Please enter again.</ERROR>");
                else
                {
                    if (UpdateSyncStatus(conn))
                    {
                        SuccessMessageXML("Synchronization successful.");
                    }
                    else
                    {
                        ErrorMessageXML("Synchronization failed.");
                    }
                    Response.Write(g_XMLMessageResponse);
                }
            }
            catch (Exception ex)
            {
                Response.Write("Error in page load : " + ex.Message); ;
            }
            finally
            {
                conn.Close();
                conn.Dispose();
            }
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

        bool UpdateSyncStatus(OracleConnection Connection)
        {
            try
            {
                OracleCommand cmdSelectStatus = new OracleCommand();
                cmdSelectStatus.Parameters.AddWithValue(":LOGINID", OracleType.VarChar).Value = LoginId.ToUpper();
                cmdSelectStatus.CommandText = @"select * from SyncStatus where LOGINID=:LOGINID";
                DataTable dtSelectStatus = DataClass.GetData(cmdSelectStatus, Connection);

                if (dtSelectStatus.Rows.Count <= 0)
                {
                    if (Connection.State != ConnectionState.Open)
                        Connection.Open();
                    OracleCommand cmdSyncStatus = new OracleCommand();
                    //cmdSyncStatus.Parameters.Add(":LOGINID", OracleType.VarChar, 20).Value = LoginId.ToUpper();
                    //cmdSyncStatus.Parameters.Add(":STATUS", OracleType.Number).Value = "1";
                    //cmdSyncStatus.Parameters.AddWithValue(":CREATIONDATE", OracleType.NVarChar).Value = DateTime.UtcNow.AddMinutes(330).ToString("DD-MMM-YYYY");
                    //cmdSyncStatus.Parameters.AddWithValue(":MODIFICATIONDATE", OracleType.NVarChar).Value = DateTime.UtcNow.AddMinutes(330).ToString("DD-MMM-YYYY");

                    cmdSyncStatus.CommandText = "insert into SyncStatus( LOGINID , STATUS , CREATIONDATE , MODIFICATIONDATE ) values( '" + LoginId.ToUpper() + "',1, sysdate , sysdate )";
                    //"insert into SyncStatus(LOGINID,STATUS,CREATIONDATE,MODIFICATIONDATE) values('" + LoginId.ToUpper() + "',1,'" + DateTime.UtcNow.AddMinutes(330).ToString("YYYY-MM-DD") + "','" + DateTime.UtcNow.AddMinutes(330).ToString("YYYY-MM-DD") + "')";

                    DataClass.ExecuteNonQuery(cmdSyncStatus, Connection);
                }
                else
                {
                    if (Connection.State != ConnectionState.Open)
                        Connection.Open();
                    OracleCommand cmdSyncStatus = new OracleCommand();
                    //cmdSyncStatus.Parameters.Add(":LOGINID", OracleType.VarChar, 20).Value = LoginId.ToUpper();
                    //cmdSyncStatus.Parameters.Add(":STATUS", OracleType.Number).Value = "1";
                    //cmdSyncStatus.Parameters.AddWithValue(":MODIFICATIONDATE", OracleType.NVarChar).Value = DateTime.UtcNow.AddMinutes(330).ToString("DD-MMM-YYYY");

                    cmdSyncStatus.CommandText = "update SyncStatus set STATUS = 1, MODIFICATIONDATE = sysdate where LOGINID ='" + LoginId.ToUpper() + "'";
                    //"update SyncStatus set STATUS = 1 , MODIFICATIONDATE = '" + DateTime.UtcNow.AddMinutes(330).ToString("YYYY-MM-DD") + "' where LOGINID = '" + LoginId.ToUpper() + "'";

                    DataClass.ExecuteNonQuery(cmdSyncStatus, Connection);
                }
                return true;
            }
            catch (Exception ex)
            {
                File.AppendAllText(Server.MapPath("~/Logs/SyncStatusAPIError_" + LoginId + ".txt"), "\r\nError(UpdateSyncStatus_" + FormatDate(DateTime.UtcNow.AddMinutes(330)) + ") : " + ex.Message.ToString());
                return false;
            }
        }

        private void ErrorMessageXML(String Message)
        {
            g_XMLMessageResponse = "<ERROR>" + Message + "</ERROR>";
        }

        private void SuccessMessageXML(String Message)
        {
            g_XMLMessageResponse = "<SUCCESS>" + Message + "</SUCCESS>";
        }

        string EscapeXmlReservedChar(string str)
        {
            return str.Replace("&", "&amp;").Replace("\"", "&quot;").Replace("'", "&apos;").Replace("<", "&lt;").Replace(">", "&gt;");
        }

        protected string FormatDate(DateTime dateValue)
        {
            string[] month = new string[] { "JAN ", "FEB ", "MAR ", "APR ", "MAY ", "JUN ", "JUL ", "AUG ", "SEP ", "OCT ", "NOV ", "DEC " };
            DateTime dt = (DateTime)dateValue;
            return month[dt.Month - 1] + dt.Day + " - " + dt.Year;
        }
    }
}
