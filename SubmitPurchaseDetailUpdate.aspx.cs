using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data.OracleClient;
using System.Data;
using System.IO;
using System.Xml;
using System.Text;

namespace LGAMCTCR
{
    public partial class SubmitPurchaseDetailUpdate : System.Web.UI.Page
    {
        OracleConnection conn;

        String LoginId;
        String Password;
        String LeadDetailsId;
        String InvoiceNo;
        DateTime InvoiceDate;
        int InvoiceAmount;
        String enggremarks;
        String HQProcessStatus;
        string data = "";
        int OperationType;
        byte[] imageData = null;
        string TokenValue = "";
        DateTime CurrentDate;
        bool PageResponce = false;
        int TimeZoneMinutes;
        String g_XMLMessageResponse;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                string ConnectionString = ConfigurationManager.AppSettings["ConnectionString"];
                conn = new OracleConnection(ConnectionString);
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                TimeZoneMinutes = Convert.ToInt32(ConfigurationManager.AppSettings["TIMEZONEMINUTES"]);
                CurrentDate = DateTime.UtcNow.AddMinutes(TimeZoneMinutes);
            }
            catch (Exception ex)
            {
                ResponseMessageLogging(TokenValue, "<ERROR>Error in creating connection.</ERROR>", "N", LoginId, conn);
                Response.Write("<ERROR>Error in creating connection.</ERROR>");

                try
                {
                    File.AppendAllText(Server.MapPath("~/Logger/SubmitRecordsError(Page_Load)_" + FormatDate(CurrentDate) + "_" + CurrentDate.Hour + "_" + CurrentDate.Minute + "_" + CurrentDate.Second + ".txt"), "\r\nError : " + ex.Message.ToString() + "\nRecord : " + Request.QueryString.ToString());
                }
                catch { }

                return;
            }

            try
            {
                #region Submitted data validation
                if (Request.QueryString["LoginId"] != null)
                {
                    LoginId = Request.QueryString["LoginId"];
                }
                else
                {
                    ResponseMessageLogging(TokenValue, "<ERROR>Parameter \"Loginid\" is missing.</ERROR>", "N", LoginId, conn);
                    Response.Write("<ERROR>Parameter \"Loginid\" is missing.</ERROR>");
                    return;
                }

                if (Request.QueryString["Password"] != null)
                {
                    Password = Request.QueryString["Password"];
                }
                else
                {
                    ResponseMessageLogging(TokenValue, "<ERROR>Parameter \"Password\" is missing.</ERROR>", "N", LoginId, conn);
                    Response.Write("<ERROR>Parameter \"Password\" is missing.</ERROR>");
                    return;
                }

                if (Request.QueryString["LeadDetailsId"] != null)
                {
                    LeadDetailsId = Request.QueryString["LeadDetailsId"];
                }
                else
                {
                    ResponseMessageLogging(TokenValue, "<ERROR>Parameter \"LeadDetailsId\" is missing.</ERROR>", "N", LoginId, conn);
                    Response.Write("<ERROR>Parameter \"LeadDetailsId\" is missing.</ERROR>");
                    return;
                }

                if (Request.QueryString["InvoiceNo"] != null)
                {
                    InvoiceNo = Request.QueryString["InvoiceNo"];
                }
                else
                {
                    ResponseMessageLogging(TokenValue, "<ERROR>Parameter \"InvoiceNo\" is missing.</ERROR>", "N", LoginId, conn);
                    Response.Write("<ERROR>Parameter \"InvoiceNo\" is missing.</ERROR>");
                    return;
                }

                if (Request.QueryString["InvoiceDate"] != null)
                {
                    InvoiceDate = Convert.ToDateTime(Request.QueryString["InvoiceDate"]);
                }
                else
                {
                    ResponseMessageLogging(TokenValue, "<ERROR>Parameter \"InvoiceDate\" is missing.</ERROR>", "N", LoginId, conn);
                    Response.Write("<ERROR>Parameter \"InvoiceDate\" is missing.</ERROR>");
                    return;
                }

                if (Request.QueryString["InvoiceAmount"] != null)
                {
                    InvoiceAmount = Convert.ToInt32(Request.QueryString["InvoiceAmount"]);
                }
                else
                {
                    ResponseMessageLogging(TokenValue, "<ERROR>Parameter \"InvoiceAmount\" is missing.</ERROR>", "N", LoginId, conn);
                    Response.Write("<ERROR>Parameter \"InvoiceAmount\" is missing.</ERROR>");
                    return;
                }

                if (Request.QueryString["enggremarks"] != null)
                {
                    enggremarks = Request.QueryString["enggremarks"];
                }
                else
                {
                    ResponseMessageLogging(TokenValue, "<ERROR>Parameter \"enggremarks\" is missing.</ERROR>", "N", LoginId, conn);
                    Response.Write("<ERROR>Parameter \"enggremarks\" is missing.</ERROR>");
                    return;
                }

                if (Request.QueryString["HQProcessStatus"] != null)
                {
                    HQProcessStatus = Request.QueryString["HQProcessStatus"];
                }

                if (Request.QueryString["OperationType"] != null)
                {
                    OperationType = Convert.ToInt32(Request.QueryString["OperationType"]);
                }
                else
                {
                    ResponseMessageLogging(TokenValue, "<ERROR>Parameter \"OperationType\" is missing.</ERROR>", "N", LoginId, conn);
                    Response.Write("<ERROR>Parameter \"OperationType\" is missing.</ERROR>");
                    return;
                }

                try
                {
                    File.AppendAllText(Server.MapPath("~/Logs/SubmitRecords_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\n" + Request.QueryString.ToString());
                }
                catch { }
                #endregion

                bool valid = ValidateLogin(LoginId, Password, conn);

                if (valid)
                {
                    ProcessOperation(conn);
                }
                else
                {
                    ResponseMessageLogging(TokenValue, "Invalid username and/or password. Please enter again.", "N", LoginId, conn);
                    ErrorMessageXML("Invalid username and/or password. Please enter again.", PageResponce);
                }

                ResponseMessageLogging(TokenValue, g_XMLMessageResponse, "Y", LoginId, conn);
            }
            catch (Exception ex)
            {
                ResponseMessageLogging(TokenValue, "<ERROR>Input value is invalid.</ERROR>", "N", LoginId, conn);
                Response.Write("<ERROR>Input value is invalid.</ERROR>");
                return;
            }
            finally
            {
                conn.Close();
                conn.Dispose();
            }

            Response.Write(g_XMLMessageResponse);
        }

        protected string FormatDate(DateTime dateValue)
        {
            string[] month = new string[] { "JAN ", "FEB ", "MAR ", "APR ", "MAY ", "JUN ", "JUL ", "AUG ", "SEP ", "OCT ", "NOV ", "DEC " };
            DateTime dt = (DateTime)dateValue;
            return month[dt.Month - 1] + dt.Day + " - " + dt.Year;
        }

        public bool ResponseMessageLogging(string uuid, string message, string status, string createdby, OracleConnection Conn)
        {
            try
            {
                if (uuid != null)
                {
                    if (uuid.Trim() != "")
                    {
                        OracleCommand cmd = new OracleCommand();
                        cmd.CommandText = "insert into ResponseMessageLog(UUID,MESSAGE,STATUS,CREATEDBY,CREATIONTIME)values(:UUID,:MESSAGE,:STATUS,:CREATEDBY,:CREATIONTIME) ";
                        cmd.Parameters.AddWithValue(":UUID", OracleType.VarChar).Value = uuid;
                        cmd.Parameters.AddWithValue(":MESSAGE", OracleType.VarChar).Value = message;
                        cmd.Parameters.AddWithValue(":STATUS", OracleType.VarChar).Value = status;
                        cmd.Parameters.AddWithValue(":CREATEDBY", OracleType.VarChar).Value = createdby;
                        cmd.Parameters.AddWithValue(":CREATIONTIME", OracleType.DateTime).Value = DateTime.UtcNow.AddMinutes(TimeZoneMinutes);

                        cmd.Connection = Conn;
                        cmd.ExecuteNonQuery();

                        return true;
                    }
                    return false;
                }
                else { return false; }
            }
            catch (Exception ex)
            {
                File.AppendAllText(Server.MapPath("~/Logs/SaveSMS.txt"), "\nException : " + ex.Message.ToString() + "\nRecord : " + uuid + "," + message + "," + status + "," + createdby);
                return false;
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
                    return true;
                else
                    return false;
            }
            catch
            {
                return false;
            }
        }

        private bool ProcessOperation(OracleConnection conn)
        {
            int flag = 0;
            try
            {
                StringBuilder sb = new StringBuilder();
                string Create_updated_by = LoginId.ToString();
                DateTime Create_update_date = DateTime.Now;

                OracleCommand cmd;

                Page.Response.ContentType = "text/xml";
                StreamReader reader = new StreamReader(Page.Request.InputStream);
                String xmlData = reader.ReadToEnd();

                data = xmlData.Substring(xmlData.IndexOf("data=") + 6);
                Request.InputStream.Close();
                data = Uri.UnescapeDataString(data);

                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(data);

                Request.InputStream.Close();

                byte[] bytes = Convert.FromBase64String(xmlDoc.InnerText);
                byte[] imageData = new byte[0];
                String s = System.Text.ASCIIEncoding.ASCII.GetString(bytes);

                if (s.Length > 0)
                {
                    imageData = new byte[s.Length];
                    Array.Copy(bytes, 0, imageData, 0, s.Length);
                }

                if (OperationType == 1)
                {
                    cmd = new OracleCommand();
                    cmd.Parameters.AddWithValue(":LeadDetailId", OracleType.Number).Value = Convert.ToInt32(LeadDetailsId);
                    cmd.Parameters.AddWithValue(":InvoiceNo", OracleType.VarChar).Value = InvoiceNo;
                    cmd.Parameters.AddWithValue(":InvoiceDate", OracleType.DateTime).Value = Convert.ToDateTime(InvoiceDate);
                    cmd.Parameters.AddWithValue(":InvoiceAmt", OracleType.Number).Value = Convert.ToInt32(InvoiceAmount);
                    cmd.Parameters.AddWithValue(":Invoiceimage", OracleType.Blob).Value = imageData;
                    cmd.Parameters.AddWithValue(":engg_remarks", OracleType.VarChar).Value = Convert.ToString(enggremarks);
                    cmd.Parameters.AddWithValue(":created_by", OracleType.VarChar).Value = Convert.ToString(Create_updated_by);

                    cmd.Connection = conn;

                    cmd.CommandText = "Insert into csnet_svcum_app_ld_clos_info(lead_detail_id, invoice_no, invoice_date, invoice_amt, engg_remarks, created_by, Invoice_Image)" +
                                      " Values(:LeadDetailId,:InvoiceNo,:InvoiceDate,:InvoiceAmt,:engg_remarks,:created_by,:Invoiceimage)";

                    cmd.ExecuteNonQuery();
                }
                else
                {
                    cmd = new OracleCommand();
                    cmd.Parameters.AddWithValue(":LeadDetailId", OracleType.Number).Value = Convert.ToInt32(LeadDetailsId);
                    cmd.Parameters.AddWithValue(":HqProcessStatus", OracleType.VarChar).Value = HQProcessStatus;
                    cmd.Parameters.AddWithValue(":InvoiceNo", OracleType.VarChar).Value = InvoiceNo;
                    cmd.Parameters.AddWithValue(":InvoiceDate", OracleType.DateTime).Value = Convert.ToDateTime(InvoiceDate);
                    cmd.Parameters.AddWithValue(":InvoiceAmt", OracleType.Number).Value = Convert.ToInt32(InvoiceAmount);
                    cmd.Parameters.AddWithValue(":Invoiceimage", OracleType.Blob).Value = imageData;
                    cmd.Parameters.AddWithValue(":engg_remarks", OracleType.VarChar).Value = Convert.ToString(enggremarks);
                    cmd.Parameters.AddWithValue(":Updated_Date", OracleType.DateTime).Value = Create_update_date;
                    cmd.Parameters.AddWithValue(":Updated_by", OracleType.VarChar).Value = Convert.ToString(Create_updated_by);

                    cmd.Connection = conn;

                    cmd.CommandText = "Update csnet_svcum_app_ld_clos_info set HQ_PROCESS_STATUS = :HqProcessStatus,"+
                                      " invoice_no = :InvoiceNo, invoice_date = :InvoiceDate, invoice_amt = :InvoiceAmt," +
                                      " engg_remarks = :engg_remarks, Invoice_Image = :Invoiceimage," +
                                      " LAST_UPDATED_BY = :Updated_by, LAST_UPDATED_DATE = :Updated_Date" +
                                      " WHERE lead_detail_id = :LeadDetailId";

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                flag = 1;
                File.AppendAllText(Server.MapPath("~/Logs/SubmitPurchaseDetailUpdate.txt"), "\nException : " + ex.Message.ToString() + "\nRecord : " + LoginId);
            }

            if (flag == 0)
            {
                g_XMLMessageResponse = "<MESSAGE>Data submitted successfully.</MESSAGE>";
                return true;
            }
            else
            {
                g_XMLMessageResponse = "<MESSAGE>Problem while submiting data.</MESSAGE>";
                return false;
            }
        }

        private void GetPostedData(ref byte[] imageData, ref string Data)
        {
            File.AppendAllText(Server.MapPath("~/XMLFiles/error_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\nData:------- started");

            if (Request.InputStream.Length == 0)
                return;

            byte[] data = new byte[Request.InputStream.Length];
            File.AppendAllText(Server.MapPath("~/XMLFiles/error_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\nData:------- after request");
            Request.InputStream.Read(data, 0, (int)Request.InputStream.Length);
            File.AppendAllText(Server.MapPath("~/XMLFiles/error_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\nData:-------  Request.InputStream.Read");
            String s = System.Text.ASCIIEncoding.ASCII.GetString(data);
            File.AppendAllText(Server.MapPath("~/XMLFiles/error_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\nData:------- .ASCIIEncoding ");
            //String[] str = s.Split(new string[] { "data=" }, StringSplitOptions.RemoveEmptyEntries);
            String strImage = "";
            String strData = "";

            if (s.IndexOf("data=") > 0)
            {
                File.AppendAllText(Server.MapPath("~/XMLFiles/error_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\nData:------- .if ");
                strImage = s.Substring(0, s.IndexOf("data="));
                strData = s.Substring(s.IndexOf("data=") + 5);

            }
            else if (s.IndexOf("data=") == 0)
            {
                File.AppendAllText(Server.MapPath("~/XMLFiles/error_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\nData:------- . else if ");
                strImage = "";
                strData = s.Substring(0);
            }
            else
            {
                File.AppendAllText(Server.MapPath("~/XMLFiles/error_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\nData:------- .else ");
                strImage = s.Substring(0);
                strData = "";
            }
            File.AppendAllText(Server.MapPath("~/XMLFiles/error_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\nData:------- .after condition ");
            if (strData != "")
                Data = strData;
            File.AppendAllText(Server.MapPath("~/XMLFiles/error_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\nData:------- data=strdata");
            if (strImage.Length > 0)
            {

                imageData = new byte[strImage.Length];
                Array.Copy(data, 0, imageData, 0, strImage.Length);
            }

            s = s.Substring(s.IndexOf("data=") + 6);



            try
            {
                //File.AppendAllText(Server.MapPath("~/Logs/PostedData_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"),
                //    "\n------ImageData:-------\n" + strImage + "\n\n------Data:-------\n" + strData);
                File.AppendAllText(Server.MapPath("~/XMLFiles/SubmitRecords_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\nData:-------" + strData);
            }
            catch
            {
                File.AppendAllText(Server.MapPath("~/XMLFiles/SubmitRecords_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\nData:-------Posted Date-----------" + strData);
            }
        }

        string UnEscapeXmlReservedChar(string str)
        {
            return str.Replace("\\\\", "\\").Replace("\\\"", "\"").Replace("&apos;", "'").Replace("&amp;", "&").Replace("&lt;", "<").Replace("&gt;", ">").Replace("&quot;", "\"");//
        }

        private void ErrorMessageXML(String Message, bool PageResponce)
        {
            if (PageResponce)
            {
                g_XMLMessageResponse = "" + Message + "";
            }
            else
            {
                g_XMLMessageResponse = "<ERROR>" + Message + "</ERROR>";
            }
        }
    }
}