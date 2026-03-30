using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OracleClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.Xml;

namespace LGAMCTCR
{
    public partial class SubmitCustBasic_Prod : System.Web.UI.Page
    {
        OracleConnection conn;

        String LoginId;
        String Password;
        string data = "";
        string TokenValue = "";
        DateTime CurrentDate;
        bool PageResponce = false;
        int TimeZoneMinutes;
        String g_XMLMessageResponse;

        //helloo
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
                    File.AppendAllText(Server.MapPath("~/Logs/SubmitRecordsError(Page_Load)_" + FormatDate(CurrentDate) + "_" + CurrentDate.Hour + "_" + CurrentDate.Minute + "_" + CurrentDate.Second + ".txt"), "\r\nError : " + ex.Message.ToString() + "\nRecord : " + Request.QueryString.ToString());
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

                Page.Response.ContentType = "text/xml";
                StreamReader reader = new StreamReader(Page.Request.InputStream);
                String xmlData = reader.ReadToEnd();

                data = xmlData.Substring(xmlData.IndexOf("data=") + 5);
                Request.InputStream.Close();
                data = Uri.UnescapeDataString(data);

                try
                {
                    File.AppendAllText(Server.MapPath("~/Logs/SubmitRecords_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\n" + Request.QueryString.ToString());
                }
                catch { }
                #endregion

                bool valid = ValidateLogin(LoginId, Password, conn);

                if (valid)
                {
                    ProcessXML(data, conn);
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

        bool ProcessXML(String XmlData, OracleConnection conn)
        {
            try
            {
                bool resultSuccess = false;
                String CustomerXMLData = "";

                String startElement = "<LeadGeneration>";
                String endElement = "</LeadGeneration>";

                int startElementIndex = XmlData.IndexOf(startElement) + startElement.Length;

                CustomerXMLData = XmlData.Substring(startElementIndex, XmlData.Length - startElementIndex);
                //CustomerXMLData = XmlData;
                int endElementIndex = CustomerXMLData.IndexOf(endElement);

                //endElementIndex = 1;
                if (endElementIndex < 0)
                    return false;

                CustomerXMLData = CustomerXMLData.Substring(0, endElementIndex);
                CustomerXMLData = UnEscapeXmlReservedChar(CustomerXMLData);

                if (CustomerXMLData == "")
                    return false;
                XmlDocument doc = new XmlDocument();
                doc.Load(new StringReader(CustomerXMLData));

                XmlElement root = doc.DocumentElement;

                if (root.Name.ToUpper() == "LeadGenerationDtls".ToUpper())
                {
                    XmlNodeList nodes = root.ChildNodes;

                    DataSet dataSetMyDay = new DataSet();
                    dataSetMyDay.ReadXml(new StringReader(CustomerXMLData));

                    resultSuccess = ProcessOperation(dataSetMyDay, conn);
                }

                return resultSuccess;
            }
            catch (Exception ex)
            {
                if (PageResponce)
                {
                    ErrorMessageXML("Input value is invalid.", PageResponce);
                }
                else
                {
                    ErrorMessageXML("Input value is invalid.", PageResponce);
                }
                return false;
            }
        }

        string UnEscapeXmlReservedChar(string str)
        {
            return str.Replace("\\\\", "\\").Replace("\\\"", "\"").Replace("&apos;", "'").Replace("&amp;", "&").Replace("&lt;", "<").Replace("&gt;", ">").Replace("&quot;", "\"");//
        }

        private bool ProcessOperation(DataSet data, OracleConnection conn)
        {
            int flag = 0;
            string id = "";
            try
            {
                if (data != null && data.Tables.Count > 0)
                {
                    for (int i = 0; i < data.Tables[0].Rows.Count; i++)
                    {
                        StringBuilder sb = new StringBuilder();

                        string CstNm = data.Tables[0].Rows[i]["CustomerName"].ToString();
                        string CstAdd1 = data.Tables[0].Rows[i]["Address1"].ToString();
                        string CstAdd2 = data.Tables[0].Rows[i]["Address2"].ToString();

                        //string CstState = data.Tables[0].Rows[i]["State"].ToString();
                        //string CstCity = data.Tables[0].Rows[i]["City"].ToString();
                        //string CstRegion = data.Tables[0].Rows[i]["Region"].ToString();

                        string CstPostlCd = data.Tables[0].Rows[i]["PostalCode"].ToString();
                        string CstPnCd = data.Tables[0].Rows[i]["PinCode"].ToString();
                        string CstPhResi = data.Tables[0].Rows[i]["PhoneResi"].ToString();
                        string CstMobNo = data.Tables[0].Rows[i]["MobileNumber"].ToString();
                        string CstEml = data.Tables[0].Rows[i]["EmailID"].ToString();
                        string attribute1 = data.Tables[0].Rows[i]["attribute1"].ToString();
                        string attribute2 = data.Tables[0].Rows[i]["attribute2"].ToString();
                        string attribute3 = data.Tables[0].Rows[i]["attribute3"].ToString();
                        string attribute4 = data.Tables[0].Rows[i]["attribute4"].ToString();
                        string attribute5 = data.Tables[0].Rows[i]["attribute5"].ToString();
                        //string CstAmt = data.Tables[0].Rows[i]["Amount"].ToString();
                        //string CstPymtMd = data.Tables[0].Rows[i]["PaymentMode"].ToString();
                        //string CstBnkNm = data.Tables[0].Rows[i]["BankName"].ToString();
                        //string CstChkNo = data.Tables[0].Rows[i]["ChequeNo"].ToString();
                        //string CstCrdNo = data.Tables[0].Rows[i]["CardNo"].ToString();
                        //string CstTrnsNo = data.Tables[0].Rows[i]["TransactionNo"].ToString();

                        OracleCommand cmd = new OracleCommand();
                        cmd.Connection = conn;
                        cmd.CommandText = "select cast(to_char(sysdate,'yyyymmdd')||'_'||CSNET_SVCUM_UNIQUEVAL_SEQ.nextval as varchar2(30)) from dual";
                        id = cmd.ExecuteScalar().ToString();
                        cmd.Parameters.Clear();
                        cmd.CommandText = "insert into CSNET_SVCUM_LEAD_HEADERS_v(lead_ref_no,lead_creator,cust_name,address_1,address_2,postal_code,pincode,phone_resi,mobile,email,CREATED_BY,LAST_UPDATED_BY,attribute1,attribute2,attribute3,attribute4,attribute5)Values(:lead_ref_no ,:LeadCreator,:CustomerName,:Address1,:Address2,:PostalCode,:PinCode,:PhoneResi,:MobileNumber,:EmailId,:CreatedBy,:LastUpdatedBy,:attribute1,:attribute2,:attribute3,:attribute4,:attribute5)";
                        cmd.Parameters.AddWithValue(":lead_ref_no", OracleType.VarChar).Value = id.ToString();
                        cmd.Parameters.AddWithValue(":LeadCreator", OracleType.VarChar).Value = LoginId.ToString();
                        cmd.Parameters.AddWithValue(":CustomerName", OracleType.VarChar).Value = CstNm.ToString();
                        cmd.Parameters.AddWithValue(":Address1", OracleType.VarChar).Value = CstAdd1.ToString();
                        cmd.Parameters.AddWithValue(":Address2", OracleType.VarChar).Value = CstAdd2.ToString();

                        //cmd.Parameters.AddWithValue(":State", OracleType.VarChar).Value = CstAdd2.ToString();
                        //cmd.Parameters.AddWithValue(":City", OracleType.VarChar).Value = CstAdd2.ToString();
                        //cmd.Parameters.AddWithValue(":Region", OracleType.VarChar).Value = CstAdd2.ToString();

                        cmd.Parameters.AddWithValue(":PostalCode", OracleType.VarChar).Value = CstPostlCd.ToString();
                        cmd.Parameters.AddWithValue(":PinCode", OracleType.VarChar).Value = CstPnCd;
                        cmd.Parameters.AddWithValue(":PhoneResi", OracleType.VarChar).Value = CstPhResi;
                        cmd.Parameters.AddWithValue(":MobileNumber", OracleType.VarChar).Value = CstMobNo;
                        cmd.Parameters.AddWithValue(":EmailId", OracleType.VarChar).Value = CstEml.ToString();
                        cmd.Parameters.AddWithValue(":CreatedBy", OracleType.VarChar).Value = LoginId.ToString();
                        cmd.Parameters.AddWithValue(":LastUpdatedBy", OracleType.VarChar).Value = LoginId;
                        cmd.Parameters.AddWithValue(":attribute1", OracleType.VarChar).Value = attribute1;
                        cmd.Parameters.AddWithValue(":attribute2", OracleType.VarChar).Value = attribute2;
                        cmd.Parameters.AddWithValue(":attribute3", OracleType.VarChar).Value = attribute3;
                        cmd.Parameters.AddWithValue(":attribute4", OracleType.VarChar).Value = attribute4;
                        cmd.Parameters.AddWithValue(":attribute5", OracleType.VarChar).Value = attribute5;
                        //cmd.Parameters.AddWithValue(":Amount", OracleType.Number).Value = Convert.ToDecimal(CstAmt);
                        //cmd.Parameters.AddWithValue(":PaymentMode", OracleType.VarChar).Value = CstPymtMd.ToString();
                        //cmd.Parameters.AddWithValue(":BankName", OracleType.VarChar).Value = CstBnkNm.ToString();
                        //cmd.Parameters.AddWithValue(":ChequeNo", OracleType.VarChar).Value = CstChkNo.ToString();
                        //cmd.Parameters.AddWithValue(":CardNo", OracleType.Number).Value = Convert.ToInt32(CstCrdNo);
                        //cmd.Parameters.AddWithValue(":TransactionNo", OracleType.VarChar).Value = CstTrnsNo.ToString();
                        cmd.ExecuteNonQuery();
                    }
                    for (int i = 0; i < data.Tables[1].Rows.Count; i++)
                    {
                        StringBuilder sb = new StringBuilder();

                        string PrdSNo = data.Tables[1].Rows[i]["SNo"].ToString();
                        string PrdNm = data.Tables[1].Rows[i]["PrdName"].ToString();
                        string PrdQty = data.Tables[1].Rows[i]["Qty"].ToString();
                        string PrdRmrks = data.Tables[1].Rows[i]["Remarks"].ToString();

                        OracleCommand cmd = new OracleCommand();
                        cmd.Connection = conn;
                        cmd.CommandText = "insert into CSNET_SVCUM_LEAD_DETAILS_v(lead_ref_no,line_no,product,qty,remarks,CREATED_BY,LAST_UPDATED_BY)values(:Id,:SNo,:PrdName,:Qty,:Remarks,:CreatedBy,:LastUpdatedBy)";
                        cmd.Parameters.AddWithValue(":Id", OracleType.Number).Value = id.ToString();
                        cmd.Parameters.AddWithValue(":SNo", OracleType.Number).Value = Convert.ToInt32(PrdSNo);
                        cmd.Parameters.AddWithValue(":PrdName", OracleType.VarChar).Value = PrdNm;
                        cmd.Parameters.AddWithValue(":Qty", OracleType.Number).Value = Convert.ToInt32(PrdQty);
                        cmd.Parameters.AddWithValue(":Remarks", OracleType.VarChar).Value = PrdRmrks;
                        cmd.Parameters.AddWithValue(":CreatedBy", OracleType.VarChar).Value = LoginId.ToString();
                        cmd.Parameters.AddWithValue(":LastUpdatedBy", OracleType.VarChar).Value = LoginId.ToString();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                flag = 1;
                File.AppendAllText(Server.MapPath("~/Logs/CustomerInfo.txt"), "\nException : " + ex.Message.ToString() + "\n" + ex.ToString() + "\nRecord : " + LoginId);
            }

            if (flag == 0)
            {
                g_XMLMessageResponse = "<MESSAGE>Data submitted successfully.\nReference No : " + id.ToString() + "</MESSAGE>";
                return true;
            }
            else
            {
                g_XMLMessageResponse = "<MESSAGE>Problem while submiting data.</MESSAGE>";
                return false;
            }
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

        protected string FormatDate(DateTime dateValue)
        {
            string[] month = new string[] { "JAN ", "FEB ", "MAR ", "APR ", "MAY ", "JUN ", "JUL ", "AUG ", "SEP ", "OCT ", "NOV ", "DEC " };
            DateTime dt = (DateTime)dateValue;
            return month[dt.Month - 1] + dt.Day + " - " + dt.Year;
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
                //}
            }
            catch
            {
                return false;
            }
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

        private void ErrorMessageXML(String Message)
        {
            g_XMLMessageResponse = "<ERROR>" + Message + "</ERROR>";
        }
    }
}