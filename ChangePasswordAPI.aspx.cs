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

namespace LGAMCTCR
{
    public partial class ChangePasswordAPI : System.Web.UI.Page
    {
        String LoginId;
        String Password;

        String OLDPASSWORD;
        String NEWPASSWORD;

        String g_XMLMessageResponse;

        int TimeZoneMinutes;
        DateTime Date;
        OracleConnection conn;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {                
                string ConnectionString = ConfigurationManager.AppSettings["ConnectionString"];
                conn = new OracleConnection(ConnectionString);
                
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                TimeZoneMinutes = Convert.ToInt32(ConfigurationManager.AppSettings["TIMEZONEMINUTES"]);

                if (Request.QueryString["LoginId"] != null)
                    LoginId = Request.QueryString["LoginId"];
                else
                {
                    Response.Write("<ERROR>Parameter \"Loginid\" is missing.</ERROR>");
                    return;
                }

                if (Request.QueryString["Password"] != null)
                    Password = Request.QueryString["Password"];
                else
                {
                    Response.Write("<ERROR>Parameter \"Password\" is missing.</ERROR>");
                    return;
                }

                //if (Request.QueryString["OldPassword"] != null)
                //    OLDPASSWORD = Request.QueryString["OldPassword"];
                //else
                //{
                //    Response.Write("<ERROR>Parameter \"OldPassword\" is missing.</ERROR>");
                //    return;
                //}
                OLDPASSWORD = Password;

                if (Request.QueryString["NewPassword"] != null)
                    NEWPASSWORD = Request.QueryString["NewPassword"];
                else
                {
                    Response.Write("<ERROR>Parameter \"NewPassword\" is missing.</ERROR>");
                    return;
                }
                try
                {
                    File.AppendAllText(Server.MapPath("~/XMLFiles/Submit_" + LoginId + ".txt"), "\nRequest : " + Request.QueryString.ToString());
                }
                catch { }
                Date = System.DateTime.UtcNow.AddMinutes(TimeZoneMinutes);

                bool valid = ValidateLogin(LoginId, Password, conn);

                string[] UserDetail = new string[2];
                if (valid)
                {
                    ChangePassword(LoginId, OLDPASSWORD, NEWPASSWORD, conn);
                }
                else
                {
                    Response.Write(getErrorMessage("Invalid username and/or password. Please enter again."));
                }
                Response.Write(g_XMLMessageResponse);
            }
            catch (Exception ex)
            {                
                ErrorMessageXML(ex.Message.ToString());
            }
            finally
            {
                conn.Close();
            }
        }

        private string getErrorMessage(String Message)
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("<?xml version=\"1.0\"?>");
            sb.Append("<ServerResponse>");
            sb.Append("<Result>");
            sb.Append("FAIL");
            sb.Append("</Result>");
            sb.Append("<Message>" + Message);
            sb.Append("</Message>");
            sb.Append("<Dashboard>");
            sb.Append("</Dashboard>");
            sb.Append("<Processes>");
            sb.Append("</Processes>");
            sb.Append("<Mobile>");
            sb.Append("</Mobile>");
            sb.Append("</ServerResponse>");

            return sb.ToString();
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

        public void ChangePassword(string LoginId,string OldPassword,string NewPassword, OracleConnection conn)
        {
            try
            {
                OracleCommand command1 = new OracleCommand();

                command1.Parameters.AddWithValue(":LOGINID", OracleType.VarChar).Value = LoginId.ToUpper();
                command1.Parameters.AddWithValue(":PASSWORD", OracleType.VarChar).Value = Password.ToUpper();
                command1.CommandText = "Select * From LG_AMC_UPDATEDPASSWORD Where Upper(LOGINID) = :LOGINID and Upper(NEWPASSWORD) = :PASSWORD";

                DataTable table1 = DataClass.GetData(command1, conn);

                if (table1.Rows.Count > 0)
                {
                    OracleCommand Command = new OracleCommand();

                    Command.Parameters.AddWithValue(":LOGINID", OracleType.VarChar).Value = LoginId.ToUpper();
                    Command.Parameters.AddWithValue(":OLDPASSWORD", OracleType.VarChar).Value = OldPassword;
                    Command.Parameters.AddWithValue(":NEWPASSWORD", OracleType.VarChar).Value = NewPassword;
                    Command.Parameters.Add(":RECORDMODIFICATIONTIME", OracleType.DateTime).Value = DateTime.UtcNow.AddMinutes(TimeZoneMinutes);

                    Command.CommandText = "UPDATE LG_AMC_UPDATEDPASSWORD set OLDPASSWORD=:OLDPASSWORD,NEWPASSWORD=:NEWPASSWORD,RECORDMODIFICATIONTIME=:RECORDMODIFICATIONTIME where LOGINID=:LOGINID";

                    Command.Connection = conn;
                    Command.ExecuteNonQuery();
                }
                else
                {
                    OracleCommand Command = new OracleCommand();

                    Command.Parameters.AddWithValue(":LOGINID", OracleType.VarChar).Value = LoginId.ToUpper();
                    Command.Parameters.AddWithValue(":OLDPASSWORD", OracleType.VarChar).Value = OldPassword;
                    Command.Parameters.AddWithValue(":NEWPASSWORD", OracleType.VarChar).Value = NewPassword;
                    Command.Parameters.Add(":RECORDCREATIONTIME", OracleType.DateTime).Value = DateTime.UtcNow.AddMinutes(TimeZoneMinutes);

                    Command.CommandText = "INSERT INTO LG_AMC_UPDATEDPASSWORD(LOGINID,OLDPASSWORD,NEWPASSWORD,RECORDCREATIONTIME) VALUES (:LOGINID,:OLDPASSWORD,:NEWPASSWORD,:RECORDCREATIONTIME)";

                    Command.Connection = conn;
                    Command.ExecuteNonQuery();
                }

                SuccessMessageXML("You have changed password successfully.");
            }
            catch (Exception ex)
            {
                File.AppendAllText(Server.MapPath("~/Logs/ChangePasswordAPIError_" + LoginId + "_" + FormatDate(DateTime.UtcNow.AddMinutes(TimeZoneMinutes)) + ".txt"), "\r\nError(ChangePassword) : " + ex.Message.ToString());
                ErrorMessageXML(ex.Message.ToString());
            }
        }

        string EscapeXmlReservedChar(string str)
        {
            return str.Replace("&", "&amp;").Replace("\"", "&quot;").Replace("'", "&apos;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("-", " ");/*.Replace("\\\"", "&quot;")*/ ;
        }

        private void ErrorMessageXML(String Message)
        {
            g_XMLMessageResponse = "<ERROR>" + Message + "</ERROR>";
        }

        private void SuccessMessageXML(String Message)
        {
            g_XMLMessageResponse = "<SUCCESS>" + Message + "</SUCCESS>";
        }

        protected string FormatDate(DateTime dateValue)
        {
            string[] month = new string[] { "JAN ", "FEB ", "MAR ", "APR ", "MAY ", "JUN ", "JUL ", "AUG ", "SEP ", "OCT ", "NOV ", "DEC " };
            DateTime dt = (DateTime)dateValue;
            return month[dt.Month - 1] + dt.Day + " - " + dt.Year;
        }
    }
}
