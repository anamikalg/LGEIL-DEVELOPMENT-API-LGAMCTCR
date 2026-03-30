using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml;
using System.Data.OracleClient;
using System.IO;
using System.Xml.Linq;
using System.Net;
using LGAMCTCR.Model;
using Newtonsoft.Json;
using LGAMCTCR.ServiceMethod;
using System.Collections.Generic;

namespace LGAMCTCR
{
    public partial class SubmitRecords : System.Web.UI.Page
    {
        String LoginId;
        String Password;
        String CHAIR;
        string sFuntion = "";
        string Resultamc = "";
        string userBranchName = "";
        String g_XMLMessageResponse = string.Empty;
        String g_XMLMessageGroup = string.Empty;


        string data = "";
        OracleConnection conn;

        DataTable dt = new DataTable();
        int TimeZoneMinutes;

        bool TestModeOn = true;

        bool PageResponce = false;

        DateTime CurrentDate;

        byte[] imageData = null;

        string TokenValue = "";
        string TCR_No = string.Empty;
        string ConnectionString = string.Empty;

        ArrayList listHLPCode = new ArrayList();

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                ConnectionString = ConfigurationManager.AppSettings["ConnectionString"];
                conn = new OracleConnection(ConnectionString);
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                TimeZoneMinutes = Convert.ToInt32(ConfigurationManager.AppSettings["TIMEZONEMINUTES"]);
                CurrentDate = DateTime.UtcNow.AddMinutes(TimeZoneMinutes);
            }
            catch (Exception ex)
            {
                if (PageResponce)
                {
                    File.AppendAllText(Server.MapPath("~/Logs/SubmitRecordsError__" + FormatDate(CurrentDate) + ".txt"), "\r\nError(PageLoad) : " + ex.Message.ToString());
                    ResponseMessageLogging(TokenValue, "Error in creating connection.", "N", LoginId, conn);
                    Response.Write("Error in creating connection.");
                }
                else
                {
                    File.AppendAllText(Server.MapPath("~/Logs/SubmitRecordsError_" + FormatDate(CurrentDate) + ".txt"), "\r\nError(PageLoad) : " + ex.Message.ToString());
                    ResponseMessageLogging(TokenValue, "<ERROR>Error in creating connection.</ERROR>", "N", LoginId, conn);
                    Response.Write("<ERROR>Error in creating connection.</ERROR>");
                }
                try
                {
                    //File.AppendAllText(Server.MapPath("~/Logs/SubmitRecordsError_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError(PageLoad) : " + ex.Message.ToString());
                }
                catch { File.AppendAllText(Server.MapPath("~/Logs/SubmitRecordsError_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError(PageLoad) : " + ex.Message.ToString()); }

                return;
            }
            try
            {
                if (Request.QueryString["value"] != null)
                {
                    PageResponce = bool.Parse(Request.QueryString["value"]);
                }
                if (Request.QueryString["LoginId"] != null)
                {
                    LoginId = Request.QueryString["LoginId"];
                    CHAIR = Request.QueryString["CHAIR"];
                    LoginId = CommonMethod.DcriptLoginid(LoginId, CHAIR);

                }
                else
                {
                    if (PageResponce)
                    {
                        ResponseMessageLogging(TokenValue, "Parameter Loginid is missing.", "N", LoginId, conn);
                        Response.Write("Parameter Loginid is missing.");
                    }
                    else
                    {
                        ResponseMessageLogging(TokenValue, "<ERROR>Parameter \"Loginid\" is missing.</ERROR>", "N", LoginId, conn);
                        Response.Write("<ERROR>Parameter \"Loginid\" is missing.</ERROR>");
                    }
                    return;
                }

                if (Request.QueryString["Password"] != null)
                {
                    Password = Request.QueryString["Password"];
                    CHAIR = Request.QueryString["CHAIR"];
                    Password = CommonMethod.DcriptLoginid(Password, CHAIR);
                }
                else
                {
                    if (PageResponce)
                    {
                        ResponseMessageLogging(TokenValue, "Parameter Password is missing.", "N", LoginId, conn);
                        Response.Write("Parameter Password is missing.");
                    }
                    else
                    {
                        ResponseMessageLogging(TokenValue, "<ERROR>Parameter \"Password\" is missing.</ERROR>", "N", LoginId, conn);
                        Response.Write("<ERROR>Parameter \"Password\" is missing.</ERROR>");
                    }
                    return;
                }

                try
                {
                    //File.AppendAllText(Server.MapPath("~/XMLFiles/SubmitRecords_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\n" + Request.QueryString.ToString());
                }
                catch { }

                if (Request.QueryString["Data"] != null)
                {
                    data = Request.QueryString["Data"];
                }
                else
                {
                    //File.AppendAllText(Server.MapPath("~/Logs/Data_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\n Request.QueryString[Data] is null");
                }

                if (Request.QueryString["uuid"] != null && Request.QueryString["uuid"].ToString() != "")
                    TokenValue = Request.QueryString["uuid"].ToString();

                if (Request.InputStream.Length > 0)
                {
                    //GetImageData(ref imageData);
                    GetPostedData(ref imageData, ref data);
                }
                else
                {
                    if (Request.Form["data"] != null)
                        data = Request.Form["data"];
                }

                if (data == "")
                {
                    if (PageResponce)
                    {
                        ResponseMessageLogging(TokenValue, "Parameter data is missing.", "N", LoginId, conn);
                        Response.Write("Parameter data is missing.");
                    }
                    else
                    {
                        ResponseMessageLogging(TokenValue, "<ERROR>Parameter \"data\" is missing.</ERROR>", "N", LoginId, conn);
                        Response.Write("<ERROR>Parameter \"data\" is missing.</ERROR>");
                    }
                    return;
                }

                //data = data.Replace("%", "");

                data = Uri.UnescapeDataString(data);

                //File.AppendAllText(Server.MapPath("~/Logs/InputtedXML_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nInputXML : " + data);

                bool valid = ValidateLogin(LoginId, Password, conn);

                if (valid)
                {
                    if (TokenValue != null && TokenValue.Trim() != "")
                    {
                        if (CheckTokenValue(TokenValue, conn))
                        {
                            if (PageResponce)
                            {
                                ResponseMessageLogging(TokenValue, "Record has already been submitted.", "N", LoginId, conn);
                                Response.Write("Record has already been submitted.");
                            }
                            else
                            {
                                ResponseMessageLogging(TokenValue, "<SUCCESS>Record has already been submitted.</SUCCESS>", "N", LoginId, conn);
                                Response.Write("<SUCCESS>Record has already been submitted.</SUCCESS>");
                            }
                            return;
                        }
                    }

                    ParseXml(data);
                }
                else
                {
                    if (PageResponce)
                    {
                        ResponseMessageLogging(TokenValue, "Invalid username and/or password. Please enter again.", "N", LoginId, conn);
                        ErrorMessageXML("Invalid username and/or password. Please enter again.", PageResponce);
                    }
                    else
                    {
                        ResponseMessageLogging(TokenValue, "Invalid username and/or password. Please enter again.", "N", LoginId, conn);
                        ErrorMessageXML("Invalid username and/or password. Please enter again.", PageResponce);
                    }
                }

                ResponseMessageLogging(TokenValue, g_XMLMessageResponse, "Y", LoginId, conn);
            }
            catch (Exception ex)
            {
                File.AppendAllText(Server.MapPath("~/Logs/FuntionError_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nInputXML : " + sFuntion + " " + data + " " + ex.ToString());
                File.AppendAllText(Server.MapPath("~/Logs/SubmitRecordsError(PageLoad)_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError : " + ex.Message.ToString());
                if (PageResponce)
                {
                    ResponseMessageLogging(TokenValue, "Input value is invalid.", "N", LoginId, conn);
                    Response.Write("Input value is invalid.");
                }
                else
                {
                    ResponseMessageLogging(TokenValue, "<ERROR>Input value is invalid.</ERROR>", "N", LoginId, conn);
                    Response.Write("<ERROR>Input value is invalid.</ERROR>");
                }
                return;
            }
            finally
            {
                conn.Close();
                conn.Dispose();
            }

            Response.Write(g_XMLMessageResponse);
        }

        bool CheckGSM_SSE(String LoginId)
        {
            try
            {
                Int64 loginid_int = Convert.ToInt64(LoginId);
                if (loginid_int >= 800000)
                    return true;
                else
                    return false;
            }
            catch
            {
                return false;
            }
        }

        bool CheckValidIMEI(String Remarks, OracleConnection Connection)
        {
            try
            {
                DataTable table = new DataTable();

                OracleCommand Command = new OracleCommand();

                Command.Connection = Connection;
                Command.CommandText = "GSM_IMEI_VALIDATE_FUN";

                Command.CommandType = CommandType.StoredProcedure;

                OracleParameter retval = new OracleParameter("result", OracleType.VarChar, 20);
                retval.Direction = ParameterDirection.ReturnValue;
                Command.Parameters.Add(retval);
                Command.Parameters.Add(new OracleParameter("P_IMEINO", OracleType.VarChar, 20)).Value = Remarks;

                Command.ExecuteNonQuery();

                if (int.Parse(retval.Value.ToString()) == 0)
                    return true;
                else
                    return false;
            }
            catch (Exception ex)
            {
                return false;
            }
            finally
            {
            }
        }

        protected string FormatDate(DateTime dateValue)
        {
            string[] month = new string[] { "JAN ", "FEB ", "MAR ", "APR ", "MAY ", "JUN ", "JUL ", "AUG ", "SEP ", "OCT ", "NOV ", "DEC " };
            DateTime dt = (DateTime)dateValue;
            return month[dt.Month - 1] + dt.Day + " - " + dt.Year;
        }

        string GetPostedData()
        {
            Page.Response.ContentType = "text/xml";
            // Read XML posted via HTTP
            StreamReader reader = new StreamReader(Page.Request.InputStream);
            String xmlData = reader.ReadToEnd();

            return UnEscapeXmlReservedChar(xmlData);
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
                    userBranchName = Convert.ToString(table.Rows[0]["Branch"]);
                    return true;
                }

                else
                {
                    return false;
                }

                //}
            }
            catch
            {
                File.AppendAllText(Server.MapPath("~/XMLFiles/SubmitRecords_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\nData:-------Validate Login--------");
                return false;
            }
        }

        bool CheckTokenValue(String TokenValue, OracleConnection con)
        {
            try
            {
                OracleCommand cmd = new OracleCommand();
                cmd.CommandText = "Select Token From LG_AMCTCR_SUBMITTOKEN Where Token =:Token";
                cmd.Parameters.AddWithValue(":Token", OracleType.VarChar).Value = TokenValue;

                DataTable dt = DataClass.GetData(cmd, conn);

                if (dt.Rows.Count > 0)
                    return true;
                else
                    return false;
            }
            catch (Exception ex)
            {
                File.AppendAllText(Server.MapPath("~/XMLFiles/SubmitRecords_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\nData:-------CheckTokenValue--------");
                return false;
            }
        }

        OracleCommand InsertTokenCommand(String TokenValue)
        {
            OracleCommand Command = new OracleCommand();
            Command.Parameters.AddWithValue(":Token", OracleType.VarChar).Value = TokenValue;
            Command.Parameters.AddWithValue(":CREATEDBY", OracleType.VarChar).Value = LoginId;
            Command.Parameters.AddWithValue(":CREATIONDATE", OracleType.DateTime).Value = DateTime.UtcNow.AddMinutes(TimeZoneMinutes);

            Command.CommandText = "Insert into LG_AMCTCR_SUBMITTOKEN (Token,CreationTime,CreatedBy) values (:Token,:CREATIONDATE,:CREATEDBY)";

            return Command;
        }

        OracleCommand InsertTCRNoCommand(String TCRNo)
        {
            OracleCommand Command = new OracleCommand();
            Command.Parameters.AddWithValue(":TCR_NO", OracleType.VarChar).Value = TCRNo;
            Command.Parameters.AddWithValue(":LoginId", OracleType.VarChar).Value = LoginId;
            Command.Parameters.AddWithValue(":RecordCreationTime", OracleType.DateTime).Value = DateTime.UtcNow.AddMinutes(TimeZoneMinutes);

            Command.CommandText = "Insert into LG_TCR_STATUS(TCR_NO,LoginId,Status,RecordCreationTime) values (:TCR_NO,:LoginId,'Y',:RecordCreationTime)";

            return Command;
        }

        bool IsHLPNoAlreadySubmitted(String HLPNo, OracleConnection con)
        {
            try
            {
                OracleCommand cmd = new OracleCommand();
                cmd.CommandText = "Select HLPNo From LG_AMC_DETAIL Where HLPNo =:HLPNo";
                cmd.Parameters.AddWithValue(":HLPNo", OracleType.VarChar).Value = HLPNo;

                DataTable dt = DataClass.GetData(cmd, conn);

                if (dt.Rows.Count > 0)
                    return true;
                else
                    return false;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        bool IsTCRNoAlreadySubmitted(String TCRNo, OracleConnection con)
        {
            try
            {
                OracleCommand cmd = new OracleCommand();
                cmd.CommandText = "Select TCRNo From LG_TCR Where TCRNo =:TCRNo";
                cmd.Parameters.AddWithValue(":TCRNo", OracleType.VarChar).Value = TCRNo;

                DataTable dt = DataClass.GetData(cmd, conn);

                if (dt.Rows.Count > 0)
                    return true;
                else
                    return false;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        bool IsDiscountApprovalPending(string engId, OracleConnection con)
        {
            try
            {
                OracleCommand cmd = new OracleCommand();
                cmd.Connection = con;
                cmd.CommandText = @"SELECT COUNT(1) 
                FROM CSNET_MOBILE_USER_MASTER_V eo 
                JOIN LG_TCR dr 
                ON dr.LOGINID = eo.Employee_No  
                AND dr.ISAPPROVED = 'P'  
                AND TRUNC(dr.recordcreationtime) < TRUNC(SYSDATE) - 30 
                WHERE eo.GSFS_CODE = ( 
                    SELECT GSFS_CODE 
                    FROM CSNET_MOBILE_USER_MASTER_V 
                    WHERE Employee_No = :Login_Id 
                    AND ROWNUM < 2 
                )";

                cmd.Parameters.Add(new OracleParameter(":Login_Id", OracleType.VarChar)).Value = engId;

                object result = DataClass.ExecuteScalarCommand(cmd, con);
                int count = (result != null && result != DBNull.Value) ? Convert.ToInt32(result) : 0;

                return count > 0;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public bool ResponseMessageLogging(string uuid, string message, string status, string createdby, OracleConnection Conn)
        {
            try
            {
                if (uuid != null)
                {
                    //if (uuid.Trim() != "")
                    //{
                    //    OracleCommand cmd = new OracleCommand();
                    //    cmd.CommandText = "insert into ResponseMessageLog(UUID,MESSAGE,STATUS,CREATEDBY,CREATIONTIME)values(:UUID,:MESSAGE,:STATUS,:CREATEDBY,:CREATIONTIME) ";
                    //    cmd.Parameters.AddWithValue(":UUID", OracleType.VarChar).Value = uuid;
                    //    cmd.Parameters.AddWithValue(":MESSAGE", OracleType.VarChar).Value = message;
                    //    cmd.Parameters.AddWithValue(":STATUS", OracleType.VarChar).Value = status;
                    //    cmd.Parameters.AddWithValue(":CREATEDBY", OracleType.VarChar).Value = createdby;
                    //    cmd.Parameters.AddWithValue(":CREATIONTIME", OracleType.DateTime).Value = DateTime.UtcNow.AddMinutes(TimeZoneMinutes);

                    //    cmd.Connection = Conn;
                    //    cmd.ExecuteNonQuery();

                    return true;
                    //}
                    //return false;
                }
                else { return false; }
            }
            catch (Exception ex)
            {
                File.AppendAllText(Server.MapPath("~/XMLFiles/SaveSMS.txt"), "\nException : " + ex.Message.ToString() + "\nRecord : " + uuid + "," + message + "," + status + "," + createdby);
                return false;
            }
        }

        bool ParseXml(String Data)
        {
            bool result = false;

            try
            {
                if (Data.Length > 0)
                {
                    result = ProcessAMC(Data);
                    result = ProcessTCR(Data);
                }
                else
                {
                    result = true;
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(Server.MapPath("~/XMLFiles/test_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\nData:-------ParseXml--------");
                if (PageResponce)
                {
                    ErrorMessageXML(ex.Message.ToString(), PageResponce);
                }
                else
                {
                    ErrorMessageXML(ex.Message.ToString(), PageResponce);
                }
                result = false;
            }

            return result;
        }

        bool ProcessAMC(String XmlData)
        {
            try
            {
                bool resultSuccess = false;

                string HLPNO = string.Empty;
                string PRODUCT = string.Empty;
                string PRODUCT_CODE = string.Empty;
                string MODEL = string.Empty;
                string SERIALNUMBER = string.Empty;
                String AMCXMLData = "";

                String startElement = "<AMC>";
                String endElement = "</AMC>";

                int startElementIndex = XmlData.IndexOf(startElement) + startElement.Length;

                AMCXMLData = XmlData.Substring(startElementIndex, XmlData.Length - startElementIndex);
                int endElementIndex = AMCXMLData.IndexOf(endElement);

                if (endElementIndex < 0)
                    return false;

                AMCXMLData = AMCXMLData.Substring(0, endElementIndex);

                AMCXMLData = EscapeXmlReservedChar(AMCXMLData);
                AMCXMLData = UnEscapeXmlReservedChar(AMCXMLData);

                if (AMCXMLData == "")
                    return false;
                XmlDocument doc = new XmlDocument();
                doc.Load(new StringReader(AMCXMLData));

                XmlElement root = doc.DocumentElement;

                if (root.Name.ToUpper() == "AMCUPDATES")
                {
                    XmlNodeList nodes = root.ChildNodes;

                    DataSet dataSetAMC = new DataSet();
                    dataSetAMC.ReadXml(new StringReader(AMCXMLData));

                    DataColumn Column = new DataColumn("GROUPID", typeof(String));
                    if (dataSetAMC.Tables.Count > 0)
                    {
                        dataSetAMC.Tables["AMCUpdates"].Columns.Add(Column);

                        String GroupID = "";
                        for (int j = 0; j < dataSetAMC.Tables["AMCUpdates"].Rows.Count; j++)
                        {
                            GroupID = Guid.NewGuid().ToString();
                            dataSetAMC.Tables["AMCUpdates"].Rows[j]["GROUPID"] = GroupID;
                            if (dataSetAMC.Tables["AMCUpdates"].Rows[j]["BankName"].ToString().Contains("_ampper"))
                            {
                                string sBankName = dataSetAMC.Tables["AMCUpdates"].Rows[j]["BankName"].ToString().Replace("_ampper", "&");
                                dataSetAMC.Tables["AMCUpdates"].Rows[j]["BankName"] = sBankName;
                            }
                        }
                        for (int k = 0; k < dataSetAMC.Tables["AMCProductPunch"].Rows.Count; k++)
                        {
                            if (dataSetAMC.Tables["AMCProductPunch"].Rows[k]["Options"].ToString().Contains("_ampper"))
                            {
                                string sOptions = dataSetAMC.Tables["AMCProductPunch"].Rows[k]["Options"].ToString().Replace("_ampper", "&");
                                dataSetAMC.Tables["AMCProductPunch"].Rows[k]["Options"] = sOptions;
                            }
                        }
                        if (dataSetAMC.Tables.Count > 1)
                        {
                            DataColumn Columns = new DataColumn("GROUPID", typeof(String));
                            dataSetAMC.Tables["AMCProductPunch"].Columns.Add(Columns);

                            for (int k = 0; k < dataSetAMC.Tables["AMCProductPunch"].Rows.Count; k++)
                            {
                                String HLPNo = dataSetAMC.Tables["AMCProductPunch"].Rows[k]["HLP_No"].ToString();

                                if (IsHLPNoAlreadySubmitted(HLPNo, conn))
                                {
                                    ErrorMessageXML("HLP Number's are already submitted.", PageResponce);
                                    return false;
                                }

                                listHLPCode.Add(dataSetAMC.Tables["AMCProductPunch"].Rows[k]["HLP_No"].ToString());
                                dataSetAMC.Tables["AMCProductPunch"].Rows[k]["GROUPID"] = GroupID;
                                HLPNO = HLPNO + ((k == 0 || k == dataSetAMC.Tables["AMCProductPunch"].Rows.Count) ? "" : ",") + dataSetAMC.Tables["AMCProductPunch"].Rows[k]["HLP_No"].ToString();
                                PRODUCT = PRODUCT + ((k == 0 || k == dataSetAMC.Tables["AMCProductPunch"].Rows.Count) ? "" : ",") + dataSetAMC.Tables["AMCProductPunch"].Rows[k]["PRODUCT"].ToString();
                                //CR, 23 Apr 2019, For Emi, First selected product sending PRODUCT_CODE which sending empty earlier.
                                PRODUCT_CODE = dataSetAMC.Tables["AMCProductPunch"].Rows[0]["PRODUCT"].ToString();
                                MODEL = MODEL + ((k == 0 || k == dataSetAMC.Tables["AMCProductPunch"].Rows.Count) ? "" : ",") + dataSetAMC.Tables["AMCProductPunch"].Rows[k]["MODEL"].ToString();
                                SERIALNUMBER = SERIALNUMBER + ((k == 0 || k == dataSetAMC.Tables["AMCProductPunch"].Rows.Count) ? "" : ",") + dataSetAMC.Tables["AMCProductPunch"].Rows[k]["SERIAL_NUMBER"].ToString();
                            }
                        }


                        resultSuccess = TriggerOperation(dataSetAMC, "AMCUPDATE");


                        // calling pine lab
                        //if (resultSuccess)
                        //{
                        //    if (Convert.ToString(dataSetAMC.Tables[0].Rows[0]["PaymentMode"]).ToUpper() == "DIGITAL")
                        //    {
                        //        //creating payment url

                        //        //string url = ConfigurationManager.AppSettings["CREATEPAYMENTURL"].ToString() + "&MERCHANT_ID=" + ConfigurationManager.AppSettings["MERCHANT_ID"].ToString() + "&MERCHANT_ACCESS_CODE=" + ConfigurationManager.AppSettings["MERCHANT_ACCESS_CODE"].ToString() + "&PRODUCT_CODE=" + "&AMOUNT=" + InputParam.TCRAMOUNT.ToString() + "&REFERENCE_NO=" + "EQWEWEE" + "&CUSTOMER_MOBILE_NO=" + dt.Rows[0]["CUSTOMER_MOBILE_NO"].ToString() + "&CUSTOMER_EMAIL_ID=" + dt.Rows[0]["CUSTOMER_EMAIL_ID"].ToString() + "&PRODUCT_DESCRIPTION=abc";
                        //        string url = ConfigurationManager.AppSettings["CREATEPAYMENTURL"].ToString();
                        //        ASCIIEncoding encoding = new ASCIIEncoding();
                        //        string data = string.Format("MERCHANT_ID={0}&MERCHANT_ACCESS_CODE={1}&PRODUCT_CODE={2}&AMOUNT={3}&REFERENCE_NO={4}&CUSTOMER_MOBILE_NO={5}&CUSTOMER_EMAIL_ID={6}&PRODUCT_DESCRIPTION={7}&UDF_FIELD1={8}&UDF_FIELD2={9}&UDF_FIELD3={10}&UDF_FIELD4={11}&PAYMENT_MODE={12}", ConfigurationManager.AppSettings["MERCHANT_ID"].ToString(), ConfigurationManager.AppSettings["MERCHANT_ACCESS_CODE"].ToString(), Convert.ToString(dataSetAMC.Tables[0].Rows[0]["PINE_PAYMENT_MODE"]) == "4" ? PRODUCT_CODE : string.Empty, Convert.ToInt64(Convert.ToDecimal(dataSetAMC.Tables[0].Rows[0]["Amount"]) * 100), GroupID, Convert.ToString(dataSetAMC.Tables[0].Rows[0]["MobileNumber"]), Convert.ToString(dataSetAMC.Tables[0].Rows[0]["Emailid"]), string.Empty, HLPNO, PRODUCT, MODEL, SERIALNUMBER, Convert.ToString(dataSetAMC.Tables[0].Rows[0]["PINE_PAYMENT_MODE"]));
                        //        byte[] bytes = encoding.GetBytes(data);
                        //        File.AppendAllText(Server.MapPath("~/ErrorLogs/SubmitRecordsErrorAMC_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nPineLabRequestAMC : " + data);
                        //        //string Result = CommonMethod.CallPinelab(bytes, url);
                        //        string Result = CommonMethod.CallApiPineLab(bytes, url);
                        //        File.AppendAllText(Server.MapPath("~/ErrorLogs/SubmitRecordsErrorAMC_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nPineLabResponseAMC : " + Result);
                        //        PAYMENT_URL_RESPONSE output = new PAYMENT_URL_RESPONSE();
                        //        output = JsonConvert.DeserializeObject<PAYMENT_URL_RESPONSE>(Result);
                        //        try
                        //        {

                        //            OracleCommand urlcommand = new OracleCommand();
                        //            urlcommand.Parameters.AddWithValue("IN_LOGINID", OracleType.VarChar).Value = LoginId.ToUpper();
                        //            urlcommand.Parameters.AddWithValue("IN_GROUPID", OracleType.VarChar).Value = GroupID;
                        //            urlcommand.Parameters.AddWithValue("IN_TAG_TYPE", OracleType.VarChar).Value = "AMC";
                        //            urlcommand.Parameters.AddWithValue("IN_RESPONSE_CODE", OracleType.VarChar).Value = output.RESPONSE_CODE;
                        //            urlcommand.Parameters.AddWithValue("IN_RESPONSE_MESSAGE", OracleType.VarChar).Value = output.RESPONSE_MESSAGE;
                        //            urlcommand.Parameters.AddWithValue("IN_PAYMENT_URL", OracleType.VarChar).Value = output.PAYMENT_URL;
                        //            urlcommand.Parameters.AddWithValue("IN_PAYMENT_LINK_ID", OracleType.Int32).Value = output.PAYMENT_LINK_ID;
                        //            urlcommand.Parameters.AddWithValue("IN_PAYMENT_MODE", OracleType.VarChar).Value = Convert.ToString(dataSetAMC.Tables[0].Rows[0]["PINE_PAYMENT_MODE"]);
                        //            urlcommand.Parameters.AddWithValue("IN_AMOUNT", OracleType.Float).Value = Convert.ToDouble(dataSetAMC.Tables[0].Rows[0]["Amount"]);
                        //            urlcommand.Parameters.AddWithValue("IN_REFERENCE_NO", OracleType.VarChar).Value = DBNull.Value;
                        //            urlcommand.Parameters.AddWithValue("IN_LG_TRAN_REF_NO", OracleType.VarChar).Value = GroupID;
                        //            urlcommand.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                        //            urlcommand.CommandText = "INSERT_PAYMENTURL_RESPONSE";
                        //            urlcommand.CommandType = CommandType.StoredProcedure;
                        //            DataTable dtUrlReponse = new DataTable();
                        //            dtUrlReponse = DataClass.GetDataTable(urlcommand, ConnectionString);
                        //            File.AppendAllText(Server.MapPath("~/ErrorLogs/SubmitRecordsError_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError(ProcessTCR.cmdProcCall) : " + dtUrlReponse.Rows[0]["ERRORCODE"].ToString() + "/n" + dtUrlReponse.Rows[0]["ERRORMESSAGE"].ToString());
                        //        }
                        //        catch (Exception ex)
                        //        {
                        //            File.AppendAllText(Server.MapPath("~/ErrorLogs/SubmitRecordsError_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError(ProcessTCR.cmdProcCall) : " + ex.Message.ToString() + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                        //        }
                        //    }
                        //    else
                        //    {
                        //        try
                        //        {
                        //            //File.AppendAllText(Server.MapPath("~/ErrorLogs/SubmitRecordsError_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError(ProcessTCR.cmdProcCall) : " + dataSetTCR.Tables[0].Rows[0]["ISAPPROVED"].ToString());
                        //            OracleCommand cmdProcCall = new OracleCommand();
                        //            cmdProcCall.Connection = conn;
                        //            cmdProcCall.CommandType = CommandType.StoredProcedure;
                        //            cmdProcCall.CommandText = "CSNET_LG_AMC_SMS_PROC('" + GroupID + "')";
                        //            //cmdProcCall.Parameters.AddWithValue("GroupID", OracleType.VarChar).Value = GroupID;
                        //            int result = cmdProcCall.ExecuteNonQuery();
                        //            //File.AppendAllText(Server.MapPath("~/ErrorLogs/SubmitRecordsError_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError(ProcessTCR.cmdProcCall) : " + dataSetTCR.Tables[0].Rows[0]["ISAPPROVED"].ToString() + " result:" + result + " GroupId:" + GroupID);
                        //        }
                        //        catch (Exception ex)
                        //        {
                        //            File.AppendAllText(Server.MapPath("~/ErrorLogs/SubmitRecordsError_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError(ProcessTCR.cmdProcCall) : " + ex.Message.ToString());
                        //        }
                        //    }
                        //}
                        //HDFC PAYMENT GATEWAY


                        //   string opt = Convert.ToString(dataSetAMC.Tables[1].Rows[0]["OUTPUT"]);

                        if (resultSuccess)
                        {

                            if (Convert.ToString(dataSetAMC.Tables[0].Rows[0]["PaymentMode"]).ToUpper() == "DIGITAL")
                            {
                                string amount = Convert.ToString(dataSetAMC.Tables[0].Rows[0]["Amount"]);
                                amount = amount.Replace(",", "");
                                MODEL = MODEL.Replace(".", "_");
                                PRODUCT = PRODUCT.Replace(" ", "");
                                string smsstatus = "{ \"order_no\":\"" + GroupID + "\" }";
                                string PINE_PAYMENT = Convert.ToString(dataSetAMC.Tables[0].Rows[0]["PINE_PAYMENT_MODE"]);
                                string emailId = Convert.ToString(dataSetAMC.Tables[0].Rows[0]["EmailID"]);
                                string sendType = string.IsNullOrEmpty(emailId) ? "SMS" : "BOTH";
                                //,\"MERCHANT_PARAM1\":\"" + HLPNO + "\",\"MERCHANT_PARAM2\":\"" + PRODUCT + "\",\"MERCHANT_PARAM3\":\"" + MODEL + "\",\"MERCHANT_PARAM4\":\"" + SERIALNUMBER + "\"
                                string url = ConfigurationManager.AppSettings["CREATEPAYMENTURL"].ToString();
                                string data = "{ \"customer_name\":\"" + Convert.ToString(dataSetAMC.Tables[0].Rows[0]["CustomerName"]) + "\", \"bill_delivery_type\":\""+ sendType + "\",\"customer_mobile_no\":\"" + Convert.ToString(dataSetAMC.Tables[0].Rows[0]["MobileNumber"]) + "\"," +
                                                 "\"customer_email_id\":\"" + Convert.ToString(dataSetAMC.Tables[0].Rows[0]["EmailID"]) + "\",\"customer_email_subject\":\"Order Payment Request\",\"invoice_description\":\"AMC/TCR\",\"currency\":\"INR\"," +
                                                 "\"valid_for\":\"2\",\"valid_type\":\"days\", \"amount\":\"" + amount + "\", \"sub_acc_id\":\" \",\"terms_and_conditions\":\"terms and conditions\"," +
                                                 "\"sms_content\":\"Pls call 022-2121212121topayyour LegalEntity_Namebill# Invoice_ID for Invoice_CurrencyInvoice_AmountorpayonlineatPay_Link.\"," +
                                                "\"order_no\":\"" + GroupID + "\",\"merchant_reference_no\":\"" + GroupID + "\",\"merchant_reference_no1\":\"" + HLPNO + "\",\"merchant_reference_no2\":\"" + PRODUCT + "\",\"merchant_reference_no3\":\"" + MODEL + "\",\"merchant_reference_no4\":\"" + userBranchName + "\" }";
                                // byte[] bytes = encoding.GetBytes(data);  HLPNO, PRODUCT, MODEL, SERIALNUMBER

                                File.AppendAllText(Server.MapPath("~/ErrorLogs/SubmitRecordsErrorAMC_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nPineLabRequestAMC HDFC Request : " + data);
                                //string Result = CommonMethod.CallPinelab(bytes, url);
                                Resultamc = CommonMethod.CallApihdfc(data, url, GroupID, PINE_PAYMENT);
                                // string smsresp = CommonMethod.CallApihdfcstatus(smsstatus, url);

                                Generate_Invoice output = new Generate_Invoice();
                                output = JsonConvert.DeserializeObject<Generate_Invoice>(Resultamc);
                                string suc = output.success;
                                if ((suc).ToLower() == "true")
                                {

                                    try
                                    {

                                        OracleCommand urlcommand = new OracleCommand();
                                        urlcommand.Parameters.AddWithValue("IN_GROUPID", OracleType.VarChar).Value = GroupID;
                                        urlcommand.Parameters.AddWithValue("p_amount", OracleType.VarChar).Value = Convert.ToDouble(dataSetAMC.Tables[0].Rows[0]["Amount"]);
                                        urlcommand.Parameters.AddWithValue("p_request_DATE", OracleType.DateTime).Value = DateTime.Now;
                                        urlcommand.Parameters.AddWithValue("p_userid", OracleType.VarChar).Value = LoginId.ToUpper();
                                        urlcommand.Parameters.AddWithValue("P_TYPE", OracleType.VarChar).Value = "AMC";
                                        urlcommand.Parameters.AddWithValue("p_pine_paymentmode", OracleType.VarChar).Value = Convert.ToString(dataSetAMC.Tables[0].Rows[0]["PINE_PAYMENT_MODE"]);
                                        urlcommand.Parameters.AddWithValue("P_bankresponse", OracleType.VarChar).Value = Resultamc;
                                        urlcommand.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                                        urlcommand.CommandText = "LGCA_HDFC_REQ_PAY_PROC";
                                        urlcommand.CommandType = CommandType.StoredProcedure;
                                        DataTable dtUrlReponse = new DataTable();
                                        dtUrlReponse = DataClass.GetDataTable(urlcommand, ConnectionString);
                                        File.AppendAllText(Server.MapPath("~/ErrorLogs/SubmitRecordsError_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError(ProcessAMC.Response) HDFC Response: " + Resultamc);
                                    }
                                    catch (Exception ex)
                                    {
                                        File.AppendAllText(Server.MapPath("~/ErrorLogs/SubmitRecordsError_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError(ProcessTCR.Exception) : " + ex.Message.ToString() + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                                    }
                                }


                                //SuccessMessageXML(Resultamc, true);
                                //return true;

                            }
                            else if (Convert.ToString(dataSetAMC.Tables[0].Rows[0]["PaymentMode"]).ToUpper() == Convert.ToString("QR Code").ToUpper())
                            {
                                string url = ConfigurationManager.AppSettings["CREATEPAYMENTURL"].ToString();
                                string amount = Convert.ToString(dataSetAMC.Tables[0].Rows[0]["Amount"]);
                                amount = amount.Replace(",", "");
                                MODEL = MODEL.Replace(".", "_");
                                //File.AppendAllText(Server.MapPath("~/ErrorLogs/SubmitRecordsErrorAMC_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nPineLabRequestAMC : " + data);
                                //string Result = CommonMethod.CallPinelab(bytes, url);
                                Resultamc = CommonMethod.CallApihdfcqrcode(amount, GroupID, HLPNO, PRODUCT, MODEL, userBranchName, GroupID);
                                Generate_Invoice output = new Generate_Invoice();
                                // if (suc == "true")
                                //{
                                try
                                {

                                    OracleCommand urlcommand = new OracleCommand();
                                    urlcommand.Parameters.AddWithValue("IN_GROUPID", OracleType.VarChar).Value = GroupID;
                                    urlcommand.Parameters.AddWithValue("p_amount", OracleType.VarChar).Value = Convert.ToDouble(dataSetAMC.Tables[0].Rows[0]["Amount"]);
                                    urlcommand.Parameters.AddWithValue("p_request_DATE", OracleType.DateTime).Value = DateTime.Now;
                                    urlcommand.Parameters.AddWithValue("p_userid", OracleType.VarChar).Value = LoginId.ToUpper();
                                    urlcommand.Parameters.AddWithValue("P_TYPE", OracleType.VarChar).Value = "AMC";
                                    urlcommand.Parameters.AddWithValue("p_pine_paymentmode", OracleType.VarChar).Value = Convert.ToString(dataSetAMC.Tables[0].Rows[0]["PINE_PAYMENT_MODE"]);
                                    urlcommand.Parameters.AddWithValue("P_bankresponse", OracleType.VarChar).Value = Resultamc;
                                    urlcommand.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                                    urlcommand.CommandText = "LGCA_HDFC_REQ_PAY_PROC";
                                    urlcommand.CommandType = CommandType.StoredProcedure;
                                    DataTable dtUrlReponse = new DataTable();
                                    dtUrlReponse = DataClass.GetDataTable(urlcommand, ConnectionString);
                                    //File.AppendAllText(Server.MapPath("~/ErrorLogs/SubmitRecordsError_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError(ProcessTCR.cmdProcCall) : " + dtUrlReponse.Rows[0]["ERRORCODE"].ToString() + "/n" + dtUrlReponse.Rows[0]["ERRORMESSAGE"].ToString());
                                }
                                catch (Exception ex)
                                {
                                    File.AppendAllText(Server.MapPath("~/ErrorLogs/SubmitRecordsError_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError(ProcessTCR.cmdProcCall) : " + ex.Message.ToString() + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                                }
                                // } 
                            }
                            else
                            {
                                try
                                {
                                    //File.AppendAllText(Server.MapPath("~/ErrorLogs/SubmitRecordsError_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError(ProcessTCR.cmdProcCall) : " + dataSetTCR.Tables[0].Rows[0]["ISAPPROVED"].ToString());
                                    OracleCommand cmdProcCall = new OracleCommand();
                                    cmdProcCall.Connection = conn;
                                    cmdProcCall.CommandType = CommandType.StoredProcedure;
                                    cmdProcCall.CommandText = "CSNET_LG_AMC_SMS_PROC('" + GroupID + "')";
                                    //cmdProcCall.Parameters.AddWithValue("GroupID", OracleType.VarChar).Value = GroupID;
                                    int result = cmdProcCall.ExecuteNonQuery();
                                    //File.AppendAllText(Server.MapPath("~/ErrorLogs/SubmitRecordsError_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError(ProcessTCR.cmdProcCall) : " + dataSetTCR.Tables[0].Rows[0]["ISAPPROVED"].ToString() + " result:" + result + " GroupId:" + GroupID);
                                }
                                catch (Exception ex)
                                {
                                    File.AppendAllText(Server.MapPath("~/ErrorLogs/SubmitRecordsError_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError(ProcessTCR.cmdProcCall) : " + ex.Message.ToString());
                                }
                            }
                        }
                        //  resultSuccess = TriggerOperation(dataSetAMC, "AMCUPDATE");

                        if (resultSuccess)
                        {
                            try
                            {
                                string strHLPCodes = "''";
                                for (int i = 0; i < listHLPCode.Count; i++)
                                {
                                    strHLPCodes += "," + "'" + listHLPCode[i].ToString() + "'";
                                }

                                OracleCommand cmdUpdateHLPCodeStatus = new OracleCommand();

                                cmdUpdateHLPCodeStatus.CommandText = "UPDATE SVC_MASTER_SEQ_TB set FLAG='Y' where Final_Seq_No in (" + strHLPCodes + ")";

                                DataClass.ExecuteNonQuery(cmdUpdateHLPCodeStatus, conn);
                                if (Convert.ToString(dataSetAMC.Tables[0].Rows[0]["PaymentMode"]).ToUpper() == Convert.ToString("QR Code").ToUpper())
                                {
                                    SuccessMessageXML(Resultamc, GroupID, true);
                                    return true;
                                }
                                else if (Convert.ToString(dataSetAMC.Tables[0].Rows[0]["PaymentMode"]).ToUpper() == Convert.ToString("DIGITAL").ToUpper())
                                {
                                    SuccessMessageXML(Resultamc, GroupID, true);
                                    return true;
                                }
                            }
                            catch (Exception ex)
                            {
                                File.AppendAllText(Server.MapPath("~/Logs/SubmitRecordsError_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError(ProcessAMC.cmdUpdateHLPCodeStatus) : " + ex.Message.ToString());
                            }
                            //try
                            //{
                            //    OracleCommand cmdProcCall = new OracleCommand();
                            //    cmdProcCall.Connection = conn;
                            //    cmdProcCall.CommandType = CommandType.StoredProcedure;
                            //    cmdProcCall.CommandText = "CSNET_LG_AMC_SMS_PROC('" + GroupID + "')";
                            //    //cmdProcCall.Parameters.AddWithValue("GroupID", OracleType.VarChar).Value = GroupID;
                            //    cmdProcCall.ExecuteNonQuery();
                            //}
                            //catch (Exception ex)
                            //{
                            //    File.AppendAllText(Server.MapPath("~/Logs/SubmitRecordsError_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError(ProcessAMC.cmdProcCall) : " + ex.Message.ToString());
                            //}
                        }
                    }

                    //resultSuccess = TriggerOperation(dataSetAMC, "AMCUPDATE");
                }


                return resultSuccess;
            }
            catch (Exception ex)
            {
                File.AppendAllText(Server.MapPath("~/Logs/SubmitRecordsError_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError(ProcessAMC) : " + ex.Message.ToString() + "\r\nError(ProcessAMC) : " + ex.StackTrace.ToString());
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

        bool ProcessTCR(String XmlData)
        {
            try
            {
                bool resultSuccess = false;
                String TCRXMLData = "";

                String startElement = "<TCR>";
                String endElement = "</TCR>";

                int startElementIndex = XmlData.IndexOf(startElement) + startElement.Length;

                TCRXMLData = XmlData.Substring(startElementIndex, XmlData.Length - startElementIndex);
                int endElementIndex = TCRXMLData.IndexOf(endElement);

                if (endElementIndex < 0)
                    return false;

                TCRXMLData = TCRXMLData.Substring(0, endElementIndex);
                TCRXMLData = UnEscapeXmlReservedChar(TCRXMLData);

                if (TCRXMLData == "")
                    return false;
                XmlDocument doc = new XmlDocument();
                doc.Load(new StringReader(TCRXMLData));

                XmlElement root = doc.DocumentElement;

                if (root.Name.ToUpper() == "TCRUPDATES")
                {
                    XmlNodeList nodes = root.ChildNodes;

                    DataSet dataSetTCR = new DataSet();
                    dataSetTCR.ReadXml(new StringReader(TCRXMLData));

                    DataColumn Column = new DataColumn("GROUPID", typeof(String));
                    if (dataSetTCR.Tables.Count > 0)
                    {
                        dataSetTCR.Tables[0].Columns.Add(Column);

                        String GroupID = "";
                        for (int j = 0; j < dataSetTCR.Tables[0].Rows.Count; j++)
                        {
                            String TCRNo = dataSetTCR.Tables[0].Rows[j]["TCRNo"].ToString().Trim();
                            if (dataSetTCR.Tables[0].Rows[j]["ISAPPROVED"].ToString()=="P")
                            {
                                if (IsDiscountApprovalPending(LoginId, conn))
                                {
                                    ErrorMessageXML("You can not select a new discount, old approval has been pending for over 30 days. Please contact the LGC Manager.", PageResponce);
                                    return false;
                                }
                            }

                            if (IsTCRNoAlreadySubmitted(TCRNo, conn))
                            {
                                ErrorMessageXML("TCR Number's are already submitted.", PageResponce);
                                return false;
                            }

                            if (dataSetTCR.Tables[0].Rows[j]["BankName"].ToString().Contains("_ampper"))
                            {
                                string sBankName = dataSetTCR.Tables[0].Rows[j]["BankName"].ToString().Replace("_ampper", "&");
                                dataSetTCR.Tables[0].Rows[j]["BankName"] = sBankName;
                            }

                            GroupID = Guid.NewGuid().ToString();
                            dataSetTCR.Tables[0].Rows[j]["GROUPID"] = GroupID;
                        }
                        if (dataSetTCR.Tables.Count > 1)
                        {
                            DataColumn Columns = new DataColumn("GROUPID", typeof(String));
                            dataSetTCR.Tables[1].Columns.Add(Columns);

                            for (int k = 0; k < dataSetTCR.Tables[1].Rows.Count; k++)
                            {
                                dataSetTCR.Tables[1].Rows[k]["GROUPID"] = GroupID;
                            }
                        }

                        resultSuccess = TriggerOperation(dataSetTCR, "TCRUPDATE");
                        //PINE LAB
                        //if (resultSuccess && (Convert.ToString(dataSetTCR.Tables[0].Rows[0]["ISAPPROVED"]) == "FS"))
                        //{
                        //    if (Convert.ToString(dataSetTCR.Tables[0].Rows[0]["PaymentMode"]).ToUpper() == "DIGITAL")
                        //    {

                        //        //creating payment url
                        //        //string url = ConfigurationManager.AppSettings["CREATEPAYMENTURL"].ToString() + "&MERCHANT_ID=" + ConfigurationManager.AppSettings["MERCHANT_ID"].ToString() + "&MERCHANT_ACCESS_CODE=" + ConfigurationManager.AppSettings["MERCHANT_ACCESS_CODE"].ToString() + "&PRODUCT_CODE=" + "&AMOUNT=" + InputParam.TCRAMOUNT.ToString() + "&REFERENCE_NO=" + "EQWEWEE" + "&CUSTOMER_MOBILE_NO=" + dt.Rows[0]["CUSTOMER_MOBILE_NO"].ToString() + "&CUSTOMER_EMAIL_ID=" + dt.Rows[0]["CUSTOMER_EMAIL_ID"].ToString() + "&PRODUCT_DESCRIPTION=abc";
                        //        //File.AppendAllText(Server.MapPath("~/ErrorLogs/SubmitRecordsError_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError(ProcessTCR.cmdProcCall) : " + Convert.ToString(dataSetTCR.Tables[0].Rows[0]["PRODUCT"]));
                        //        string url = ConfigurationManager.AppSettings["CREATEPAYMENTURL"].ToString();
                        //        ASCIIEncoding encoding = new ASCIIEncoding();
                        //        string data = string.Format("MERCHANT_ID={0}&MERCHANT_ACCESS_CODE={1}&PRODUCT_CODE={2}&AMOUNT={3}&REFERENCE_NO={4}&CUSTOMER_MOBILE_NO={5}&CUSTOMER_EMAIL_ID={6}&PRODUCT_DESCRIPTION={7}&UDF_FIELD1={8}&UDF_FIELD2={9}&UDF_FIELD3={10}&UDF_FIELD4={11}&PAYMENT_MODE={12}", ConfigurationManager.AppSettings["MERCHANT_ID"].ToString(), ConfigurationManager.AppSettings["MERCHANT_ACCESS_CODE"].ToString(), string.Empty, Convert.ToInt64(Convert.ToDecimal(dataSetTCR.Tables[0].Rows[0]["Total"]) * 100), GroupID, Convert.ToString(dataSetTCR.Tables[0].Rows[0]["MobileNumber"]), Convert.ToString(dataSetTCR.Tables[0].Rows[0]["Emailid"]), string.Empty, Convert.ToString(dataSetTCR.Tables[0].Rows[0]["TCRNo"]), Convert.ToString(dataSetTCR.Tables[0].Rows[0]["PRODUCT"]), Convert.ToString(dataSetTCR.Tables[0].Rows[0]["MODEL"]), Convert.ToString(dataSetTCR.Tables[0].Rows[0]["SERIALNUMBER"]), "1,3,11");
                        //        byte[] bytes = encoding.GetBytes(data);
                        //        File.AppendAllText(Server.MapPath("~/ErrorLogs/SubmitRecordsErrorTCR_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nPineLabResponseTCR : " + data);
                        //        //string Result = CommonMethod.CallPinelab(bytes, url);
                        //        string Result = CommonMethod.CallApiPineLab(bytes, url);
                        //        PAYMENT_URL_RESPONSE output = new PAYMENT_URL_RESPONSE();
                        //        output = JsonConvert.DeserializeObject<PAYMENT_URL_RESPONSE>(Result);
                        //        //output =(PAYMENT_URL_RESPONSE) JsonConvert.DeserializeObject(Result);
                        //        File.AppendAllText(Server.MapPath("~/ErrorLogs/SubmitRecordsErrorTCR_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nPineLabResponseTCR : " + Result);
                        //        OracleCommand urlcommand = new OracleCommand();
                        //        urlcommand.Parameters.AddWithValue("IN_LOGINID", OracleType.VarChar).Value = LoginId.ToUpper();
                        //        urlcommand.Parameters.AddWithValue("IN_GROUPID", OracleType.VarChar).Value = GroupID;
                        //        urlcommand.Parameters.AddWithValue("IN_TAG_TYPE", OracleType.VarChar).Value = "TCR";
                        //        urlcommand.Parameters.AddWithValue("IN_RESPONSE_CODE", OracleType.VarChar).Value = output.RESPONSE_CODE;
                        //        urlcommand.Parameters.AddWithValue("IN_RESPONSE_MESSAGE", OracleType.VarChar).Value = output.RESPONSE_MESSAGE;
                        //        urlcommand.Parameters.AddWithValue("IN_PAYMENT_URL", OracleType.VarChar).Value = output.PAYMENT_URL;
                        //        urlcommand.Parameters.AddWithValue("IN_PAYMENT_LINK_ID", OracleType.Int32).Value = output.PAYMENT_LINK_ID;
                        //        urlcommand.Parameters.AddWithValue("IN_PAYMENT_MODE", OracleType.VarChar).Value = "1,3,11";
                        //        urlcommand.Parameters.AddWithValue("IN_AMOUNT", OracleType.Float).Value = Convert.ToString(dataSetTCR.Tables[0].Rows[0]["Total"]);
                        //        urlcommand.Parameters.AddWithValue("IN_REFERENCE_NO", OracleType.VarChar).Value = DBNull.Value;
                        //        urlcommand.Parameters.AddWithValue("IN_LG_TRAN_REF_NO", OracleType.VarChar).Value = GroupID;
                        //        urlcommand.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                        //        urlcommand.CommandText = "INSERT_PAYMENTURL_RESPONSE";
                        //        urlcommand.CommandType = CommandType.StoredProcedure;
                        //        DataTable dtUrlReponse = new DataTable();
                        //        dtUrlReponse = DataClass.GetDataTable(urlcommand, ConnectionString);

                        //    }
                        //    else
                        //    {
                        //        try
                        //        {
                        //            //File.AppendAllText(Server.MapPath("~/ErrorLogs/SubmitRecordsError_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError(ProcessTCR.cmdProcCall) : " + dataSetTCR.Tables[0].Rows[0]["ISAPPROVED"].ToString());
                        //            OracleCommand cmdProcCall = new OracleCommand();
                        //            cmdProcCall.Connection = conn;
                        //            cmdProcCall.CommandType = CommandType.StoredProcedure;
                        //            cmdProcCall.CommandText = "CSNET_LG_TCR_SMS_PROC('" + GroupID + "')";
                        //            //cmdProcCall.Parameters.AddWithValue("GroupID", OracleType.VarChar).Value = GroupID;
                        //            int result = cmdProcCall.ExecuteNonQuery();
                        //            //File.AppendAllText(Server.MapPath("~/ErrorLogs/SubmitRecordsError_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError(ProcessTCR.cmdProcCall) : " + dataSetTCR.Tables[0].Rows[0]["ISAPPROVED"].ToString() + " result:" + result + " GroupId:" + GroupID);
                        //        }
                        //        catch (Exception ex)
                        //        {
                        //            File.AppendAllText(Server.MapPath("~/ErrorLogs/SubmitRecordsError_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError(ProcessTCR.cmdProcCall) : " + ex.Message.ToString());
                        //        }
                        //    }
                        //}
                        //HDFC 
                        if (resultSuccess && ((Convert.ToString(dataSetTCR.Tables[0].Rows[0]["ISAPPROVED"]) == "FS") || (Convert.ToString(dataSetTCR.Tables[0].Rows[0]["ISAPPROVED"]) == "P")))
                        {
                            if (Convert.ToString(dataSetTCR.Tables[0].Rows[0]["PaymentMode"]).ToUpper() == "DIGITAL")
                            {
                                string amount = Convert.ToString(dataSetTCR.Tables[0].Rows[0]["Total"]);
                                amount = amount.Replace(",", "");
                                string PRODUCT = Convert.ToString(dataSetTCR.Tables[0].Rows[0]["PRODUCT"]);
                                // PRODUCT = PRODUCT.Replace(".", "-");
                                string tcrno = Convert.ToString(dataSetTCR.Tables[0].Rows[0]["TCRNo"]);
                                tcrno = tcrno.Replace("/", "-");
                                string MODEL = Convert.ToString(dataSetTCR.Tables[0].Rows[0]["MODEL"]);
                                MODEL = MODEL.Replace(".", "-");
                                PRODUCT = PRODUCT.Replace(" ", "");
                                string emailId = Convert.ToString(dataSetTCR.Tables[0].Rows[0]["Emailid"]);
                                string sendType = string.IsNullOrEmpty(emailId) ? "SMS" : "BOTH";
                                //,\"MERCHANT_PARAM1\":\"" + HLPNO + "\",\"MERCHANT_PARAM2\":\"" + PRODUCT + "\",\"MERCHANT_PARAM3\":\"" + MODEL + "\",\"MERCHANT_PARAM4\":\"" + SERIALNUMBER + "\"
                                string url = ConfigurationManager.AppSettings["CREATEPAYMENTURL"].ToString();
                                string data = "{ \"customer_name\":\"" + Convert.ToString(dataSetTCR.Tables[0].Rows[0]["CustomerName"]) + "\", \"bill_delivery_type\":\"" + sendType + "\",\"customer_mobile_no\":\"" + Convert.ToString(dataSetTCR.Tables[0].Rows[0]["MobileNumber"]) + "\"," +
                                                 "\"customer_email_id\":\"" + Convert.ToString(dataSetTCR.Tables[0].Rows[0]["Emailid"]) + "\",\"customer_email_subject\":\"Order Payment Request\",\"invoice_description\":\"AMC/TCR\",\"currency\":\"INR\"," +
                                                 "\"valid_for\":\"2\",\"valid_type\":\"days\", \"amount\":\"" + amount + "\", \"sub_acc_id\":\" \",\"terms_and_conditions\":\"terms and conditions\"," +
                                                "\"sms_content\":\"Pls call 022-2121212121topayyour LegalEntity_Namebill# Invoice_ID for Invoice_CurrencyInvoice_AmountorpayonlineatPay_Link.\"," +
                                                 "\"order_no\":\"" + GroupID + "\",\"merchant_reference_no\":\"" + GroupID + "\",\"merchant_reference_no1\":\"" + tcrno + "\",\"merchant_reference_no2\":\"" + PRODUCT + "\",\"merchant_reference_no3\":\"" + MODEL + "\",\"merchant_reference_no4\":\"" + userBranchName + "\" }";
                                // byte[] bytes = encoding.GetBytes(data);   "\"order_no\":\"" + GroupID + "\",\"merchant_reference_no\":\"" + GroupID + "\",\"merchant_reference_no1\":\"1\",\"merchant_reference_no2\":\"2\",\"merchant_reference_no3\":\"3\" }"; " + tcrno + " " + modelno + "

                                // File.AppendAllText(Server.MapPath("~/ErrorLogs/SubmitRecordsErrorAMC_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nPineLabRequestAMC : " + data);
                                //string Result = CommonMethod.CallPinelab(bytes, url);
                                string Result = CommonMethod.CallApihdfc(data, url, GroupID, "1,3,11");
                                Generate_Invoice output = new Generate_Invoice();
                                output = JsonConvert.DeserializeObject<Generate_Invoice>(Result);
                                string suc = output.success;
                                if ((suc).ToLower() == "true")
                                {

                                    try
                                    {

                                        OracleCommand urlcommand = new OracleCommand();
                                        urlcommand.Parameters.AddWithValue("IN_GROUPID", OracleType.VarChar).Value = GroupID;
                                        urlcommand.Parameters.AddWithValue("p_amount", OracleType.VarChar).Value = Convert.ToString(dataSetTCR.Tables[0].Rows[0]["Total"]);
                                        urlcommand.Parameters.AddWithValue("p_request_DATE", OracleType.DateTime).Value = DateTime.Now;
                                        urlcommand.Parameters.AddWithValue("p_userid", OracleType.VarChar).Value = LoginId.ToUpper();
                                        urlcommand.Parameters.AddWithValue("P_TYPE", OracleType.VarChar).Value = "TCR";
                                        urlcommand.Parameters.AddWithValue("p_pine_paymentmode", OracleType.VarChar).Value = "1,3,11";
                                        urlcommand.Parameters.AddWithValue("P_bankresponse", OracleType.VarChar).Value = Result;
                                        urlcommand.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                                        urlcommand.CommandText = "LGCA_HDFC_REQ_PAY_PROC";
                                        urlcommand.CommandType = CommandType.StoredProcedure;
                                        DataTable dtUrlReponse = new DataTable();
                                        dtUrlReponse = DataClass.GetDataTable(urlcommand, ConnectionString);
                                        //File.AppendAllText(Server.MapPath("~/ErrorLogs/SubmitRecordsError_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError(ProcessTCR.cmdProcCall) : " + dtUrlReponse.Rows[0]["ERRORCODE"].ToString() + "/n" + dtUrlReponse.Rows[0]["ERRORMESSAGE"].ToString());
                                    }
                                    catch (Exception ex)
                                    {
                                        File.AppendAllText(Server.MapPath("~/ErrorLogs/SubmitRecordsError_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError(ProcessTCR.cmdProcCall) : " + ex.Message.ToString() + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                                    }
                                }

                                SuccessMessageXML(Result, GroupID, true);
                                return true;


                            }
                            else if (Convert.ToString(dataSetTCR.Tables[0].Rows[0]["PaymentMode"]).ToUpper() == Convert.ToString("QR Code").ToUpper())
                            {
                                string url = ConfigurationManager.AppSettings["CREATEPAYMENTURL"].ToString();
                                string amount = Convert.ToString(dataSetTCR.Tables[0].Rows[0]["Total"]);
                                amount = amount.Replace(",", "");
                                string PRODUCT = Convert.ToString(dataSetTCR.Tables[0].Rows[0]["PRODUCT"]);
                                //PRODUCT = PRODUCT.Replace(".", "-");
                                string tcrno = Convert.ToString(dataSetTCR.Tables[0].Rows[0]["TCRNo"]);
                                tcrno = tcrno.Replace("/", "-");
                                string MODEL = Convert.ToString(dataSetTCR.Tables[0].Rows[0]["MODEL"]);
                                MODEL = MODEL.Replace(".", "-");
                                //File.AppendAllText(Server.MapPath("~/ErrorLogs/SubmitRecordsErrorAMC_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nPineLabRequestAMC : " + data);
                                //string Result = CommonMethod.CallPinelab(bytes, url);
                                string Result = CommonMethod.CallApihdfcqrcode(amount, GroupID, tcrno, PRODUCT, MODEL, userBranchName, GroupID);
                                Generate_Invoice output = new Generate_Invoice();
                                // if (suc == "true")
                                //{
                                try
                                {

                                    OracleCommand urlcommand = new OracleCommand();
                                    urlcommand.Parameters.AddWithValue("IN_GROUPID", OracleType.VarChar).Value = GroupID;
                                    urlcommand.Parameters.AddWithValue("p_amount", OracleType.VarChar).Value = amount;
                                    urlcommand.Parameters.AddWithValue("p_request_DATE", OracleType.DateTime).Value = DateTime.Now;
                                    urlcommand.Parameters.AddWithValue("p_userid", OracleType.VarChar).Value = LoginId.ToUpper();
                                    urlcommand.Parameters.AddWithValue("P_TYPE", OracleType.VarChar).Value = "TCR";
                                    urlcommand.Parameters.AddWithValue("p_pine_paymentmode", OracleType.VarChar).Value = "1,3,12";
                                    urlcommand.Parameters.AddWithValue("P_bankresponse", OracleType.VarChar).Value = Result;
                                    urlcommand.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                                    urlcommand.CommandText = "LGCA_HDFC_REQ_PAY_PROC";
                                    urlcommand.CommandType = CommandType.StoredProcedure;
                                    DataTable dtUrlReponse = new DataTable();
                                    dtUrlReponse = DataClass.GetDataTable(urlcommand, ConnectionString);
                                    // File.AppendAllText(Server.MapPath("~/ErrorLogs/SubmitRecordsError_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError(ProcessTCR.cmdProcCall) : " + dtUrlReponse.Rows[0]["ERRORCODE"].ToString() + "/n" + dtUrlReponse.Rows[0]["ERRORMESSAGE"].ToString());
                                }
                                catch (Exception ex)
                                {
                                    File.AppendAllText(Server.MapPath("~/ErrorLogs/SubmitRecordsError_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError(ProcessTCR.cmdProcCall) : " + ex.Message.ToString() + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                                }
                                // }

                                SuccessMessageXML(Result, GroupID, true);
                                return true;


                            }
                            else
                            {
                                try
                                {
                                    //File.AppendAllText(Server.MapPath("~/ErrorLogs/SubmitRecordsError_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError(ProcessTCR.cmdProcCall) : " + dataSetTCR.Tables[0].Rows[0]["ISAPPROVED"].ToString());
                                    OracleCommand cmdProcCall = new OracleCommand();
                                    cmdProcCall.Connection = conn;
                                    cmdProcCall.CommandType = CommandType.StoredProcedure;
                                    cmdProcCall.CommandText = "CSNET_LG_TCR_SMS_PROC('" + GroupID + "')";
                                    //cmdProcCall.Parameters.AddWithValue("GroupID", OracleType.VarChar).Value = GroupID;
                                    int result = cmdProcCall.ExecuteNonQuery();
                                    //File.AppendAllText(Server.MapPath("~/ErrorLogs/SubmitRecordsError_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError(ProcessTCR.cmdProcCall) : " + dataSetTCR.Tables[0].Rows[0]["ISAPPROVED"].ToString() + " result:" + result + " GroupId:" + GroupID);
                                }
                                catch (Exception ex)
                                {
                                    File.AppendAllText(Server.MapPath("~/ErrorLogs/SubmitRecordsError_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError(ProcessTCR.cmdProcCall) : " + ex.Message.ToString());
                                }
                            }
                        }
                                

                        //File.AppendAllText(Server.MapPath("~/ErrorLogs/SubmitRecordsError_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError(ProcessTCR.cmdProcCall) : " + dataSetTCR.Tables[0].Rows[0]["ISAPPROVED"].ToString());

                        // as discussion with Sriniwas, When No Discount then IsApproval will be 'FS', then sms has been sent change on 21 dec 2018.
                        //if (Convert.ToString(dataSetTCR.Tables[0].Rows[0]["ISAPPROVED"])=="FS")
                        //{
                        //    try
                        //    {
                        //        File.AppendAllText(Server.MapPath("~/ErrorLogs/SubmitRecordsError_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError(ProcessTCR.cmdProcCall) : " + dataSetTCR.Tables[0].Rows[0]["ISAPPROVED"].ToString());
                        //        OracleCommand cmdProcCall = new OracleCommand();
                        //        cmdProcCall.Connection = conn;
                        //        cmdProcCall.CommandType = CommandType.StoredProcedure;
                        //        cmdProcCall.CommandText = "CSNET_LG_TCR_SMS_PROC('" + GroupID + "')";
                        //        //cmdProcCall.Parameters.AddWithValue("GroupID", OracleType.VarChar).Value = GroupID;
                        //        int result=cmdProcCall.ExecuteNonQuery();
                        //        File.AppendAllText(Server.MapPath("~/ErrorLogs/SubmitRecordsError_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError(ProcessTCR.cmdProcCall) : " + dataSetTCR.Tables[0].Rows[0]["ISAPPROVED"].ToString() + " result:" + result + " GroupId:" + GroupID);
                        //    }
                        //    catch (Exception ex)
                        //    {
                        //        File.AppendAllText(Server.MapPath("~/ErrorLogs/SubmitRecordsError_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError(ProcessTCR.cmdProcCall) : " + ex.Message.ToString());
                        //    }
                        //}
                    }
                }
                return resultSuccess;
            }
            catch (Exception ex)
            {
                File.AppendAllText(Server.MapPath("~/ErrorLogs/SubmitRecordsError_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError(ProcessTCR) : " + ex.Message.ToString());
                if (PageResponce)
                {
                    ErrorMessageXML("Input value is invalid.", PageResponce);
                }
                else
                {
                    ErrorMessageXML("Input value is invalid.", PageResponce);//ex.Message.ToString()
                }
                return false;
            }
        }

        bool TriggerOperation(DataSet dataSet, String Operation)
        {
            bool result = false;
            if (dataSet.Tables.Count > 0)
            {
                if (Operation == "AMCUPDATE")
                {
                    if (imageData == null || imageData.Length <= 0)
                    {
                        ErrorMessageXML("Parameter \"CustomerSignature\" missing.", PageResponce);
                        return false;
                    }

                    foreach (DataRow row in dataSet.Tables[0].Rows)
                    {

                        result = InsertRecords(conn, row, "LG_AMC");
                    }
                    if (result == true)
                    {
                        if (dataSet.Tables.Count > 1)
                        {
                            foreach (DataRow rows in dataSet.Tables[1].Rows)
                            {
                                DateTime InsertDate = new DateTime();

                                string TimeString = rows["Date_of_Purchase"].ToString().Trim();
                                try
                                {
                                    InsertDate = Convert.ToDateTime(TimeString);
                                }
                                catch
                                { throw new Exception(); }
                                ;

                                TimeString = "";
                                TimeString = rows["AMC_Start_Date"].ToString().Trim();
                                try
                                {
                                    InsertDate = Convert.ToDateTime(TimeString);
                                }
                                catch
                                { throw new Exception(); }
                                ;

                                TimeString = "";
                                TimeString = rows["AMC_End_Date"].ToString().Trim();
                                try
                                {
                                    InsertDate = Convert.ToDateTime(TimeString);
                                }
                                catch
                                { throw new Exception(); }
                                ;


                                InsertRecords(conn, rows, "LG_AMC_DETAIL");

                            }
                        }
                    }
                }
                else if (Operation == "TCRUPDATE")
                {
                    foreach (DataRow row in dataSet.Tables[0].Rows)
                    {
                        //TCR_No = row["TCRNo"].ToString();
                        result = InsertRecords(conn, row, "LG_TCR");
                    }

                    if (result == true)
                    {
                        if (dataSet.Tables.Count > 1)
                        {
                            foreach (DataRow rows in dataSet.Tables[1].Rows)
                            {
                                result = InsertRecords(conn, rows, "LG_TCR_DETAIL");
                            }
                        }
                    }


                }

                if (TokenValue != null && TokenValue.Trim() != "")
                {
                    OracleCommand CommandToken = new OracleCommand();
                    CommandToken = InsertTokenCommand(TokenValue);

                    CommandToken.Connection = conn;
                    CommandToken.ExecuteNonQuery();
                }
            }
            return result;
        }

        bool InsertRecords(OracleConnection Connection, DataRow Row, String TableName)
        {
            int result = 0;
            try
            {
                OracleCommand command = new OracleCommand();
                command = GenerateInsertCommand(Row, TableName, command);

                command.Connection = Connection;
                result = command.ExecuteNonQuery();

                if ((TableName == "LG_AMC") || (TableName == "LG_AMC_DETAIL"))
                {
                    SuccessMessageXML("AMC data submitted successfully.", "", PageResponce);
                }
                else if ((TableName == "LG_TCR") || (TableName == "LG_TCR_DETAIL"))
                {
                    try
                    {
                        if (TableName == "LG_TCR")
                        {
                            string TCRNo = Row["TCRNo"].ToString();
                            OracleCommand CommandTCRNoStatus = new OracleCommand();
                            CommandTCRNoStatus = InsertTCRNoCommand(TCRNo);

                            CommandTCRNoStatus.Connection = Connection;
                            CommandTCRNoStatus.ExecuteNonQuery();
                        }
                    }
                    catch (Exception ex)
                    {
                        File.AppendAllText(Server.MapPath("~/Logs/LG_TCRERROR(LG_TCR)_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError : " + ex.Message.ToString());

                    }
                    finally
                    {
                        //    Connection.Close(); 
                    }

                    SuccessMessageXML("TCR data submitted successfully.", "", PageResponce);
                }

            }
            catch (Exception ex)
            {
                File.AppendAllText(Server.MapPath("~/Logs/SubmitRecordsError(InsertRecords)_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError : " + ex.Message.ToString() + "Table Name" + TableName);
                //ErrorMessageXML(ex.Message.ToString(), PageResponce);
                ErrorMessageXML("Process failed, Please contact to administrator.", PageResponce);
                if (TableName == "LG_AMC_DETAIL")
                {
                    //First delete from LG_AMC then any entry from LG_AMC_DETAIL
                    OracleCommand cmdDeleteLGAMC = new OracleCommand();
                    cmdDeleteLGAMC.CommandText = "DELETE LG_AMC where GROUPID in (" + Row["GROUPID"] + ")";
                    DataClass.ExecuteNonQuery(cmdDeleteLGAMC, conn);

                    OracleCommand cmdDeleteLGAMCDetail = new OracleCommand();
                    cmdDeleteLGAMCDetail.CommandText = "DELETE LG_AMC_DETAIL where GROUPID in (" + Row["GROUPID"] + ")";
                    DataClass.ExecuteNonQuery(cmdDeleteLGAMCDetail, conn);
                }

                try
                {
                    //File.AppendAllText(Server.MapPath("~/XMLFiles/SubmitRecordsError(InsertRecords)_" + FormatDate(CurrentDate) + "_" + CurrentDate.Hour + "_" + CurrentDate.Minute + "_" + CurrentDate.Second + ".txt"), "\r\nError : " + ex.Message.ToString() + "\nRecord : " + Request.QueryString.ToString());
                }
                catch { }

                return false;
            }
            finally
            {
                //    Connection.Close(); 
            }
            return result > 0 ? true : false;
        }

        OracleCommand GenerateInsertCommand(DataRow Row, String TableName, OracleCommand Command)
        {
            try
            {
                StringBuilder sbInsertCommand = new StringBuilder();
                sbInsertCommand.Append("INSERT INTO " + TableName + " ");

                string FieldList = "";
                string ParameterList = "";

                DataTable table = Row.Table;
                DataColumnCollection dataColumns = table.Columns;

                if (TableName.ToUpper().ToString() == "LG_AMC" || TableName.ToUpper().ToString() == "LG_AMC_DETAIL")
                {
                    foreach (DataColumn column in dataColumns)
                    {
                        if (Row[column.ColumnName] == null || Row[column.ColumnName].ToString() == "")
                            continue;
                        if (column.ColumnName.Trim() == "AMCUpdates_Id")
                            continue;
                        FieldList += "::" + column.ColumnName + "::,";
                        ParameterList += ":" + column.ColumnName + ",";

                        if (column.ColumnName.ToUpper() == "PHONERESI" || column.ColumnName.ToUpper() == "MOBILENUMBER" || column.ColumnName.ToUpper() == "EMAILID")
                        {
                            Command.Parameters.AddWithValue(":" + column.ColumnName, column.DataType).Value = ServiceMethod.ServiceLGTCRDetail.EncryptDecrypt(Row[column.ColumnName].ToString().Trim(), "ENC");
                        }
                        else
                        {
                            Command.Parameters.AddWithValue(":" + column.ColumnName, column.DataType).Value = Row[column.ColumnName].ToString().Trim();
                        }

                    }
                }
                else if (TableName.ToUpper().ToString() == "LG_TCR" || TableName.ToUpper().ToString() == "LG_TCR_DETAIL")
                {
                    foreach (DataColumn column in dataColumns)
                    {
                        if (Row[column.ColumnName] == null || Row[column.ColumnName].ToString() == "")
                            continue;
                        if (column.ColumnName.Trim() == "TCRUpdates_Id")
                            continue;
                        FieldList += column.ColumnName + ",";
                        ParameterList += ":" + column.ColumnName + ",";

                        if (column.ColumnName.ToUpper() == "PHONERESI" || column.ColumnName.ToUpper() == "MOBILENUMBER" || column.ColumnName.ToUpper() == "EMAILID")
                        {
                            Command.Parameters.AddWithValue(":" + column.ColumnName, column.DataType).Value = ServiceMethod.ServiceLGTCRDetail.EncryptDecrypt(Row[column.ColumnName].ToString().Trim(), "ENC");
                        }
                        else
                        {
                            Command.Parameters.AddWithValue(":" + column.ColumnName, column.DataType).Value = Row[column.ColumnName].ToString().Trim();
                        }

                    }
                }
                else
                {
                    foreach (DataColumn column in dataColumns)
                    {
                        if (Row[column.ColumnName] == null || Row[column.ColumnName].ToString() == "")
                            continue;

                        FieldList += column.ColumnName + ",";
                        ParameterList += ":" + column.ColumnName + ",";

                        Command.Parameters.AddWithValue(":" + column.ColumnName, column.DataType).Value = Row[column.ColumnName].ToString().Trim();
                    }
                }

                FieldList = FieldList.Substring(0, FieldList.Length - 1);
                ParameterList = ParameterList.Substring(0, ParameterList.Length - 1);

                FieldList = SetInsertParameterList(TableName, FieldList, ref ParameterList, ref Command);

                sbInsertCommand.Append(" ( " + FieldList + " ) VALUES ( " + ParameterList + " ) ");
                Command.CommandText = sbInsertCommand.ToString();
                // File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/AMCTCRQUERY_" + LoginId.ToUpper() + "_" + DateTime.Now.Day.ToString() + "" + DateTime.Now.Month.ToString() + "" + DateTime.Now.Year.ToString() + ".txt"), "\nQuery:-\n" + sbInsertCommand.ToString());
                return Command;
            }
            catch (Exception ex)
            {
                File.AppendAllText(Server.MapPath("~/Logs/GenerateInsertError(GenerateInsertCommand)_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError : " + ex.Message.ToString());
                return null;
            }
            finally
            {
                //    Connection.Close(); 
            }
        }

        String SetInsertParameterList(String TableName, String FieldList, ref String ParameterList, ref OracleCommand Command)
        {
            try
            {
                if (TableName == "LG_AMC")
                {
                    DateTime InsertDate = new DateTime();

                    Command.Parameters.AddWithValue(":LOGINID", OracleType.VarChar).Value = LoginId.ToUpper();
                    Command.Parameters.Add(":RECORDCREATIONTIME", OracleType.DateTime).Value = DateTime.UtcNow.AddMinutes(TimeZoneMinutes);

                    foreach (OracleParameter Parameter in Command.Parameters)
                    {
                        if (Parameter.ParameterName.ToUpper() == ":AMOUNT")
                        {
                            Parameter.OracleType = OracleType.Double;
                            Parameter.Value = Convert.ToDouble(Parameter.Value.ToString());
                        }
                        else if (Parameter.ParameterName.ToUpper() == ":CARDNO")
                        {
                            Parameter.OracleType = OracleType.Number;
                            Parameter.Value = Convert.ToInt32(Parameter.Value.ToString());
                        }
                    }

                    if (imageData != null && imageData.Length > 0)
                    {
                        Command.Parameters.Add(":IMAGE", OracleType.Blob).Value = imageData;

                        FieldList = FieldList.ToUpper();
                        ParameterList += ", :LOGINID" + ", :RECORDCREATIONTIME" + ",:IMAGE";
                        FieldList += ", LOGINID" + ", RECORDCREATIONTIME" + ",IMAGE";
                    }
                    else
                    {
                        FieldList = FieldList.ToUpper();
                        ParameterList += ", :LOGINID" + ",:RECORDCREATIONTIME" + "";
                        FieldList += ", LOGINID" + ",RECORDCREATIONTIME" + "";
                    }

                    return FieldList.Replace("IMAGE", "CUSTOMERSIGNATURE").Replace("::", "");
                }
                if (TableName == "LG_AMC_DETAIL")
                {
                    foreach (OracleParameter Parameter in Command.Parameters)
                    {
                        if (Parameter.ParameterName.ToUpper() == ":DATE_OF_PURCHASE")
                        {
                            Parameter.OracleType = OracleType.DateTime;

                            string TimeString = Parameter.Value.ToString();
                            try
                            {
                                DateTime InsertDate = Convert.ToDateTime(TimeString);
                            }
                            catch
                            { throw new Exception(); }
                            ;
                        }
                        else if (Parameter.ParameterName.ToUpper() == ":AMC_START_DATE")
                        {
                            Parameter.OracleType = OracleType.DateTime;

                            string TimeString = Parameter.Value.ToString();
                            try
                            {
                                DateTime InsertDate = Convert.ToDateTime(TimeString);
                            }
                            catch
                            { throw new Exception(); }
                            ;
                        }
                        else if (Parameter.ParameterName.ToUpper() == ":AMC_END_DATE")
                        {
                            Parameter.OracleType = OracleType.DateTime;

                            string TimeString = Parameter.Value.ToString();
                            try
                            {
                                DateTime InsertDate = Convert.ToDateTime(TimeString);
                            }
                            catch
                            { throw new Exception(); }
                            ;
                        }
                        if (Parameter.ParameterName.ToUpper() == ":AMC_PRICE")
                        {
                            Parameter.OracleType = OracleType.Double;
                            Parameter.Value = Convert.ToDouble(Parameter.Value.ToString());
                        }
                        if (Parameter.ParameterName.ToUpper() == ":TAX_RATE")
                        {
                            Parameter.OracleType = OracleType.Double;
                            Parameter.Value = Convert.ToDouble(Parameter.Value.ToString());
                        }
                        if (Parameter.ParameterName.ToUpper() == ":TAX_PRICE")
                        {
                            Parameter.OracleType = OracleType.Double;
                            Parameter.Value = Convert.ToDouble(Parameter.Value.ToString());
                        }
                        if (Parameter.ParameterName.ToUpper() == ":SUB_TOTAL")
                        {
                            Parameter.OracleType = OracleType.Double;
                            Parameter.Value = Convert.ToDouble(Parameter.Value.ToString());
                        }
                        if (Parameter.ParameterName.ToUpper() == ":DISCOUNT_RATE")
                        {
                            Parameter.OracleType = OracleType.Double;
                            Parameter.Value = Convert.ToDouble(Parameter.Value.ToString());
                        }
                        if (Parameter.ParameterName.ToUpper() == ":DISCOUNT_PRICE")
                        {
                            Parameter.OracleType = OracleType.Double;
                            Parameter.Value = Convert.ToDouble(Parameter.Value.ToString());
                        }
                        if (Parameter.ParameterName.ToUpper() == ":TOTAL")
                        {
                            Parameter.OracleType = OracleType.Double;
                            Parameter.Value = Convert.ToDouble(Parameter.Value.ToString());
                        }
                        if (Parameter.ParameterName.ToUpper() == ":SURCHARGE_RATE")
                        {
                            Parameter.OracleType = OracleType.Double;
                            Parameter.Value = Convert.ToDouble(Parameter.Value.ToString());
                        }
                        if (Parameter.ParameterName.ToUpper() == ":SURCHARGE_PRICE")
                        {
                            Parameter.OracleType = OracleType.Double;
                            Parameter.Value = Convert.ToDouble(Parameter.Value.ToString());
                        }
                        if (Parameter.ParameterName.ToUpper() == ":AMOUNT")
                        {
                            Parameter.OracleType = OracleType.Double;
                            Parameter.Value = Convert.ToDouble(Parameter.Value.ToString());
                        }
                    }
                    return FieldList.Replace("::", "").Replace("HLP_No", "HLPNo").Replace("SERIAL_NUMBER", "SERIALNUMBER").
                        Replace("DATE_OF_PURCHASE", "DATEOFPURCHASE").Replace("HLP_PLAN_CODE", "HLPPLANCODE").
                        Replace("AMC_START_DATE", "AMCSTARTDATE").Replace("AMC_END_DATE", "AMCENDDATE").Replace("AMC_PRICE", "AMCPRICE").
                        Replace("TAX_RATE", "TAXRATE").Replace("TAX_PRICE", "TAXPRICE").Replace("SUB_TOTAL", "SUBTOTAL").
                        Replace("DISCOUNT_RATE", "DISCOUNTRATE").Replace("DISCOUNT_PRICE", "DISCOUNTPRICE").
                        Replace("AMC_DISCOUNT_REASON", "DISCOUNTREASON").Replace("AMC_DISCOUNT_REMARKS", "DISCOUNTREMARKS").
                        Replace("SURCHARGE_RATE", "SURCHARGERATE").Replace("SURCHARGE_PRICE", "SURCHARGEPRICE").
                        Replace("AMC_PLAN", "AMCPLAN");
                }
                else if (TableName == "LG_TCR")
                {
                    Command.Parameters.AddWithValue(":LOGINID", OracleType.VarChar).Value = LoginId.ToUpper();
                    Command.Parameters.Add(":RECORDCREATIONTIME", OracleType.DateTime).Value = DateTime.UtcNow.AddMinutes(TimeZoneMinutes);

                    foreach (OracleParameter Parameter in Command.Parameters)
                    {
                        if (Parameter.ParameterName.ToUpper() == ":VATCST")
                        {
                            Parameter.OracleType = OracleType.Double;
                            Parameter.Value = Convert.ToDouble(Parameter.Value.ToString());
                        }
                        else if (Parameter.ParameterName.ToUpper() == ":TRANSPORTATIONCHARGES")
                        {
                            Parameter.OracleType = OracleType.Double;
                            Parameter.Value = Convert.ToDouble(Parameter.Value.ToString());
                        }
                        else if (Parameter.ParameterName.ToUpper() == ":SERVICECHARGES")
                        {
                            Parameter.OracleType = OracleType.Double;
                            Parameter.Value = Convert.ToDouble(Parameter.Value.ToString());
                        }
                        else if (Parameter.ParameterName.ToUpper() == ":BSTAXPLUSCESS")
                        {
                            Parameter.OracleType = OracleType.Double;
                            Parameter.Value = Convert.ToDouble(Parameter.Value.ToString());
                        }
                        else if (Parameter.ParameterName.ToUpper() == ":TOTAL")
                        {
                            Parameter.OracleType = OracleType.Double;
                            Parameter.Value = Convert.ToDouble(Parameter.Value.ToString());
                        }
                        else if (Parameter.ParameterName.ToUpper() == ":CARDNO")
                        {
                            Parameter.OracleType = OracleType.Number;
                            Parameter.Value = Convert.ToInt32(Parameter.Value.ToString());
                        }
                    }

                    if (imageData != null && imageData.Length > 0)
                    {
                        Command.Parameters.Add(":IMAGE", OracleType.Blob).Value = imageData;

                        FieldList = FieldList.ToUpper();
                        ParameterList += ", :LOGINID" + ", :RECORDCREATIONTIME" + ",:IMAGE";
                        FieldList += ", LOGINID" + ", RECORDCREATIONTIME" + ",IMAGE";
                    }
                    else
                    {
                        FieldList = FieldList.ToUpper();
                        ParameterList += ", :LOGINID" + ",:RECORDCREATIONTIME" + "";
                        FieldList += ", LOGINID" + ",RECORDCREATIONTIME" + "";
                    }

                    return FieldList.Replace("IMAGE", "CUSTOMERSIGNATURE").Replace("::", "");
                }
                else if (TableName == "LG_TCR_DETAIL")
                {
                    foreach (OracleParameter Parameter in Command.Parameters)
                    {
                        if (Parameter.ParameterName.ToUpper() == ":QTY")
                        {
                            Parameter.OracleType = OracleType.Double;
                            Parameter.Value = Convert.ToDouble(Parameter.Value.ToString());
                        }
                        else if (Parameter.ParameterName.ToUpper() == ":UNITPRICE")
                        {
                            Parameter.OracleType = OracleType.Double;
                            Parameter.Value = Convert.ToDouble(Parameter.Value.ToString());
                        }
                        else if (Parameter.ParameterName.ToUpper() == ":AMOUNT")
                        {
                            Parameter.OracleType = OracleType.Double;
                            Parameter.Value = Convert.ToDouble(Parameter.Value.ToString());
                        }
                    }
                    return FieldList.Replace("::", "");
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(Server.MapPath("~/Logs/SubmitRecordsError(SetInsertParameterList)_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError : " + ex.Message.ToString());
                ErrorMessageXML(ex.Message.ToString(), PageResponce);
                return "";
            }
            return "";
        }

        bool UpdateRecords(OracleConnection Connection, DataRow Row)
        {
            try
            {
                OracleCommand command = new OracleCommand();
                if (!TestModeOn)
                {
                    command = GenerateUpdateCommand(Row, "LG_ATTENDANCE", command);
                }
                else
                {
                    command = GenerateUpdateCommand(Row, "LG_ATTENDANCE_TEST", command);
                }
                command.Connection = Connection;
                command.ExecuteNonQuery();

                SuccessMessageXML("Attendance updated successfully.", "", PageResponce);
            }
            catch (Exception ex)
            {
                ErrorMessageXML(ex.Message.ToString(), PageResponce);
                return false;
            }
            finally
            {
                //    Connection.Close(); 
            }
            return true;
        }

        OracleCommand GenerateUpdateCommand(DataRow Row, String TableName, OracleCommand Command)
        {
            StringBuilder sbUpdateCommand = new StringBuilder();
            sbUpdateCommand.Append("UPDATE " + TableName + " SET ");

            string FieldList = "";
            string WhereConditionList = "";

            DataTable table = Row.Table;
            DataColumnCollection dataColumns = table.Columns;

            foreach (DataColumn column in dataColumns)
            {
                FieldList += column.ColumnName + ":" + column.ColumnName + ",";

                Command.Parameters.AddWithValue(":" + column.ColumnName, column.DataType).Value = Row[column.ColumnName];
            }

            FieldList = FieldList.Substring(0, FieldList.Length - 1);

            FieldList = SetUpdateParameterList(TableName, FieldList, ref WhereConditionList, ref Command);

            sbUpdateCommand.Append(" " + FieldList + " " + WhereConditionList + " ");
            Command.CommandText = sbUpdateCommand.ToString();

            return Command;
        }

        String SetUpdateParameterList(String TableName, String FieldList, ref String WhereConditionList, ref OracleCommand Command)
        {
            if ((TableName == "LG_ATTENDANCE") || (TableName == "LG_ATTENDANCE_TEST"))
            {
                DateTime InsertDate = new DateTime();
                DateTime TimeOutDate = new DateTime();

                foreach (OracleParameter Parameter in Command.Parameters)
                {
                    if (Parameter.ParameterName.ToUpper() == ":ATTENDANCEDATE")
                    {
                        Parameter.OracleType = OracleType.DateTime;

                        string TimeString = Parameter.Value.ToString();
                        string[] TimeParts = TimeString.Split(new char[] { '-' }, StringSplitOptions.RemoveEmptyEntries);

                        if (TimeParts.Length > 2)
                        {
                            InsertDate = new DateTime(Convert.ToInt16(TimeParts[2].ToString()), Convert.ToInt16(TimeParts[1].ToString()), Convert.ToInt16(TimeParts[0].ToString()));
                            Parameter.Value = InsertDate;
                        }
                        else
                            throw new Exception();
                    }
                    else if (Parameter.ParameterName.ToUpper() == ":ATTENDANCETIMEOUT")
                    {
                        string TimeString = Parameter.Value.ToString();
                        string[] TimeParts = TimeString.Split(new char[] { ':' }, StringSplitOptions.RemoveEmptyEntries);

                        Parameter.OracleType = OracleType.DateTime;
                        if (TimeParts.Length > 1)
                        {
                            TimeOutDate = new DateTime(InsertDate.Year, InsertDate.Month, InsertDate.Day, Convert.ToInt16(TimeParts[0].ToString()), Convert.ToInt16(TimeParts[1].ToString()), 00);
                            Parameter.Value = TimeOutDate;
                        }
                        else
                            Parameter.Value = DBNull.Value;
                    }
                }

                FieldList = FieldList.ToUpper();

                FieldList = " ATTENDANCETIMEOUT=TO_DATE('" + TimeOutDate + "', 'MM/DD/YYYY HH:MI:SS AM'), RECORDMODIFICATIONTIME=TO_DATE('" + DateTime.UtcNow.AddMinutes(TimeZoneMinutes) + "', 'MM/DD/YY HH:MI:SS AM') ";
                WhereConditionList += " WHERE UPPER(EMPLOYEELOGINID)='" + LoginId.ToUpper() + "' AND RECORDCREATIONTIME between to_date('" + CurrentDate.ToShortDateString() + " 00:00:00', 'MM/DD/YYYY HH24:MI:SS') and to_date('" + CurrentDate.ToShortDateString() + " 23:59:59', 'MM/DD/YYYY HH24:MI:SS')  ";

                Command.Parameters.Clear();

                return FieldList;
            }

            return "";
        }

        string EscapeXmlReservedChar(string str)
        {
            return str.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("'", "&apos;").Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("\\\"", "&quot;");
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
            //ResponseMessageLogging(TokenValue, Message, "N", LoginId, conn);
        }

        private void SuccessMessageXML(String Message, String groupid, bool PageResponce)
        {
            if (PageResponce)
            {
                g_XMLMessageResponse = "" + Message + "";
                g_XMLMessageGroup = "" + groupid + "";
            }
            else
            {
                g_XMLMessageResponse = "<SUCCESS>" + Message + "</SUCCESS>";
                g_XMLMessageGroup = "<SUCCESS>" + groupid + "</SUCCESS>";
            }
            //ResponseMessageLogging(TokenValue, g_XMLMessageResponse, "Y", LoginId, conn);
        }

        private void GetImageData(ref byte[] imageData)
        {
            if (Request.InputStream.Length == 0)
                return;

            byte[] data = new byte[Request.InputStream.Length];
            Request.InputStream.Read(data, 0, (int)Request.InputStream.Length);

            String s = System.Text.ASCIIEncoding.ASCII.GetString(data);

            if (s.Length > 0)
            {
                imageData = new byte[s.Length];
                Array.Copy(data, 0, imageData, 0, s.Length);
            }
            Request.InputStream.Close();

            try
            {
                //File.AppendAllText(Server.MapPath("~/Logs/ImageData_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\nData:" + s + "-----");
            }
            catch { }
        }

        private void GetPostedData(ref byte[] imageData, ref string Data)
        {

            //File.AppendAllText(Server.MapPath("~/XMLFiles/error_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\nData:------- started");
            if (Request.InputStream.Length == 0)
                return;
            byte[] data = new byte[Request.InputStream.Length];
            //File.AppendAllText(Server.MapPath("~/XMLFiles/error_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\nData:------- after request");
            Request.InputStream.Read(data, 0, (int)Request.InputStream.Length);
            //File.AppendAllText(Server.MapPath("~/XMLFiles/error_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\nData:-------  Request.InputStream.Read");
            String s = System.Text.ASCIIEncoding.ASCII.GetString(data);
            //File.AppendAllText(Server.MapPath("~/XMLFiles/error_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\nData:------- .ASCIIEncoding ");
            //String[] str = s.Split(new string[] { "data=" }, StringSplitOptions.RemoveEmptyEntries);
            String strImage = "";
            String strData = "";
            if (s.IndexOf("data=") > 0)
            {
                //File.AppendAllText(Server.MapPath("~/XMLFiles/error_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\nData:------- .if ");
                strImage = s.Substring(0, s.IndexOf("data="));
                strData = s.Substring(s.IndexOf("data=") + 5);

            }
            else if (s.IndexOf("data=") == 0)
            {
                // File.AppendAllText(Server.MapPath("~/XMLFiles/error_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\nData:------- . else if ");
                strImage = "";
                strData = s.Substring(0);
            }
            else
            {
                //File.AppendAllText(Server.MapPath("~/XMLFiles/error_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\nData:------- .else ");
                strImage = s.Substring(0);
                strData = "";
            }
            //File.AppendAllText(Server.MapPath("~/XMLFiles/error_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\nData:------- .after condition ");
            if (strData != "")
                Data = strData;
            //File.AppendAllText(Server.MapPath("~/XMLFiles/error_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\nData:------- data=strdata");
            if (strImage.Length > 0)
            {

                imageData = new byte[strImage.Length];
                Array.Copy(data, 0, imageData, 0, strImage.Length);
            }

            Request.InputStream.Close();

            try
            {
                //File.AppendAllText(Server.MapPath("~/Logs/PostedData_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"),
                //    "\n------ImageData:-------\n" + strImage + "\n\n------Data:-------\n" + strData);
                //File.AppendAllText(Server.MapPath("~/XMLFiles/SubmitRecords_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\nData:-------" + strData);
            }
            catch
            {
                File.AppendAllText(Server.MapPath("~/XMLFiles/SubmitRecords_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\nData:-------Posted Date-----------" + strData);
            }
        }
    }
}