using LGAMCTCR.ServiceMethod;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OracleClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LGAMCTCR
{
    public partial class TCRTaxAPI : System.Web.UI.Page
    {
        String LoginId;
        String Password;
        string Role = "";
        OracleConnection conn;
        string ConnectionString = string.Empty;
        String CHAIR;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                ConnectionString = ConfigurationManager.AppSettings["ConnectionString"];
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
                string json = "";
                if (HttpContext.Current.Request.InputStream.Length > 0)
                {
                    HttpContext.Current.Request.InputStream.Position = 0;
                    using (var inputStream = new StreamReader(HttpContext.Current.Request.InputStream))
                    {
                        json = inputStream.ReadToEnd();
                    }
                }
                JObject jsond = JObject.Parse(json);
                LoginId = (string)jsond["LoginId"];
                Password = (string)jsond["PASSWORD"];

                CHAIR = (string)jsond["CHAIR"];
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
                    File.AppendAllText(Server.MapPath("~/XMLFiles/Submit_" + LoginId + ".txt"), "\nRequest : " + Request.QueryString.ToString());
                }
                catch { }

                bool valid = ValidateLogin(LoginId, Password, conn);

                if (!valid)
                    Response.Write("<ERROR>Invalid username and/or password. Please enter again.</ERROR>");
                else
                {
                    String XMLDATA = GenerateXMLResponse(conn);
                    Response.Write(XMLDATA);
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
                OracleCommand command = new OracleCommand();

                command.Parameters.AddWithValue(":LOGINID", OracleType.VarChar).Value = LoginId.ToUpper();
                command.Parameters.AddWithValue(":PASSWORD", OracleType.VarChar).Value = Password.ToUpper();
                command.CommandText = "Select * From csnet_mobile_user_master_v Where Upper(EMPLOYEE_NO) = :LOGINID and Upper(PASSWORD) = :PASSWORD and Upper(DELETE_FLAG)='F' and Upper(DISABLE_FLAG)='F'";

                DataTable table = DataClass.GetData(command, Conn);

                if (table.Rows.Count > 0)
                {
                    Role = table.Rows[0]["Role"].ToString();
                    return true;
                }
                else
                    return false;
            }
            catch
            {
                return false;
            }
        }

        String GenerateXMLResponse(OracleConnection Connection)
        {
            DataTable TCRTaxData = new DataTable();
            OracleCommand cmdTCRTax = new OracleCommand(@"select t.TAX_RATE from csnet_mobile_amc_tax_rt_v t where UPPER(t.TAX_TYPE)=UPPER('TCR_TAX')");
            TCRTaxData = DataClass.GetData(cmdTCRTax, Connection);

            DataTable TCRLGCMData = new DataTable();
            OracleCommand cmdTCRLGCMData = new OracleCommand();
            cmdTCRLGCMData.Parameters.AddWithValue(":LOGINID", OracleType.VarChar).Value = LoginId.ToUpper();
            cmdTCRLGCMData.CommandText = "select t1.EMPLOYEE_NO as APPROVALMANAGERID,t1.FIRST_NAME||' '||t1.LAST_NAME APPROVALMANAGER from csnet_mobile_user_master_v t, csnet_mobile_user_master_v t1 where t.employee_no =:LOGINID  and t.GSFS_CODE = t1.GSFS_CODE and t1.role = 'M'";
            TCRLGCMData = DataClass.GetDataTable(cmdTCRLGCMData, ConnectionString);

            StringBuilder sb = new StringBuilder();
            sb.Append("<?xml version=\"1.0\"?>");
            sb.Append("<SyncData>");
            sb.Append("<Data Name=\"TCRTaxData\">");
            sb.Append(EscapeXmlReservedChar(GetTCRTaxListXML(TCRTaxData)));
            sb.Append("</Data>");
            sb.Append("<Data Name=\"TCRApprovalManager\">");
            sb.Append(EscapeXmlReservedChar(GetTCRApprovalManagerXML(TCRLGCMData)));
            sb.Append("</Data>");
            sb.Append("</SyncData>");

            return sb.ToString();
        }

        string EscapeXmlReservedChar(string str)
        {
            return str.Replace("&", "&amp;").Replace("\"", "&quot;").Replace("'", "&apos;").Replace("<", "&lt;").Replace(">", "&gt;");
        }

        String GetTCRTaxListXML(DataTable BankTable)
        {
            StringBuilder sb = new StringBuilder();
            StringBuilder modelList = new StringBuilder();

            sb.Append("<?xml version=\"1.0\"?>");
            sb.Append("<DataList Name=\"TCRTaxDataList\">");

            for (int i = 0; i < BankTable.Rows.Count; i++)
            {
                sb.Append("<TCRTax Id=\"" + EscapeXmlReservedChar(BankTable.Rows[i]["TAX_RATE"].ToString()) + "\" Name=\"" + EscapeXmlReservedChar(BankTable.Rows[i]["TAX_RATE"].ToString()) + "\" />");
            }

            sb.Append("</DataList>");

            return sb.ToString();
        }


        String GetTCRApprovalManagerXML(DataTable dtAppManager)
        {
            StringBuilder sb = new StringBuilder();
            StringBuilder modelList = new StringBuilder();

            sb.Append("<?xml version=\"1.0\"?>");
            sb.Append("<DataList Name=\"TCRApprovalManagerList\">");

            for (int i = 0; i < dtAppManager.Rows.Count; i++)
            {
                sb.Append("<TCRApprovalManager APPROVALMANAGERID=\"" + EscapeXmlReservedChar(dtAppManager.Rows[i]["APPROVALMANAGERID"].ToString()) + "\" APPROVALMANAGER=\"" + EscapeXmlReservedChar(dtAppManager.Rows[i]["APPROVALMANAGER"].ToString()) + "\" />");
            }

            sb.Append("</DataList>");

            return sb.ToString();
        }

      
    }
}