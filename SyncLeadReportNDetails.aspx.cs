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
    public partial class SyncLeadReportNDetails : System.Web.UI.Page
    {
        String LoginId;
        String Password;
        String Status = "Open";
        String Month;
        String currmonth;
        String DrpList;
        String resourceId;
        String g_XMLMessageResponse;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                string ConnectionString = ConfigurationManager.AppSettings["ConnectionString"];
                OracleConnection conn = new OracleConnection(ConnectionString);
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                OracleCommand command = new OracleCommand("",conn);
                command.CommandText = "select to_char(sysdate,'yyyymm') from dual";
                currmonth = command.ExecuteScalar().ToString();
                //conn.Close();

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

                if (Request.QueryString["Status"] != null)
                    Status = Request.QueryString["Status"];
                else
                {
                    Response.Write("<ERROR>Parameter \"Status\" is missing.</ERROR>");
                    return;
                }

                if (Request.QueryString["Month"] != null)
                {
                    if (Request.QueryString["Month"] == "")
                        Month = "";
                    else
                        Month = Request.QueryString["Month"];
                }
                else
                {
                    Response.Write("<ERROR>Parameter \"Month\" is missing.</ERROR>");
                    return;
                }


                if (Request.QueryString["DrpList"] != null)
                    DrpList = Request.QueryString["DrpList"];
                else
                {
                    Response.Write("<ERROR>Parameter \"DrpList\" is missing.</ERROR>");
                    return;
                }

                bool valid = ValidateLogin(LoginId, Password, conn);
                //bool valid = true;

                if (valid)
                {
                    String XMLDATA = GenerateXMLResponse(conn,Status,Month);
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

        String GenerateXMLResponse(OracleConnection Connection,String Sts,String Mnth)
        {
            DataTable CustomerDetails = new DataTable();
             //select LEAD_REF_NO,  LEAD_DATE_CHAR,  CUST_NAME, MOBILE, STATUS
             // from CSNET_SVCUM_APP_LD_CLOS_MN_V  mn 
             //where mn.lead_creator = 'YIL009035'  -- Pass engg ex  YIL009035  ,  YIL005301
             //and mn.STATUS       = nvl('Open',mn.STATUS)  -- Pass null in 'Open' for all status
             //and mn.lead_date between to_date(nvl('201601',to_char(sysdate-100,'yyyymm')),'yyyymm')   -- Pass null in '201601' for last 3 months data
             //and last_day(to_date(nvl('201601',to_char(sysdate,'yyyymm')),'yyyymm')) + .99999 
            OracleCommand cmdCustomerDetails = new OracleCommand(@"select LEAD_REF_NO,  trim(LEAD_DATE_CHAR)LEAD_DATE_CHAR,  CUST_NAME, MOBILE, STATUS from CSNET_SVCUM_APP_LD_CLOS_MN_V  mn where mn.lead_creator = '" + LoginId + "'  and mn.STATUS       = nvl('" + Status + "',mn.STATUS)  and mn.lead_date between to_date(nvl('" + Month + "',to_char(sysdate-100,'yyyymm')),'yyyymm') and last_day(to_date(nvl('" + Month + "',to_char(sysdate,'yyyymm')),'yyyymm')) + .99999 ");
            //cmdCustomerDetails.Parameters.AddWithValue(":LOGINID", OracleType.VarChar).Value = LoginId.ToUpper();
            //cmdCustomerDetails.Parameters.AddWithValue(":Status", OracleType.VarChar).Value = Status.ToUpper();
            //cmdCustomerDetails.Parameters.AddWithValue(":Month", OracleType.VarChar).Value = Month;
            CustomerDetails = DataClass.GetData(cmdCustomerDetails, Connection);

            DataTable StatusDetails = new DataTable();
            OracleCommand cmdStatusDetails = new OracleCommand(@"select status from csnet_svcum_lead_status_v");
            StatusDetails = DataClass.GetData(cmdStatusDetails, Connection);

            DataTable MonthDetails = new DataTable();
            OracleCommand cmdcrmnthDetails = new OracleCommand(@"select to_date(nvl('',to_char(sysdate-100,'yyyymm')),'yyyymm') LM,to_date(nvl('',to_char(add_months(sysdate-100,1),'yyyymm')),'yyyymm') NM,to_date(nvl('',to_char(add_months(sysdate-100,2),'yyyymm')),'yyyymm') NM1,to_date(nvl('',to_char(add_months(sysdate-100,3),'yyyymm')),'yyyymm') NM2 ,last_day(to_date(nvl('',to_char(sysdate,'yyyymm')),'yyyymm')) + .99999 as Currmonth from dual");
            MonthDetails = DataClass.GetData(cmdcrmnthDetails, Connection);

            StringBuilder sb = new StringBuilder();
            sb.Append("<?xml version=\"1.0\"?>");
            sb.Append("<LeadReports>");

            sb.Append(EscapeXmlReservedChar(GetCustomerDetailsXML(CustomerDetails)));

            if (DrpList != null && DrpList == "1")
            {
                sb.Append(EscapeXmlReservedChar(GetStatusDetailsXML(StatusDetails)));

                sb.Append(EscapeXmlReservedChar(GetMonthDetailsXML(MonthDetails)));
            }

            sb.Append("</LeadReports>");

            return sb.ToString();
        }
        String GetCustomerDetailsXML(DataTable ProductDetailsTable)
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("<?xml version=\"1.0\"?>");
            sb.Append("<DataList Name=\"CustomerDetails\">");

            for (int i = 0; i < ProductDetailsTable.Rows.Count; i++)
            {
                sb.Append("<L.No No=\"" + EscapeXmlReservedChar(ProductDetailsTable.Rows[i]["LEAD_REF_NO"].ToString()) + "\" Date=\"" + EscapeXmlReservedChar(ProductDetailsTable.Rows[i]["LEAD_DATE_CHAR"].ToString()) + "\" CustomerName=\"" + EscapeXmlReservedChar(ProductDetailsTable.Rows[i]["CUST_NAME"].ToString()) + "\" " + "  MobileNo=\"" + EscapeXmlReservedChar(ProductDetailsTable.Rows[i]["MOBILE"].ToString()) + "\" " + " Status=\"" + EscapeXmlReservedChar(ProductDetailsTable.Rows[i]["STATUS"].ToString()) + "\" " + "  /"  + ">");
                //sb.Append("<Date Date=\"" + EscapeXmlReservedChar(ProductDetailsTable.Rows[i]["LEAD_DATE_CHAR"].ToString()) + "\" " + " /" + ">");
                //sb.Append("<CustomerName Name=\"" + EscapeXmlReservedChar(ProductDetailsTable.Rows[i]["CUST_NAME"].ToString()) + "\" " + " /" + ">");
                //sb.Append("<Mobile No=\"" + EscapeXmlReservedChar(ProductDetailsTable.Rows[i]["MOBILE"].ToString()) + "\" " + " /" + ">");
                //sb.Append("<Status Name=\"" + EscapeXmlReservedChar(ProductDetailsTable.Rows[i]["STATUS"].ToString()) + "\" " + " /" + ">");
                //sb.Append("</L.No>");
            }
            sb.Append("</DataList>");
            return sb.ToString();
        }
        String GetStatusDetailsXML(DataTable StatusDetails)
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("<?xml version=\"1.0\"?>");
            sb.Append("<DataList Name=\"StatusDetails\">");

            for (int i = 0; i < StatusDetails.Rows.Count; i++)
            {
                sb.Append("<Status Name=\"" + EscapeXmlReservedChar(StatusDetails.Rows[i]["Status"].ToString()) + "\" " + " /" + ">");
                //sb.Append("</Product>");
            }
            sb.Append("</DataList>");
            return sb.ToString();
        }

        String GetMonthDetailsXML(DataTable CrMnth)
        {
            StringBuilder sb = new StringBuilder();
            DateTime LM = Convert.ToDateTime(CrMnth.Rows[0]["LM"].ToString());
            DateTime NM = Convert.ToDateTime(CrMnth.Rows[0]["NM"].ToString());
            DateTime NM1 = Convert.ToDateTime(CrMnth.Rows[0]["NM1"].ToString());
            DateTime NM2 = Convert.ToDateTime(CrMnth.Rows[0]["NM2"].ToString());
            DateTime CM = Convert.ToDateTime(CrMnth.Rows[0]["Currmonth"].ToString());

            sb.Append("<?xml version=\"1.0\"?>");
            sb.Append("<DataList Name=\"MonthDetails\">");

            sb.Append("<Month Name=\"" + FormatDate(LM) + "\" " + " /" + ">");
            sb.Append("<Month Name=\"" + FormatDate(NM) + "\" " + " /" + ">");
            sb.Append("<Month Name=\"" + FormatDate(NM1) + "\" " + " /" + ">");
            sb.Append("<Month Name=\"" + FormatDate(NM2) + "\" " + " /" + ">");
            //sb.Append("<Month Name=\"" + FormatDate(CM) + "\" " + " /" + ">");

            //for (int i = 0; i < CrMnth.Rows.Count; i++)
            //{
            //    sb.Append("<Status Name=\"" + EscapeXmlReservedChar(CrMnth.Rows[i]["Status"].ToString()) + "\" " + " /" + ">");
            //    //sb.Append("</Product>");
            //}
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

        protected string FormatDate(DateTime dateValue)
        {
            string[] month = new string[] { "JAN ", "FEB ", "MAR ", "APR ", "MAY ", "JUN ", "JUL ", "AUG ", "SEP ", "OCT ", "NOV ", "DEC " };
            DateTime dt = (DateTime)dateValue;
            return month[dt.Month - 1] + " - " + dt.Year;
            //return month[dt.Month - 1] + dt.Day + " - " + dt.Year;
        }

    }

}
