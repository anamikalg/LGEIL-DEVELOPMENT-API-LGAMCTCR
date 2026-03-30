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
    public partial class SynchronizationAPI : System.Web.UI.Page
    {
        String LoginId;
        String Password;

        String MOBILENUMBER;
        String EMPLOYEENAME;
        String GERP_SHIPTO_CODE;
        String BRANCH;
        String ImagePostUrl;
        String g_XMLMessageResponse;
        Int32 IsNew = 1;
        String IsNewJs = "";
        String CHAIR;
        String MESSAGE;
        String DASHBOARD;

        OracleConnection conn;
        string json = "";
        String LastSyncDateString;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {

                if (HttpContext.Current.Request.InputStream.Length > 0)
                {
                    HttpContext.Current.Request.InputStream.Position = 0;
                    using (var inputStream = new StreamReader(HttpContext.Current.Request.InputStream))
                    {
                        json = inputStream.ReadToEnd();
                    }
                }
                JObject jsond = JObject.Parse(json);
                LoginId = (string)jsond["loginid"];
                Password = (string)jsond["password"];
                IsNewJs = (string)jsond["IsNew"];
                CHAIR = (string)jsond["CHAIR"];
                IsNew = Convert.ToInt32(IsNewJs);
                ImagePostUrl = ConfigurationManager.AppSettings["IMAGEPOSTURL"];
                string ConnectionString = ConfigurationManager.AppSettings["ConnectionString"];
                conn = new OracleConnection(ConnectionString);
               // File.AppendAllText(Server.MapPath("~/XMLFiles/Submit_" + DateTime.Now.Day + ".txt"), "\nCreatingconnection :  nmn");
                if (conn.State != ConnectionState.Open)
                    conn.Open();
            }
            catch (Exception ex)
            {
                File.AppendAllText(Server.MapPath("~/XMLFiles/Submit_" + DateTime.Now.Day + ".txt"), "\nCreatingconnection : " + ex.Message);
                Response.Write("<ERROR>Error in creating connection.</ERROR>");
                return;
            }

            try
            {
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

                //else
                //{
                //    Response.Write("<ERROR>Parameter \"IsNew\" is missing.</ERROR>");
                //    return;
                //}
                //if (Request.QueryString["HLPNumber"] != null)
                //    HLPNumber = Int32.Parse(Request.QueryString["HLPNumber"].ToString());
                //else
                //{
                //    Response.Write("<ERROR>Parameter \"HLPNumber\" is missing.</ERROR>");
                //    return;
                //}
                try
                {
                    File.AppendAllText(Server.MapPath("~/XMLFiles/Submit_" + LoginId + ".txt"), "\nRequest : " + json.ToString());
                }
                catch { }

                bool valid = ValidateLogin(LoginId, Password, conn);

                if (!valid)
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
            String UserDetail = getUserDetail(LoginId, Connection);
            GetDashBoardMessageInfo(Connection, LoginId);

            DataTable ProductListTable = new DataTable();
            DataTable ModelListTable = new DataTable();

            OracleCommand CommandProductList = new OracleCommand();
            OracleCommand CommandModelList = new OracleCommand();

            //CommandProductList.CommandText = @"select distinct PRODUCT1_CODE,MODEL_DESC from CSNET_MOBILE_AMC_MODEL_MST_V order by MODEL_DESC";
            CommandProductList.CommandText = "select PRODUCT_CODE,PRODUCT_DESC,'AMC' as \"PROCESS\" from csnet_mobile_amc_prd_cd_mst_v where AMC_FLAG='Y' " +
                                       "union select PRODUCT_CODE,PRODUCT_DESC,'TCR' as \"PROCESS\" from csnet_mobile_amc_prd_cd_mst_v where TCR_FLAG='Y'";

            ProductListTable = DataClass.GetData(CommandProductList, Connection);

            //CommandModelList.CommandText = @"select CMAMMV.MODEL_CODE,CMAMMV.PRODUCT1_CODE,CMAMMV.SERVICE_TECHNICAL_GRADE_CODE 
            //from CSNET_MOBILE_AMC_MODEL_MST_V CMAMMV inner join CSNET_MOBILE_AMC_PRICE_MST_V CMAPMV on CMAMMV.PRODUCT3_CODE=CMAPMV.PRODUCT_CODE 
            //and CMAMMV.SERVICE_TECHNICAL_GRADE_CODE=CMAPMV.TEHNICAL_GRADE where UPPER(CMAMMV.STATUS_CODE)='ACTIVE' and UPPER(CMAPMV.ENABLED_FLAG)='Y' 
            //ORDER BY CMAMMV.PRODUCT1_CODE,CMAMMV.MODEL_CODE";

            if (IsNew == 1)
            {
                CommandModelList.CommandText = @"select CMATMV.MODEL_CODE,CMATMV.PRODUCT1_CODE,CMATMV.SERVICE_TECHNICAL_GRADE_CODE,
(case CMATMV.AMC_TCR_FLAG when '1' then 'AMC' when '2' then 'TCR' when '3' then 'BOTH' end) as PROCESS 
from CSNET_MOBILE_TCR_MST_V CMATMV where UPPER(CMATMV.STATUS_CODE)='ACTIVE' ORDER BY CMATMV.AMC_TCR_FLAG,CMATMV.PRODUCT1_CODE,CMATMV.MODEL_CODE";
            }
            else if (IsNew == 0 && !SyncStatus(Connection))
            {
                CommandModelList.CommandText = @"select CMATMV.MODEL_CODE,CMATMV.PRODUCT1_CODE,CMATMV.SERVICE_TECHNICAL_GRADE_CODE,
(case CMATMV.AMC_TCR_FLAG when '1' then 'AMC' when '2' then 'TCR' when '3' then 'BOTH' end) as PROCESS 
from CSNET_MOBILE_TCR_MST_V CMATMV where UPPER(CMATMV.STATUS_CODE)='ACTIVE' ORDER BY CMATMV.AMC_TCR_FLAG,CMATMV.PRODUCT1_CODE,CMATMV.MODEL_CODE";
            }
            else
            {
                string SyncDate = (Convert.ToDateTime(LastSyncDateString)).ToString("yyyy-MM-dd HH:mm:ss");
                string CurrentDate = DateTime.UtcNow.AddMinutes(330).ToString("yyyy-MM-dd HH:mm:ss");

                CommandModelList.CommandText = @"select CMATMV.MODEL_CODE,CMATMV.PRODUCT1_CODE,CMATMV.SERVICE_TECHNICAL_GRADE_CODE,
(case CMATMV.AMC_TCR_FLAG when '1' then 'AMC' when '2' then 'TCR' when '3' then 'BOTH' end) as PROCESS 
from CSNET_MOBILE_TCR_MST_V CMATMV where UPPER(CMATMV.STATUS_CODE)='ACTIVE' " +
"and (CMATMV.CREATION_DATE between to_date('" + SyncDate + "', 'yyyy-mm-dd hh24:mi:ss') and to_date('" + CurrentDate + "', 'yyyy-mm-dd hh24:mi:ss') " +
"OR CMATMV.LAST_UPDATE_DATE between to_date('" + SyncDate + "', 'yyyy-mm-dd hh24:mi:ss') and to_date('" + CurrentDate + "', 'yyyy-mm-dd hh24:mi:ss')) " +
"ORDER BY CMATMV.AMC_TCR_FLAG,CMATMV.PRODUCT1_CODE,CMATMV.MODEL_CODE";
            }

            ModelListTable = DataClass.GetData(CommandModelList, Connection);

            //DataTable TCRProductListTable = new DataTable();
            //DataTable TCRModelListTable = new DataTable();

            //OracleCommand CommandTCRProductList = new OracleCommand();
            //OracleCommand CommandTCRModelList = new OracleCommand();

            //CommandTCRProductList.CommandText = @"select distinct PRODUCT1_CODE,PRODUCT1_CODE_DESC from CSNET_MOBILE_TCR_MST_V where UPPER(STATUS_CODE)='ACTIVE' order by PRODUCT1_CODE";
            //TCRProductListTable = DataClass.GetData(CommandTCRProductList, Connection);

            //CommandTCRModelList.CommandText = @"select MODEL_CODE,MODEL_DESC,PRODUCT1_CODE from CSNET_MOBILE_TCR_MST_V where UPPER(STATUS_CODE)='ACTIVE' 
            //ORDER BY PRODUCT1_CODE,MODEL_CODE,MODEL_DESC";
            //TCRModelListTable = DataClass.GetData(CommandTCRModelList, Connection);

            DataTable ProductCheckListData = new DataTable();
            OracleCommand cmdProductCheckListData = new OracleCommand(@"select distinct t.PRODUCT,t.CHECKLIST from csnet_mobile_amc_engg_chklst_v 
                                                                        t order by t.PRODUCT,t.CHECKLIST");
            ProductCheckListData = DataClass.GetData(cmdProductCheckListData, Connection);

            DataTable BankData = new DataTable();
            OracleCommand cmdBankData = new OracleCommand(@"select BANK_NAME from csnet_mobile_banklist_tb_v where UPPER(ACTIVE)='Y' order by BANK_NAME");
            BankData = DataClass.GetData(cmdBankData, Connection);

            DataTable TCRTaxData = new DataTable();
            OracleCommand cmdTCRTax = new OracleCommand(@"select BANK_NAME from csnet_mobile_banklist_tb_v where UPPER(ACTIVE)='Y' order by BANK_NAME");
            TCRTaxData = DataClass.GetData(cmdTCRTax, Connection);

            DataTable StateDtls = new DataTable();
            OracleCommand cmdStateDtls = new OracleCommand(@"select state_name, city_name, region, postal_code from CSNET_SVCUM_POSTAL_CODE_MAST_v ORDER BY STATE_NAME,CITY_NAME ASC");
            StateDtls = DataClass.GetData(cmdStateDtls, Connection);

            DataTable ProductDetails = new DataTable();
            OracleCommand cmdProductDetails = new OracleCommand(@"select Product from CSNET_SVCUM_product_v");
            ProductDetails = DataClass.GetData(cmdProductDetails, Connection);

            #region Source Water Hardness
            DataTable SourceWaterHardnessData = new DataTable();
            OracleCommand cmdSourceWaterHardnessData = new OracleCommand(@"Select t.PPM_VALUE,t.PPM_DETAIL from csnet_mobile_wqi_swh_mst_v t order by t.PPM_ID");
            SourceWaterHardnessData = DataClass.GetData(cmdSourceWaterHardnessData, Connection);
            #endregion

            #region Source Water Hardness - Service Type
            DataTable ServiceTypeData = new DataTable();
            OracleCommand cmdServiceTypeData = new OracleCommand(@"Select T.ST_KEY, T.ST_VALUE from CSNET_MOBILE_WQI_ST_MST_V T where active_status = 'A' order by 1");
            ServiceTypeData = DataClass.GetData(cmdServiceTypeData, Connection);
            #endregion


            #region Discount Accessories
            DataTable DiscountData_ACS = new DataTable();
            OracleCommand cmdDiscountDataAcs = new OracleCommand(@"select t.ID,t.DISCOUNT_PERCENTAGE from csnet_mobile_discount_mst_v t where ACTIVE_STATUS=1 and ATTRIBUTE1 = 'A'");
            DiscountData_ACS = DataClass.GetData(cmdDiscountDataAcs, Connection);
            #endregion

            #region Discount Manual
            DataTable DiscountData_MNU = new DataTable();
            OracleCommand cmdDiscountDataMnu = new OracleCommand(@"select t.ID,t.DISCOUNT_PERCENTAGE from csnet_mobile_discount_mst_v t where ACTIVE_STATUS=1 and ATTRIBUTE1 = 'M'");
            DiscountData_MNU = DataClass.GetData(cmdDiscountDataMnu, Connection);
            #endregion

            #region Discount
            DataTable DiscountData = new DataTable();
            OracleCommand cmdDiscountData = new OracleCommand(@"select t.ID,t.DISCOUNT_PERCENTAGE from csnet_mobile_discount_mst_v t where ACTIVE_STATUS=1 and (ATTRIBUTE1 = 'N' or ATTRIBUTE1 = '')"); //and (ATTRIBUTE1 = 'N' or ATTRIBUTE1 = '')
            DiscountData = DataClass.GetData(cmdDiscountData, Connection);
            #endregion

            #region DiscountReason
            DataTable DiscountReasonData = new DataTable();
            OracleCommand cmdDiscountReasonData = new OracleCommand(@"SELECT t.ID,t.DISCOUNT_REASON FROM csnet_mobile_reason_mst_v t where ACTIVE_STATUS=1");
            DiscountReasonData = DataClass.GetData(cmdDiscountReasonData, Connection);
            #endregion

            #region Payment Gateway

            ////Payment Process like completed, pending closed etc.
            //DataTable PaymentProcessData = new DataTable();
            //OracleCommand cmdPaymentProcess = new OracleCommand(@"SELECT ID,PROCESS FROM LG_PAYMENTPROCESS");
            //PaymentProcessData = DataClass.GetData(cmdPaymentProcess, Connection);

            //// Payment Type list like cash/cheque/digital
            //DataTable PaymentTypeData = new DataTable();
            //OracleCommand cmdPaymentType = new OracleCommand(@"select ID,PAYMENTTYPE FROM LG_PAYMENTTYPE");
            //PaymentTypeData = DataClass.GetData(cmdPaymentType, Connection);


            //// Payment Mode list like cash/cheque/digital
            //DataTable PaymentModeData = new DataTable();
            //OracleCommand cmdPaymentMode = new OracleCommand(@"select ID,PAYMENTTYPE FROM LG_PAYMENTTYPE;");
            //PaymentModeData = DataClass.GetData(cmdPaymentMode, Connection);



            // Payment Sub Mode list like EMI/Non EMI
            DataTable PaymentSubModeData = new DataTable();
            OracleCommand cmdPaymentSubMode = new OracleCommand(@"SELECT ID,PAYMENT_CODE,PAYMENTSUBMODE FROM LG_PAYMENTSUBMODE");
            PaymentSubModeData = DataClass.GetData(cmdPaymentSubMode, Connection);

            //// EMI Duration list 3M/6M/9M/12M
            //DataTable PaymentEMIDurationData = new DataTable();
            //OracleCommand cmdPaymentEMIDuration = new OracleCommand(@"SELECT ID,EMI FROM  LG_EMI_DURATION;");
            //PaymentEMIDurationData = DataClass.GetData(cmdPaymentEMIDuration, Connection);

            DataTable TCRServiceTypeData = new DataTable();
            OracleCommand cmdTCRServiceType = new OracleCommand(@"SELECT ID,SERVICETYPE FROM LG_SERVICE_TYPE");
            TCRServiceTypeData = DataClass.GetData(cmdTCRServiceType, Connection);

            DataTable TCRDiscountMatrixData = new DataTable();
            OracleCommand cmdTCRDiscountMatrix = new OracleCommand(@"SELECT ID,APPROVAL,LABOR,OP_LABOR,PART,OP_PART,GAS,OP_GAS,OTHERS,OP_OTHERS,MAXAMOUNT,OP_MAXAMOUNT FROM LG_DISCOUNT_MATRIX order by id asc");
            TCRDiscountMatrixData = DataClass.GetData(cmdTCRDiscountMatrix, Connection);

            //DataTable TCRChargeData = new DataTable();
            //OracleCommand cmdTCRCharge = new OracleCommand(@"SELECT MODEL_CODE,ACCESSORY_AMT,INSPECTION_AMT,LABOR_AMOUNT_CI,LABOR_AMOUNT_IH,GAS_AMOUNT_CI,GAS_AMOUNT_IH,TPT_AMOUNT_CI,TPT_AMOUNT_IH,OTHER_AMOUNT_CI_IH FROM LGC_OOW_LABOR_TB");
            //TCRChargeData = DataClass.GetData(cmdTCRCharge, Connection);

            #endregion

            #region Attendance

            //// Attendance Type
            //DataTable dtAttType = new DataTable();
            //OracleCommand cmdAttType = new OracleCommand(@"SELECT ID,ATTENDANCE_TYPE from LG_ATTENDANCE_TYPE");
            //dtAttType = DataClass.GetData(cmdAttType, Connection);

            //// Leave Type
            //DataTable dtLeaveType = new DataTable();
            //OracleCommand cmdLeaveType = new OracleCommand(@"SELECT ID,LEAVE_TYPE,DESCRIPTION FROM LG_LEAVE_TYPE");
            //dtLeaveType = DataClass.GetData(cmdLeaveType, Connection);

            #endregion


            StringBuilder sb = new StringBuilder();
            sb.Append("<?xml version=\"1.0\"?>");
            sb.Append("<SyncData>");

            sb.Append("<Data Name=\"AuthenticationResponse\">");
            sb.Append(EscapeXmlReservedChar(GetAuthenticationXML(Connection, true, UserDetail)));
            sb.Append("</Data>");

            sb.Append("<Data Name=\"ModelData\">");
            //sb.Append(EscapeXmlReservedChar(GetModelListXML(ModelListTable)));
            sb.Append(EscapeXmlReservedChar(GetProductModelListXML(ModelListTable)));
            sb.Append("</Data>");

            //sb.Append("<Data Name=\"ProductData\">");
            //sb.Append(EscapeXmlReservedChar(GetProductListXML(ProductListTable)));
            //sb.Append("</Data>");

            sb.Append("<Data Name=\"ProductCheckListData\">");
            sb.Append(EscapeXmlReservedChar(GetProductCheckListListXML(ProductListTable, ProductCheckListData)));
            sb.Append("</Data>");

            //sb.Append("<Data Name=\"TCRProductData\">");
            //sb.Append(EscapeXmlReservedChar(GetTCRProductListXML(TCRProductListTable)));
            //sb.Append("</Data>");

            //sb.Append("<Data Name=\"TCRModelData\">");
            //sb.Append(EscapeXmlReservedChar(GetTCRModelListXML(TCRModelListTable)));
            //sb.Append("</Data>");

            sb.Append("<Data Name=\"BankData\">");
            sb.Append(EscapeXmlReservedChar(GetBankListXML(BankData)));
            sb.Append("</Data>");

            sb.Append("<Data Name=\"TCRTaxData\">");
            sb.Append(EscapeXmlReservedChar(GetTCRTaxListXML(TCRTaxData)));
            sb.Append("</Data>");

            sb.Append("<Data Name=\"StateDetails\">");
            sb.Append(EscapeXmlReservedChar(GetStateDetailsXML(StateDtls)));
            sb.Append("</Data>");

            //sb.Append("<Data Name=\"ProductDetails\">");
            //sb.Append(EscapeXmlReservedChar(GetProductDetailsXML(ProductDetails)));
            //sb.Append("</Data>");

            #region Source Water Hardness
            sb.Append("<Data Name=\"SourceWaterHardnessDetails\">");
            sb.Append(EscapeXmlReservedChar(GetSourceWaterHardnessXML(SourceWaterHardnessData)));
            sb.Append("</Data>");
            #endregion

            #region Source Water Hardness - Service Type
            sb.Append("<Data Name=\"ServiceType\">");
            sb.Append(EscapeXmlReservedChar(GetSourceWaterHardnessServiceTypeXML(ServiceTypeData)));
            sb.Append("</Data>");
            #endregion
            #region Discount
            sb.Append("<Data Name=\"Discount\">");
            sb.Append(EscapeXmlReservedChar(GetDiscountDataXML(DiscountData)));
            sb.Append("</Data>");
            #endregion

            #region Discount Accessories
            sb.Append("<Data Name=\"DiscountData_ACS\">");
            sb.Append(EscapeXmlReservedChar(GetDiscountAcsDataXML(DiscountData_ACS)));
            sb.Append("</Data>");
            #endregion

            #region Discount Manual
            sb.Append("<Data Name=\"DiscountData_MNU\">");
            sb.Append(EscapeXmlReservedChar(GetDiscountMnuDataXML(DiscountData_MNU)));
            sb.Append("</Data>");
            #endregion


            #region DiscountReason
            sb.Append("<Data Name=\"DiscountReason\">");
            sb.Append(EscapeXmlReservedChar(GetDiscountReasonDataXML(DiscountReasonData)));
            sb.Append("</Data>");
            #endregion


            #region Paymnet Gateway

            // Payment Process
            //sb.Append("<Data Name=\"PaymentProcess\">");
            //sb.Append(EscapeXmlReservedChar(GetPaymentProcessDataXML(PaymentProcessData)));
            //sb.Append("</Data>");

            //// Payment Type
            //sb.Append("<Data Name=\"PaymentType\">");
            //sb.Append(EscapeXmlReservedChar(GetPaymentTypeDataXML(PaymentTypeData)));
            //sb.Append("</Data>");

            //// Payment Mode
            //sb.Append("<Data Name=\"PaymentMode\">");
            //sb.Append(EscapeXmlReservedChar(GetPaymentModeDataXML(PaymentModeData)));
            //sb.Append("</Data>");


            // Payment sub Mode
            sb.Append("<Data Name=\"PaymentSubMode\">");
            sb.Append(EscapeXmlReservedChar(GetPaymentSubModeDataXML(PaymentSubModeData)));
            sb.Append("</Data>");

            ////Payment EMI Duration
            //sb.Append("<Data Name=\"PaymentEMIDuration\">");
            //sb.Append(EscapeXmlReservedChar(GetPaymentSubModeDataXML(PaymentEMIDurationData)));
            //sb.Append("</Data>");


            #endregion

            #region Attendance

            //// Attendance Type
            //sb.Append("<Data Name=\"AttendanceType\">");
            //sb.Append(EscapeXmlReservedChar(GetAttendanceTypeDataXML(dtAttType)));
            //sb.Append("</Data>");

            //// Leave Type
            //sb.Append("<Data Name=\"LeaveType\">");
            //sb.Append(EscapeXmlReservedChar(GetLeaveTypeDataXML(dtLeaveType)));
            //sb.Append("</Data>");

            #endregion

            //ServiceType
            sb.Append("<Data Name=\"TCRServiceTypeData\">");
            sb.Append(EscapeXmlReservedChar(GetTCRServiceTypeDataXML(TCRServiceTypeData)));
            sb.Append("</Data>");

            //DiscountMatrix
            sb.Append("<Data Name=\"TCRDiscountMatrixData\">");
            sb.Append(EscapeXmlReservedChar(GetTCRDiscountMatrixXML(TCRDiscountMatrixData)));
            sb.Append("</Data>");

            //TCRChargeData
            //sb.Append("<Data Name=\"TCRChargeData\">");
            //sb.Append(EscapeXmlReservedChar(GetTCRChargeXML(TCRChargeData)));
            //sb.Append("</Data>");

            sb.Append("</SyncData>");

            return sb.ToString();
        }

        #region New TCR CHANGES 06 Dec 2019

        String GetTCRServiceTypeDataXML(DataTable TCRServiceTypeData)
        {
            StringBuilder sb = new StringBuilder();
            StringBuilder modelList = new StringBuilder();

            sb.Append("<?xml version=\"1.0\"?>");
            sb.Append("<DataList Name=\"TCRServiceTypeData\">");

            for (int i = 0; i < TCRServiceTypeData.Rows.Count; i++)
            {
                sb.Append("<TCRServiceTypeData Key=\"" + EscapeXmlReservedChar(TCRServiceTypeData.Rows[i]["ID"].ToString()) + "\" Value=\"" + EscapeXmlReservedChar(TCRServiceTypeData.Rows[i]["SERVICETYPE"].ToString()) + "\">" + "</TCRServiceTypeData>");

            }
            sb.Append("</DataList>");

            return sb.ToString();
        }


        String GetTCRChargeXML(DataTable TCRChargeData)
        {
            File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/TCRChargeDataList" + ".txt"), "\nData:-------rows--------\n" + Convert.ToInt64(TCRChargeData.Rows.Count));
            StringBuilder sb = new StringBuilder();
            StringBuilder modelList = new StringBuilder();

            sb.Append("<?xml version=\"1.0\"?>");
            sb.Append("<DataList Name=\"TCRChargeDataList\">");

            foreach (DataRow rowsModel in TCRChargeData.Rows)
            {
                sb.Append("<TCRChargeData MODEL_CODE=\"" + EscapeXmlReservedChar(rowsModel["MODEL_CODE"].ToString()) +
                    "\" ACCESSORY_AMT=\"" + EscapeXmlReservedChar(rowsModel["ACCESSORY_AMT"].ToString()) +
                    "\" INSPECTION_AMT=\"" + EscapeXmlReservedChar(rowsModel["INSPECTION_AMT"].ToString()) +
                    "\" LABOR_AMOUNT_CI=\"" + EscapeXmlReservedChar(rowsModel["LABOR_AMOUNT_CI"].ToString()) +
                    "\" LABOR_AMOUNT_IH=\"" + EscapeXmlReservedChar(rowsModel["LABOR_AMOUNT_IH"].ToString()) +
                    "\" GAS_AMOUNT_CI=\"" + EscapeXmlReservedChar(rowsModel["GAS_AMOUNT_CI"].ToString()) +
                    "\" GAS_AMOUNT_IH=\"" + EscapeXmlReservedChar(rowsModel["GAS_AMOUNT_IH"].ToString()) +
                    "\" TPT_AMOUNT_CI=\"" + EscapeXmlReservedChar(rowsModel["TPT_AMOUNT_CI"].ToString()) +
                    "\" TPT_AMOUNT_IH=\"" + EscapeXmlReservedChar(rowsModel["TPT_AMOUNT_IH"].ToString()) +
                    "\" OTHER_AMOUNT_CI_IH=\"" + EscapeXmlReservedChar(rowsModel["OTHER_AMOUNT_CI_IH"].ToString()) + "\" />");
            }
            sb.Append("</DataList>");

            return sb.ToString();
        }

        String GetTCRDiscountMatrixXML(DataTable TCRDiscountMatrixData)
        {
            StringBuilder sb = new StringBuilder();
            StringBuilder modelList = new StringBuilder();

            sb.Append("<?xml version=\"1.0\"?>");
            sb.Append("<DataList Name=\"TCRDiscountMatrixList\">");

            foreach (DataRow rowsModel in TCRDiscountMatrixData.Rows)
            {
                sb.Append("<DiscountMatrix ID=\"" + EscapeXmlReservedChar(rowsModel["ID"].ToString()) +
                    "\" APPROVAL=\"" + EscapeXmlReservedChar(rowsModel["APPROVAL"].ToString()) +
                    "\" LABOR=\"" + EscapeXmlReservedChar(rowsModel["LABOR"].ToString()) +
                    "\" OP_LABOR=\"" + EscapeXmlReservedChar(rowsModel["OP_LABOR"].ToString()) +
                    "\" PART=\"" + EscapeXmlReservedChar(rowsModel["PART"].ToString()) +
                    "\" OP_PART=\"" + EscapeXmlReservedChar(rowsModel["OP_PART"].ToString()) +
                    "\" GAS=\"" + EscapeXmlReservedChar(rowsModel["GAS"].ToString()) +
                    "\" OP_GAS=\"" + EscapeXmlReservedChar(rowsModel["OP_GAS"].ToString()) +
                    "\" OTHERS=\"" + EscapeXmlReservedChar(rowsModel["OTHERS"].ToString()) +
                    "\" OP_OTHERS=\"" + EscapeXmlReservedChar(rowsModel["OP_OTHERS"].ToString()) +
                    "\" MAXAMOUNT=\"" + EscapeXmlReservedChar(rowsModel["MAXAMOUNT"].ToString()) +
                    "\" OP_MAXAMOUNT=\"" + EscapeXmlReservedChar(rowsModel["OP_MAXAMOUNT"].ToString()) + "\" />");
            }
            sb.Append("</DataList>");

            return sb.ToString();
        }

        //String GetTCRDiscountMatrixXML(DataTable TCRDiscountMatrixData)
        //{
        //    StringBuilder sb = new StringBuilder();
        //    StringBuilder modelList = new StringBuilder();

        //    sb.Append("<?xml version=\"1.0\"?>");
        //    sb.Append("<DataList Name=\"TCRDiscountMatrixList\">");

        //    foreach (DataRow rowsModel in TCRDiscountMatrixData.Rows)
        //    {
        //        sb.Append("<DiscountMatrix ID=\"" + EscapeXmlReservedChar(rowsModel["ID"].ToString()) +
        //            "\" APPROVAL=\"" + EscapeXmlReservedChar(rowsModel["APPROVAL"].ToString()) +
        //            "\" LABOR=\"" + EscapeXmlReservedChar(rowsModel["LABOR"].ToString()) +
        //            "\" OP_LABOR=\"" + EscapeXmlReservedChar(rowsModel["OP_LABOR"].ToString()) +
        //            "\" PART=\"" + EscapeXmlReservedChar(rowsModel["PART"].ToString()) +
        //            "\" OP_PART=\"" + EscapeXmlReservedChar(rowsModel["OP_PART"].ToString()) +
        //            "\" GAS=\"" + EscapeXmlReservedChar(rowsModel["GAS"].ToString()) +
        //            "\" OP_GAS=\"" + EscapeXmlReservedChar(rowsModel["OP_GAS"].ToString()) +
        //            "\" OTHERS=\"" + EscapeXmlReservedChar(rowsModel["OTHERS"].ToString()) +
        //            "\" OP_OTHERS=\"" + EscapeXmlReservedChar(rowsModel["OP_OTHERS"].ToString()) +
        //            "\" MAXAMOUNT=\"" + EscapeXmlReservedChar(rowsModel["MAXAMOUNT"].ToString()) +
        //            "\" OP_MAXAMOUNT=\"" + EscapeXmlReservedChar(rowsModel["OP_MAXAMOUNT"].ToString()) + "\" />");
        //    }
        //    sb.Append("</DataList>");

        //    return sb.ToString();
        //}

        #endregion

        String GetProductDetailsXML(DataTable ProductDetailsTable)
        {
            StringBuilder sb = new StringBuilder();
            StringBuilder modelList = new StringBuilder();

            sb.Append("<?xml version=\"1.0\"?>");
            sb.Append("<DataList Name=\"ProductDetails\">");

            for (int i = 0; i < ProductDetailsTable.Rows.Count; i++)
            {
                sb.Append("<Product Name=\"" + EscapeXmlReservedChar(ProductDetailsTable.Rows[i]["Product"].ToString()) + "\">");
                sb.Append("</Product>");
            }

            //foreach (DataRow rowsProduct in ProductListTable.Rows)
            //{
            //    sb.Append("<Product Id=\"" + EscapeXmlReservedChar(rowsProduct["PRODUCT1_CODE"].ToString()) + "\" Name=\"" + EscapeXmlReservedChar(rowsProduct["MODEL_DESC"].ToString()) + "\">");
            //    sb.Append("</Product>");
            //}
            sb.Append("</DataList>");

            return sb.ToString();
        }

        String GetSourceWaterHardnessXML(DataTable SourceWaterHardnessTable)
        {
            StringBuilder sb = new StringBuilder();
            StringBuilder modelList = new StringBuilder();
            sb.Append("<?xml version=\"1.0\"?>");
            sb.Append("<DataList Name=\"SourceWaterHardnessDetails\">");
            for (int i = 0; i < SourceWaterHardnessTable.Rows.Count; i++)
            {
                sb.Append("<Product Value=\"" + EscapeXmlReservedChar(SourceWaterHardnessTable.Rows[i]["PPM_VALUE"].ToString()) + "\" Display=\"" + EscapeXmlReservedChar(SourceWaterHardnessTable.Rows[i]["PPM_DETAIL"].ToString()) + "\">");
                sb.Append("</Product>");
            }
            sb.Append("</DataList>");
            return sb.ToString();
        }

        String GetDiscountDataXML(DataTable DiscountData)
        {
            StringBuilder sb = new StringBuilder();
            StringBuilder modelList = new StringBuilder();

            sb.Append("<?xml version=\"1.0\"?>");
            sb.Append("<DataList Name=\"DiscountData\">");

            for (int i = 0; i < DiscountData.Rows.Count; i++)
            {
                sb.Append("<DiscountData Key=\"" + EscapeXmlReservedChar(DiscountData.Rows[i]["ID"].ToString()) + "\" Value=\"" + EscapeXmlReservedChar(DiscountData.Rows[i]["DISCOUNT_PERCENTAGE"].ToString()) + "\">" + "</DiscountData>");
               // sb.Append("</DiscountData>");
            }
            sb.Append("</DataList>");

            return sb.ToString();
        }

        String GetDiscountAcsDataXML(DataTable DiscountData_ACS)
        {
            StringBuilder sb = new StringBuilder();
            StringBuilder modelList = new StringBuilder();

            sb.Append("<?xml version=\"1.0\"?>");
            sb.Append("<DataList Name=\"DiscountData_ACS\">");

            for (int i = 0; i < DiscountData_ACS.Rows.Count; i++)
            {
                sb.Append("<DiscountData_ACS Key=\"" + EscapeXmlReservedChar(DiscountData_ACS.Rows[i]["ID"].ToString()) + "\" Value=\"" + EscapeXmlReservedChar(DiscountData_ACS.Rows[i]["DISCOUNT_PERCENTAGE"].ToString()) + "\">" + "</DiscountData_ACS>");
                // sb.Append("</DiscountData>");
            }
            sb.Append("</DataList>");

            return sb.ToString();
        }
        String GetDiscountMnuDataXML(DataTable DiscountData_MNU)
        {
            StringBuilder sb = new StringBuilder();
            StringBuilder modelList = new StringBuilder();

            sb.Append("<?xml version=\"1.0\"?>");
            sb.Append("<DataList Name=\"DiscountData_MNU\">");

            for (int i = 0; i < DiscountData_MNU.Rows.Count; i++)
            {
                sb.Append("<DiscountData_MNU Key=\"" + EscapeXmlReservedChar(DiscountData_MNU.Rows[i]["ID"].ToString()) + "\" Value=\"" + EscapeXmlReservedChar(DiscountData_MNU.Rows[i]["DISCOUNT_PERCENTAGE"].ToString()) + "\">" + "</DiscountData_MNU>");
                // sb.Append("</DiscountData>");
            }
            sb.Append("</DataList>");

            return sb.ToString();
        }
        String GetDiscountReasonDataXML(DataTable DiscountReasonData)
        {
            StringBuilder sb = new StringBuilder();
            StringBuilder modelList = new StringBuilder();

            sb.Append("<?xml version=\"1.0\"?>");
            sb.Append("<DataList Name=\"DiscountReason\">");

            for (int i = 0; i < DiscountReasonData.Rows.Count; i++)
            {
                sb.Append("<DiscountReasonData Key=\"" + EscapeXmlReservedChar(DiscountReasonData.Rows[i]["ID"].ToString()) + "\" Value=\"" + EscapeXmlReservedChar(DiscountReasonData.Rows[i]["DISCOUNT_REASON"].ToString()) + "\">" + "</DiscountReasonData>");
                //sb.Append("</DiscountReasonData>");
            }
            sb.Append("</DataList>");

            return sb.ToString();
        }

        #region Payment Gateway
        /// <summary>
        /// Getting Process like completed, pending etc.
        /// </summary>
        /// <param name="PaymentProcessData"></param>
        /// <returns></returns>
        //String GetPaymentProcessDataXML(DataTable PaymentProcessData)
        //{
        //    StringBuilder sb = new StringBuilder();
        //    StringBuilder modelList = new StringBuilder();

        //    sb.Append("<?xml version=\"1.0\"?>");
        //    sb.Append("<DataList Name=\"PaymentProcessData\">");

        //    for (int i = 0; i < PaymentProcessData.Rows.Count; i++)
        //    {
        //        sb.Append("<PaymentProcessData Key=\"" + EscapeXmlReservedChar(PaymentProcessData.Rows[i]["ID"].ToString()) + "\" Value=\"" + EscapeXmlReservedChar(PaymentProcessData.Rows[i]["PROCESS"].ToString()) + "\">" + "</PaymentProcessData>");
                
        //    }
        //    sb.Append("</DataList>");

        //    return sb.ToString();
        //}

        ///// <summary>
        ///// Getting Payment type like cash/cheque/digital etc.
        ///// </summary>
        ///// <param name="PaymentProcessData"></param>
        ///// <returns></returns>
        //String GetPaymentTypeDataXML(DataTable PaymentProcessData)
        //{
        //    StringBuilder sb = new StringBuilder();
        //    StringBuilder modelList = new StringBuilder();

        //    sb.Append("<?xml version=\"1.0\"?>");
        //    sb.Append("<DataList Name=\"PaymentTypeData\">");

        //    for (int i = 0; i < PaymentProcessData.Rows.Count; i++)
        //    {
        //        sb.Append("<PaymentTypeData Key=\"" + EscapeXmlReservedChar(PaymentProcessData.Rows[i]["ID"].ToString()) + "\" Value=\"" + EscapeXmlReservedChar(PaymentProcessData.Rows[i]["PAYMENTTYPE"].ToString()) + "\">" + "</PaymentTypeData>");
                
        //    }
        //    sb.Append("</DataList>");

        //    return sb.ToString();
        //}

        ///// <summary>
        ///// Getting Payment Mode like Credit card/Debit card/Net banking etc.
        ///// </summary>
        ///// <param name="PaymentProcessData"></param>
        ///// <returns></returns>
        //String GetPaymentModeDataXML(DataTable PaymentModeData)
        //{
        //    StringBuilder sb = new StringBuilder();
        //    StringBuilder modelList = new StringBuilder();

        //    sb.Append("<?xml version=\"1.0\"?>");
        //    sb.Append("<DataList Name=\"PaymentModeData\">");

        //    for (int i = 0; i < PaymentModeData.Rows.Count; i++)
        //    {
        //        sb.Append("<PaymentModeData Key=\"" + EscapeXmlReservedChar(PaymentModeData.Rows[i]["ID"].ToString()) + "\" Value=\"" + EscapeXmlReservedChar(PaymentModeData.Rows[i]["PAYMENTTYPE"].ToString()) + "\">" + "</PaymentModeData>");
                
        //    }
        //    sb.Append("</DataList>");

        //    return sb.ToString();
        //}


        /// <summary>
        /// Getting Sub mode like EMI/Non EMI etc.
        /// </summary>
        /// <param name="PaymentProcessData"></param>
        /// <returns></returns>
        String GetPaymentSubModeDataXML(DataTable PaymentSubModeData)
        {
            StringBuilder sb = new StringBuilder();
            StringBuilder modelList = new StringBuilder();

            sb.Append("<?xml version=\"1.0\"?>");
            sb.Append("<DataList Name=\"PaymentModeData\">");

            for (int i = 0; i < PaymentSubModeData.Rows.Count; i++)
            {
                sb.Append("<PaymentSubModeData Key=\"" + EscapeXmlReservedChar(PaymentSubModeData.Rows[i]["ID"].ToString()) + "\" PAYMENT_CODE=\"" + EscapeXmlReservedChar(PaymentSubModeData.Rows[i]["PAYMENT_CODE"].ToString()) + "\" Value=\"" + EscapeXmlReservedChar(PaymentSubModeData.Rows[i]["PAYMENTSUBMODE"].ToString()) + "\">" + "</PaymentSubModeData>");

            }
            sb.Append("</DataList>");

            return sb.ToString();
        }

        ///// <summary>
        ///// Getting EMI Duration(3m/6M/9M/12M).
        ///// </summary>
        ///// <param name="PaymentProcessData"></param>
        ///// <returns></returns>
        //String GetPaymentEMIDurationDataXML(DataTable PaymentEMIDurationData)
        //{
        //    StringBuilder sb = new StringBuilder();
        //    StringBuilder modelList = new StringBuilder();

        //    sb.Append("<?xml version=\"1.0\"?>");
        //    sb.Append("<DataList Name=\"PaymentEMIDurationData\">");

        //    for (int i = 0; i < PaymentEMIDurationData.Rows.Count; i++)
        //    {
        //        sb.Append("<PaymentEMIDurationData Key=\"" + EscapeXmlReservedChar(PaymentEMIDurationData.Rows[i]["ID"].ToString()) + "\" Value=\"" + EscapeXmlReservedChar(PaymentEMIDurationData.Rows[i]["EMI"].ToString()) + "\">" + "</PaymentEMIDurationData>");               
        //    }
        //    sb.Append("</DataList>");

        //    return sb.ToString();
        //}

        #endregion

        #region Attendance/Leave

        /// <summary>
        /// This is for getting attendance Type in sync.
        /// </summary>
        /// <param name="AttTypeData"></param>
        /// <returns></returns>
        //String GetAttendanceTypeDataXML(DataTable AttTypeData)
        //{
        //    StringBuilder sb = new StringBuilder();
        //    StringBuilder modelList = new StringBuilder();

        //    sb.Append("<?xml version=\"1.0\"?>");
        //    sb.Append("<DataList Name=\"AttendanceTypeData\">");

        //    for (int i = 0; i < AttTypeData.Rows.Count; i++)
        //    {
        //        sb.Append("<AttendanceTypeData Key=\"" + EscapeXmlReservedChar(AttTypeData.Rows[i]["ID"].ToString()) + "\" Value=\"" + EscapeXmlReservedChar(AttTypeData.Rows[i]["ATTENDANCE_TYPE"].ToString()) + "\">" + "</AttendanceTypeData>");
        //    }
        //    sb.Append("</DataList>");

        //    return sb.ToString();
        //}

        //string GetLeaveTypeDataXML(DataTable LeaveType)
        //{
        //    StringBuilder sb = new StringBuilder();
        //    StringBuilder modelList = new StringBuilder();

        //    sb.Append("<?xml version=\"1.0\"?>");
        //    sb.Append("<DataList Name=\"LeaveTypeData\">");
        //    for (int i = 0; i < LeaveType.Rows.Count; i++)
        //    {
        //        sb.Append("<LeaveTypeData Id=\"" + EscapeXmlReservedChar(LeaveType.Rows[i]["ID"].ToString()) +
        //            "\" LEAVE_TYPE=\"" + EscapeXmlReservedChar(LeaveType.Rows[i]["LEAVE_TYPE"].ToString()) +
        //            "\" DESCRIPTION=\"" + EscapeXmlReservedChar(LeaveType.Rows[i]["DESCRIPTION"].ToString()) + "\" />");
        //    }

        //    return sb.ToString();
        //}

        #endregion

        String GetSourceWaterHardnessServiceTypeXML(DataTable SourceWaterHardnessServiceTypeTable)
        {
            StringBuilder sb = new StringBuilder();
            StringBuilder modelList = new StringBuilder();

            sb.Append("<?xml version=\"1.0\"?>");
            sb.Append("<DataList Name=\"ServiceType\">");

            for (int i = 0; i < SourceWaterHardnessServiceTypeTable.Rows.Count; i++)
            {
                sb.Append("<ServiceTypeData Key=\"" + EscapeXmlReservedChar(SourceWaterHardnessServiceTypeTable.Rows[i]["ST_KEY"].ToString()) + "\" Value=\"" + EscapeXmlReservedChar(SourceWaterHardnessServiceTypeTable.Rows[i]["ST_VALUE"].ToString()) + "\">");
                sb.Append("</ServiceTypeData>");
            }

            sb.Append("</DataList>");

            return sb.ToString();
        }



        String GetStateDetailsXML(DataTable StateDetailsTable)
        {
            StringBuilder sb = new StringBuilder();
            StringBuilder modelList = new StringBuilder();

            StateDetailsTable.TableName = "StateDetails";

            sb.Append("<?xml version=\"1.0\"?>");
            sb.Append("<DataList Name=\"StateDetails\">");

            //string xmlString = string.Empty;
            //using (TextWriter writer = new StringWriter())
            //{
            //    StateDetailsTable.WriteXml(writer);
            //    sb.Append(writer.ToString());
            //}  
            string statenm = string.Empty;
            string statenm1 = string.Empty;
            string citynm = string.Empty;
            string citynm1 = string.Empty;

            for (int i = 0; i < StateDetailsTable.Rows.Count; i++)
            {
                if (i == 0)
                {
                    sb.Append("<State Name=\"" + EscapeXmlReservedChar(StateDetailsTable.Rows[i]["state_name"].ToString()) + '"' + ">");
                    sb.Append("<City Name=\"" + EscapeXmlReservedChar(StateDetailsTable.Rows[i]["city_name"].ToString()) + '"' + ">");
                    sb.Append("<Region Name=\"" + EscapeXmlReservedChar(StateDetailsTable.Rows[i]["Region"].ToString()) + '"' + ">");
                    sb.Append("<PostalCode Code=\"" + EscapeXmlReservedChar(StateDetailsTable.Rows[i]["postal_code"].ToString()) + '"' + "/>");
                    sb.Append("</Region>");
                    statenm1 = StateDetailsTable.Rows[i]["state_name"].ToString();
                }
                else
                {
                    statenm = StateDetailsTable.Rows[i]["state_name"].ToString();
                    //statenm1 = statenm;
                    citynm = StateDetailsTable.Rows[i]["City_name"].ToString();
                    citynm1 = citynm;
                    if (statenm1 == statenm)
                    {
                        for (int j = 1; j < StateDetailsTable.Rows.Count; j++)
                        {
                            if (i != 0 && j == 1)
                                j = i;
                            citynm = StateDetailsTable.Rows[j]["City_name"].ToString();

                            if (citynm1 == citynm)
                            {
                                sb.Append("<Region Name=\"" + EscapeXmlReservedChar(StateDetailsTable.Rows[j]["Region"].ToString()) + '"' + ">");
                                sb.Append("<PostalCode Code=\"" + EscapeXmlReservedChar(StateDetailsTable.Rows[j]["postal_code"].ToString()) + '"' + "/>");
                                sb.Append("</Region>");
                                i = j;
                            }
                            else
                            {
                                statenm = StateDetailsTable.Rows[j]["state_name"].ToString();
                                if (statenm != StateDetailsTable.Rows[j - 1]["state_name"].ToString())
                                {
                                    i = j;
                                    statenm = StateDetailsTable.Rows[j - 1]["state_name"].ToString();
                                    sb.Append("</City>");
                                    break;
                                }

                                citynm1 = citynm;
                                //sb.Append("</City>");
                                sb.Append("<City Name=\"" + EscapeXmlReservedChar(StateDetailsTable.Rows[j]["city_name"].ToString()) + '"' + ">");
                                sb.Append("<Region Name=\"" + EscapeXmlReservedChar(StateDetailsTable.Rows[j]["Region"].ToString()) + '"' + ">");
                                sb.Append("<PostalCode Code=\"" + EscapeXmlReservedChar(StateDetailsTable.Rows[j]["postal_code"].ToString()) + '"' + "/>");
                                sb.Append("</Region>");
                            }
                            citynm1 = citynm;
                        }
                        statenm1 = statenm;

                    }
                    else
                    {
                        sb.Append("</State>");
                        sb.Append("<State Name=\"" + EscapeXmlReservedChar(StateDetailsTable.Rows[i]["state_name"].ToString()) + '"' + ">");
                        sb.Append("<City Name=\"" + EscapeXmlReservedChar(StateDetailsTable.Rows[i]["city_name"].ToString()) + '"' + ">");
                        sb.Append("<Region Name=\"" + EscapeXmlReservedChar(StateDetailsTable.Rows[i]["Region"].ToString()) + '"' + ">");
                        sb.Append("<PostalCode Code=\"" + EscapeXmlReservedChar(StateDetailsTable.Rows[i]["postal_code"].ToString()) + '"' + "/>");
                        sb.Append("</Region>");

                        //statenm1 = StateDetailsTable.Rows[i]["state_name"].ToString();

                        for (int j = 1; j < StateDetailsTable.Rows.Count; j++)
                        {
                            if (i != 0 && j == 1)
                                j = i;
                            citynm = StateDetailsTable.Rows[j]["City_name"].ToString();

                            if (citynm1 == citynm)
                            {
                                sb.Append("<Region Name=\"" + EscapeXmlReservedChar(StateDetailsTable.Rows[j]["Region"].ToString()) + '"' + ">");
                                sb.Append("<PostalCode Code=\"" + EscapeXmlReservedChar(StateDetailsTable.Rows[j]["postal_code"].ToString()) + '"' + "/>");
                                sb.Append("</Region>");
                                i = j;
                            }
                            else
                            {
                                statenm = StateDetailsTable.Rows[j]["state_name"].ToString();
                                if (statenm != StateDetailsTable.Rows[j - 1]["state_name"].ToString())
                                {
                                    i = j;
                                    statenm = StateDetailsTable.Rows[j - 1]["state_name"].ToString();
                                    sb.Append("</City>");
                                    break;
                                }

                                citynm1 = citynm;
                                sb.Append("</City>");
                                sb.Append("<City Name=\"" + EscapeXmlReservedChar(StateDetailsTable.Rows[j]["city_name"].ToString()) + '"' + ">");
                                sb.Append("<Region Name=\"" + EscapeXmlReservedChar(StateDetailsTable.Rows[j]["Region"].ToString()) + '"' + ">");
                                sb.Append("<PostalCode Code=\"" + EscapeXmlReservedChar(StateDetailsTable.Rows[j]["postal_code"].ToString()) + '"' + "/>");
                                sb.Append("</Region>");
                            }
                            citynm1 = citynm;
                        }
                        statenm1 = statenm;
                        //sb.Append("</City>");
                    }
                }

            }

            //for (int i = 0; i < StateDetailsTable.Rows.Count; i++)
            //{
            //    if (i == 0)
            //    {
            //        sb.Append("<State Name=\"" + EscapeXmlReservedChar(StateDetailsTable.Rows[i]["state_name"].ToString()) + '"' + ">");
            //        sb.Append("<City Name=\"" + EscapeXmlReservedChar(StateDetailsTable.Rows[i]["city_name"].ToString()) + '"' + ">");
            //        sb.Append("<Region Name=\"" + EscapeXmlReservedChar(StateDetailsTable.Rows[i]["Region"].ToString()) + '"' + ">");
            //        sb.Append("<PostalCode Code=\"" + EscapeXmlReservedChar(StateDetailsTable.Rows[i]["postal_code"].ToString()) + '"' + "/>");
            //        sb.Append("</Region>");
            //    }
            //    else
            //    {
            //        if (StateDetailsTable.Rows[i]["state_name"].ToString() != StateDetailsTable.Rows[i - 1]["state_name"].ToString())
            //        {
            //            if (StateDetailsTable.Rows[i]["state_name"].ToString() != StateDetailsTable.Rows[i - 1]["state_name"].ToString())
            //            {
            //                sb.Append("<State Name=\"" + EscapeXmlReservedChar(StateDetailsTable.Rows[i]["state_name"].ToString()) + '"' + ">");
            //            }

            //            if (StateDetailsTable.Rows[i]["city_name"].ToString() != StateDetailsTable.Rows[i - 1]["city_name"].ToString())
            //            {
            //                if (StateDetailsTable.Rows[i]["city_name"].ToString() != StateDetailsTable.Rows[i - 1]["city_name"].ToString())
            //                {
            //                    sb.Append("<City Name=\"" + EscapeXmlReservedChar(StateDetailsTable.Rows[i]["city_name"].ToString()) + '"' + ">");
            //                }
            //                if (StateDetailsTable.Rows[i]["Region"] != StateDetailsTable.Rows[i - 1]["Region"])
            //                {
            //                    if (StateDetailsTable.Rows[i]["Region"] != StateDetailsTable.Rows[i - 1]["Region"])
            //                        sb.Append("<Region Name=\"" + EscapeXmlReservedChar(StateDetailsTable.Rows[i]["Region"].ToString()) + '"' + ">");
            //                    if (StateDetailsTable.Rows[i]["postal_code"] != StateDetailsTable.Rows[i - 1]["postal_code"])
            //                    {
            //                        sb.Append("<PostalCode Code=\"" + EscapeXmlReservedChar(StateDetailsTable.Rows[i]["postal_code"].ToString()) + '"' + "/>");
            //                        sb.Append("</Region>");
            //                        //sb.Append("</City>");
            //                        //sb.Append("</State>");
            //                    }
            //                }
            //            }
            //            else if (StateDetailsTable.Rows[i]["city_name"].ToString() == StateDetailsTable.Rows[i - 1]["city_name"].ToString())
            //            {
            //                if (StateDetailsTable.Rows[i]["Region"] != StateDetailsTable.Rows[i - 1]["Region"])
            //                {
            //                    if (StateDetailsTable.Rows[i]["Region"] != StateDetailsTable.Rows[i - 1]["Region"])
            //                        sb.Append("<Region Name=\"" + EscapeXmlReservedChar(StateDetailsTable.Rows[i]["Region"].ToString()) + '"' + ">");
            //                    if (StateDetailsTable.Rows[i]["postal_code"] != StateDetailsTable.Rows[i - 1]["postal_code"])
            //                    {
            //                        sb.Append("<PostalCode Code=\"" + EscapeXmlReservedChar(StateDetailsTable.Rows[i]["postal_code"].ToString()) + '"' + "/>");
            //                        sb.Append("</Region>");
            //                    }
            //                }
            //            }
            //                //sb.Append("</State>");

            //        }
            //        else
            //        {
            //            if (StateDetailsTable.Rows[i]["city_name"].ToString() != StateDetailsTable.Rows[i - 1]["city_name"].ToString())
            //            {
            //                if (StateDetailsTable.Rows[i]["city_name"].ToString() != StateDetailsTable.Rows[i - 1]["city_name"].ToString())
            //                {
            //                    sb.Append("</City>");
            //                    sb.Append("<City Name=\"" + EscapeXmlReservedChar(StateDetailsTable.Rows[i]["city_name"].ToString()) + '"' + ">");
            //                }
            //                if (StateDetailsTable.Rows[i]["Region"] != StateDetailsTable.Rows[i - 1]["Region"])
            //                {
            //                    if (StateDetailsTable.Rows[i]["Region"] != StateDetailsTable.Rows[i - 1]["Region"])
            //                        sb.Append("<Region Name=\"" + EscapeXmlReservedChar(StateDetailsTable.Rows[i]["Region"].ToString()) + '"' + ">");
            //                    if (StateDetailsTable.Rows[i]["postal_code"] != StateDetailsTable.Rows[i - 1]["postal_code"])
            //                    {
            //                        sb.Append("<PostalCode Code=\"" + EscapeXmlReservedChar(StateDetailsTable.Rows[i]["postal_code"].ToString()) + '"' + "/>");
            //                        sb.Append("</Region>");
            //                        sb.Append("</City>");
            //                        //sb.Append("</State>");
            //                    }
            //                }
            //            }
            //            else if (StateDetailsTable.Rows[i]["city_name"].ToString() == StateDetailsTable.Rows[i - 1]["city_name"].ToString())
            //            {
            //                if (StateDetailsTable.Rows[i]["Region"] != StateDetailsTable.Rows[i - 1]["Region"])
            //                {
            //                    if (StateDetailsTable.Rows[i]["Region"] != StateDetailsTable.Rows[i - 1]["Region"])
            //                        sb.Append("<Region Name=\"" + EscapeXmlReservedChar(StateDetailsTable.Rows[i]["Region"].ToString()) + '"' + ">");
            //                    if (StateDetailsTable.Rows[i]["postal_code"] != StateDetailsTable.Rows[i - 1]["postal_code"])
            //                    {
            //                        sb.Append("<PostalCode Code=\"" + EscapeXmlReservedChar(StateDetailsTable.Rows[i]["postal_code"].ToString()) + '"' + "/>");
            //                        sb.Append("</Region>");
            //                    }
            //                }
            //            }
            //                //sb.Append("</State>");


            //        }
            //    }//main else part close
            //}
            sb.Append("</City>");
            sb.Append("</State>");

            sb.Append("</DataList>");

            return sb.ToString();
        }

        private void ErrorMessageXML(String Message)
        {
            g_XMLMessageResponse = "<ERROR>" + Message + "</ERROR>";
        }

        void GetDashBoardMessageInfo(OracleConnection Connection, String LOGINID)
        {
            try
            {
                //OracleCommand command = new OracleCommand("SELECT MESSAGE, DASHBOARD From LG_USER_MESSAGE_INFO WHERE Upper(LOGINID) = :LOGINID ");
                //command.Parameters.AddWithValue(":LOGINID", OracleType.VarChar).Value = LOGINID.ToUpper();

                //DataTable table = DataClass.GetData(command, Connection);

                //if (table.Rows.Count > 0)
                //{
                //    MESSAGE = table.Rows[0]["MESSAGE"].ToString();
                //    DASHBOARD = table.Rows[0]["DASHBOARD"].ToString();
                //}
                //else
                //{
                MESSAGE = "Logged in successfully.";
                DASHBOARD = " ";
                //}
            }
            catch (Exception e)
            {
                ErrorMessageXML(e.Message.ToString());
            }
        }

        private string getUserDetail(string LoginId, OracleConnection conn)
        {
            try
            {
                OracleCommand command = new OracleCommand("select FIRST_NAME||' '||LAST_NAME as NAME,MOBILE_NO,GERP_SHIPTO_CODE,BRANCH from CSNET_MOBILE_USER_MASTER_V Where Upper(EMPLOYEE_NO) = :EMPLOYEE_NO and Upper(DELETE_FLAG)='F' and Upper(DISABLE_FLAG)='F'");
                command.Parameters.AddWithValue(":EMPLOYEE_NO", OracleType.VarChar).Value = LoginId.ToUpper();

                DataTable table = DataClass.GetData(command, conn);
                if (table.Rows.Count > 0)
                {
                    EMPLOYEENAME = table.Rows[0]["NAME"].ToString();
                    GERP_SHIPTO_CODE = table.Rows[0]["GERP_SHIPTO_CODE"].ToString();
                    BRANCH = table.Rows[0]["BRANCH"].ToString();
                    MOBILENUMBER = table.Rows[0]["MOBILE_NO"].ToString();
                }
                else
                    return null;

                //OracleCommand command1 = new OracleCommand("Select * From tb_profile_mobile_v where resourceid = :resourceid");
                //command1.Parameters.AddWithValue(":resourceid", OracleType.Number).Value = resourceUserId;

                //DataTable table1 = DataClass.GetData(command1, conn);
                string UserDetail = "";
                //if (table1.Rows.Count > 0)
                //    UserDetail = table1.Rows[0]["UserDetail"].ToString();

                return UserDetail;
            }
            catch (Exception e)
            {
                ErrorMessageXML(e.Message.ToString());
                return null;
            }
        }

        public string GetAuthenticationXML(OracleConnection Con, bool valid, string UserDetail)
        {
            try
            {
                DataSet Nextds = new DataSet();
                StringBuilder sb = new StringBuilder();

                if (valid)
                {
                    sb.Append("<?xml version=\"1.0\"?>");
                    sb.Append("<ServerResponse>");

                    sb.Append("<Result>");
                    if (valid)
                        sb.Append("SUCCESS");
                    else
                        sb.Append("FAIL");
                    sb.Append("</Result>");

                    sb.Append("<Message>" + EscapeXmlReservedChar(MESSAGE));
                    sb.Append("</Message>");

                    sb.Append("<Dashboard>" + EscapeXmlReservedChar(DASHBOARD));
                    sb.Append("</Dashboard>");

                    sb.Append("<Mobile>" + EscapeXmlReservedChar(MOBILENUMBER) + "</Mobile>");

                    sb.Append("<Name>" + EscapeXmlReservedChar(EMPLOYEENAME) + "</Name>");

                    sb.Append("<Branch>" + EscapeXmlReservedChar(BRANCH) + "</Branch>");

                    sb.Append("<GERP_SHIPTO_CODE>" + EscapeXmlReservedChar(GERP_SHIPTO_CODE) + "</GERP_SHIPTO_CODE>");

                    sb.Append("<ImagePostUrl>" + EscapeXmlReservedChar(ImagePostUrl) + "</ImagePostUrl>");

                    sb.Append("</ServerResponse>");
                }
                else
                {
                    sb.Append("FAIL");
                }
                return sb.ToString();
            }
            catch (Exception ex)
            {
                //File.AppendAllText(Server.MapPath("~/XMLFiles/syncerr.txt"), "\nbranchid : " + ex.ToString());
                ErrorMessageXML(ex.Message.ToString());
                return "";
            }
        }

        String GetProductListXML(DataTable ProductListTable)
        {
            StringBuilder sb = new StringBuilder();
            StringBuilder modelList = new StringBuilder();

            sb.Append("<?xml version=\"1.0\"?>");
            sb.Append("<DataList Name=\"ProductDataList\">");

            for (int i = 0; i < ProductListTable.Rows.Count; i++)
            {
                sb.Append("<Product Id=\"" + EscapeXmlReservedChar(ProductListTable.Rows[i]["PRODUCT1_CODE"].ToString()) + "\" Name=\"" + EscapeXmlReservedChar(ProductListTable.Rows[i]["MODEL_DESC"].ToString()) + "\">");
                sb.Append("</Product>");
            }

            //foreach (DataRow rowsProduct in ProductListTable.Rows)
            //{
            //    sb.Append("<Product Id=\"" + EscapeXmlReservedChar(rowsProduct["PRODUCT1_CODE"].ToString()) + "\" Name=\"" + EscapeXmlReservedChar(rowsProduct["MODEL_DESC"].ToString()) + "\">");
            //    sb.Append("</Product>");
            //}
            sb.Append("</DataList>");

            return sb.ToString();
        }

        String GetModelListXML(DataTable ModelListTable)
        {
            StringBuilder sb = new StringBuilder();
            StringBuilder modelList = new StringBuilder();

            sb.Append("<?xml version=\"1.0\"?>");
            sb.Append("<DataList Name=\"ModelDataList\">");

            for (int i = 0; i < ModelListTable.Rows.Count; i++)
            {
                sb.Append("<Model Id=\"" + EscapeXmlReservedChar(ModelListTable.Rows[i]["MODEL_CODE"].ToString()) + "\" Product=\"" + EscapeXmlReservedChar(ModelListTable.Rows[i]["PRODUCT1_CODE"].ToString()) + "\" />");//Name=\"" + EscapeXmlReservedChar(ModelListTable.Rows[i]["MODEL_DESC"].ToString()) + "\" 
            }

            //foreach (DataRow rowsModel in ModelListTable.Rows)
            //{
            //    sb.Append("<Model Id=\"" + EscapeXmlReservedChar(rowsModel["MODEL_CODE"].ToString()) + "\" Product=\"" + EscapeXmlReservedChar(rowsModel["PRODUCT1_CODE"].ToString()) + "\" />");//Name=\"" + EscapeXmlReservedChar(rowsModel["MODEL_DESC"].ToString()) + "\" 
            //}
            sb.Append("</DataList>");

            return sb.ToString();
        }

        String GetProductModelListXML(DataTable ModelListTable)
        {
            StringBuilder sb = new StringBuilder();
            StringBuilder modelList = new StringBuilder();

            sb.Append("<?xml version=\"1.0\"?>");
            sb.Append("<DataList Name=\"ModelDataList\">");

            foreach (DataRow rowsModel in ModelListTable.Rows)
            {
                sb.Append("<Model Id=\"" + EscapeXmlReservedChar(rowsModel["MODEL_CODE"].ToString()) +
                    "\" Product=\"" + EscapeXmlReservedChar(rowsModel["PRODUCT1_CODE"].ToString()) +
                    "\" Process=\"" + EscapeXmlReservedChar(rowsModel["PROCESS"].ToString()) +
                    "\" Grade=\"" + EscapeXmlReservedChar(rowsModel["SERVICE_TECHNICAL_GRADE_CODE"].ToString()) + "\" />");
            }

            //foreach (DataRow rowsModel in ModelListTable.Rows)
            //{
            //    sb.Append("<Model Id=\"" + EscapeXmlReservedChar(rowsModel["MODEL_CODE"].ToString()) + "\" Product=\"" + EscapeXmlReservedChar(rowsModel["PRODUCT1_CODE"].ToString()) + "\" />");//Name=\"" + EscapeXmlReservedChar(rowsModel["MODEL_DESC"].ToString()) + "\" 
            //}
            sb.Append("</DataList>");

            return sb.ToString();
        }

        String GetTCRProductListXML(DataTable ProductListTable)
        {
            StringBuilder sb = new StringBuilder();
            StringBuilder modelList = new StringBuilder();

            sb.Append("<?xml version=\"1.0\"?>");
            sb.Append("<DataList Name=\"TCRProductDataList\">");

            for (int i = 0; i < ProductListTable.Rows.Count; i++)
            {
                sb.Append("<Product Id=\"" + EscapeXmlReservedChar(ProductListTable.Rows[i]["PRODUCT1_CODE"].ToString()) + "\" Name=\"" + EscapeXmlReservedChar(ProductListTable.Rows[i]["PRODUCT1_CODE_DESC"].ToString()) + "\">");
                sb.Append("</Product>");
            }

            //foreach (DataRow rowsProduct in ProductListTable.Rows)
            //{
            //    sb.Append("<Product Id=\"" + EscapeXmlReservedChar(rowsProduct["PRODUCT1_CODE"].ToString()) + "\" Name=\"" + EscapeXmlReservedChar(rowsProduct["PRODUCT1_CODE_DESC"].ToString()) + "\">");
            //    sb.Append("</Product>");
            //}
            sb.Append("</DataList>");

            return sb.ToString();
        }

        String GetTCRModelListXML(DataTable ModelListTable)
        {
            StringBuilder sb = new StringBuilder();
            StringBuilder modelList = new StringBuilder();

            sb.Append("<?xml version=\"1.0\"?>");
            sb.Append("<DataList Name=\"TCRModelDataList\">");

            for (int i = 0; i < ModelListTable.Rows.Count; i++)
            {
                sb.Append("<Model Id=\"" + EscapeXmlReservedChar(ModelListTable.Rows[i]["MODEL_CODE"].ToString()) + "\" Product=\"" + EscapeXmlReservedChar(ModelListTable.Rows[i]["PRODUCT1_CODE"].ToString()) + "\" />");//Name=\"" + EscapeXmlReservedChar(ModelListTable.Rows[i]["MODEL_DESC"].ToString()) + "\" 
            }

            //foreach (DataRow rowsModel in ModelListTable.Rows)
            //{
            //    sb.Append("<Model Id=\"" + EscapeXmlReservedChar(rowsModel["MODEL_CODE"].ToString()) + "\" Product=\"" + EscapeXmlReservedChar(rowsModel["PRODUCT1_CODE"].ToString()) + "\" />");//Name=\"" + EscapeXmlReservedChar(rowsModel["MODEL_DESC"].ToString()) + "\" 
            //}
            sb.Append("</DataList>");

            return sb.ToString();
        }

        String GetProductCheckListListXML(DataTable ProductListTable, DataTable ProductCheckListTable)
        {
            StringBuilder sb = new StringBuilder();
            StringBuilder modelList = new StringBuilder();

            sb.Append("<?xml version=\"1.0\"?>");
            sb.Append("<DataList Name=\"ProductCheckListDataList\">");

            //ArrayList listProduct = new ArrayList();
            for (int i = 0; i < ProductListTable.Rows.Count; i++)
            {
                //if (!listProduct.Contains(ProductListTable.Rows[i]["PRODUCT_CODE"].ToString() + "," + ProductListTable.Rows[i]["PROCESS"].ToString())
                //    && ((ProductListTable.Rows[i]["PROCESS"].ToString() == "BOTH") ? (!listProduct.Contains(ProductListTable.Rows[i]["PRODUCT_CODE"].ToString() + ",AMC")
                //    && !listProduct.Contains(ProductListTable.Rows[i]["PRODUCT_CODE"].ToString() + ",TCR")) : true)
                //       && !listProduct.Contains(ProductListTable.Rows[i]["PRODUCT_CODE"].ToString() + ",BOTH"))
                //{
                //listProduct.Add(ProductListTable.Rows[i]["PRODUCT1_CODE"].ToString() + "," + ProductListTable.Rows[i]["PROCESS"].ToString());
                sb.Append("<Product Id=\"" + EscapeXmlReservedChar(ProductListTable.Rows[i]["PRODUCT_CODE"].ToString()) + "\" Name=\"" + EscapeXmlReservedChar(ProductListTable.Rows[i]["PRODUCT_DESC"].ToString()) + "\" Process=\"" + EscapeXmlReservedChar(ProductListTable.Rows[i]["PROCESS"].ToString()) + "\">");

                DataRow[] drProductCheckList = ProductCheckListTable.Select("PRODUCT='" + ProductListTable.Rows[i]["PRODUCT_CODE"].ToString().Trim() + "'");
                for (int j = 0; j < drProductCheckList.Count(); j++)
                    sb.Append("<CheckList Name=\"" + EscapeXmlReservedChar(drProductCheckList[j]["CHECKLIST"].ToString()) + "\" Product=\"" + EscapeXmlReservedChar(drProductCheckList[j]["PRODUCT"].ToString()) + "\" />");

                sb.Append("</Product>");
                //}
            }

            //for (int i = 0; i < ProductListTable.Rows.Count; i++)
            //{
            //    sb.Append("<Product Id=\"" + EscapeXmlReservedChar(ProductListTable.Rows[i]["PRODUCT1_CODE"].ToString()) + "\" Name=\"" + EscapeXmlReservedChar(ProductListTable.Rows[i]["PRODUCT1_CODE_DESC"].ToString()) + "\" Process=\"" + EscapeXmlReservedChar(ProductListTable.Rows[i]["PROCESS"].ToString()) + "\">");

            //    DataRow[] drProductCheckList = ProductCheckListTable.Select("PRODUCT='" + ProductListTable.Rows[i]["PRODUCT1_CODE"].ToString().Trim() + "'");
            //    for (int j = 0; j < drProductCheckList.Count(); j++)
            //        sb.Append("<CheckList Name=\"" + EscapeXmlReservedChar(drProductCheckList[j]["CHECKLIST"].ToString()) + "\" Product=\"" + EscapeXmlReservedChar(drProductCheckList[j]["PRODUCT"].ToString()) + "\" />");

            //    sb.Append("</Product>");
            //}

            sb.Append("</DataList>");

            return sb.ToString();
        }

        String GetBankListXML(DataTable BankTable)
        {
            StringBuilder sb = new StringBuilder();
            StringBuilder modelList = new StringBuilder();

            sb.Append("<?xml version=\"1.0\"?>");
            sb.Append("<DataList Name=\"BankDataList\">");

            for (int i = 0; i < BankTable.Rows.Count; i++)
            {
                sb.Append("<Bank Id=\"" + EscapeXmlReservedChar(BankTable.Rows[i]["BANK_NAME"].ToString()) + "\" Name=\"" + EscapeXmlReservedChar(BankTable.Rows[i]["BANK_NAME"].ToString()) + "\" />");
            }

            sb.Append("</DataList>");

            return sb.ToString();
        }

        String GetTCRTaxListXML(DataTable BankTable)
        {
            StringBuilder sb = new StringBuilder();
            StringBuilder modelList = new StringBuilder();

            sb.Append("<?xml version=\"1.0\"?>");
            sb.Append("<DataList Name=\"TCRTaxDataList\">");

            for (int i = 0; i < BankTable.Rows.Count; i++)
            {
                sb.Append("<TCRTax Id=\"" + EscapeXmlReservedChar(BankTable.Rows[i]["BANK_NAME"].ToString()) + "\" Name=\"" + EscapeXmlReservedChar(BankTable.Rows[i]["BANK_NAME"].ToString()) + "\" />");
            }

            sb.Append("</DataList>");

            return sb.ToString();
        }

        string EscapeXmlReservedChar(string str)
        {
            return str.Replace("&", "&amp;").Replace("\"", "&quot;").Replace("'", "&apos;").Replace("<", "&lt;").Replace(">", "&gt;");
        }

        bool SyncStatus(OracleConnection conn)
        {
            OracleCommand cmdSelectStatus = new OracleCommand();
            cmdSelectStatus.Parameters.AddWithValue(":LOGINID", OracleType.VarChar).Value = LoginId.ToUpper();
            cmdSelectStatus.CommandText = @"select * from SyncStatus where LOGINID=:LOGINID";
            DataTable dtSelectStatus = DataClass.GetData(cmdSelectStatus, conn);

            if (dtSelectStatus.Rows.Count > 0)
            {
                LastSyncDateString = dtSelectStatus.Rows[0]["MODIFICATIONDATE"].ToString();
                return true;
            }
            else
                return false;
        }
    }
}