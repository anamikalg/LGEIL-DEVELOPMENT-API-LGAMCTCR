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
    public partial class TCRNoAPI : System.Web.UI.Page
    {
        String g_XMLMessageResponse;
        String LoginId;
        String Password;

        OracleConnection conn;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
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

        String GenerateXMLResponse(OracleConnection Connection)
        {
            DataTable TCRNoData = new DataTable();
            OracleCommand cmdTCRNoData = new OracleCommand();
            cmdTCRNoData.Parameters.AddWithValue(":LOGINID", OracleType.VarChar).Value = LoginId.ToUpper();
            cmdTCRNoData.CommandText = @"select tcr_no from (select t.tcr_seq_no,t.tcr_no from csnet_mobile_tcr_master_v t 
where upper(t.tcr_status)=UPPER('ALLOC_TECH') and UPPER(t.service_engineer_code)=:LOGINID 
order by t.tcr_seq_no,t.tcr_no) where rownum=1";
            TCRNoData = DataClass.GetData(cmdTCRNoData, Connection);

            StringBuilder sb = new StringBuilder();
            sb.Append("<?xml version=\"1.0\"?>");
            sb.Append("<SyncData>");

            sb.Append("<Data Name=\"TCRNoData\">");
            sb.Append(EscapeXmlReservedChar(GetTCRNoListXML(TCRNoData)));
            sb.Append("</Data>");

            sb.Append("</SyncData>");

            return sb.ToString();
        }

        private void ErrorMessageXML(String Message)
        {
            g_XMLMessageResponse = "<ERROR>" + Message + "</ERROR>";
        }

        String GetTCRNoListXML(DataTable TCRNoTable)
        {
            StringBuilder sb = new StringBuilder();
            StringBuilder modelList = new StringBuilder();

            sb.Append("<?xml version=\"1.0\"?>");
            sb.Append("<DataList Name=\"TCRNoDataList\">");

            foreach (DataRow rowsTCRNo in TCRNoTable.Rows)
            {
                sb.Append("<TCRNo>");
                sb.Append(EscapeXmlReservedChar(rowsTCRNo["tcr_no"].ToString()));
                sb.Append("</TCRNo>");
            }
            sb.Append("</DataList>");

            return sb.ToString();
        }

        string EscapeXmlReservedChar(string str)
        {
            return str.Replace("&", "&amp;").Replace("\"", "&quot;").Replace("'", "&apos;").Replace("<", "&lt;").Replace(">", "&gt;");
        }
    }
}
