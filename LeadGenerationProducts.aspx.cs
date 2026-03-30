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
    public partial class LeadGenerationProducts : System.Web.UI.Page
    {
        String LoginId;
        String Password;
        String resourceId;
        String g_XMLMessageResponse;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                string ConnectionString = ConfigurationManager.AppSettings["ConnectionString"];
                OracleConnection conn = new OracleConnection(ConnectionString);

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

                bool valid = ValidateLogin(LoginId, Password, conn);
                //bool valid = true;

                if (valid)
                {
                    String XMLDATA = GenerateXMLResponse(conn);
                    Response.Write(XMLDATA);
                }
                else
                {
                    Response.Write(getErrorMessage("Invalid username and/or password. Please enter again."));
                }

            }
            catch (Exception ex)
            {
                File.AppendAllText(Server.MapPath("~/Logs/ProductDetails.txt"), "\nException : " + ex.Message.ToString() + "\nRecord : " + LoginId + "," + ex.Message + ",," + LoginId);
                ErrorMessageXML(ex.Message.ToString());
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
            DataTable ProductDetails = new DataTable();
            OracleCommand cmdProductDetails = new OracleCommand(@"select Product from CSNET_SVCUM_product_v");
            ProductDetails = DataClass.GetData(cmdProductDetails, Connection);

            StringBuilder sb = new StringBuilder();
            sb.Append(EscapeXmlReservedChar(GetProductDetailsXML(ProductDetails)));
            return sb.ToString();
        }
        String GetProductDetailsXML(DataTable ProductDetailsTable)
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("<?xml version=\"1.0\"?>");
            sb.Append("<SyncData>");
            sb.Append("<DataList Name=\"ProductDetails\">");

            for (int i = 0; i < ProductDetailsTable.Rows.Count; i++)
            {
                sb.Append("<Product Name=\"" + EscapeXmlReservedChar(ProductDetailsTable.Rows[i]["Product"].ToString()) + "\" " + " /" + ">");
                //sb.Append("</Product>");
            }
            sb.Append("</DataList>");
            sb.Append("</SyncData>");
            return sb.ToString();
        }

        string EscapeXmlReservedChar(string str)
        {
            return str;
            //return str.Replace("&", "&amp;").Replace("\"", "&quot;").Replace("'", "&apos;").Replace("<", "&lt;").Replace(">", "&gt;");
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

        private void ErrorMessageXML(String Message)
        {
            g_XMLMessageResponse = "<ERROR>" + Message + "</ERROR>";
        }

    }
}
