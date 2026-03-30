using LGAMCTCR.Model;
using LGAMCTCR.ServiceMethod;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OracleClient;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;

namespace LGAMCTCR
{
    public partial class EstimateoutofWarranty : System.Web.UI.Page
    {
        String LoginId;
        String Password;
        string sFuntion = "";
        string Resultamc = "";
        string userBranchName = "";
        string emailTo = "";
        string mobileno = "";
        String g_XMLMessageResponse = string.Empty;
        String g_XMLMessageGroup = string.Empty;
        Int32 estid = 0;

        string data = "";
        string json = "";
        OracleConnection conn;
        String CHAIR;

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
        public static string ConnString = ConfigurationManager.AppSettings["ConnectionString"];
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
                    ResponseMessageLogging(TokenValue, "Error in creating connection.", "N", LoginId, conn);
                    Response.Write("Error in creating connection.");
                }
                else
                {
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
        string createascno()
        {
            string srno = "";
            OracleCommand cmd = new OracleCommand();
            cmd.Parameters.AddWithValue("P_USERID", OracleType.VarChar).Value = LoginId.ToUpper();
            cmd.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
            cmd.CommandText = "GET_EST_NO";
            cmd.CommandType = CommandType.StoredProcedure;
            var datatable = DataClass.GetDataTable(cmd, ConnString);

            dt = DataClass.GetDataTable(cmd, ConnString);
            if (dt != null && dt.Rows.Count > 0)
            {
                estid = Convert.ToInt32(dt.Rows[0]["estid"]);
                //cmdProcCall.Parameters.AddWithValue("GroupID", OracleType.VarChar).Value = GroupID;               
            }
            return srno;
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
                cmd.CommandText = "Select Token From LG_ESTIMATE_SUBMITTOKEN Where Token =:Token";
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

            Command.CommandText = "Insert into LG_ESTIMATE_SUBMITTOKEN (Token,CreationTime,CreatedBy) values (:Token,:CREATIONDATE,:CREATEDBY)";

            return Command;
        }

        OracleCommand InsertTCRNoCommand(String TCRNo)
        {
            OracleCommand Command = new OracleCommand();
            Command.Parameters.AddWithValue(":TCR_NO", OracleType.VarChar).Value = TCRNo;
            Command.Parameters.AddWithValue(":LoginId", OracleType.VarChar).Value = LoginId;
            Command.Parameters.AddWithValue(":RecordCreationTime", OracleType.DateTime).Value = DateTime.UtcNow.AddMinutes(TimeZoneMinutes);

            Command.CommandText = "Insert into LG_ESTIMATE_STATUS(TCR_NO,LoginId,Status,RecordCreationTime) values (:TCR_NO,:LoginId,'Y',:RecordCreationTime)";

            return Command;
        }

     

        bool IsTCRNoAlreadySubmitted(String TCRNo, OracleConnection con)
        {
            try
            {
                OracleCommand cmd = new OracleCommand();
                cmd.CommandText = "Select TCRNo From LG_TCR_ESTIMATE Where TCRNo =:TCRNo";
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

       

        bool ProcessTCR(String XmlData)
        {
            try
            {
                bool resultSuccess = false;
                String TCRXMLData = "";
                createascno();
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
                    dataSetTCR.Tables[0].Columns.Add("ID", typeof(string));
                    DataColumn Column = new DataColumn("GROUPID", typeof(String));
                    if (dataSetTCR.Tables.Count > 0)
                    {
                        dataSetTCR.Tables[0].Columns.Add(Column);

                        String GroupID = "";
                        for (int j = 0; j < dataSetTCR.Tables[0].Rows.Count; j++)
                        {
                            dataSetTCR.Tables[0].Rows[j]["ID"] = estid;
                            String TCRNo = dataSetTCR.Tables[0].Rows[j]["TCRNo"].ToString().Trim();
                            emailTo = dataSetTCR.Tables[0].Rows[j]["Emailid"].ToString().Trim();
                            mobileno = dataSetTCR.Tables[0].Rows[j]["MobileNumber"].ToString().Trim();
                            //if (IsTCRNoAlreadySubmitted(TCRNo, conn))
                            //{
                            //    ErrorMessageXML("TCR Number's are already submitted.", PageResponce);
                            //    return false;
                            //}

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

                        
                        string url = ConfigurationManager.AppSettings["EmailRedirectURL"].ToString();
                        string  subject = "Estimate for the Out warranty repair";
                        string message = "Dear LG Customer, Please find attached the Estimate for the Out warranty repair"+
                             " "+url + GroupID;
                        if (emailTo != "")
                        {
                            SendEmail("Email", subject, message, emailTo);
                        }
                        string urls = url + GroupID;
                        //Send SMS
                        try
                        {

                            OracleCommand urlcommand = new OracleCommand();
                            urlcommand.Parameters.AddWithValue("P_GROUPID", OracleType.VarChar).Value = GroupID;
                            urlcommand.Parameters.AddWithValue("P_URLS", OracleType.VarChar).Value = urls;
                            urlcommand.Parameters.AddWithValue("P_MOBILENO", OracleType.VarChar).Value = mobileno; 
                            urlcommand.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                            urlcommand.CommandText = "CSNET_LG_SMS_ESTIMATE";
                            urlcommand.CommandType = CommandType.StoredProcedure;
                            DataTable dtUrlReponse = new DataTable();
                            dtUrlReponse = DataClass.GetDataTable(urlcommand, ConnectionString);
                            //File.AppendAllText(Server.MapPath("~/ErrorLogs/SubmitRecordsError_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError(ProcessTCR.cmdProcCall) : " + dtUrlReponse.Rows[0]["ERRORCODE"].ToString() + "/n" + dtUrlReponse.Rows[0]["ERRORMESSAGE"].ToString());
                        }
                        catch (Exception ex)
                        {
                            File.AppendAllText(Server.MapPath("~/ErrorLogs/CSNET_LG_SMS_ESTIMATE" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError(ProcessTCR.cmdProcCall) : " + ex.Message.ToString() + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                        }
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
               
                if (Operation == "TCRUPDATE")
                {
                    foreach (DataRow row in dataSet.Tables[0].Rows)
                    {
                        //TCR_No = row["TCRNo"].ToString();
                        result = InsertRecords(conn, row, "LG_TCR_ESTIMATE");
                    }

                    if (result == true)
                    {
                        if (dataSet.Tables.Count > 1)
                        {
                            foreach (DataRow rows in dataSet.Tables[1].Rows)
                            {
                                result = InsertRecords(conn, rows, "LG_TCR_ESTIMATE_DETAIL");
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

               if ((TableName == "LG_TCR_ESTIMATE") || (TableName == "LG_TCR_ESTIMATE_DETAIL"))
                {
                    try
                    {
                        if (TableName == "LG_TCR_ESTIMATE")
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
                        File.AppendAllText(Server.MapPath("~/Logs/LG_TCR_ESTIMATEERROR(LG_TCR_ESTIMATE)_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError : " + ex.Message.ToString());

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
                else if (TableName.ToUpper().ToString() == "LG_TCR_ESTIMATE" || TableName.ToUpper().ToString() == "LG_TCR_ESTIMATE_DETAIL")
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
                            { throw new Exception(); };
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
                            { throw new Exception(); };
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
                            { throw new Exception(); };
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
                        Replace("SURCHARGE_RATE", "SURCHARGERATE").Replace("SURCHARGE_PRICE", "SURCHARGEPRICE");
                }
                else if (TableName == "LG_TCR_ESTIMATE")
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
                else if (TableName == "LG_TCR_ESTIMATE_DETAIL")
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
        public static bool SendEmail(string mail_from, string subject, string message,string toemail)
        {
            string mail_to, mail_cc, test_mail_to, test_mail_cc;
            string env = ConfigurationManager.AppSettings["smtp.Enviroment"].ToString();
            //test_mail_to = ConfigurationManager.AppSettings["smtp.TestMailTo"].ToString();
            test_mail_cc = ConfigurationManager.AppSettings["smtp.TestCCTo"].ToString();
            mail_to = ConfigurationManager.AppSettings["smtp.TestMailTo"].ToString();
            mail_cc = ConfigurationManager.AppSettings["smtp.TestCCTo"].ToString();

            if (env.Equals("PROD"))
                return SendEmail(toemail, mail_cc, mail_from, subject, message);
            else
                return SendEmail(toemail, test_mail_cc, mail_from, subject, message);

        }

        public static bool SendEmail(string to, string cc, string mail_from, string subject, string message)
        {
            return SendEmail(0, to, cc, mail_from, subject, message, string.Empty, null);
        }

        public static bool SendEmail(long logid, string to, string cc, string mail_from, string subject, string body, string fileName = "", byte[] attachment = null)
        {
            bool f = false;
            if (System.Configuration.ConfigurationManager.AppSettings["Smtp.Enable"] != "Y")
            {
                return true;
            }

            try
            {
                string smtphost = System.Configuration.ConfigurationManager.AppSettings["Smtp.Host"];
                string usecredentials = ConfigurationManager.AppSettings["smtp.UseCredentials"].ToString();
                string mailfrom = System.Configuration.ConfigurationManager.AppSettings["Smtp.Username"];
                string password = System.Configuration.ConfigurationManager.AppSettings["Smtp.Password"];
                int port = Convert.ToInt32(System.Configuration.ConfigurationManager.AppSettings["Smtp.Port"]);
                bool enablessl = Convert.ToBoolean(System.Configuration.ConfigurationManager.AppSettings["Smtp.EnableSsl"]);

                using (MailMessage mm = new MailMessage())
                {
                    //lblmsg.Text = string.Empty;
                    //lbllogid.Text = string.Empty;
                    //mm.From = new MailAddress(ConfigurationManager.AppSettings["smtp.FromAddress"], ConfigurationManager.AppSettings["smtp.DisplayName"]);
                    mm.From = new MailAddress(ConfigurationManager.AppSettings["smtp.FromAddress"], mail_from);
                    mm.Subject = subject;
                    mm.To.Add(to);
                    string[] strCC = cc.Split(',');
                    if (strCC.Length > 0)
                    {
                        for (int c = 0; c < strCC.Length; c++)
                        {
                            if (!string.IsNullOrEmpty(strCC[c]))
                            {
                                mm.CC.Add(cc);
                            }
                        }
                    }
                    mm.Body = body;
                    if (attachment != null)
                    {
                        mm.Attachments.Add(new Attachment(new MemoryStream(attachment), fileName));
                    }
                    mm.IsBodyHtml = true;
                    mm.Priority = System.Net.Mail.MailPriority.High;
                    SmtpClient smtp = new SmtpClient(smtphost);
                  
                        if (usecredentials == "Y")
                        {
                            smtp.EnableSsl = enablessl;
                            System.Net.NetworkCredential credentials = new System.Net.NetworkCredential();
                            credentials.UserName = mailfrom;
                            credentials.Password = password;
                            smtp.UseDefaultCredentials = false;
                            smtp.Credentials = credentials;
                            smtp.Port = port;
                        }
                        smtp.Send(mm);
                    
                    //lbllogid.Text = "##" + logid.ToString() + "##";
                    //lblmsg.Text = "SUCCESS";
                    f = true;
                }
            }
            catch (Exception ex)
            {
                throw ex;
                //lblmsg.Text = "Error - SendEmail :" + ex.Message + "ST" + ex.StackTrace + "##" + logid.ToString() + "##";
                //                lblmsg.Text = "Error - SendEmail :" + ex.Message + "##" + logid.ToString() + "##";
                //throw ex;
            }
            return f;
        }


    }
     
}