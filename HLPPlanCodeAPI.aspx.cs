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
using Newtonsoft.Json.Linq;
using LGAMCTCR.ServiceMethod;

namespace LGAMCTCR
{
    public partial class HLPPlanCodeAPI : System.Web.UI.Page
    {
        String LoginId;
        String Password;
        String g_XMLMessageResponse;
        Int32 HLPNumber;
        String HLPNumberJs;
        String CHAIR;     
        string Role = "";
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
                LoginId = (string)jsond["LOGINID"];
                Password = (string)jsond["PASSWORD"];
                HLPNumberJs = (string)jsond["HLPNumber"];
                CHAIR = (string)jsond["CHAIR"];
                HLPNumber = Convert.ToInt32(HLPNumberJs);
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

                if (HLPNumber != null)
                    HLPNumber = HLPNumber;
                else
                {
                    Response.Write("<ERROR>Parameter \"HLPNumber\" is missing.</ERROR>");
                    return;
                }

                bool status = ValidateLogin(LoginId, Password, conn);

                if (!status)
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
                {
                    Role = table.Rows[0]["Role"].ToString();
                    return true;
                }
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
            DataTable AMCTypeData = new DataTable();
            string whereQuery = "";

            if (Role.ToUpper().Trim() == "D")
                whereQuery = "where UPPER(DEALER_FLAG)='Y'";
            else if (Role.ToUpper().Trim() == "L")
                whereQuery = "where UPPER(ENGG_FLAG)='Y'";
            else if (Role.ToUpper().Trim() == "S")
                whereQuery = "where UPPER(DEALER_FLAG)='Y'";
            else if (Role.ToUpper().Trim() == "A")
                whereQuery = "where UPPER(ENGG_FLAG)='Y'";

            if (HLPNumber > 1)
            {
                whereQuery += " and substr(UPPER(AMC_TYPE),0,1)!='N'";
            }

            OracleCommand cmdAMCTypeData = new OracleCommand(@"select distinct AMC_TYPE,AMC_DESCRIPTION,PERIOD,OFFER_FLAG from CSNET_MOBILE_AMC_TYPES_V " + whereQuery + "");//
            AMCTypeData = DataClass.GetData(cmdAMCTypeData, Connection);

            StringBuilder sb = new StringBuilder();
            sb.Append("<?xml version=\"1.0\"?>");
            sb.Append("<SyncData>");

            sb.Append("<Data Name=\"HLPPlanCodeData\">");
            sb.Append(EscapeXmlReservedChar(GetHLPPlanCodeListXML(AMCTypeData)));
            sb.Append("</Data>");

            sb.Append("</SyncData>");

            return sb.ToString();
        }

        private void ErrorMessageXML(String Message)
        {
            g_XMLMessageResponse = "<ERROR>" + Message + "</ERROR>";
        }

        String GetHLPPlanCodeListXML(DataTable HLPPlanCodeTable)
        {
            StringBuilder sb = new StringBuilder();
            StringBuilder modelList = new StringBuilder();

            sb.Append("<?xml version=\"1.0\"?>");
            sb.Append("<DataList Name=\"HLPPlanCodeDataList\">");

            foreach (DataRow rowsHLPPlanCode in HLPPlanCodeTable.Rows)
            {
                sb.Append("<HLPPlanCode Id=\"" + EscapeXmlReservedChar(rowsHLPPlanCode["AMC_TYPE"].ToString()) + "\" Name=\""
                    + EscapeXmlReservedChar(rowsHLPPlanCode["AMC_DESCRIPTION"].ToString())
                    + "\" PERIOD=\"" 
                    + EscapeXmlReservedChar(rowsHLPPlanCode["PERIOD"].ToString())
                    + "\" OFFER_FLAG=\"" 
                    + EscapeXmlReservedChar(rowsHLPPlanCode["OFFER_FLAG"].ToString()) 
                    + "\">");
                sb.Append("</HLPPlanCode>");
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
