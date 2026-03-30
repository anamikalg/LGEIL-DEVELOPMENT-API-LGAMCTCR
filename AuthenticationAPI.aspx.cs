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
    public partial class AuthenticationAPI : System.Web.UI.Page
    {
        String LoginId;
        String Password;

        String MOBILENUMBER;
        String EMPLOYEENAME;
        String GERP_SHIPTO_CODE;
        String BRANCH;
        String ImagePostUrl;
        String g_XMLMessageResponse;

        String MESSAGE;
        String DASHBOARD;

        int TimeZoneMinutes;
        DateTime Date;
        OracleConnection conn;
        bool VersionCheck = true;
        string LatestVersion = "";
        string AppLink = "";
        string Role = "";
        string ConnectionString = string.Empty;
        string CESS_PER = string.Empty;
        string CESS_FLAG = string.Empty;
        string BSM_ID = string.Empty;
        string BSM_NAME = string.Empty;
        string RSM_ID = string.Empty;
        string RSM_NAME = string.Empty;
        string TL_ID = string.Empty;
        string TL_NAME = string.Empty;
        string HOD_ID = string.Empty;
        string HOD_NAME = string.Empty;
        string LGC_NAME = string.Empty;
        //Noor, CR fro festival 10 sep 2020
        string OFFER_FLAG = string.Empty;
        string OFFER_START_DATE = string.Empty;
        string OFFER_END_DATE = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                ImagePostUrl = ConfigurationManager.AppSettings["IMAGEPOSTURL"];
                VersionCheck = bool.Parse(ConfigurationManager.AppSettings["VersionCheck"]);
                LatestVersion = ConfigurationManager.AppSettings["LatestVersion"];
                AppLink = ConfigurationManager.AppSettings["AppLink"];
                ConnectionString = ConfigurationManager.AppSettings["ConnectionString"];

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

                try
                {
                    File.AppendAllText(Server.MapPath("~/XMLFiles/Submit_" + LoginId + ".txt"), "\nRequest : " + Request.QueryString.ToString());
                }
                catch { }

                if (VersionCheck)
                {
                    if (Request.QueryString["Version"] != null)
                    {
                        string version = Request.QueryString["Version"].ToString();
                        if (LatestVersion.Trim() != version.Trim())
                        {
                            Response.Write(getErrorMessage("LGCollection Version upgraded, Please download new version (" + LatestVersion.Trim() + ")."));
                            return;
                        }
                    }
                    else
                    {
                        Response.Write(getErrorMessage("LGCollection Version upgraded, Please download new version (" + LatestVersion.Trim() + ")."));
                        return;
                    }
                }

                Date = System.DateTime.UtcNow.AddMinutes(TimeZoneMinutes);

                int valid = ValidateLogin(LoginId, Password, conn);

                string[] UserDetail = new string[2];
                if (valid == 1)
                {
                    try
                    {
                        SaveLoginLog(LoginId, conn);
                    }
                    catch { }

                    GetDashBoardMessageInfo(conn, LoginId);//For Dashboard Message

                    UserDetail = getUserDetail(LoginId, conn);//For UserDetail Against LoginId

                    AuthenticationData(conn, true, UserDetail, Password);//For Server Response (Result, Message, Dashboard, Processes, Mobile)
                }
                else
                {
                   // if (valid == -1)
                   // {
                   //     Response.Write(getErrorMessage("You are required to use New Engineer Application. Please contact administirator for more information."));
                   // }
                    if (valid < 5)
                    {
                        Response.Write(getErrorMessage("Invalid username and/or password. Please enter again."));
                    }
                    else if (valid >= 5)
                    {
                        Response.Write(getErrorMessage("Your account has been blocked.Please contact administirator."));
                    }

                }
            }
            catch (Exception ex)
            {
                try
                {
                    SaveLoginLog(LoginId, conn);
                }
                catch { }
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
            sb.Append("<Url>" + AppLink + "</Url>");
            sb.Append("<Dashboard>");
            sb.Append("</Dashboard>");
            sb.Append("<Processes>");
            sb.Append("</Processes>");
            sb.Append("<Mobile>");
            sb.Append("</Mobile>");
            sb.Append("</ServerResponse>");

            return sb.ToString();
        }

        void GetDashBoardMessageInfo(OracleConnection Connection, String LOGINID)
        {
            try
            {
                MESSAGE = "Logged in successfully.";
                DASHBOARD = " ";
            }
            catch (Exception e)
            {
                ErrorMessageXML(e.Message.ToString());
            }
        }

        private string[] getUserDetail(string LoginId, OracleConnection conn)
        {
            try
            {
                OracleCommand command = new OracleCommand("select FIRST_NAME||' '||LAST_NAME as NAME,MOBILE_NO,GERP_SHIPTO_CODE,BRANCH,ROLE,CESS_PER,CESS_FLAG,BSM_ID,BSM_NAME,RSM_ID,RSM_NAME,TL_ID,TL_NAME,HOD_ID,HOD_NAME,LGC_NAME,OFFER_FLAG,OFFER_START_DATE,OFFER_END_DATE from CSNET_MOBILE_USER_MASTER_V Where Upper(EMPLOYEE_NO) = :EMPLOYEE_NO and Upper(DELETE_FLAG)='F' and Upper(DISABLE_FLAG)='F'");
                command.Parameters.AddWithValue(":EMPLOYEE_NO", OracleType.VarChar).Value = LoginId.ToUpper();

                DataTable table = DataClass.GetData(command, conn);
                if (table.Rows.Count > 0)
                {
                    EMPLOYEENAME = table.Rows[0]["NAME"].ToString();
                    GERP_SHIPTO_CODE = table.Rows[0]["GERP_SHIPTO_CODE"].ToString();
                    BRANCH = table.Rows[0]["BRANCH"].ToString();
                    MOBILENUMBER = table.Rows[0]["MOBILE_NO"].ToString();
                    Role = table.Rows[0]["ROLE"].ToString();
                    CESS_PER = Convert.ToString(table.Rows[0]["CESS_PER"]);
                    CESS_FLAG = table.Rows[0]["CESS_FLAG"].ToString();
                    //New
                    LGC_NAME = table.Rows[0]["LGC_NAME"].ToString();
                    BSM_ID = table.Rows[0]["BSM_ID"].ToString();
                    BSM_NAME = table.Rows[0]["BSM_NAME"].ToString();
                    RSM_ID = table.Rows[0]["RSM_ID"].ToString();
                    RSM_NAME = table.Rows[0]["RSM_NAME"].ToString();
                    TL_ID = table.Rows[0]["TL_ID"].ToString();
                    TL_NAME = table.Rows[0]["TL_NAME"].ToString();
                    HOD_ID = table.Rows[0]["HOD_ID"].ToString();
                    HOD_NAME = table.Rows[0]["HOD_NAME"].ToString();
                    //Noor, Cr fro fest, 10 sep 2020
                    OFFER_FLAG = table.Rows[0]["OFFER_FLAG"].ToString();
                    OFFER_START_DATE = table.Rows[0]["OFFER_START_DATE"].ToString();
                    OFFER_END_DATE = table.Rows[0]["OFFER_END_DATE"].ToString();
                }
                else
                    return null;

                //OracleCommand command1 = new OracleCommand("Select * From tb_profile_mobile_v where resourceid = :resourceid");
                //command1.Parameters.AddWithValue(":resourceid", OracleType.Number).Value = resourceUserId;

                //DataTable table1 = DataClass.GetData(command1, conn);
                string[] Data = new String[2];
                //if (table1.Rows.Count > 0)
                //{
                //    Data[0] = table1.Rows[0]["UserDetail"].ToString();
                //    Data[1] = table1.Rows[0]["profilename"].ToString();
                //}
                return Data;
            }
            catch (Exception e)
            {
                ErrorMessageXML(e.Message.ToString());
                return null;
            }
        }

        public void AuthenticationData(System.Data.OracleClient.OracleConnection Con, bool valid, string[] Login, string pwd)
        {
            try
            {
                DataSet Nextds = new DataSet();

                StringBuilder sb = new StringBuilder();

                if (valid)
                {
                    sb.Append("<?xml version=\"1.0\"?>");
                    sb.Append("<ServerResponse>");

                    sb.Append("<Result>");
                    if (valid)
                        sb.Append("SUCCESS");
                    else
                        sb.Append("FAIL");
                    sb.Append("</Result>");

                    sb.Append("<Message>" + EscapeXmlReservedChar(MESSAGE));
                    sb.Append("</Message>");

                    sb.Append("<Dashboard>" + EscapeXmlReservedChar(DASHBOARD));
                    sb.Append("</Dashboard>");

                    sb.Append("<Mobile>" + EscapeXmlReservedChar(MOBILENUMBER) + "</Mobile>");

                    //sb.Append("<Profile>" + EscapeXmlReservedChar(Login[1]) + "</Profile>");

                    sb.Append("<Name>" + EscapeXmlReservedChar(EMPLOYEENAME) + "</Name>");

                    sb.Append("<Branch>" + EscapeXmlReservedChar(BRANCH) + "</Branch>");
                    sb.Append("<Role>" + EscapeXmlReservedChar(Role) + "</Role>");
                    sb.Append("<CESS_FLAG>" + EscapeXmlReservedChar(CESS_FLAG) + "</CESS_FLAG>");
                    sb.Append("<CESS_PER>" + EscapeXmlReservedChar(CESS_PER) + "</CESS_PER>");

                    //New
                    sb.Append("<LGC_NAME>" + EscapeXmlReservedChar(LGC_NAME) + "</LGC_NAME>");
                    sb.Append("<BSM_ID>" + EscapeXmlReservedChar(BSM_ID) + "</BSM_ID>");
                    sb.Append("<BSM_NAME>" + EscapeXmlReservedChar(BSM_NAME) + "</BSM_NAME>");
                    sb.Append("<RSM_ID>" + EscapeXmlReservedChar(RSM_ID) + "</RSM_ID>");
                    sb.Append("<RSM_NAME>" + EscapeXmlReservedChar(RSM_NAME) + "</RSM_NAME>");
                    sb.Append("<TL_ID>" + EscapeXmlReservedChar(TL_ID) + "</TL_ID>");
                    sb.Append("<TL_NAME>" + EscapeXmlReservedChar(TL_NAME) + "</TL_NAME>");
                    sb.Append("<HOD_ID>" + EscapeXmlReservedChar(HOD_ID) + "</HOD_ID>");
                    sb.Append("<HOD_NAME>" + EscapeXmlReservedChar(HOD_NAME) + "</HOD_NAME>");

                    //Noor, CR for Festival
                    sb.Append("<OFFER_FLAG>" + EscapeXmlReservedChar(OFFER_FLAG) + "</OFFER_FLAG>");
                    sb.Append("<OFFER_START_DATE>" + EscapeXmlReservedChar(OFFER_START_DATE) + "</OFFER_START_DATE>");
                    sb.Append("<OFFER_END_DATE>" + EscapeXmlReservedChar(OFFER_END_DATE) + "</OFFER_END_DATE>");


                    sb.Append("<GERP_SHIPTO_CODE>" + EscapeXmlReservedChar(GERP_SHIPTO_CODE) + "</GERP_SHIPTO_CODE>");                    

                    sb.Append("<ImagePostUrl>" + EscapeXmlReservedChar(ImagePostUrl) + "</ImagePostUrl>");

                    sb.Append("</ServerResponse>");

                    Response.Write(sb.ToString());
                }
                else
                {
                    sb.Append("FAIL");
                }
            }
            catch (Exception ex)
            {
                ErrorMessageXML(ex.Message.ToString());
            }
        }
        string loginchkbranch(String LoginId, String Password, OracleConnection Conn)
        {
            DataTable table = new DataTable();
            DataTable tab = new DataTable();

            try
            {
                
                OracleCommand command = new OracleCommand();
                command.Parameters.AddWithValue(":LOGINID", OracleType.VarChar).Value = LoginId.ToUpper();
                command.CommandText = "Select BRANCH From csnet_mobile_user_master_v where Upper(EMPLOYEE_NO)  = :LOGINID";
                tab = DataClass.GetData(command, Conn);
                if (tab.Rows.Count > 0)
                {
                    return Convert.ToString(tab.Rows[0]["BRANCH"]);
                }
                else
                {
                    return "";
                }

            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateCounter_" + LoginId.ToUpper() + "_" + DateTime.Now.Day.ToString() + "" + DateTime.Now.Month.ToString() + "" + DateTime.Now.Year.ToString() + ".txt"), "\nError:-\n" + ex.Message);
                return "";
            }
        }
        Int32 chkbranchname(String branchname, OracleConnection Conn)
        {
            DataTable table = new DataTable();
            DataTable tab = new DataTable();

            try
            {

                OracleCommand command = new OracleCommand();
                command.Parameters.AddWithValue(":branchname", OracleType.VarChar).Value = branchname.ToUpper();
                command.CommandText = "Select * From MOB_USER_MASTER Where Upper(BRANCH) = :branchname";
                tab = DataClass.GetData(command, Conn);
                if (tab.Rows.Count > 0)
                {
                    return -1;
                }
                else
                {
                    return 1;
                }

            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateCounter_" + LoginId.ToUpper() + "_" + DateTime.Now.Day.ToString() + "" + DateTime.Now.Month.ToString() + "" + DateTime.Now.Year.ToString() + ".txt"), "\nError:-\n" + ex.Message);
                return 0;
            }
        }

        int ValidateLogin(String LoginId, String Password, OracleConnection Conn)
        {
            DataTable tab = new DataTable();
            DataTable table = new DataTable();
            try
            {
               // string branchname = loginchkbranch(LoginId, Password, conn);
               //Int32 branchnames = chkbranchname(branchname, conn);
               //
               //if (branchnames == -1)
               //{     
               //
               //    return -1;
               //
               //}
                OracleCommand command = new OracleCommand();
                command.Parameters.AddWithValue(":LOGINID", OracleType.VarChar).Value = LoginId.ToUpper();
                command.Parameters.AddWithValue(":PASSWORD", OracleType.VarChar).Value = Password.ToUpper();
                command.CommandText = "Select * From csnet_mobile_user_master_v Where Upper(EMPLOYEE_NO) = :LOGINID and Upper(PASSWORD) = :PASSWORD and Upper(DELETE_FLAG)='F' and Upper(DISABLE_FLAG)='F'";
                table = DataClass.GetData(command, Conn);
                //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateCounter_" + LoginId.ToUpper() + "_" + DateTime.Now.Day.ToString() + "" + DateTime.Now.Month.ToString() + "" + DateTime.Now.Year.ToString() + ".txt"), "\nDatabaseReponse:-\n" + Convert.ToString(table.Rows[0]["FAIL_COUNT"]));
                if (table.Rows.Count > 0)
                {
                    Role = table.Rows[0]["Role"].ToString();
                    if (Convert.ToInt32(table.Rows[0]["FAIL_COUNT"]) >= 5)
                        return Convert.ToInt32(table.Rows[0]["FAIL_COUNT"]);
                    else
                    {
                        UpdateCounter(0);// Reset to 0 when log in successfully.
                        return 1;
                    }
                }
                else
                {
                    int counter = UpdateCounter(1);// when login failed update counter with one.
                    return counter == 1 ? 2 : counter;
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateCounter_" + LoginId.ToUpper() + "_" + DateTime.Now.Day.ToString() + "" + DateTime.Now.Month.ToString() + "" + DateTime.Now.Year.ToString() + ".txt"), "\nError:-\n" + ex.Message);
                return 0;
            }
        }

        public int UpdateCounter(int value)
        {
            try
            {
                OracleCommand Command = new OracleCommand();
                Command.Parameters.AddWithValue("IN_LOGINID", OracleType.VarChar).Value = LoginId.ToUpper();
                Command.Parameters.Add("IN_COUNTER", OracleType.Int32).Value = value;
                Command.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                Command.CommandText = "INSERT_UPDATE_COUNTER";
                Command.CommandType = CommandType.StoredProcedure;
                DataTable dtReponse = new DataTable();
                dtReponse = DataClass.GetDataTable(Command, ConnectionString);
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateCounter_" + DateTime.Now.Day.ToString() + "" + DateTime.Now.Month.ToString() + "" + DateTime.Now.Year.ToString() + ".txt"), "\nReponse:-\n" + dtReponse.Rows[0]["ERRORMESSAGE"].ToString());
                return Convert.ToInt32(dtReponse.Rows[0]["COUNTER"]);
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateCounter_" + DateTime.Now.Day.ToString() + "" + DateTime.Now.Month.ToString() + "" + DateTime.Now.Year.ToString() + ".txt"), "\nError:-\n" + ex.Message + "\n" + ex.TargetSite + "\n" + ex.Source);
                return 0;
            }
        }

        public void SaveLoginLog(string LoginId, OracleConnection conn)
        {
            try
            {
                OracleCommand Command = new OracleCommand();

                Command.Parameters.AddWithValue(":LOGINID", OracleType.VarChar).Value = LoginId.ToUpper();
                Command.Parameters.Add(":LOGINTIME", OracleType.DateTime).Value = DateTime.UtcNow.AddMinutes(TimeZoneMinutes);

                Command.CommandText = "INSERT INTO LG_LOGINLOG_TEST (LOGINID,LOGINTIME) VALUES (:LOGINID,:LOGINTIME)";

                Command.Connection = conn;
                Command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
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
    }
}
