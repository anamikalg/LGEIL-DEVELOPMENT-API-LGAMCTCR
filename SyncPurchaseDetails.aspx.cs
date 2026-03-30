using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.OracleClient;
using System.Configuration;
using System.Data;
using System.Text;
using System.IO;

namespace LGAMCTCR
{
    public partial class SyncPurchaseDetails : System.Web.UI.Page
    {
        String LoginId;
        String Password;
        String LeadRefNo;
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

                if (Request.QueryString["Leaddetailid"] != null)
                    LeadRefNo = Request.QueryString["Leaddetailid"];
                else
                {
                    Response.Write("<ERROR>Parameter \"Leaddetailid\" is missing.</ERROR>");
                    return;
                }

                bool valid = ValidateLogin(LoginId, Password, conn);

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
                OracleCommand command = new OracleCommand();

                command.Parameters.AddWithValue(":LOGINID", OracleType.VarChar).Value = LoginId.ToUpper();
                command.Parameters.AddWithValue(":PASSWORD", OracleType.VarChar).Value = Password.ToUpper();
                command.CommandText = "Select * From csnet_mobile_user_master_v Where Upper(EMPLOYEE_NO) = :LOGINID and Upper(PASSWORD) = :PASSWORD and Upper(DELETE_FLAG)='F' and Upper(DISABLE_FLAG)='F'";

                DataTable table = DataClass.GetData(command, Conn);

                if (table.Rows.Count > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }

        String GenerateXMLResponse(OracleConnection Connection, String Ldno)
        {
            DataTable dtPurchaseDetails = new DataTable();

            OracleCommand cmdPurchaseDetails = new OracleCommand(@"Select Lead_Detail_ID, Invoice_No, Invoice_Date, Invoice_AMT, ENGG_Remarks, Invoice_Image, HQ_Process_Status from csnet_svcum_app_ld_clos_info where LEAD_Detail_ID = :LeadNo");
            cmdPurchaseDetails.Parameters.AddWithValue(":LeadNo", OracleType.VarChar).Value = Ldno.ToUpper();
            dtPurchaseDetails = DataClass.GetData(cmdPurchaseDetails, Connection);

            StringBuilder sb = new StringBuilder();
            sb.Append(GetCustomerDetailsXML(dtPurchaseDetails));

            return sb.ToString();
        }

        String GetCustomerDetailsXML(DataTable CustomerDetailsTable)
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("<?xml version=\"1.0\"?>");
            sb.Append("<ProductDetails>");

            string image = "";

            for (int i = 0; i < CustomerDetailsTable.Rows.Count; i++)
            {
                if (!Convert.IsDBNull(CustomerDetailsTable.Rows[i]["Invoice_Image"]))
                {
                    image = "";
                    image = BinaryToText((Byte[])CustomerDetailsTable.Rows[i]["Invoice_Image"]);
                }

                sb.Append("<Row ID=\"" + (i + 1) + "\" LeadDetailsId=\"" + EscapeXmlReservedChar(CustomerDetailsTable.Rows[i]["Lead_Detail_ID"].ToString()) + "\" InvoiceNo=\"" + EscapeXmlReservedChar(CustomerDetailsTable.Rows[i]["Invoice_No"].ToString()) + "\" InvoiceDate=\"" + EscapeXmlReservedChar(CustomerDetailsTable.Rows[i]["Invoice_Date"].ToString()) + "\" " + "  InvoiceAmount=\"" + EscapeXmlReservedChar(CustomerDetailsTable.Rows[i]["Invoice_AMT"].ToString()) + "\" " + " EnggRemarks=\"" + EscapeXmlReservedChar(CustomerDetailsTable.Rows[i]["ENGG_Remarks"].ToString()) + "\" " + " InvoiceImage=\"" + image + "\" " + " HQProcessStatus=\"" + EscapeXmlReservedChar(CustomerDetailsTable.Rows[i]["HQ_Process_Status"].ToString()) + "\" /" + ">");
            }

            sb.Append("</ProductDetails>");
            return sb.ToString();
        }

        public string BinaryToText(byte[] data)
        {
            //return Encoding.UTF8.GetString(data);
            //return System.Text.ASCIIEncoding.ASCII.GetString(data);
            return Convert.ToBase64String(data);
        }

        string EscapeXmlReservedChar(string str)
        {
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