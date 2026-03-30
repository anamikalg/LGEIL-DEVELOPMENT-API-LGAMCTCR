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
    public partial class SyncLeadProductDetails : System.Web.UI.Page
    {
        String LoginId;
        String Password;
        String LeadRefNo;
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

                if (Request.QueryString["LeadRefNo"] != null)
                    LeadRefNo = Request.QueryString["LeadRefNo"];
                else
                {
                    Response.Write("<ERROR>Parameter \"LeadRefNo\" is missing.</ERROR>");
                    return;
                }

                bool valid = ValidateLogin(LoginId, Password, conn);
                //bool valid = true;

                if (valid)
                {
                    String XMLDATA = GenerateXMLResponse(conn, LeadRefNo);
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

        String GenerateXMLResponse(OracleConnection Connection, String Ldno)
        {
            DataTable CustomerDetails = new DataTable();
            //select LEAD_REF_NO,  LEAD_DATE_CHAR,  CUST_NAME, MOBILE, STATUS
            // from CSNET_SVCUM_APP_LD_CLOS_MN_V  mn 
            //where mn.lead_creator = 'YIL009035'  -- Pass engg ex  YIL009035  ,  YIL005301
            //and mn.STATUS       = nvl('Open',mn.STATUS)  -- Pass null in 'Open' for all status
            //and mn.lead_date between to_date(nvl('201601',to_char(sysdate-100,'yyyymm')),'yyyymm')   -- Pass null in '201601' for last 3 months data
            //and last_day(to_date(nvl('201601',to_char(sysdate,'yyyymm')),'yyyymm')) + .99999 
            OracleCommand cmdCustomerDetails = new OracleCommand(@"select LEAD_REF_NO, CUST_NAME, MOBILE, ADDRESS_HOUSE_NO, ADDRESS_AREA, ADDRESS_REGION, ADDRESS_CITY, ADDRESS_STATE from csnet_svcum_app_ld_dtl_s1hdr_v  where lead_ref_no    = :LeadNo");
            cmdCustomerDetails.Parameters.AddWithValue(":LeadNo", OracleType.VarChar).Value = Ldno.ToUpper();
            CustomerDetails = DataClass.GetData(cmdCustomerDetails, Connection);

            DataTable ProductDetails = new DataTable();
            OracleCommand cmdProductDetails = new OracleCommand(@"select line_no, product, qty, status, remarks, Lead_Detail_ID from csnet_svcum_app_ld_dtl_s1dtl_v  where lead_ref_no = :LeadNo ");
            cmdProductDetails.Parameters.AddWithValue(":LeadNo", OracleType.VarChar).Value = Ldno.ToUpper();
            ProductDetails = DataClass.GetData(cmdProductDetails, Connection);

            StringBuilder sb = new StringBuilder();
            sb.Append("<?xml version=\"1.0\"?>");
            sb.Append("<LeadDetails>");

            sb.Append(EscapeXmlReservedChar(GetCustomerDetailsXML(CustomerDetails)));

            sb.Append(EscapeXmlReservedChar(GetProductDetailsXML(ProductDetails)));
            sb.Append("</LeadDetails>");

            return sb.ToString();
        }

        String GetCustomerDetailsXML(DataTable CustomerDetailsTable)
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("<?xml version=\"1.0\"?>");
            sb.Append("<DataList Name=\"CustomerDetails\">");

            for (int i = 0; i < CustomerDetailsTable.Rows.Count; i++)
            {
                sb.Append("<L.No No=\"" + EscapeXmlReservedChar(CustomerDetailsTable.Rows[i]["LEAD_REF_NO"].ToString()) + "\" CustomerName=\"" + EscapeXmlReservedChar(CustomerDetailsTable.Rows[i]["CUST_NAME"].ToString()) + "\" MobileNo=\"" + EscapeXmlReservedChar(CustomerDetailsTable.Rows[i]["MOBILE"].ToString()) + "\" " + "  ADDRESS_HOUSE_NO=\"" + EscapeXmlReservedChar(CustomerDetailsTable.Rows[i]["ADDRESS_HOUSE_NO"].ToString()) + "\" " + " ADDRESS_AREA=\"" + EscapeXmlReservedChar(CustomerDetailsTable.Rows[i]["ADDRESS_AREA"].ToString()) + "\" " + " ADDRESS_REGION=\"" + EscapeXmlReservedChar(CustomerDetailsTable.Rows[i]["ADDRESS_REGION"].ToString()) + "\" " + " ADDRESS_CITY=\"" + EscapeXmlReservedChar(CustomerDetailsTable.Rows[i]["ADDRESS_CITY"].ToString()) + "\" ADDRESS_STATE=\"" + EscapeXmlReservedChar(CustomerDetailsTable.Rows[i]["ADDRESS_STATE"].ToString()) + "\" /" + ">");
                //sb.Append("<Date Date=\"" + EscapeXmlReservedChar(ProductDetailsTable.Rows[i]["LEAD_DATE_CHAR"].ToString()) + "\" " + " /" + ">");
                //sb.Append("<CustomerName Name=\"" + EscapeXmlReservedChar(ProductDetailsTable.Rows[i]["CUST_NAME"].ToString()) + "\" " + " /" + ">");
                //sb.Append("<Mobile No=\"" + EscapeXmlReservedChar(ProductDetailsTable.Rows[i]["MOBILE"].ToString()) + "\" " + " /" + ">");
                //sb.Append("<Status Name=\"" + EscapeXmlReservedChar(ProductDetailsTable.Rows[i]["STATUS"].ToString()) + "\" " + " /" + ">");
                //sb.Append("</L.No>");
            }
            sb.Append("</DataList>");
            return sb.ToString();
        }

        String GetProductDetailsXML(DataTable ProductDetailsTable)
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("<?xml version=\"1.0\"?>");
            sb.Append("<DataList Name=\"ProductDetails\">");

            for (int i = 0; i < ProductDetailsTable.Rows.Count; i++)
            {
                sb.Append("<Line.No No=\"" + EscapeXmlReservedChar(ProductDetailsTable.Rows[i]["line_no"].ToString()) + "\" Product=\"" + EscapeXmlReservedChar(ProductDetailsTable.Rows[i]["product"].ToString()) + "\" Quantity=\"" + EscapeXmlReservedChar(ProductDetailsTable.Rows[i]["qty"].ToString()) + "\" " + "  Status=\"" + EscapeXmlReservedChar(ProductDetailsTable.Rows[i]["status"].ToString()) + "\" " + " Remarks=\"" + EscapeXmlReservedChar(ProductDetailsTable.Rows[i]["remarks"].ToString()) + "\" " + " LeadDetailId=\"" + EscapeXmlReservedChar(ProductDetailsTable.Rows[i]["Lead_Detail_ID"].ToString()) + "\"  /" + ">");
                //sb.Append("</Product>");
            }
            sb.Append("</DataList>");
            return sb.ToString();
        }

        string EscapeXmlReservedChar(string str)
        {
            //return str;
            return str.Replace("&", "&amp;").Replace("\"", "&quot;").Replace("'", "&apos;").Replace("<", "&lt;").Replace(">", "&gt;");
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
