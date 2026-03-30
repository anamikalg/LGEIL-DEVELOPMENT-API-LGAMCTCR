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
using LGAMCTCR.ServiceMethod;
using System.Collections.Generic;

namespace LGAMCTCR
{
    public partial class IntermediateSubmit : System.Web.UI.Page
    {
        String LoginId;
        String Password;
        String CHAIR;
        string Role = "";
        String AmcPlan;

        String g_XMLMessageResponse = string.Empty;

        string data = "";
        OracleConnection conn;

        DataTable dt = new DataTable();
        int TimeZoneMinutes;

        bool TestModeOn = true;

        bool PageResponce = false;

        DateTime CurrentDate;

        byte[] imageData = null;

        string TokenValue = "";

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
                if (PageResponce)
                {
                    Response.Write("Error in creating connection.");
                }
                else
                {
                    Response.Write("<ERROR>Error in creating connection.</ERROR>");
                }
                try
                {
                    //File.AppendAllText(Server.MapPath("~/XMLFiles/SubmitRecordsError(Page_Load)_" + FormatDate(CurrentDate) + "_" + CurrentDate.Hour + "_" + CurrentDate.Minute + "_" + CurrentDate.Second + ".txt"), "\r\nError : " + ex.Message.ToString() + "\nRecord : " + Request.QueryString.ToString());
                }
                catch { }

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

                    if (Request.QueryString["AmcPlan"] != null)
                        AmcPlan = Request.QueryString["AmcPlan"];
                }

                else
                {
                    if (PageResponce)
                    {
                        Response.Write("Parameter Loginid is missing.");
                    }
                    else
                    {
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
                        Response.Write("Parameter Password is missing.");
                    }
                    else
                    {
                        Response.Write("<ERROR>Parameter \"Password\" is missing.</ERROR>");
                    }
                    return;
                }

                try
                {
                    File.AppendAllText(Server.MapPath("~/XMLFiles/SubmitRecords_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\n" + Request.QueryString.ToString());
                }
                catch { }

                if (Request.QueryString["Data"] != null)
                {
                    data = Request.QueryString["Data"];
                }
                else
                {
                }

                //if (Request.QueryString["uuid"] != null && Request.QueryString["uuid"].ToString() != "")
                //    TokenValue = Request.QueryString["uuid"].ToString();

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
                        Response.Write("Parameter data is missing.");
                    }
                    else
                    {
                        Response.Write("<ERROR>Parameter \"data\" is missing.</ERROR>");
                    }
                    return;
                }

                data = Uri.UnescapeDataString(data);

                bool valid = ValidateLogin(LoginId, Password, conn);

                if (valid)
                {
                    ParseXml(data);
                }
                else
                {
                    if (PageResponce)
                    {
                        ErrorMessageXML("Invalid username and/or password. Please enter again.", PageResponce);
                    }
                    else
                    {
                        ErrorMessageXML("Invalid username and/or password. Please enter again.", PageResponce);
                    }
                }
            }
            catch (Exception ex)
            {
                if (PageResponce)
                {
                    Response.Write("Input value is invalid.");
                }
                else
                {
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
                    Role = table.Rows[0]["Role"].ToString();
                    return true;
                }
                else
                    return false;
                //}
            }
            catch (Exception ex)
            {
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
                    //result = ProcessTCR(Data);
                }
                else
                {
                    result = true;
                }
            }
            catch (Exception ex)
            {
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

                    if (dataSetAMC.Tables.Count > 0)
                    {
                        if (dataSetAMC.Tables["AMCProductPunch"] != null && dataSetAMC.Tables["AMCProductPunch"].Rows.Count > 0)
                        {
                            dataSetAMC.Tables["AMCProductPunch"].Columns.Add("AMC_PRICE", typeof(string));
                            dataSetAMC.Tables["AMCProductPunch"].Columns.Add("TAX_RATE", typeof(string));
                            dataSetAMC.Tables["AMCProductPunch"].Columns.Add("TAX_PRICE", typeof(string));
                            dataSetAMC.Tables["AMCProductPunch"].Columns.Add("SUB_TOTAL", typeof(string));
                            dataSetAMC.Tables["AMCProductPunch"].Columns.Add("DISCOUNT_PRICE", typeof(string));
                            dataSetAMC.Tables["AMCProductPunch"].Columns.Add("TOTAL", typeof(string));
                            dataSetAMC.Tables["AMCProductPunch"].Columns.Add("SURCHARGE_RATE", typeof(string));
                            dataSetAMC.Tables["AMCProductPunch"].Columns.Add("SURCHARGE_PRICE", typeof(string));
                            dataSetAMC.Tables["AMCProductPunch"].Columns.Add("AMOUNT", typeof(string));
                            //cess
                            dataSetAMC.Tables["AMCProductPunch"].Columns.Add("CESSAMOUNT", typeof(string));

                            if (!dataSetAMC.Tables["AMCProductPunch"].Columns.Contains("DISCOUNT_RATE"))
                            {
                                dataSetAMC.Tables["AMCProductPunch"].Columns.Add("DISCOUNT_RATE", typeof(string));
                            }

                            if (!dataSetAMC.Tables["AMCProductPunch"].Columns.Contains("AMC_DISCOUNT_REASON"))
                            {
                                dataSetAMC.Tables["AMCProductPunch"].Columns.Add("AMC_DISCOUNT_REASON", typeof(string));
                            }

                            if (!dataSetAMC.Tables["AMCProductPunch"].Columns.Contains("AMC_DISCOUNT_REMARKS"))
                            {
                                dataSetAMC.Tables["AMCProductPunch"].Columns.Add("AMC_DISCOUNT_REMARKS", typeof(string));
                            }


                            DataTable dtAMC = dataSetAMC.Tables["AMCProductPunch"];

                            string ModelList = "";

                            // Create the list
                            List<string> Products = new List<string>();

                            foreach (DataRow dr in dtAMC.Rows)
                            {
                                if (dr["MODEL"] != DBNull.Value && dr["MODEL"].ToString() != "")
                                {
                                    ModelList += "'" + dr["MODEL"].ToString() + "',";
                                }

                                if (dr["PRODUCT"] != DBNull.Value && dr["PRODUCT"].ToString() != "")
                                {
                                    Products.Add(dr["PRODUCT"].ToString());
                                }
                            }

                            if (!string.IsNullOrEmpty(AmcPlan) && AmcPlan.ToUpper().Contains("HOME"))
                            {
                                bool hasAtLeastTwoDifferent = Products.Distinct().Count() >= 1;

                                if (!hasAtLeastTwoDifferent)
                                {
                                    ErrorMessageXML("Alert : Please select at least 2 different product category, Cannot continue.", PageResponce);
                                    return false;
                                }
                            }

                            DataTable dtModel = GetModelData(ModelList);
                            DataTable dtAMCTax = GetAMCTaxData();
                            DataTable dtAMCPeriodDiscount = GetAMCPeriodDiscountData();
                            DataTable dtMultipleAMCDiscount = GetMultipleAMCDiscountData();
                            DataTable dtSurcharge = GetSurchargeData();
                            DataTable dtHLPPlanCode = GetHLPPlanCodeData();
                            DataTable dtHLPPlanCode_new = GetHLPPlanCodeData_new(); //New function Add for new plan
                            DataTable dtProductCategoryWiseDiscount = GetProductCategoryWiseDiscount();
                            DataTable dtAMCDealerProductAgeData = GetAMCDealerProductAgeData();

                            int count = dtAMC.Rows.Count;

                            DataRow[] drMultipleAMCDiscount = dtMultipleAMCDiscount.Select("AMC_PRCHSE_CNT='" + ((count > 3) ? 3 : count) + "'");
                            double MultipleAMCDC_RATE = 0;
                            if (drMultipleAMCDiscount.Count() > 0)
                                MultipleAMCDC_RATE = Convert.ToDouble(drMultipleAMCDiscount[0]["DC_RATE"].ToString());

                            DateTime CurrentDate = DateTime.UtcNow.AddMinutes(3030);

                            for (int i = 0; i < dtAMC.Rows.Count; i++)
                            {
                                string MODEL = dtAMC.Rows[i]["MODEL"].ToString();
                                string SERIALNUMBER = dtAMC.Rows[i]["SERIAL_NUMBER"].ToString();
                                string DATEOFPURCHASE = dtAMC.Rows[i]["DATE_OF_PURCHASE"].ToString();
                                string HLPPLANCODE = dtAMC.Rows[i]["HLP_PLAN_CODE"].ToString();
                                string AMCStartDate = dtAMC.Rows[i]["AMC_START_DATE"].ToString();
                                string AMCEndDate = dtAMC.Rows[i]["AMC_END_DATE"].ToString();
                                string PRODUCT = dtAMC.Rows[i]["PRODUCT"].ToString();
                                string TYPE = dtAMC.Rows[i]["TYPE"].ToString();
                                string PRODUCT_TYPE = dtAMC.Rows[i]["PRODUCT_TYPE"].ToString();
                                // getting Cess %
                                string CESS = dtAMC.Rows[i]["CESS"].ToString();
                                //getting Offer flag, CR for festival
                                string OFFER_FLAG = Convert.ToString(dtAMC.Rows[i]["OFFER_FLAG"]);

                                #region DISCOUNT_RATE, DISCOUNT_REASON, DISCOUNT_REMARKS
                                ///Harpreet Singh Saini
                                //getting discount_rate, discount_reason, discount_remarks
                                string dis_rate_str = dtAMC.Columns.Contains("AMC_DISCOUNT_RATE")
                                    ? Convert.ToString(dtAMC.Rows[i]["AMC_DISCOUNT_RATE"])
                                    : string.Empty;

                                string dis_reason_str = dtAMC.Columns.Contains("AMC_DISCOUNT_REASON")
                                    ? Convert.ToString(dtAMC.Rows[i]["AMC_DISCOUNT_REASON"])
                                    : string.Empty;

                                string dis_remarks_str = dtAMC.Columns.Contains("AMC_DISCOUNT_REMARKS")
                                    ? Convert.ToString(dtAMC.Rows[i]["AMC_DISCOUNT_REMARKS"])
                                    : string.Empty;
                                #endregion

                                DataRow[] drModel = dtModel.Select("MODEL_CODE='" + MODEL.Trim() + "' and PRODUCT1_CODE='" + PRODUCT + "'");

                                string PRODUCT3_CODE = "";
                                string SERVICE_TECHNICAL_GRADE_CODE = "";
                                string PRODUCT_AGE = "";
                                double DC_RATE = 0;
                                string product_New = "";
                                double PRICE = 0;
                                double HLPYears = 0;
                                dataSetAMC.Tables["AMCProductPunch"].Rows[i]["AMC_PRICE"] = PRICE.ToString("0.00");

                                if (drModel.Count() > 0)
                                {
                                    PRODUCT3_CODE = drModel[0]["PRODUCT3_CODE"].ToString();
                                    SERVICE_TECHNICAL_GRADE_CODE = drModel[0]["SERVICE_TECHNICAL_GRADE_CODE"].ToString();
                                    DataRow[] drHLPYear = null;
                                    /// if (TYPE == "WPF")
                                    //{ Audio
                                    if (PRODUCT_TYPE == "HE/HA/AC")
                                    {
                                        PRODUCT_TYPE = "HEHA";
                                    }
                                    if (PRODUCT == "AC")
                                    {
                                        product_New = "Airconditioner";
                                    }
                                    else if (PRODUCT == "RF")
                                    {
                                        product_New = "Refrigerator";
                                    }
                                    else if (PRODUCT == "AV")
                                    {
                                        product_New = "Audio";
                                    }
                                    else if (PRODUCT == "CA")
                                    {
                                        product_New = "Micro Wave";
                                    }
                                    else if (PRODUCT == "HC")
                                    {
                                        product_New = "Health Care";
                                    }
                                    else if (PRODUCT == "WM")
                                    {
                                        product_New = "Washing Machine";
                                    }
                                    else if (PRODUCT == "TV")
                                    {
                                        product_New = "Television";
                                    }
                                    else if (PRODUCT == "AO")
                                    {
                                        product_New = "Song Star";
                                    }
                                    if (product_New == "Health Care")
                                    {
                                        PRODUCT_TYPE = "WPF";
                                    }
                                    else
                                    {
                                        PRODUCT_TYPE = "HEHA";
                                    }
                                    drHLPYear = dtHLPPlanCode_new.Select("AMC_TYPE='" + HLPPLANCODE + "'and PRODUCT_TYPE='" + PRODUCT_TYPE + "' and PRODUCT='" + product_New + "' ");//
                                    //drHLPYear = dtHLPPlanCode.Select("AMC_TYPE='" + HLPPLANCODE + "'");


                                    // }
                                    // else
                                    // {
                                    //     drHLPYear = dtHLPPlanCode.Select("AMC_TYPE='" + HLPPLANCODE + "'");
                                    //
                                    // }


                                    if (drHLPYear.Count() > 0)
                                    {
                                        HLPYears = Convert.ToDouble(drHLPYear[0]["YEAR"].ToString());
                                        PRICE = OFFER_FLAG.ToUpper() == "Y" ? Convert.ToDouble(drModel[0]["OFFER_PRICE"].ToString()) : Convert.ToDouble(drHLPYear[0]["YEAR"].ToString()) * Convert.ToDouble(drModel[0]["PRICE"].ToString());

                                    }
                                    else
                                    {
                                        PRICE = (OFFER_FLAG.ToUpper() == "Y" ? Convert.ToDouble(drModel[0]["OFFER_PRICE"].ToString()) : Convert.ToDouble(drModel[0]["PRICE"].ToString()));
                                    }

                                }

                                if (PRICE == 0 || PRICE == 0.00)
                                {
                                    ErrorMessageXML("Alert : AMC Price is not available for this model, Cannot continue.", PageResponce);
                                    return false;
                                }

                                int ProductMonth = Convert.ToInt16(SERIALNUMBER.Substring(1, 2));
                                int ProductYear = Convert.ToInt16(SERIALNUMBER.Substring(0, 1));

                                DateTime dateDATEOFPURCHASE = Convert.ToDateTime(DATEOFPURCHASE);
                                int PurchaseMonth = dateDATEOFPURCHASE.Month;
                                int PurchaseYear = dateDATEOFPURCHASE.Year;

                                DateTime dateAMCStartDate = Convert.ToDateTime(AMCStartDate);
                                int AMCStartMonth = dateAMCStartDate.Month;
                                int AMCStartYear = dateAMCStartDate.Year;

                                DateTime dateAMCEndDate = Convert.ToDateTime(AMCEndDate);
                                int AMCEndMonth = dateAMCEndDate.Month;
                                int AMCEndYear = dateAMCEndDate.Year;

                                //Commented, No use of this, 9 aug 2021 
                                //if (HLPPLANCODE.ToUpper().Contains("N"))
                                //{
                                //    if (dateDATEOFPURCHASE.AddDays(30) < CurrentDate)
                                //    {
                                //        ErrorMessageXML("Extended Warranty is not applicable.", PageResponce);
                                //        return false;
                                //    }
                                //}

                                int iAMCDealerProductAge = 1;
                                if (Role.Trim().ToUpper() == "D")
                                {
                                    iAMCDealerProductAge = Convert.ToInt32(dtAMCDealerProductAgeData.Rows[0]["PRODUCT_AGE"]) * 10;
                                    if (dateDATEOFPURCHASE.AddDays(iAMCDealerProductAge) < CurrentDate)
                                    {
                                        ErrorMessageXML("AMC is not applicable.", PageResponce);
                                        return false;
                                    }
                                }

                                #region AC
                                if (PRODUCT.Trim().ToUpper() == "AC")
                                {
                                    //DateTime DateBefore8Years = dateAMCStartDate.AddYears(-8); -----------Comment on 13-July-2015 as per excel sheet provided by LG
                                    DateTime DateBefore8Years = dateAMCEndDate.AddYears(-8);

                                    if ((DateBefore8Years.Year >
                                        (Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString()) <= CurrentDate.Year
                                        ? Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString())
                                        : (Convert.ToInt16(DateBefore8Years.Year.ToString().Substring(0, 3) + ProductYear.ToString()) > CurrentDate.Year
                                        ? (Convert.ToInt16((Convert.ToInt16(DateBefore8Years.Year.ToString().Substring(0, 3)) - 1).ToString() + ProductYear.ToString())) :
                                        Convert.ToInt16(DateBefore8Years.Year.ToString().Substring(0, 3) + ProductYear.ToString()))))
                                    || (DateBefore8Years.Year ==
                                        (Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString()) <= CurrentDate.Year
                                        ? Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString())
                                        : (Convert.ToInt16(DateBefore8Years.Year.ToString().Substring(0, 3) + ProductYear.ToString()) > CurrentDate.Year
                                        ? (Convert.ToInt16((Convert.ToInt16(DateBefore8Years.Year.ToString().Substring(0, 3)) - 1).ToString() + ProductYear.ToString())) :
                                        Convert.ToInt16(DateBefore8Years.Year.ToString().Substring(0, 3) + ProductYear.ToString())))
                                        && DateBefore8Years.Month > ProductMonth)
                                    || (DateBefore8Years.Year ==
                                        (Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString()) <= CurrentDate.Year
                                        ? Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString())
                                        : (Convert.ToInt16(DateBefore8Years.Year.ToString().Substring(0, 3) + ProductYear.ToString()) > CurrentDate.Year ?
                                        (Convert.ToInt16((Convert.ToInt16(DateBefore8Years.Year.ToString().Substring(0, 3)) - 1).ToString() + ProductYear.ToString())) :
                                        Convert.ToInt16(DateBefore8Years.Year.ToString().Substring(0, 3) + ProductYear.ToString())))
                                        && DateBefore8Years.Month == ProductMonth && DateBefore8Years.Day >= DateTime.DaysInMonth(CurrentDate.Year, ProductMonth)))
                                    {
                                        //File.AppendAllText(Server.MapPath("~/Logs/IntermediateSubmit_age_" + LoginId + "_" + FormatDate(DateTime.UtcNow.AddMinutes(TimeZoneMinutes)) + ".txt"), "\r\nError(ProcessAMC For 8 Years) : " + DateBefore8Years.Year + "---" + (Convert.ToInt16(dateAMCStartDate.Year.ToString().Substring(0, 3) + ProductYear.ToString()) <= CurrentDate.Year ? Convert.ToInt16(dateAMCStartDate.Year.ToString().Substring(0, 3) + ProductYear.ToString()) : Convert.ToInt16(DateBefore8Years.Year.ToString().Substring(0, 3) + ProductYear.ToString())) + "---" + DateBefore8Years.Month + "---" + ProductMonth);
                                        ErrorMessageXML("AMC is not applicable for \"" + PRODUCT + "\" after 8 years age.", PageResponce);
                                        return false;
                                    }
                                }
                                else if (PRODUCT.Trim().ToUpper() == "HC")
                                {
                                    //DateTime DateBefore8Years = dateAMCStartDate.AddYears(-8); -----------Comment on 13-July-2015 as per excel sheet provided by LG
                                    DateTime DateBefore8Years = dateAMCEndDate.AddYears(-8);

                                    //if ((DateBefore8Years.Year >
                                    //    (Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString()) <= CurrentDate.Year
                                    //    ? Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString())
                                    //    : (Convert.ToInt16(DateBefore8Years.Year.ToString().Substring(0, 3) + ProductYear.ToString()) > CurrentDate.Year ? (Convert.ToInt16((Convert.ToInt16(DateBefore8Years.Year.ToString().Substring(0, 3)) - 1).ToString() + ProductYear.ToString())) : Convert.ToInt16(DateBefore8Years.Year.ToString().Substring(0, 3) + ProductYear.ToString()))))
                                    //|| (DateBefore8Years.Year ==
                                    //    (Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString()) <= CurrentDate.Year
                                    //    ? Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString())
                                    //    : (Convert.ToInt16(DateBefore8Years.Year.ToString().Substring(0, 3) + ProductYear.ToString()) > CurrentDate.Year ? (Convert.ToInt16((Convert.ToInt16(DateBefore8Years.Year.ToString().Substring(0, 3)) - 1).ToString() + ProductYear.ToString())) : Convert.ToInt16(DateBefore8Years.Year.ToString().Substring(0, 3) + ProductYear.ToString())))
                                    //    && DateBefore8Years.Month > ProductMonth)
                                    //|| (DateBefore8Years.Year ==
                                    //    (Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString()) <= CurrentDate.Year
                                    //    ? Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString())
                                    //    : (Convert.ToInt16(DateBefore8Years.Year.ToString().Substring(0, 3) + ProductYear.ToString()) > CurrentDate.Year ? (Convert.ToInt16((Convert.ToInt16(DateBefore8Years.Year.ToString().Substring(0, 3)) - 1).ToString() + ProductYear.ToString())) : Convert.ToInt16(DateBefore8Years.Year.ToString().Substring(0, 3) + ProductYear.ToString())))
                                    //    && DateBefore8Years.Month == ProductMonth && DateBefore8Years.Day >= DateTime.DaysInMonth(CurrentDate.Year, ProductMonth)))
                                    //{
                                    //    //File.AppendAllText(Server.MapPath("~/Logs/IntermediateSubmit_age_" + LoginId + "_" + FormatDate(DateTime.UtcNow.AddMinutes(TimeZoneMinutes)) + ".txt"), "\r\nError(ProcessAMC For 8 Years) : " + DateBefore8Years.Year + "---" + (Convert.ToInt16(dateAMCStartDate.Year.ToString().Substring(0, 3) + ProductYear.ToString()) <= CurrentDate.Year ? Convert.ToInt16(dateAMCStartDate.Year.ToString().Substring(0, 3) + ProductYear.ToString()) : Convert.ToInt16(DateBefore8Years.Year.ToString().Substring(0, 3) + ProductYear.ToString())) + "---" + DateBefore8Years.Month + "---" + ProductMonth);
                                    //    ErrorMessageXML("AMC is not applicable for \"" + PRODUCT + "\" after 8 years age.", PageResponce);
                                    //    return false;
                                    //}
                                }
                                else
                                {
                                    //DateTime DateBefore6Years = dateAMCStartDate.AddYears(-6); -----------Comment on 13-July-2015 as per excel sheet provided by LG
                                    DateTime DateBefore6Years = dateAMCEndDate.AddYears(-6);

                                    if ((DateBefore6Years.Year >
                                        (Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString()) <= CurrentDate.Year
                                        ? Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString())
                                        : (Convert.ToInt16(DateBefore6Years.Year.ToString().Substring(0, 3) + ProductYear.ToString()) > CurrentDate.Year ? (Convert.ToInt16((Convert.ToInt16(DateBefore6Years.Year.ToString().Substring(0, 3)) - 1).ToString() + ProductYear.ToString())) : Convert.ToInt16(DateBefore6Years.Year.ToString().Substring(0, 3) + ProductYear.ToString()))))
                                    || (DateBefore6Years.Year ==
                                        (Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString()) <= CurrentDate.Year
                                        ? Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString())
                                        : (Convert.ToInt16(DateBefore6Years.Year.ToString().Substring(0, 3) + ProductYear.ToString()) > CurrentDate.Year ? (Convert.ToInt16((Convert.ToInt16(DateBefore6Years.Year.ToString().Substring(0, 3)) - 1).ToString() + ProductYear.ToString())) : Convert.ToInt16(DateBefore6Years.Year.ToString().Substring(0, 3) + ProductYear.ToString())))
                                        && DateBefore6Years.Month > ProductMonth)
                                    || (DateBefore6Years.Year ==
                                        (Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString()) <= CurrentDate.Year
                                        ? Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString())
                                        : (Convert.ToInt16(DateBefore6Years.Year.ToString().Substring(0, 3) + ProductYear.ToString()) > CurrentDate.Year ? (Convert.ToInt16((Convert.ToInt16(DateBefore6Years.Year.ToString().Substring(0, 3)) - 1).ToString() + ProductYear.ToString())) : Convert.ToInt16(DateBefore6Years.Year.ToString().Substring(0, 3) + ProductYear.ToString())))
                                        && DateBefore6Years.Month == ProductMonth && DateBefore6Years.Day >= DateTime.DaysInMonth(CurrentDate.Year, ProductMonth)))
                                    {
                                        //File.AppendAllText(Server.MapPath("~/Logs/IntermediateSubmit_age_" + LoginId + "_" + FormatDate(DateTime.UtcNow.AddMinutes(TimeZoneMinutes)) + ".txt"), "\r\nError(ProcessAMC For 6Years) : " + DateBefore6Years.Year + "---" + (Convert.ToInt16(dateAMCStartDate.Year.ToString().Substring(0, 3) + ProductYear.ToString()) <= CurrentDate.Year ? Convert.ToInt16(dateAMCStartDate.Year.ToString().Substring(0, 3) + ProductYear.ToString()) : Convert.ToInt16(DateBefore6Years.Year.ToString().Substring(0, 3) + ProductYear.ToString())) + "---" + DateBefore6Years.Month + "---" + ProductMonth);
                                        ErrorMessageXML("AMC is not applicable for \"" + PRODUCT + "\" after 6 years age.", PageResponce);
                                        return false;
                                    }
                                }

                                #endregion

                                DataRow[] drAMCPeriodDiscount = dtAMCPeriodDiscount.Select("PRODUCT_CODE='" + PRODUCT3_CODE + "' and TEHNICAL_GRADE='" + SERVICE_TECHNICAL_GRADE_CODE + "' and AMC_TYPE='" + HLPPLANCODE + "'");
                                double AMCPeriodDC_RATE = 0;



                                if (drAMCPeriodDiscount.Count() > 0)
                                {
                                    // File.AppendAllText(Server.MapPath("~/Logs/Issue_DCRATE_1" + LoginId + "_" + FormatDate(DateTime.UtcNow.AddMinutes(TimeZoneMinutes)) + ".txt"), "\r\nDiscount rate - drAMCPeriodDiscount : " + Convert.ToString(drAMCPeriodDiscount[0]["DC_RATE"]));
                                    AMCPeriodDC_RATE = Convert.ToDouble(drAMCPeriodDiscount[0]["DC_RATE"].ToString());
                                }


                                if (dateDATEOFPURCHASE.AddDays((iAMCDealerProductAge > 1 ? iAMCDealerProductAge : 30)) >= CurrentDate)
                                {
                                    DataRow[] drProductCategoryWiseDiscount = dtProductCategoryWiseDiscount.Select("PRODUCT_CODE='" + PRODUCT3_CODE.Trim() + "' and TEHNICAL_GRADE='" + SERVICE_TECHNICAL_GRADE_CODE.Trim() + "' and PRODUCT_AGE=1");
                                    if (drProductCategoryWiseDiscount.Count() > 0)
                                    {
                                        PRODUCT_AGE = drProductCategoryWiseDiscount[0]["PRODUCT_AGE"].ToString();
                                        DC_RATE = Convert.ToDouble(drProductCategoryWiseDiscount[0]["DC_RATE"]);
                                        //File.AppendAllText(Server.MapPath("~/Logs/Issue_DCRATE_2" + LoginId + "_" + FormatDate(DateTime.UtcNow.AddMinutes(TimeZoneMinutes)) + ".txt"), "\r\nDiscount rate - drProductCategoryWiseDiscount : " + Convert.ToString(drProductCategoryWiseDiscount[0]["DC_RATE"]));
                                    }
                                    if (DC_RATE > AMCPeriodDC_RATE)
                                        AMCPeriodDC_RATE = DC_RATE;
                                }

                                if (HLPYears == 1)
                                {
                                    //File.AppendAllText(Server.MapPath("~/Logs/Issue_DCRATE_4" + LoginId + "_" + FormatDate(DateTime.UtcNow.AddMinutes(TimeZoneMinutes)) + ".txt"), "\r\nDiscount rate - HLPYears : " + HLPYears);
                                    DateTime DateForWarranty = CurrentDate.AddYears(-1);
                                    if (PRODUCT.Trim().ToUpper() == "WM")
                                    {
                                        DateForWarranty = CurrentDate.AddYears(-5);
                                    }
                                    //if ((DateForWarranty.Year > PurchaseYear)
                                    //|| (DateForWarranty.Year == PurchaseYear && DateForWarranty.Month > ProductMonth)
                                    //|| (DateForWarranty.Year == PurchaseYear && DateForWarranty.Month == ProductMonth && DateForWarranty.Month > ProductMonth))
                                    //Commented for validating issue,23 June 2021, 
                                    // File.AppendAllText(Server.MapPath("~/Logs/Issue_DCRATE_4" + LoginId + "_" + FormatDate(DateTime.UtcNow.AddMinutes(TimeZoneMinutes)) + ".txt"), "\r\nDiscount rate - PRODUCT_AGE : " + Convert.ToInt32(dtAMCDealerProductAgeData.Rows[0]["PRODUCT_AGE"]));
                                    if (Convert.ToDateTime(DateForWarranty.ToString("dd-MMM-yyyy")) >= dateDATEOFPURCHASE)
                                    {
                                        DataRow[] drProductCategoryWiseDiscount = null;
                                        //if (PRODUCT.Trim().ToUpper() == "WM" || PRODUCT.Trim().ToUpper() == "TV")
                                        // {

                                        DateTime nowt = DateTime.Now;
                                        DateTime compareTo = Convert.ToDateTime(dateDATEOFPURCHASE.ToString("dd-MMM-yyyy"));
                                        DateTime now = Convert.ToDateTime(nowt.ToString("dd-MMM-yyyy"));
                                        int res = DateTime.Compare(compareTo, now);
                                        var dateSpan = DateTimeSpan.CompareDates(compareTo, now);
                                        int month = (dateSpan.Years * 24) + dateSpan.Months;
                                        int dy = dateSpan.Days;
                                        drProductCategoryWiseDiscount = dtProductCategoryWiseDiscount.Select("PRODUCT_CODE='" + PRODUCT3_CODE.Trim() + "' and TEHNICAL_GRADE='" + SERVICE_TECHNICAL_GRADE_CODE.Trim() + "'"); // and PRODUCT_AGE <= '"+ month + "'
                                        int lng = drProductCategoryWiseDiscount.Length;
                                        lng = (lng - 1);
                                        for (int ii = 0; ii <= lng; ii++)
                                        {
                                            PRODUCT_AGE = drProductCategoryWiseDiscount[ii]["PRODUCT_AGE"].ToString();
                                            DC_RATE = Convert.ToDouble(drProductCategoryWiseDiscount[ii]["DC_RATE"]);
                                            if (Convert.ToInt32(PRODUCT_AGE) != 1)
                                            {
                                                if (Convert.ToInt32(PRODUCT_AGE) == month)
                                                {
                                                    if (dy == 0)
                                                    {
                                                        drProductCategoryWiseDiscount = dtProductCategoryWiseDiscount.Select("PRODUCT_CODE='" + PRODUCT3_CODE.Trim() + "' and TEHNICAL_GRADE='" + SERVICE_TECHNICAL_GRADE_CODE.Trim() + "' and PRODUCT_AGE = '" + PRODUCT_AGE + "'"); // and PRODUCT_AGE <= '"+ month + "'
                                                        if (drProductCategoryWiseDiscount.Count() > 0)
                                                        {
                                                            PRODUCT_AGE = drProductCategoryWiseDiscount[0]["PRODUCT_AGE"].ToString();
                                                            DC_RATE = Convert.ToDouble(drProductCategoryWiseDiscount[0]["DC_RATE"]);
                                                            //File.AppendAllText(Server.MapPath("~/Logs/Issue_DCRATE_4" + LoginId + "_" + FormatDate(DateTime.UtcNow.AddMinutes(TimeZoneMinutes)) + ".txt"), "\r\nDiscount rate - drProductCategoryWiseDiscount : " + Convert.ToString(drProductCategoryWiseDiscount[0]["DC_RATE"]));
                                                        }
                                                        if (DC_RATE > AMCPeriodDC_RATE)
                                                            AMCPeriodDC_RATE = DC_RATE;
                                                    }
                                                }
                                                else if (Convert.ToInt32(PRODUCT_AGE) >= month)
                                                {
                                                    drProductCategoryWiseDiscount = dtProductCategoryWiseDiscount.Select("PRODUCT_CODE='" + PRODUCT3_CODE.Trim() + "' and TEHNICAL_GRADE='" + SERVICE_TECHNICAL_GRADE_CODE.Trim() + "' and PRODUCT_AGE = '" + PRODUCT_AGE + "'"); // and PRODUCT_AGE <= '"+ month + "'
                                                    if (drProductCategoryWiseDiscount.Count() > 0)
                                                    {
                                                        PRODUCT_AGE = drProductCategoryWiseDiscount[0]["PRODUCT_AGE"].ToString();
                                                        DC_RATE = Convert.ToDouble(drProductCategoryWiseDiscount[0]["DC_RATE"]);
                                                        //File.AppendAllText(Server.MapPath("~/Logs/Issue_DCRATE_4" + LoginId + "_" + FormatDate(DateTime.UtcNow.AddMinutes(TimeZoneMinutes)) + ".txt"), "\r\nDiscount rate - drProductCategoryWiseDiscount : " + Convert.ToString(drProductCategoryWiseDiscount[0]["DC_RATE"]));
                                                    }
                                                    if (DC_RATE > AMCPeriodDC_RATE)
                                                        AMCPeriodDC_RATE = DC_RATE;
                                                }
                                            }

                                        }

                                        //}
                                    }

                                    else
                                    {
                                        DataRow[] drProductCategoryWiseDiscount = null;
                                        // if (PRODUCT.Trim().ToUpper() == "WM" || PRODUCT.Trim().ToUpper() == "TV")
                                        // {

                                        DateTime nowt = DateTime.Now;
                                        DateTime compareTo = Convert.ToDateTime(dateDATEOFPURCHASE.ToString("dd-MMM-yyyy"));
                                        DateTime now = Convert.ToDateTime(nowt.ToString("dd-MMM-yyyy"));
                                        int res = DateTime.Compare(compareTo, now);
                                        var dateSpan = DateTimeSpan.CompareDates(compareTo, now);
                                        Int64 toYear = dateSpan.Years;
                                        int month = (dateSpan.Years * 10) + dateSpan.Months;
                                        int dy = dateSpan.Days;
                                        drProductCategoryWiseDiscount = dtProductCategoryWiseDiscount.Select("PRODUCT_CODE='" + PRODUCT3_CODE.Trim() + "' and TEHNICAL_GRADE='" + SERVICE_TECHNICAL_GRADE_CODE.Trim() + "'"); // and PRODUCT_AGE <= '"+ month + "'
                                        int lng = drProductCategoryWiseDiscount.Length;
                                        lng = (lng - 1);
                                        if (month == 0 && toYear == 0)
                                        {
                                            drProductCategoryWiseDiscount = dtProductCategoryWiseDiscount.Select("PRODUCT_CODE='" + PRODUCT3_CODE.Trim() + "' and TEHNICAL_GRADE='" + SERVICE_TECHNICAL_GRADE_CODE.Trim() + "' and PRODUCT_AGE =1 ");
                                            if (drProductCategoryWiseDiscount.Count() > 0)
                                            {
                                                PRODUCT_AGE = drProductCategoryWiseDiscount[0]["PRODUCT_AGE"].ToString();
                                                DC_RATE = Convert.ToDouble(drProductCategoryWiseDiscount[0]["DC_RATE"]);
                                                //File.AppendAllText(Server.MapPath("~/Logs/Issue_DCRATE_4" + LoginId + "_" + FormatDate(DateTime.UtcNow.AddMinutes(TimeZoneMinutes)) + ".txt"), "\r\nDiscount rate - drProductCategoryWiseDiscount : " + Convert.ToString(drProductCategoryWiseDiscount[0]["DC_RATE"]));
                                            }
                                            if (DC_RATE > AMCPeriodDC_RATE)
                                                AMCPeriodDC_RATE = DC_RATE;
                                        }
                                        else
                                        {
                                            for (int ii = 0; ii <= lng; ii++)
                                            {
                                                PRODUCT_AGE = drProductCategoryWiseDiscount[ii]["PRODUCT_AGE"].ToString();
                                                DC_RATE = Convert.ToDouble(drProductCategoryWiseDiscount[ii]["DC_RATE"]);
                                                if (Convert.ToInt32(PRODUCT_AGE) != 1)
                                                {
                                                    if (Convert.ToInt32(PRODUCT_AGE) == month)
                                                    {
                                                        if (dy == 0)
                                                        {
                                                            drProductCategoryWiseDiscount = dtProductCategoryWiseDiscount.Select("PRODUCT_CODE='" + PRODUCT3_CODE.Trim() + "' and TEHNICAL_GRADE='" + SERVICE_TECHNICAL_GRADE_CODE.Trim() + "' and PRODUCT_AGE = '" + PRODUCT_AGE + "'"); // and PRODUCT_AGE <= '"+ month + "'
                                                            if (drProductCategoryWiseDiscount.Count() > 0)
                                                            {
                                                                PRODUCT_AGE = drProductCategoryWiseDiscount[0]["PRODUCT_AGE"].ToString();
                                                                DC_RATE = Convert.ToDouble(drProductCategoryWiseDiscount[0]["DC_RATE"]);
                                                                //File.AppendAllText(Server.MapPath("~/Logs/Issue_DCRATE_4" + LoginId + "_" + FormatDate(DateTime.UtcNow.AddMinutes(TimeZoneMinutes)) + ".txt"), "\r\nDiscount rate - drProductCategoryWiseDiscount : " + Convert.ToString(drProductCategoryWiseDiscount[0]["DC_RATE"]));
                                                            }
                                                            if (DC_RATE > AMCPeriodDC_RATE)
                                                                AMCPeriodDC_RATE = DC_RATE;
                                                        }
                                                    }

                                                    else if (Convert.ToInt32(PRODUCT_AGE) >= month)
                                                    {
                                                        drProductCategoryWiseDiscount = dtProductCategoryWiseDiscount.Select("PRODUCT_CODE='" + PRODUCT3_CODE.Trim() + "' and TEHNICAL_GRADE='" + SERVICE_TECHNICAL_GRADE_CODE.Trim() + "' and PRODUCT_AGE = '" + PRODUCT_AGE + "'"); // and PRODUCT_AGE <= '"+ month + "'
                                                        if (drProductCategoryWiseDiscount.Count() > 0)
                                                        {
                                                            PRODUCT_AGE = drProductCategoryWiseDiscount[0]["PRODUCT_AGE"].ToString();
                                                            DC_RATE = Convert.ToDouble(drProductCategoryWiseDiscount[0]["DC_RATE"]);
                                                            //File.AppendAllText(Server.MapPath("~/Logs/Issue_DCRATE_4" + LoginId + "_" + FormatDate(DateTime.UtcNow.AddMinutes(TimeZoneMinutes)) + ".txt"), "\r\nDiscount rate - drProductCategoryWiseDiscount : " + Convert.ToString(drProductCategoryWiseDiscount[0]["DC_RATE"]));
                                                        }
                                                        if (DC_RATE > AMCPeriodDC_RATE)
                                                            AMCPeriodDC_RATE = DC_RATE;
                                                    }
                                                }

                                            }
                                        }

                                        //}
                                        //else
                                        //{
                                        //    drProductCategoryWiseDiscount = dtProductCategoryWiseDiscount.Select("PRODUCT_CODE='" + PRODUCT3_CODE.Trim() + "' and TEHNICAL_GRADE='" + SERVICE_TECHNICAL_GRADE_CODE.Trim() + "' and PRODUCT_AGE >=1 and PRODUCT_AGE <=12");
                                        //    if (drProductCategoryWiseDiscount.Count() > 0)
                                        //    {
                                        //        PRODUCT_AGE = drProductCategoryWiseDiscount[0]["PRODUCT_AGE"].ToString();
                                        //        DC_RATE = Convert.ToDouble(drProductCategoryWiseDiscount[0]["DC_RATE"]);
                                        //        //File.AppendAllText(Server.MapPath("~/Logs/Issue_DCRATE_4" + LoginId + "_" + FormatDate(DateTime.UtcNow.AddMinutes(TimeZoneMinutes)) + ".txt"), "\r\nDiscount rate - drProductCategoryWiseDiscount : " + Convert.ToString(drProductCategoryWiseDiscount[0]["DC_RATE"]));
                                        //    }
                                        //    if (DC_RATE > AMCPeriodDC_RATE)
                                        //        AMCPeriodDC_RATE = DC_RATE;
                                        //}

                                        //File.AppendAllText(Server.MapPath("~/Logs/ProductAge_" + LoginId + ".txt"), "\r\nError(ProcessAMC_" + PRODUCT_AGE+") :" );
                                    }
                                    //else
                                    //{
                                    //    DataRow [] drProductCategoryWiseDiscount =null;
                                    //    if (PRODUCT.Trim().ToUpper() == "WM")
                                    //    {

                                    //        DateTime nowt = DateTime.Now;
                                    //        DateTime compareTo = Convert.ToDateTime(dateDATEOFPURCHASE.ToString("dd-MMM-yyyy"));
                                    //        DateTime now = Convert.ToDateTime(nowt.ToString("dd-MMM-yyyy"));
                                    //        var dateSpan = DateTimeSpan.CompareDates(compareTo, now);

                                    //        if (dateSpan.Months <= 1)
                                    //        {
                                    //            drProductCategoryWiseDiscount = dtProductCategoryWiseDiscount.Select("PRODUCT_CODE='" + PRODUCT3_CODE.Trim() + "' and TEHNICAL_GRADE='" + SERVICE_TECHNICAL_GRADE_CODE.Trim() + "' and PRODUCT_AGE=1");


                                    //        }
                                    //        else if (dateSpan.Months > 1 && dateSpan.Months <= 24)
                                    //        {
                                    //            drProductCategoryWiseDiscount = dtProductCategoryWiseDiscount.Select("PRODUCT_CODE='" + PRODUCT3_CODE.Trim() + "' and TEHNICAL_GRADE='" + SERVICE_TECHNICAL_GRADE_CODE.Trim() + "' and PRODUCT_AGE=24");

                                    //        }
                                    //        else if (dateSpan.Months > 24 && dateSpan.Months <= 36)
                                    //        {
                                    //            drProductCategoryWiseDiscount = dtProductCategoryWiseDiscount.Select("PRODUCT_CODE='" + PRODUCT3_CODE.Trim() + "' and TEHNICAL_GRADE='" + SERVICE_TECHNICAL_GRADE_CODE.Trim() + "' and PRODUCT_AGE=26");

                                    //        }
                                    //    }
                                    //    else
                                    //    {
                                    //        drProductCategoryWiseDiscount  = dtProductCategoryWiseDiscount.Select("PRODUCT_CODE='" + PRODUCT3_CODE.Trim() + "' and TEHNICAL_GRADE='" + SERVICE_TECHNICAL_GRADE_CODE.Trim() + "' and PRODUCT_AGE=12");

                                    //    }


                                    //    if (drProductCategoryWiseDiscount.Count() > 0)
                                    //    {
                                    //        PRODUCT_AGE = drProductCategoryWiseDiscount[0]["PRODUCT_AGE"].ToString();
                                    //        DC_RATE = Convert.ToDouble(drProductCategoryWiseDiscount[0]["DC_RATE"]);
                                    //        //File.AppendAllText(Server.MapPath("~/Logs/Issue_DCRATE_4" + LoginId + "_" + FormatDate(DateTime.UtcNow.AddMinutes(TimeZoneMinutes)) + ".txt"), "\r\nDiscount rate - drProductCategoryWiseDiscount : " + Convert.ToString(drProductCategoryWiseDiscount[0]["DC_RATE"]));
                                    //    }
                                    //    if (DC_RATE > AMCPeriodDC_RATE)
                                    //        AMCPeriodDC_RATE = DC_RATE;
                                    //}
                                }
                                //File.AppendAllText(Server.MapPath("~/Logs/Issue_DCRATE_4" + LoginId + "_" + FormatDate(DateTime.UtcNow.AddMinutes(TimeZoneMinutes)) + ".txt"), "\r\nDiscount rate - Bypass : " + 2);
                                #region Surcharge Logic

                                DateTime DateBefore60Months = dateAMCEndDate.AddMonths(-60 - 12);
                                double SURCHARGE_RT = 0;
                                double SURCHARGE_PRICE = 0;
                                double SUB_TOTAL = PRICE;
                                Int32 ComputedProductYear = 0;
                                int dopYear = dateDATEOFPURCHASE.Year;
                                int currentYear = DateTime.Now.Year;
                                if (product_New == "Health Care")
                                {
                                    if (dopYear == currentYear)
                                    {
                                        ComputedProductYear = (Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString()) <= CurrentDate.Year
                                       ? Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString())
                                       : (Convert.ToInt16(DateBefore60Months.Year.ToString().Substring(0, 3) + ProductYear.ToString()) > CurrentDate.Year ? (Convert.ToInt16((Convert.ToInt16(DateBefore60Months.Year.ToString().Substring(0, 3)) - 1).ToString() + ProductYear.ToString())) : Convert.ToInt16(DateBefore60Months.Year.ToString().Substring(0, 3) + ProductYear.ToString())));
                                    }
                                    else
                                    {
                                        ComputedProductYear = (Convert.ToInt16(dopYear.ToString().Substring(0, 3) + ProductYear.ToString()) <= CurrentDate.Year
                                      ? Convert.ToInt16(dopYear.ToString().Substring(0, 3) + ProductYear.ToString())
                                      : (Convert.ToInt16(DateBefore60Months.Year.ToString().Substring(0, 3) + ProductYear.ToString()) > CurrentDate.Year ? (Convert.ToInt16((Convert.ToInt16(DateBefore60Months.Year.ToString().Substring(0, 3)) - 1).ToString() + ProductYear.ToString())) : Convert.ToInt16(DateBefore60Months.Year.ToString().Substring(0, 3) + ProductYear.ToString())));
                                        //int purchYeaar = dateDATEOFPURCHASE.Year;
                                        //int  PrYear = Convert.ToInt16(purchYeaar.ToString().Substring(2, 2));                                      
                                        //ComputedProductYear = (Convert.ToInt16(AMCStartYear.ToString().Substring(0, 2) + PrYear.ToString()) <= CurrentDate.Year
                                        //   ? Convert.ToInt16(AMCStartYear.ToString().Substring(0, 2) + PrYear.ToString())
                                        //   : (Convert.ToInt16(DateBefore60Months.Year.ToString().Substring(0, 2) + PrYear.ToString()) > CurrentDate.Year ? (Convert.ToInt16((Convert.ToInt16(DateBefore60Months.Year.ToString().Substring(0, 2)) - 1).ToString() + PrYear.ToString())) : Convert.ToInt16(DateBefore60Months.Year.ToString().Substring(0, 2) + PrYear.ToString())));
                                        if (ComputedProductYear > dopYear)
                                        {
                                            ComputedProductYear = ComputedProductYear - 10;
                                        }
                                    }

                                }
                                else
                                {
                                    ComputedProductYear = (Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString()) <= CurrentDate.Year
                                       ? Convert.ToInt16(AMCStartYear.ToString().Substring(0, 3) + ProductYear.ToString())
                                       : (Convert.ToInt16(DateBefore60Months.Year.ToString().Substring(0, 3) + ProductYear.ToString()) > CurrentDate.Year ? (Convert.ToInt16((Convert.ToInt16(DateBefore60Months.Year.ToString().Substring(0, 3)) - 1).ToString() + ProductYear.ToString())) : Convert.ToInt16(DateBefore60Months.Year.ToString().Substring(0, 3) + ProductYear.ToString())));
                                }



                                if ((DateBefore60Months.Year > ComputedProductYear)
                                    || (DateBefore60Months.Year == ComputedProductYear && DateBefore60Months.Month > ProductMonth))
                                {
                                    DataRow[] drSurcharge = dtSurcharge.Select("PRODUCT_CODE='" + PRODUCT3_CODE + "' and TEHNICAL_GRADE='" + SERVICE_TECHNICAL_GRADE_CODE + "'");
                                    DateTime dtManufacturingDate;
                                    if (drSurcharge.Count() > 0)
                                        SURCHARGE_RT = Convert.ToDouble(drSurcharge[0]["SURCHARGE_RT"].ToString());
                                    if (product_New == "Health Care")
                                    {
                                        if (dopYear == currentYear)
                                        {
                                            dtManufacturingDate = new DateTime(Convert.ToInt32(AMCStartYear.ToString().Substring(0, 3) + ProductYear), ProductMonth, DateTime.DaysInMonth(Convert.ToInt32(AMCEndYear.ToString().Substring(0, 3) + ProductYear), ProductMonth));
                                        }
                                        else
                                        {
                                            dtManufacturingDate = new DateTime(Convert.ToInt32(dopYear.ToString().Substring(0, 3) + ProductYear), ProductMonth, DateTime.DaysInMonth(Convert.ToInt32(dopYear.ToString().Substring(0, 3) + ProductYear), ProductMonth));
                                            if (Convert.ToInt32(dtManufacturingDate.Year) > dopYear)
                                            {
                                                int yr = -10;
                                                dtManufacturingDate = dtManufacturingDate.AddYears(yr);
                                            }
                                            //int purchYeaar = dateDATEOFPURCHASE.Year;
                                            //int PrYear = Convert.ToInt16(purchYeaar.ToString().Substring(2, 2));
                                            //dtManufacturingDate = new DateTime(Convert.ToInt32(AMCStartYear.ToString().Substring(0, 2) + PrYear), ProductMonth, DateTime.DaysInMonth(Convert.ToInt32(AMCEndYear.ToString().Substring(0, 2) + PrYear), ProductMonth));
                                        }
                                    }
                                    else
                                    {
                                        dtManufacturingDate = new DateTime(Convert.ToInt32(AMCStartYear.ToString().Substring(0, 3) + ProductYear), ProductMonth, DateTime.DaysInMonth(Convert.ToInt32(AMCEndYear.ToString().Substring(0, 3) + ProductYear), ProductMonth));
                                    }

                                    if (dtManufacturingDate.Year > CurrentDate.Year)
                                    {
                                        dtManufacturingDate = dtManufacturingDate.AddYears(-10);
                                    }
                                    if (dtManufacturingDate.Year > CurrentDate.Year)
                                    {
                                        dtManufacturingDate = dtManufacturingDate.AddYears(-10);
                                    }

                                    DateTime dtNoSurchargeTillDate = dtManufacturingDate.AddMonths(72);
                                    int months = 0;
                                    int years = 0;

                                    if (dtNoSurchargeTillDate >= dateAMCStartDate)
                                    {
                                        months = dateAMCEndDate.Month - dtNoSurchargeTillDate.Month;
                                        years = dateAMCEndDate.Year - dtNoSurchargeTillDate.Year;
                                        //months = (dateAMCEndDate.Subtract(dtNoSurchargeTillDate).Days / 30);

                                        //if ((dateAMCEndDate.Subtract(dtNoSurchargeTillDate).Days % 30) > 1)
                                        //{
                                        //    months += 1;
                                        //}
                                    }
                                    else
                                    {
                                        months = dateAMCEndDate.Month - dateAMCStartDate.Month;
                                        years = dateAMCEndDate.Year - dateAMCStartDate.Year;
                                        //months = (dateAMCEndDate.Subtract(dateAMCStartDate).Days / 30);

                                        //if ((dateAMCEndDate.Subtract(dateAMCStartDate).Days % 30) > 1)
                                        //{
                                        //    months += 1;
                                        //}
                                    }

                                    months = (years * 12) + months;

                                    if (months == 0)
                                    {
                                        if (dateAMCEndDate.Month > dtNoSurchargeTillDate.Month)
                                        {
                                            SURCHARGE_PRICE = (PRICE * SURCHARGE_RT / 100) / HLPYears;
                                        }
                                        else if (dateAMCEndDate.Month == dtNoSurchargeTillDate.Month)
                                        {
                                            if (dateAMCEndDate.Day >= dtNoSurchargeTillDate.Day)
                                            {
                                                SURCHARGE_PRICE = (PRICE * SURCHARGE_RT / 100) / HLPYears;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        int suchargeForYears = 1;
                                        suchargeForYears = months / 12;
                                        if (months % 12 > 0)
                                        {
                                            suchargeForYears += 1;
                                        }
                                        //if (dateAMCEndDate.Month > dtNoSurchargeTillDate.Month)
                                        //{
                                        //    suchargeForYears += 1;
                                        //}
                                        //else if (dateAMCEndDate.Month == dtNoSurchargeTillDate.Month)
                                        //{
                                        //    if (dateAMCEndDate.Day >= dtNoSurchargeTillDate.Day)
                                        //    {
                                        //        suchargeForYears += 1;
                                        //    }
                                        //}

                                        SURCHARGE_PRICE = ((PRICE * SURCHARGE_RT / 100) * suchargeForYears) / HLPYears;
                                    }

                                    //if (AMCStartYear + HLPYears - ComputedProductYear - 6 > 0)
                                    //{
                                    //    if ((AMCStartYear + HLPYears - ComputedProductYear - 6) < HLPYears)
                                    //    {
                                    //        int monthDifference = 0;
                                    //        if (AMCEndMonth > ProductMonth)
                                    //        {
                                    //            monthDifference = 1;
                                    //        }
                                    //        SURCHARGE_PRICE = (PRICE * SURCHARGE_RT / 100) * (AMCStartYear + HLPYears + monthDifference - ComputedProductYear - 6) / HLPYears;
                                    //    }
                                    //    else if ((AMCStartYear + HLPYears - ComputedProductYear - 6) == HLPYears)
                                    //    {
                                    //        if (ProductMonth <= AMCEndMonth)
                                    //            SURCHARGE_PRICE = (PRICE * SURCHARGE_RT / 100) * (AMCStartYear + HLPYears - ComputedProductYear - 6) / HLPYears;
                                    //        else
                                    //            SURCHARGE_PRICE = (PRICE * SURCHARGE_RT / 100) * (AMCStartYear + HLPYears - ComputedProductYear - 6 - 1) / HLPYears;
                                    //    }
                                    //    else
                                    //        SURCHARGE_PRICE = (PRICE * SURCHARGE_RT / 100);
                                    //}
                                    //else if ((AMCStartYear + HLPYears - ComputedProductYear - 6 == 0) && AMCEndMonth > ProductMonth)
                                    //{
                                    //    SURCHARGE_PRICE = (PRICE * SURCHARGE_RT / 100);
                                    //}
                                    //if (AMCEndYear + HLPYears - ComputedProductYear - 6 > 0)
                                    //{
                                    //    if ((AMCEndYear + HLPYears - ComputedProductYear - 6) < HLPYears)
                                    //        SURCHARGE_PRICE = (PRICE * SURCHARGE_RT / 100) * (AMCEndYear + HLPYears - ComputedProductYear - 6) / HLPYears;
                                    //    else if ((AMCEndYear + HLPYears - ComputedProductYear - 6) == HLPYears)
                                    //    {
                                    //        if (ProductMonth <= AMCEndMonth)
                                    //            SURCHARGE_PRICE = (PRICE * SURCHARGE_RT / 100) * (AMCEndYear + HLPYears - ComputedProductYear - 6) / HLPYears;
                                    //        else
                                    //            SURCHARGE_PRICE = (PRICE * SURCHARGE_RT / 100) * (AMCEndYear + HLPYears - ComputedProductYear - 6 - 1) / HLPYears;
                                    //    }
                                    //    else
                                    //        SURCHARGE_PRICE = (PRICE * SURCHARGE_RT / 100);
                                    //}
                                    //else
                                    //{
                                    //    SURCHARGE_RT = 0;
                                    //    SURCHARGE_PRICE = 0;
                                    //}
                                    //Int32 YearsForSurcharge = ((AMCStartYear + HLPYears - ComputedProductYear - 5 > 0) ? (AMCStartYear + HLPYears - ComputedProductYear - 5) : ((AMCStartYear + HLPYears - ComputedProductYear - 5 == 0 && AMCStartMonth > ProductMonth) ? 1 : 0));
                                    //SURCHARGE_PRICE = (AMOUNT * SURCHARGE_RT / 100) * YearsForSurcharge / (HLPYears != 0 ? HLPYears : 1);

                                    SUB_TOTAL = SUB_TOTAL + SURCHARGE_PRICE;
                                }
                                #endregion

                                //File.AppendAllText(Server.MapPath("~/Logs/Issue_DCRATE_5" + LoginId + "_" + FormatDate(DateTime.UtcNow.AddMinutes(TimeZoneMinutes)) + ".txt"), "\r\nDiscount rate - AMCPeriodDC_RATE : " + Convert.ToString(AMCPeriodDC_RATE) + " - MultipleAMCDC_RATE : " + Convert.ToString(MultipleAMCDC_RATE));
                                double Discount = 0, AMC_Discount = 0;
                                if (AMCPeriodDC_RATE >= MultipleAMCDC_RATE)
                                    Discount = AMCPeriodDC_RATE;
                                else
                                    Discount = MultipleAMCDC_RATE;

                                //CR, 5 Aug 2021   
                                //if (HLPPLANCODE.Trim().ToUpper().Contains("N")
                                //    || HLPPLANCODE.Trim().ToUpper().Contains("L")
                                //    || HLPPLANCODE.Trim().ToUpper().Contains("B")
                                //    || HLPPLANCODE.Trim().ToUpper().Contains("R")
                                //    )
                                //File.AppendAllText(Server.MapPath("~/Logs/Issue_DCRATE_5" + LoginId + "_" + FormatDate(DateTime.UtcNow.AddMinutes(TimeZoneMinutes)) + ".txt"), "\r\nDiscount rate - HLPPLANCODE : " + HLPPLANCODE );

                                if (!HLPPLANCODE.Trim().ToUpper().Contains("A"))//Other than A series, e.g. R,B,L,N etc.
                                {
                                    if (drAMCPeriodDiscount.Count() > 0)
                                    {
                                        Discount = Convert.ToDouble(drAMCPeriodDiscount[0]["DC_RATE"].ToString());
                                    }
                                    else
                                    {
                                        Discount = 0;
                                    }
                                }
                                //File.AppendAllText(Server.MapPath("~/Logs/Issue_DCRATE_5" + LoginId + "_" + FormatDate(DateTime.UtcNow.AddMinutes(TimeZoneMinutes)) + ".txt"), "\r\nDiscount rate - DISCOUNT_PRICE : " + SUB_TOTAL * Discount / 100 + " - DC_RATE : " + Discount);

                                #region DISCOUNT_RATE
                                ///Harpreet Singh Saini
                                //get discount from posted XML

                                if (!string.IsNullOrEmpty(dis_rate_str))
                                    AMC_Discount = Convert.ToDouble(dis_rate_str);
                                #endregion

                                double DISCOUNT_PRICE = SUB_TOTAL * Discount / 100;
                                
                                double TOTAL = (OFFER_FLAG.ToUpper() == "Y" ? PRICE : SUB_TOTAL - DISCOUNT_PRICE);

                                

                                double TAX_RATE = 0;
                                if (dtAMCTax.Rows.Count > 0)
                                    TAX_RATE = Convert.ToDouble(dtAMCTax.Rows[0][0].ToString());

                                //Applying cess
                                double CESSAMOUNT = 0;
                                if (Convert.ToInt32(CESS) > 0)
                                {
                                    CESSAMOUNT = (TOTAL * Convert.ToInt32(CESS)) / 100;
                                    //TOTAL = TOTAL + CESSAMOUNT; formula changed GST Calculate on base price.
                                }

                                //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/CESS_" + LoginId + "_" + FormatDate(DateTime.Now) + ".txt"), "\nData:-------CESS--------\n" + "CESS: " + Convert.ToString(CESS) + " CESSAMOUNT: " + Convert.ToString(CESSAMOUNT) + " TOTAL: " + Convert.ToString(TOTAL));
                                double TAX_PRICE = TOTAL * TAX_RATE / 100;
                                //double AMOUNT = TOTAL + TAX_PRICE + (OFFER_FLAG.ToUpper()=="Y"?0:CESSAMOUNT);
                                double AMOUNT = TOTAL + TAX_PRICE + CESSAMOUNT;

                                if (AMC_Discount > 0)
                                {
                                    DISCOUNT_PRICE = AMOUNT * AMC_Discount / 100;
                                    AMOUNT = AMOUNT - DISCOUNT_PRICE;
                                    Discount = Discount + AMC_Discount;
                                }                                    

                                //  File.AppendAllText(Server.MapPath("~/Logs/IntermediateSubmitError_" + LoginId + ".txt"), "\r\nError(AMC_PRICE_" + PRICE.ToString("0.00") + ") :Price :" + PRICE + " ");
                                dataSetAMC.Tables["AMCProductPunch"].Rows[i]["AMC_PRICE"] = PRICE.ToString("0.00");
                                

                                dataSetAMC.Tables["AMCProductPunch"].Rows[i]["TAX_RATE"] = TAX_RATE.ToString("0.00");// + "%"
                                dataSetAMC.Tables["AMCProductPunch"].Rows[i]["TAX_PRICE"] = TAX_PRICE.ToString("0.00");                                
                                dataSetAMC.Tables["AMCProductPunch"].Rows[i]["SUB_TOTAL"] = (OFFER_FLAG.ToUpper() == "Y" ? "0.00" : SUB_TOTAL.ToString("0.00"));                               
                                dataSetAMC.Tables["AMCProductPunch"].Rows[i]["DISCOUNT_RATE"] = (OFFER_FLAG.ToUpper() == "Y" ? "0.00" : Discount.ToString("0.00"));// + "%"                               
                                dataSetAMC.Tables["AMCProductPunch"].Rows[i]["DISCOUNT_PRICE"] = (OFFER_FLAG.ToUpper() == "Y" ? "0.00" : DISCOUNT_PRICE.ToString("0.00"));  
                                dataSetAMC.Tables["AMCProductPunch"].Rows[i]["TOTAL"] = TOTAL.ToString("0.00");
                                dataSetAMC.Tables["AMCProductPunch"].Rows[i]["SURCHARGE_RATE"] = (OFFER_FLAG.ToUpper() == "Y" ? "0.00" : SURCHARGE_RT.ToString("0.00"));// + "%"
                                dataSetAMC.Tables["AMCProductPunch"].Rows[i]["SURCHARGE_PRICE"] = (OFFER_FLAG.ToUpper() == "Y" ? "0.00" : SURCHARGE_PRICE.ToString("0.00"));
                                dataSetAMC.Tables["AMCProductPunch"].Rows[i]["AMOUNT"] = AMOUNT.ToString("0.00");
                                //dataSetAMC.Tables["AMCProductPunch"].Rows[i]["CESSAMOUNT"] =(OFFER_FLAG.ToUpper()=="Y"?"0.00": CESSAMOUNT.ToString("0.00"));
                                dataSetAMC.Tables["AMCProductPunch"].Rows[i]["CESSAMOUNT"] = CESSAMOUNT.ToString("0.00");

                                #region DISCOUNT_REASON && DISCOUNT_REMARKS
                                ///Harpreet Singh Saini
                                
                                if (!string.IsNullOrEmpty(dis_reason_str) && OFFER_FLAG.ToUpper() != "Y")
                                    dataSetAMC.Tables["AMCProductPunch"].Rows[i]["AMC_DISCOUNT_REASON"] = dis_reason_str;
                                if (!string.IsNullOrEmpty(dis_remarks_str) && OFFER_FLAG.ToUpper() != "Y")
                                    dataSetAMC.Tables["AMCProductPunch"].Rows[i]["AMC_DISCOUNT_REMARKS"] = dis_remarks_str;
                                #endregion
                            }
                        }
                    }

                    StringWriter sw = new StringWriter();
                    dataSetAMC.WriteXml(sw);
                    string xmlData = sw.ToString();

                    StringBuilder sb = new StringBuilder();
                    sb.Append("<?xml version=\"1.0\"?>");
                    sb.Append("<SyncData>");

                    sb.Append("<Data Name=\"AMCUpdatesData\">");

                    sb.Append(EscapeXmlReservedChar("<?xml version=\"1.0\"?>" + xmlData.Replace("\n", "").Replace("\r", "").
                        Replace("<AMCUpdates>", "<DataList Name=\"AMCUpdates\">").Replace("</AMCUpdates>", "</DataList>")));

                    sb.Append("</Data>");

                    sb.Append("</SyncData>");

                    Response.Write(sb.ToString());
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
                File.AppendAllText(Server.MapPath("~/Logs/IntermediateSubmitError_" + LoginId + ".txt"), "\r\nError(ProcessAMC_" + FormatDate(DateTime.UtcNow.AddMinutes(TimeZoneMinutes)) + ") : " + ex.Message.ToString());
                return false;
            }
        }

        private DataTable GetProductCategoryWiseDiscount()
        {
            OracleCommand cmdProductCategoryWiseDiscount = new OracleCommand(@"select PRODUCT_CODE,TEHNICAL_GRADE,PRODUCT_AGE,DC_RATE from csnet_mobile_amc_prdage_dc_v");
            return DataClass.GetData(cmdProductCategoryWiseDiscount, conn);
        }

        DataTable GetSurchargeData()
        {
            OracleCommand cmdAMCDiscountData = new OracleCommand(@"select PRODUCT_CODE,TEHNICAL_GRADE,PRODUCT_AGE,SURCHARGE_RT 
from CSNET_MOBILE_AMC_SURCHRGE_V where UPPER(ENABLED_FLAG)='Y' and SYSDATE between NVL(START_DATE,SYSDATE) and NVL(END_DATE,SYSDATE+1)");
            return DataClass.GetData(cmdAMCDiscountData, conn);
        }

        DataTable GetMultipleAMCDiscountData()
        {
            OracleCommand cmdAMCDiscountData = new OracleCommand(@"select AMC_PRCHSE_CNT,DC_RATE from CSNET_MOBILE_AMC_DC_RATE_MST_V 
where UPPER(ENABLED_FLAG)='Y' and SYSDATE between NVL(START_DATE,SYSDATE) and NVL(END_DATE,SYSDATE+1)");
            return DataClass.GetData(cmdAMCDiscountData, conn);
        }

        DataTable GetAMCPeriodDiscountData()
        {
            OracleCommand cmdAMCDiscountData = new OracleCommand(@"select distinct PRODUCT_CODE,TEHNICAL_GRADE,AMC_TYPE,AMC_TYE_DESC,PERIOD,
DC_RATE from CSNET_MOBILE_AMC_PERIOD_DC_V where UPPER(ENABLED_FLAG)='Y' and SYSDATE between NVL(START_DATE,SYSDATE) and NVL(END_DATE,SYSDATE+1)");
            return DataClass.GetData(cmdAMCDiscountData, conn);
        }

        DataTable GetAMCTaxData()
        {
            OracleCommand cmdAMCTaxData = new OracleCommand(@"select t.TAX_RATE from csnet_mobile_amc_tax_rt_v t where UPPER(t.TAX_TYPE)=UPPER('AMC_TAX')");
            return DataClass.GetData(cmdAMCTaxData, conn);
        }

        DataTable GetModelData(string ModelList)
        {
            OracleCommand cmdModelData = new OracleCommand(@"select CMATMV.MODEL_CODE,CMATMV.PRODUCT1_CODE,CMAPMV.PRICE,CMATMV.PRODUCT3_CODE,
CMATMV.SERVICE_TECHNICAL_GRADE_CODE,NVL(CMAPMV.OFFER_PRICE,0)OFFER_PRICE from CSNET_MOBILE_TCR_MST_V CMATMV 
inner join CSNET_MOBILE_AMC_PRICE_MST_V CMAPMV on CMATMV.PRODUCT3_CODE=CMAPMV.PRODUCT_CODE and CMATMV.SERVICE_TECHNICAL_GRADE_CODE=CMAPMV.TEHNICAL_GRADE 
where UPPER(CMATMV.STATUS_CODE)='ACTIVE' and UPPER(CMAPMV.ENABLED_FLAG)='Y' " +// and (CMATMV.AMC_TCR_FLAG='1' OR CMATMV.AMC_TCR_FLAG='3')
@"and CMATMV.MODEL_CODE in(" + ModelList.TrimEnd(new char[] { ',' }) + ") " +
@"ORDER BY CMATMV.PRODUCT1_CODE,CMATMV.MODEL_CODE,CMATMV.MODEL_DESC");
            return DataClass.GetData(cmdModelData, conn);
        }

        DataTable GetHLPPlanCodeData()
        {
            OracleCommand cmdAMCDiscountData = new OracleCommand(@"select AMC_TYPE,PERIOD/12 as YEAR from CSNET_MOBILE_AMC_TYPES_V");
            return DataClass.GetData(cmdAMCDiscountData, conn);
        }
        DataTable GetHLPPlanCodeData_new()
        {
            OracleCommand cmdAMCDiscountData = new OracleCommand(@"select AMC_TYPE_CODE as AMC_TYPE,PERIOD/12 as YEAR,PRODUCT_TYPE,PRODUCT from csnet_new_mobile_amc_type_v");
            return DataClass.GetData(cmdAMCDiscountData, conn);
        }

        DataTable GetAMCDealerProductAgeData()
        {
            OracleCommand cmdAMCDealerProductAgeData = new OracleCommand(@"Select PRODUCT_AGE from CSNET_MOBILE_AMC_DLR_PAGE_V where UPPER(ENABLED_FLAG)='Y' and SYSDATE between NVL(START_DATE,SYSDATE) and NVL(END_DATE,SYSDATE+1)");
            return DataClass.GetData(cmdAMCDealerProductAgeData, conn);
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

        private void SuccessMessageXML(String Message, bool PageResponce)
        {
            if (PageResponce)
            {
                g_XMLMessageResponse = "" + Message + "";
            }
            else
            {
                g_XMLMessageResponse = "<SUCCESS>" + Message + "</SUCCESS>";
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
                File.AppendAllText(Server.MapPath("~/ImageData/ImageReporter_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\nData:" + s + "-----");
            }
            catch { }
        }

        private void GetPostedData(ref byte[] imageData, ref string Data)
        {
            if (Request.InputStream.Length == 0)
                return;

            byte[] data = new byte[Request.InputStream.Length];
            Request.InputStream.Read(data, 0, (int)Request.InputStream.Length);

            String s = System.Text.ASCIIEncoding.ASCII.GetString(data);

            //String[] str = s.Split(new string[] { "data=" }, StringSplitOptions.RemoveEmptyEntries);
            String strImage = "";
            String strData = "";

            if (s.IndexOf("data=") > 0)
            {
                strImage = s.Substring(0, s.IndexOf("data="));
                strData = s.Substring(s.IndexOf("data=") + 5);
            }
            else if (s.IndexOf("data=") == 0)
            {
                strImage = "";
                strData = s.Substring(0);
            }
            else
            {
                strImage = s.Substring(0);
                strData = "";
            }

            if (strData != "")
                Data = strData;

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
            }
            catch { }
        }
        public struct DateTimeSpan
        {
            public int Years { get; }
            public int Months { get; }
            public int Days { get; }
            public int Hours { get; }
            public int Minutes { get; }
            public int Seconds { get; }
            public int Milliseconds { get; }

            public DateTimeSpan(int years, int months, int days, int hours, int minutes, int seconds, int milliseconds)
            {
                Years = years;
                Months = months;
                Days = days;
                Hours = hours;
                Minutes = minutes;
                Seconds = seconds;
                Milliseconds = milliseconds;
            }

            enum Phase { Years, Months, Days, Done }

            public static DateTimeSpan CompareDates(DateTime date1, DateTime date2)
            {
                if (date2 < date1)
                {
                    var sub = date1;
                    date1 = date2;
                    date2 = sub;
                }

                DateTime current = date1;
                int years = 0;
                int months = 0;
                int days = 0;

                Phase phase = Phase.Years;
                DateTimeSpan span = new DateTimeSpan();
                int officialDay = current.Day;

                while (phase != Phase.Done)
                {
                    switch (phase)
                    {
                        case Phase.Years:
                            if (current.AddYears(years + 1) > date2)
                            {
                                phase = Phase.Months;
                                current = current.AddYears(years);
                            }
                            else
                            {
                                years++;
                            }
                            break;
                        case Phase.Months:
                            if (current.AddMonths(months + 1) > date2)
                            {
                                phase = Phase.Days;
                                current = current.AddMonths(months);
                                if (current.Day < officialDay && officialDay <= DateTime.DaysInMonth(current.Year, current.Month))
                                    current = current.AddDays(officialDay - current.Day);
                            }
                            else
                            {
                                months++;
                            }
                            break;
                        case Phase.Days:
                            if (current.AddDays(days + 1) > date2)
                            {
                                current = current.AddDays(days);
                                var timespan = date2 - current;
                                span = new DateTimeSpan(years, months, days, timespan.Hours, timespan.Minutes, timespan.Seconds, timespan.Milliseconds);
                                phase = Phase.Done;
                            }
                            else
                            {
                                days++;
                            }
                            break;
                    }
                }

                return span;
            }
        }
    }
}
