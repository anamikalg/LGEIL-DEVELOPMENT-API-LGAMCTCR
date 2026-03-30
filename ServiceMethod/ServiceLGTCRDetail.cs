using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.OracleClient;
using System.Configuration;
using System.Data;
using System.IO;
using LGAMCTCR.Model;
using System.Reflection;
using System.Text;
using System.Net;
using Newtonsoft.Json;

namespace LGAMCTCR.ServiceMethod
{
    public class ServiceLGTCRDetail
    {
        public static string ConnectionString = ConfigurationManager.AppSettings["ConnectionString"];
        DateTime CurrentDate;
        byte[] imageData = null;
        string userBranchName = "";
        #region TCR
        public List<object> GetTcrListByUserId(string LoginId)
        {

            List<object> objList = new List<object>();
            DataTable table = new DataTable();
            try
            {
                OracleCommand command = new OracleCommand();
                command.Parameters.AddWithValue("IN_LOGINID", OracleType.VarChar).Value = LoginId.ToUpper();
                //command.CommandText = "SELECT RNO,ID,TCRNO,GROUPID,CUSTOMERNAME,ISAPPROVED,CAST(COUNT as varchar2(30))COUNT,REMARKS FROM (Select ROW_NUMBER() OVER (PARTITION BY tcr.ID ORDER BY tcr.ID) AS RNO,CAST(tcr.ID AS varchar2(30))ID,tcr.TCRNO,tcr.GROUPID,tcr.CUSTOMERNAME,NVL(tcr.ISAPPROVED,'')ISAPPROVED,(SELECT COUNT(*) FROM LG_TCR_DISC_APPROVED WHERE GROUPID=tcr.GROUPID)COUNT,app.REMARKS From LG_TCR tcr LEFT JOIN LG_TCR_DISC_APPROVED app ON app.GROUPID=tcr.GROUPID WHERE tcr.LOGINID=:LOGINID and tcr.ISAPPROVED IN('P','R','A') ) WHERE COUNT<4 and RNO=1 order by ISAPPROVED desc";
                command.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                command.CommandText = "GET_TCRLISTBYUSERID";
                command.CommandType = CommandType.StoredProcedure;
                table = DataClass.GetDataTable(command, ConnectionString);

                if (table != null && table.Rows.Count > 0)
                {
                    List<LGTCRByUser> lstOfTCR = ConvertTo<LGTCRByUser>(table);
                    objList.Add(lstOfTCR);

                }
                return objList;
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/GetTcrListByUserId" + LoginId + "_" + FormatDate(DateTime.Now) + ".txt"), "\nData:-------TCR List--------\n" + ex.Message + "\n" + ex.TargetSite + "\n" + ex.Source);
                return objList;
            }
        }
        public int GetRNPIsExist(string LoginId)
        {

            try
            {
                DataTable table = new DataTable();
                OracleCommand command = new OracleCommand();
                command.Parameters.AddWithValue("IN_LOGINID", OracleType.VarChar).Value = LoginId;
                command.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                command.CommandText = "GETRNPISEXIST";
                command.CommandType = CommandType.StoredProcedure;
                table = DataClass.GetDataTable(command, ConnectionString);
                int result = 20;

                return result;
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/GetTcrListByUserId" + LoginId + "_" + FormatDate(DateTime.Now) + ".txt"), "\nData:-------RNP NO Is Exist--------\n" + ex.Message + "\n" + ex.TargetSite + "\n" + ex.Source);
                return 0;
            }
        }
        public List<object> GetAMCListByUserId(string LoginId)
        {

            List<object> objList = new List<object>();
            DataTable table = new DataTable();
            try
            {
                OracleCommand command = new OracleCommand();
                command.Parameters.AddWithValue("IN_LOGINID", OracleType.VarChar).Value = LoginId.ToUpper();
                command.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                command.CommandText = "GET_AMCLISTBYUSERID";
                command.CommandType = CommandType.StoredProcedure;
                table = DataClass.GetDataTable(command, ConnectionString);

                if (table != null && table.Rows.Count > 0)
                {
                    List<LGAMCByUser> lstOfAMC = ConvertTo<LGAMCByUser>(table);
                    objList.Add(lstOfAMC);

                }
                return objList;
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/GetAMCListByUserId" + LoginId + "_" + FormatDate(DateTime.Now) + ".txt"), "\nData:-------TCR List--------\n" + ex.Message + "_" + table.Rows[0]["ID"] + "_" + table.Rows[0]["ID"].GetType());
                return objList;
            }
        }

        public List<object> GetTcrDetailByTcrNO(TCRInputParam InputParam)
        {
            List<object> objList = new List<object>();
            try
            {
                OracleCommand command = new OracleCommand();
                //command.Parameters.AddWithValue(":LOGINID", OracleType.VarChar).Value = InputParam.LoginId.ToUpper();
                //command.Parameters.AddWithValue(":GROUPID", OracleType.VarChar).Value = InputParam.GroupId.ToUpper();
                command.Parameters.AddWithValue(":TCRNO", OracleType.VarChar).Value = InputParam.TcrNo;
                command.CommandText = "SELECT CAST(ID AS varchar2(30))ID,GROUPID,LOGINID,NVL(TCRNO,'')TCRNO,NVL(CUSTOMERNAME,'')CUSTOMERNAME,NVL(ADDRESS,'')ADDRESS,NVL(PINCODE,'')PINCODE,NVL(p_encrypt.decrypt_ssn(PHONERESI),'')PHONERESI,NVL(p_encrypt.decrypt_ssn(MOBILENUMBER),'')MOBILENUMBER,JOBNO,NVL(SERIALNUMBER,'')SERIALNUMBER,NVL(PRODUCT,'')PRODUCT,NVL(MODEL,'')MODEL,NVL(IMEIRSN,'')IMEIRSN,CAST(NVL(VATCST,0) as varchar2(100))VATCST,CAST(NVL(TRANSPORTATIONCHARGES,0) as varchar2(100))TRANSPORTATIONCHARGES,CAST(NVL(SERVICECHARGES,0) as varchar(100))SERVICECHARGES,CAST(NVL(BSTAXPLUSCESS,0) as varchar2(100))BSTAXPLUSCESS,CAST(NVL(TOTAL,0) as varchar2(100))TOTAL,CUSTOMERSIGNATURE,p_encrypt.decrypt_ssn(EMAILID)EMAILID,NVL(PAYMENTMODE,'')PAYMENTMODE,NVL(BANKNAME,'')BANKNAME,NVL(CHEQUENO,'')CHEQUENO,CAST(NVL(CARDNO,0) as varchar2(100))CARDNO,NVL(TRANSACTIONNO,'')TRANSACTIONNO,NVL(GSTIN_NO,'')GSTIN_NO,CAST(DISCOUNTID as varchar2(100))DISCOUNTID,NVL(APPROVALID,'')APPROVALID,NVL(ISAPPROVED,'')ISAPPROVED,CAST(DISC_REASON_ID AS varchar2(30))DISC_REASON_ID,NVL(DISC_REMARKS,'')DISC_REMARKS,NVL(TOTAL_AMOUNT_WITHOUT_DISCOUNT,'')TOTAL_AMOUNT_WITHOUT_DISCOUNT,CAST(NVL(CESS,0) as varchar2(20))CESS,CAST(NVL(GASCHARGES,0) as varchar2(100))GASCHARGES,CAST(NVL(TRANSPORT_CHARGE_CESS,0) as varchar2(50))TRANSPORT_CHARGE_CESS,CAST(NVL(SERVICE_CHARGE_CESS,0) as varchar2(50))SERVICE_CHARGE_CESS,CAST(NVL(GASCHARGE_CESS,0) as varchar2(50))GASCHARGE_CESS,CAST(NVL(PART_DISC_ID,0) as varchar2(50))PART_DISC_ID,CAST(NVL(SERVICECHARGES,0) as varchar2(50))SERVICECHARGES,"
                    + "CAST(NVL(SERVICETYPEID,0) as varchar2(50))SERVICETYPEID,"
                    + "CAST(NVL(SERVICE_TAX_PERC,0) as varchar2(50))SERVICE_TAX_PERC,"
                                        + "CAST(NVL(SERVICE_DISC_ID,0) as varchar2(50))SERVICE_DISC_ID,"
                                        //+"CAST(NVL(GASCHARGES,0) as varchar2(50))GAS_CHARGES,"
                                        + "CAST(NVL(GAS_TAX_PERC,0) as varchar2(50))GAS_TAX_PERC,"
                                        + "CAST(NVL(GAS_DISC_ID,0) as varchar2(50))GAS_DISC_ID,"
                                        + "CAST(NVL(OTHERS_CHARGES,0) as varchar2(50))OTHERS_CHARGES,"
                                        + "CAST(NVL(OTHERS_DISC_ID,0) as varchar2(50))OTHERS_DISC_ID,"
                                        + "CAST(NVL(TOTAL_DISC_AMT,0) as varchar2(50))TOTAL_DISC_AMT,"
                                        //+"CAST(NVL(TRANSPORTATIONCHARGES,0) as varchar2(50))TRANSPORTATION_CHARGES,"                                        
                                        + "CAST(NVL(OTHERS_CHARGE_CESS,0) as varchar2(50))OTHERS_CHARGE_CESS,"
                                        + "CAST(NVL(TRANSPORTATION_TAX_PERC,0) as varchar2(50))TRANSPORTATION_TAX_PERC,"
                                        + "CAST(NVL(PART_CHARGE,0) as varchar2(50))PART_CHARGE,"
                                        + "CAST(NVL(PART_TAX_PERC,0) as varchar2(50))PART_TAX_PERC,"
                                        + "(SELECT usr.FIRST_NAME||' '||usr.LAST_NAME FROM CSNET_MOBILE_USER_MASTER_V usr WHERE usr.employee_no=APPROVALID)APPROVALNAME,"
                                        + "CAST(NVL(TRANSPORTATION_DISC_ID,0) as varchar2(50))TRANSPORTATION_DISC_ID,case when SERIALNUMBER = 'NULL' then 'yes' else 'no' end as missingserialnumber FROM LG_TCR WHERE TCRNO=:TCRNO";
                command.CommandType = CommandType.Text;
                DataTable tableTcr = DataClass.GetDataTable(command, ConnectionString);

                OracleCommand commandPart = new OracleCommand();
                commandPart.Parameters.AddWithValue(":GROUPID", OracleType.VarChar).Value = InputParam.GroupId;
                commandPart.CommandText = "SELECT GROUPID,PARTCODE,DESCRIPTION,CAST(QTY AS varchar2(30))QTY,CAST(UNITPRICE AS varchar2(30))UNITPRICE,CAST(AMOUNT AS varchar2(30))AMOUNT,CAST(TAX_RATE AS varchar2(30))TAXRATE,CAST(TAX_AMOUNT AS varchar2(30))TAXAMOUNT,CAST(TOTAL_AMOUNT AS varchar2(30))TOTALAMOUNT,CAST(CESSAMOUNT AS varchar2(30))CESSAMOUNT FROM LG_TCR_DETAIL WHERE GROUPID=:GROUPID";
                commandPart.CommandType = CommandType.Text;
                DataTable tablePart = DataClass.GetDataTable(commandPart, ConnectionString);

                if (tableTcr != null && tableTcr.Rows.Count > 0)
                {
                    List<LGTCRDetail> lstLGTCRDetail = ConvertTo<LGTCRDetail>(tableTcr);
                    objList.Add(lstLGTCRDetail);
                }
                if (tablePart != null && tableTcr.Rows.Count > 0)
                {
                    List<LGTCRPartPunch> lstLGTCRPartPunch = ConvertTo<LGTCRPartPunch>(tablePart);
                    objList.Add(lstLGTCRPartPunch);
                }

                return objList;
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/GetTcrDetailByTcrNO" + InputParam.LoginId + "_" + FormatDate(DateTime.Now) + ".txt"), "\nData:-------LG_TCR_DETAIL--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                return objList;
            }
        }

        public List<object> GetAMCDetailByGroupId(string GroupId)
        {

            List<object> objList = new List<object>();
            DataTable table = new DataTable();
            try
            {
                OracleCommand command = new OracleCommand();
                command.Parameters.AddWithValue("IN_GROUPID", OracleType.VarChar).Value = GroupId;
                command.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                command.CommandText = "GET_AMCLISTBYGROUPID";
                command.CommandType = CommandType.StoredProcedure;
                table = DataClass.GetDataTable(command, ConnectionString);

                if (table != null && table.Rows.Count > 0)
                {
                    List<LGAMCByGroupId> lstOfAMCDetail = ConvertTo<LGAMCByGroupId>(table);
                    objList.Add(lstOfAMCDetail);

                }
                return objList;
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/GetAMCListByGroupId_" + FormatDate(DateTime.Now) + ".txt"), "\nData:-------TCR List--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                return objList;
            }
        }



        public List<object> GetApprovalManager(string LoginId)
        {
            List<object> objList = new List<object>();
            try
            {
                OracleCommand command = new OracleCommand();
                command.Parameters.AddWithValue(":LOGINID", OracleType.VarChar).Value = LoginId.ToUpper();
                command.CommandText = "select t1.EMPLOYEE_NO as APPROVALMANAGERID,t1.FIRST_NAME||' '||t1.LAST_NAME APPROVALMANAGER from csnet_mobile_user_master_v t, csnet_mobile_user_master_v t1 where t.employee_no =:LOGINID  and t.GSFS_CODE = t1.GSFS_CODE and t1.role = 'M'";
                command.CommandType = CommandType.Text;
                DataTable tableLgcm = DataClass.GetDataTable(command, ConnectionString);

                if (tableLgcm != null && tableLgcm.Rows.Count > 0)
                {
                    List<LGTCM> lstLGTCM = ConvertTo<LGTCM>(tableLgcm);
                    objList.Add(lstLGTCM);
                }

                return objList;
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/GetApprovalManager" + LoginId + "_" + FormatDate(DateTime.Now) + ".txt"), "\nData:-------LG_TCR_Manager--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                return objList;
            }
        }

        public List<StatusReturnProc> UpdateDiscount(LGTCRDiscUpdateParam InputParam)
        {
            List<StatusReturnProc> objList = new List<StatusReturnProc>();
            DataTable dtTCR = new DataTable();
            DataTable dtPart = new DataTable();
            try
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateDiscount" + InputParam.LoginId + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\nUpdateDiscountRequestParam:" + JsonConvert.SerializeObject(InputParam));
                OracleCommand command = new OracleCommand();
                command.Parameters.AddWithValue("IN_ID", OracleType.VarChar).Value = InputParam.Id;
                command.Parameters.AddWithValue("IN_APPROVALID", OracleType.VarChar).Value = InputParam.Approval_Id;
                command.Parameters.AddWithValue("IN_DISCOUNTID", OracleType.VarChar).Value = InputParam.DiscountId;
                command.Parameters.AddWithValue("IN_DISC_REASON_ID", OracleType.VarChar).Value = InputParam.Disc_Reason_Id;
                command.Parameters.AddWithValue("IN_DISC_REMARKS", OracleType.VarChar).Value = InputParam.Disc_Remarks;
                command.Parameters.AddWithValue("IN_ISAPPROVED", OracleType.VarChar).Value = InputParam.IsApproved.ToUpper();
                command.Parameters.AddWithValue("IN_PAYMENTMODE", OracleType.VarChar).Value = InputParam.PaymentMode;
                command.Parameters.AddWithValue("IN_BANKNAME", OracleType.VarChar).Value = InputParam.BankName.ToUpper();
                command.Parameters.AddWithValue("IN_CHEQUENO", OracleType.VarChar).Value = InputParam.ChequeNo;
                command.Parameters.AddWithValue("IN_CARDNO", OracleType.VarChar).Value = InputParam.CardNo;
                command.Parameters.AddWithValue("IN_TRANSACTIONNO", OracleType.VarChar).Value = InputParam.TransactionNo;
                command.Parameters.AddWithValue("IN_GSTIN_NO", OracleType.VarChar).Value = InputParam.GSTIN_NO;
                command.Parameters.AddWithValue("IN_PART_DISC_ID", OracleType.VarChar).Value = InputParam.PART_DISC_ID;
                command.Parameters.AddWithValue("IN_SERVICE_CHARGES", OracleType.VarChar).Value = InputParam.SERVICE_CHARGES;
                command.Parameters.AddWithValue("IN_SERVICE_TAX_PERC", OracleType.VarChar).Value = InputParam.SERVICE_TAX_PERC;
                command.Parameters.AddWithValue("IN_SERVICE_DISC_ID", OracleType.VarChar).Value = InputParam.SERVICE_DISC_ID;
                command.Parameters.AddWithValue("IN_GAS_CHARGES", OracleType.VarChar).Value = InputParam.GAS_CHARGES;
                command.Parameters.AddWithValue("IN_GAS_TAX_PERC", OracleType.VarChar).Value = InputParam.GAS_TAX_PERC;
                command.Parameters.AddWithValue("IN_GAS_DISC_ID", OracleType.VarChar).Value = InputParam.GAS_DISC_ID;
                command.Parameters.AddWithValue("IN_OTHERS_CHARGES", OracleType.VarChar).Value = InputParam.OTHERS_CHARGES;
                command.Parameters.AddWithValue("IN_OTHERS_DISC_ID", OracleType.VarChar).Value = InputParam.OTHERS_DISC_ID;
                command.Parameters.AddWithValue("IN_TOTAL_DISC_AMT", OracleType.VarChar).Value = InputParam.TOTAL_DISC_AMT;
                command.Parameters.AddWithValue("IN_TRANSPORTATION_CHARGES", OracleType.VarChar).Value = InputParam.TRANSPORTATION_CHARGES;
                command.Parameters.AddWithValue("IN_TRANSPORTATION_TAX_PERC", OracleType.VarChar).Value = InputParam.TRANSPORTATION_TAX_PERC;
                command.Parameters.AddWithValue("IN_TRANSPORTATION_DISC_ID", OracleType.VarChar).Value = InputParam.TRANSPORTATION_DISC_ID;
                command.Parameters.AddWithValue("IN_TRANSPORT_CHARGE_CESS", OracleType.VarChar).Value = InputParam.TRANSPORT_CHARGE_CESS;
                command.Parameters.AddWithValue("IN_SERVICE_CHARGE_CESS", OracleType.VarChar).Value = InputParam.SERVICE_CHARGE_CESS;
                command.Parameters.AddWithValue("IN_GASCHARGE_CESS", OracleType.VarChar).Value = InputParam.GASCHARGE_CESS;
                command.Parameters.AddWithValue("IN_OTHERS_CHARGE_CESS", OracleType.VarChar).Value = InputParam.OTHERS_CHARGE_CESS;
                //command.Parameters.AddWithValue("IN_TOTAL_WITHOUT_DISCOUNT", OracleType.VarChar).Value = InputParam.total_amount_without_discount;
                //command.Parameters.AddWithValue("GROUPID", OracleType.VarChar).Value = InputParam.GROUPID;
                if (InputParam.CustomerSignature == "")
                {
                    command.Parameters.AddWithValue("IN_CUSTOMERSIGNATURE", OracleType.Blob).Value = InputParam.CustomerSignature;
                }
                else
                {
                    string data = InputParam.CustomerSignature;
                    GetPostedData(ref imageData, ref data);
                    command.Parameters.AddWithValue("IN_CUSTOMERSIGNATURE", OracleType.Blob).Value = imageData;
                }

                command.Parameters.AddWithValue("IN_TOTAL", OracleType.VarChar).Value = InputParam.TCRAMOUNT;
                command.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                command.CommandText = "AMCTCR_UPDATEDISCOUNT_PROC";
                command.CommandType = CommandType.StoredProcedure;
                dtTCR = DataClass.GetDataTable(command, ConnectionString);
                // File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateDiscount" + InputParam.LoginId + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\nData:-------AMCTCR_UPDATEDISCOUNT_PROC Result:--------\n" + dtTCR.Rows[0]["errorcode"].ToString());
                //Udating part code cess
                ValidateLogin(InputParam.LoginId, InputParam.Password);
                if (Convert.ToInt32(dtTCR.Rows[0]["errorcode"]) == 1)
                {
                    //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateDiscount" + InputParam.LoginId + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\nData:-------tcr_partdetail_proc CAL:--------\n" + InputParam.ListOfPartCode);
                    int resultPart = 0;
                    for (int i = 0; i < InputParam.ListOfPartCode.Count(); i++)
                    {
                        dtPart = new DataTable();
                        OracleCommand commandPart = new OracleCommand();
                        commandPart.Parameters.AddWithValue("IN_GROUPID", OracleType.VarChar).Value = InputParam.GROUPID;
                        commandPart.Parameters.AddWithValue("IN_PARTCODE", OracleType.VarChar).Value = InputParam.ListOfPartCode[i].PARTCODE;
                        commandPart.Parameters.AddWithValue("IN_TAXAMOUNT", OracleType.VarChar).Value = InputParam.ListOfPartCode[i].TAXAMOUNT;
                        commandPart.Parameters.AddWithValue("IN_TOTALAMOUNT", OracleType.VarChar).Value = InputParam.ListOfPartCode[i].TOTALAMOUNT;
                        commandPart.Parameters.AddWithValue("IN_CESSAMOUNT", OracleType.VarChar).Value = InputParam.ListOfPartCode[i].CESSAMOUNT;
                        commandPart.Parameters.AddWithValue("IN_AMOUNT", OracleType.VarChar).Value = InputParam.ListOfPartCode[i].AMOUNT;
                        commandPart.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                        commandPart.CommandText = "tcr_partdetail_proc";
                        commandPart.CommandType = CommandType.StoredProcedure;
                        dtPart = DataClass.GetDataTable(commandPart, ConnectionString);
                        //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateDiscount" + InputParam.LoginId + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\nData:-------tcr_partdetail_proc Result:--------\n" + dtTCR.Rows[0]["errorcode"].ToString());
                        if (Convert.ToInt32(dtPart.Rows[0]["errorcode"]) == 1)
                        {
                            resultPart++;
                        }
                    }


                    // if (resultPart > 0)
                    //  {
                    if ((InputParam.PaymentMode.ToUpper() == "DIGITAL" || InputParam.PaymentMode.ToUpper() == Convert.ToString("QR Code").ToUpper()) && InputParam.IsApproved.ToUpper() == "FS")
                    {
                        //  int result = Convert.ToInt32(dtPart.Rows[0]["errorcode"]);
                        //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/GetLeaveApprovalListMAN_" + InputParam.LOGINID + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\nData:-------Leave Approval List--------\n" + dt.Rows[0][4].ToString() + " Parameter:" + InputParam.IsApprovalPending);
                        //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateDiscount" + InputParam.LoginId + "_" + FormatDate(DateTime.Now) + ".txt"), "\nData:-------UpdateDiscount--------\n result:" + result);
                        // if (dtPart.Rows[0]["errorcode"].ToString() == "1")
                        // {

                        #region Harpreet Singh Saini Stop for Payment again when approver is approving discount
                        /*
                        //creating payment url
                        string lg_ref_no = InputParam.LG_REF_NO + "1";
                        if (InputParam.PaymentMode.ToUpper() == "DIGITAL")
                        {
                            string url = ConfigurationManager.AppSettings["CREATEPAYMENTURL"].ToString();
                            string amount = Convert.ToString(InputParam.TCRAMOUNT);
                            amount = amount.Replace(",", "");
                            string MODEL = dtTCR.Rows[0]["MODEL"].ToString();
                            MODEL = MODEL.Replace(".", "_");
                            string PRODUCT = Convert.ToString(dtTCR.Rows[0]["PRODUCT_CODE"].ToString());
                            PRODUCT = PRODUCT.Replace(".", "-");
                            PRODUCT = PRODUCT.Replace(" ", "");
                            string tcrno = Convert.ToString(dtTCR.Rows[0]["TCRNO"].ToString());
                            tcrno = tcrno.Replace("/", "-");
                            string CUSTOMERNAME = Convert.ToString(dtTCR.Rows[0]["CUSTOMERNAME"].ToString());

                            //,\"MERCHANT_PARAM1\":\"" + HLPNO + "\",\"MERCHANT_PARAM2\":\"" + PRODUCT + "\",\"MERCHANT_PARAM3\":\"" + MODEL + "\",\"MERCHANT_PARAM4\":\"" + SERIALNUMBER + "\"  " + dtTCR.Rows[0]["CUSTOMER_MOBILE_NO"].ToString() + "
                            string urll = ConfigurationManager.AppSettings["CREATEPAYMENTURL"].ToString();
                            string data = "{ \"customer_name\":\"" + CUSTOMERNAME + "\", \"bill_delivery_type\":\"SMS\",\"customer_mobile_no\":\"" + dtTCR.Rows[0]["CUSTOMER_MOBILE_NO"].ToString() + "\"," +
                                             "\"customer_email_id\":\"" + dtTCR.Rows[0]["CUSTOMER_EMAIL_ID"].ToString() + "\",\"customer_email_subject\":\"Live\",\"invoice_description\":\"Test\",\"currency\":\"INR\"," +
                                             "\"valid_for\":\"2\",\"valid_type\":\"days\", \"amount\":\"" + amount + "\", \"sub_acc_id\":\" \",\"terms_and_conditions\":\"terms and conditions\"," +
                                             "\"sms_content\":\"Pls call 022-2121212121topayyour LegalEntity_Namebill# Invoice_ID for Invoice_CurrencyInvoice_AmountorpayonlineatPay_Link.\"," +
                            //"\"order_no\":\"" + InputParam.GROUPID + "\",\"merchant_reference_no\":\"" + InputParam.GROUPID + "\",\"merchant_reference_no1\":\""+ HLPNO + "\",\"merchant_reference_no2\":\"2\",\"merchant_reference_no3\":\"3\" }";
                            "\"order_no\":\"" + InputParam.GROUPID + "\",\"merchant_reference_no\":\"" + InputParam.GROUPID + "\",\"merchant_reference_no1\":\"" + tcrno + "\",\"merchant_reference_no2\":\"" + PRODUCT + "\",\"merchant_reference_no3\":\"" + MODEL + "\",\"merchant_reference_no4\":\"" + userBranchName + "\" }";
                            // byte[] bytes = encoding.GetBytes(data);                              
                            string Result = CommonMethod.CallApihdfc(data, url, InputParam.GROUPID, "1,3,11");
                            //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateDiscount_" + InputParam.LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nPineLabRequest : " + data);
                            //string Result = CommonMethod.CallPinelab(bytes, url);

                            Generate_Invoice output = new Generate_Invoice();
                            output = JsonConvert.DeserializeObject<Generate_Invoice>(Result);
                            //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateDiscount_" + InputParam.LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nPineLabResponse : " + output);
                            string suc = output.success;
                            if ((suc).ToLower() == "true" )
                            {
                                try
                                {
                                    OracleCommand urlcommandd = new OracleCommand();
                                    urlcommandd.Parameters.AddWithValue("IN_GROUPID", OracleType.VarChar).Value = InputParam.GROUPID;
                                    urlcommandd.Parameters.AddWithValue("p_amount", OracleType.VarChar).Value = amount;
                                    urlcommandd.Parameters.AddWithValue("p_request_DATE", OracleType.DateTime).Value = DateTime.Now;
                                    urlcommandd.Parameters.AddWithValue("p_userid", OracleType.VarChar).Value = InputParam.LoginId.ToUpper();
                                    urlcommandd.Parameters.AddWithValue("P_TYPE", OracleType.VarChar).Value = "TCR";
                                    urlcommandd.Parameters.AddWithValue("p_pine_paymentmode", OracleType.VarChar).Value = "1,3,11";
                                    urlcommandd.Parameters.AddWithValue("P_bankresponse", OracleType.VarChar).Value = Result;
                                    urlcommandd.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                                    urlcommandd.CommandText = "LGCA_HDFC_REQ_PAY_PROC";
                                    urlcommandd.CommandType = CommandType.StoredProcedure;
                                    DataTable dtUrlReponsee = new DataTable();
                                    dtUrlReponsee = DataClass.GetDataTable(urlcommandd, ConnectionString);
                                    //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateDiscount" + InputParam.LoginId + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\nData:-------tcr_partdetail_proc Result:--------\n" + dtTCR.Rows[0]["errorcode"].ToString());
                                    StatusReturnProc objResponse = new StatusReturnProc();
                                    objResponse.ERRORCODE = dtUrlReponsee.Rows[0]["ERRORCODE"].ToString();
                                    objResponse.ERRORMESSAGE = Result;
                                    //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateDiscount" + InputParam.LoginId + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\nData:-------tcr_afertSave Result:--------\n" + dtUrlReponsee.Rows[0]["ERRORCODE"].ToString());
                                    objList.Add(objResponse);
                                    // return objList;
                                }
                                catch (Exception ex)
                                {
                                    //File.AppendAllText(System.Web.HttpContext.Current.Server..MapPath("~/ErrorLogs/SubmitRecordsError_" + InputParam.LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError(ProcessTCR.cmdProcCall) : " + ex.Message.ToString() + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                                }
                            }



                        }
                        else if (InputParam.PaymentMode.ToUpper() == Convert.ToString("QR Code").ToUpper())
                        {
                            //Check QR Code Status     

                            string url = ConfigurationManager.AppSettings["CREATEPAYMENTURL"].ToString();
                            string amount = Convert.ToString(InputParam.TCRAMOUNT);
                            amount = amount.Replace(",", "");
                            string MODEL = dtTCR.Rows[0]["MODEL"].ToString();
                            MODEL = MODEL.Replace(".", "_");
                            string PRODUCT = Convert.ToString(dtTCR.Rows[0]["PRODUCT_CODE"].ToString());
                            PRODUCT = PRODUCT.Replace(".", "-");
                            string tcrno = Convert.ToString(dtTCR.Rows[0]["TCRNO"].ToString());
                            tcrno = tcrno.Replace("/", "-");
                            //string Result = CommonMethod.CallPinelab(bytes, url);
                            //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateDiscount_" + InputParam.LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nBeforesave : ");
                            string Result = CommonMethod.CallApihdfcqrcode(amount, InputParam.GROUPID, tcrno, PRODUCT, MODEL, userBranchName, InputParam.GROUPID);
                            //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateDiscount_" + InputParam.LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nPineLabRequest : " + Result);

                            Generate_Invoice output = new Generate_Invoice();
                            // if (suc == "true")
                            //{
                            try
                            {

                                OracleCommand urlcommandn = new OracleCommand();
                                urlcommandn.Parameters.AddWithValue("IN_GROUPID", OracleType.VarChar).Value = InputParam.GROUPID;
                                urlcommandn.Parameters.AddWithValue("p_amount", OracleType.VarChar).Value = amount;
                                urlcommandn.Parameters.AddWithValue("p_request_DATE", OracleType.DateTime).Value = DateTime.Now;
                                urlcommandn.Parameters.AddWithValue("p_userid", OracleType.VarChar).Value = InputParam.LoginId.ToUpper();
                                urlcommandn.Parameters.AddWithValue("P_TYPE", OracleType.VarChar).Value = "TCR";
                                urlcommandn.Parameters.AddWithValue("p_pine_paymentmode", OracleType.VarChar).Value = "1,3,12";
                                urlcommandn.Parameters.AddWithValue("P_bankresponse", OracleType.VarChar).Value = Result;
                                urlcommandn.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                                urlcommandn.CommandText = "LGCA_HDFC_REQ_PAY_PROC";
                                urlcommandn.CommandType = CommandType.StoredProcedure;
                                DataTable dtUrlReponses = new DataTable();
                                dtUrlReponses = DataClass.GetDataTable(urlcommandn, ConnectionString);
                                //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateDiscount" + InputParam.LoginId + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\nData:-------tcr_partdetail_proc Result:--------\n" + dtTCR.Rows[0]["errorcode"].ToString());
                                StatusReturnProc objResponse = new StatusReturnProc();
                                objResponse.ERRORCODE = "1";
                                objResponse.ERRORMESSAGE = Result;
                                objList.Add(objResponse);
                                return objList;
                            }
                            catch (Exception ex)
                            {

                            }
                        }
                        */
                        #endregion

                        ////string url = ConfigurationManager.AppSettings["CREATEPAYMENTURL"].ToString() + "&MERCHANT_ID=" + ConfigurationManager.AppSettings["MERCHANT_ID"].ToString() + "&MERCHANT_ACCESS_CODE=" + ConfigurationManager.AppSettings["MERCHANT_ACCESS_CODE"].ToString() + "&PRODUCT_CODE=" + "&AMOUNT=" + InputParam.TCRAMOUNT.ToString() + "&REFERENCE_NO=" + "EQWEWEE" + "&CUSTOMER_MOBILE_NO=" + dt.Rows[0]["CUSTOMER_MOBILE_NO"].ToString() + "&CUSTOMER_EMAIL_ID=" + dt.Rows[0]["CUSTOMER_EMAIL_ID"].ToString() + "&PRODUCT_DESCRIPTION=abc";
                        //string url = ConfigurationManager.AppSettings["CREATEPAYMENTURL"].ToString();
                        //ASCIIEncoding encoding = new ASCIIEncoding();
                        //string data = string.Format("MERCHANT_ID={0}&MERCHANT_ACCESS_CODE={1}&PRODUCT_CODE={2}&AMOUNT={3}&REFERENCE_NO={4}&CUSTOMER_MOBILE_NO={5}&CUSTOMER_EMAIL_ID={6}&PRODUCT_DESCRIPTION={7}&UDF_FIELD1={8}&UDF_FIELD2={9}&UDF_FIELD3={10}&UDF_FIELD4={11}&PAYMENT_MODE={12}", ConfigurationManager.AppSettings["MERCHANT_ID"].ToString(), ConfigurationManager.AppSettings["MERCHANT_ACCESS_CODE"].ToString(), string.Empty, Convert.ToInt64(Convert.ToDecimal(InputParam.TCRAMOUNT) * 100), lg_ref_no, dtTCR.Rows[0]["CUSTOMER_MOBILE_NO"].ToString(), dtTCR.Rows[0]["CUSTOMER_EMAIL_ID"].ToString(), string.Empty, dtTCR.Rows[0]["TCRNO"].ToString(), dtTCR.Rows[0]["PRODUCT_CODE"].ToString(), dtTCR.Rows[0]["MODEL"].ToString(), dtTCR.Rows[0]["SERIALNUMBER"].ToString(),InputParam.PINE_PAYMENT_MODE);
                        //byte[] bytes = encoding.GetBytes(data);
                        //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateDiscount_" + InputParam.LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nPineLabRequest : " + data);
                        ////string Result = CommonMethod.CallPinelab(bytes, url);
                        //string Result = CommonMethod.CallApiPineLab(bytes, url);
                        //PAYMENT_URL_RESPONSE output = new PAYMENT_URL_RESPONSE();
                        //output = JsonConvert.DeserializeObject<PAYMENT_URL_RESPONSE>(Result);
                        //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateDiscount_" + InputParam.LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nPineLabResponse : " + output);
                        //if (output.RESPONSE_CODE == 1)
                        //{
                        //OracleCommand urlcommand = new OracleCommand();
                        //urlcommand.Parameters.AddWithValue("IN_LOGINID", OracleType.VarChar).Value = InputParam.LoginId;
                        //urlcommand.Parameters.AddWithValue("IN_GROUPID", OracleType.VarChar).Value = InputParam.GROUPID;
                        //urlcommand.Parameters.AddWithValue("IN_TAG_TYPE", OracleType.VarChar).Value = "TCR";
                        //urlcommand.Parameters.AddWithValue("IN_RESPONSE_CODE", OracleType.VarChar).Value = output.RESPONSE_CODE;
                        //urlcommand.Parameters.AddWithValue("IN_RESPONSE_MESSAGE", OracleType.VarChar).Value = output.RESPONSE_MESSAGE;
                        //urlcommand.Parameters.AddWithValue("IN_PAYMENT_URL", OracleType.VarChar).Value = output.PAYMENT_URL;
                        //urlcommand.Parameters.AddWithValue("IN_PAYMENT_LINK_ID", OracleType.Int32).Value = output.PAYMENT_LINK_ID;
                        //urlcommand.Parameters.AddWithValue("IN_PAYMENT_MODE", OracleType.VarChar).Value = InputParam.PINE_PAYMENT_MODE;
                        //urlcommand.Parameters.AddWithValue("IN_AMOUNT", OracleType.Float).Value = InputParam.TCRAMOUNT;
                        //urlcommand.Parameters.AddWithValue("IN_REFERENCE_NO", OracleType.VarChar).Value = DBNull.Value;
                        //urlcommand.Parameters.AddWithValue("IN_LG_TRAN_REF_NO", OracleType.VarChar).Value = lg_ref_no;
                        //urlcommand.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                        //urlcommand.CommandText = "INSERT_PAYMENTURL_RESPONSE";
                        //urlcommand.CommandType = CommandType.StoredProcedure;
                        //DataTable dtUrlReponse = new DataTable();
                        //dtUrlReponse = DataClass.GetDataTable(urlcommand, ConnectionString);
                        //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateDiscount_" + InputParam.LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nUpdateDiscountDatabaseResponse : " + dtUrlReponse.Rows[0]["ERRORMESSAGE"].ToString());
                        //if (dtUrlReponse != null && dtUrlReponse.Rows.Count > 0)
                        //{
                        //    StatusReturnProc objResponse = new StatusReturnProc();
                        //    objResponse.ERRORCODE = dtUrlReponse.Rows[0]["ERRORCODE"].ToString();
                        //    objResponse.ERRORMESSAGE = dtUrlReponse.Rows[0]["ERRORMESSAGE"].ToString();
                        //    objList.Add(objResponse);
                        //}
                        // }
                        // else
                        // {
                        //     StatusReturnProc objResponse = new StatusReturnProc();
                        //     objResponse.ERRORCODE = dtPart.Rows[0]["ERRORCODE"].ToString();
                        //     objResponse.ERRORMESSAGE = dtPart.Rows[0]["ERRORMESSAGE"].ToString() + " Bit link not generated as " + output.RESPONSE_MESSAGE.ToLower().ToString();
                        //     objList.Add(objResponse);
                        // }
                        // }
                        // else
                        // {
                        //     StatusReturnProc objResponse = new StatusReturnProc();
                        //     objResponse.ERRORCODE = dtPart.Rows[0]["ERRORCODE"].ToString();
                        //     objResponse.ERRORMESSAGE = dtPart.Rows[0]["ERRORMESSAGE"].ToString();
                        //     objList.Add(objResponse);
                        // }
                    }
                    else
                    {
                        StatusReturnProc objResponse = new StatusReturnProc();
                        objResponse.ERRORCODE = dtPart.Rows[0]["ERRORCODE"].ToString();
                        objResponse.ERRORMESSAGE = dtPart.Rows[0]["ERRORMESSAGE"].ToString();
                        objList.Add(objResponse);
                    }
                    //}
                    //else
                    //{
                    //    StatusReturnProc objResponse = new StatusReturnProc();
                    //    objResponse.ERRORCODE = dtPart.Rows[0]["ERRORCODE"].ToString();
                    //    objResponse.ERRORMESSAGE = dtPart.Rows[0]["ERRORMESSAGE"].ToString();
                    //    objList.Add(objResponse);
                    //}

                    #region Harpreet Singh Saini Stop for Payment again when approver is approving discount
                    /*
                    if (dtPart.Rows[0]["errorcode"].ToString() == "1")
                    {
                        if (InputParam.PaymentMode.ToUpper() != "DIGITAL" && InputParam.IsApproved.ToUpper() == "FS")
                        {
                            try
                            {
                                OracleConnection connection = null;
                                connection = DataClass.CreateConnection(ConnectionString);
                                OracleCommand cmdProcCall = new OracleCommand();
                                cmdProcCall.Connection = connection;
                                cmdProcCall.CommandType = CommandType.StoredProcedure;
                                cmdProcCall.CommandText = "CSNET_LG_TCR_SMS_PROC('" + InputParam.GROUPID + "')";
                                //cmdProcCall.Parameters.AddWithValue("GroupID", OracleType.VarChar).Value = GroupID;
                                cmdProcCall.ExecuteNonQuery();
                                connection.Close();
                            }
                            catch (Exception ex)
                            {
                                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/Logs/UpdateDiscountSMS_" + InputParam.LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError : " + ex.Message.ToString());
                            }
                        }
                    }*/
                    #endregion
                }
                else
                {
                    StatusReturnProc objResponse = new StatusReturnProc();
                    objResponse.ERRORCODE = dtTCR.Rows[0]["ERRORCODE"].ToString();
                    objResponse.ERRORMESSAGE = dtTCR.Rows[0]["ERRORMESSAGE"].ToString();
                    objList.Add(objResponse);
                }
                return objList;
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateDiscount" + InputParam.LoginId + "_" + FormatDate(DateTime.Now) + ".txt"), "\nData:-------UpdateAMC--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                return null;
            }
        }


        public List<StatusReturnProc> UpdateAMC(LGAMCUpdateParam InputParam)
        {
            string HLPNO = string.Empty;
            string PRODUCT = string.Empty;
            string MODEL = string.Empty;
            string SERIALNUMBER = string.Empty;
            string Resultamc = "";
            List<StatusReturnProc> objList = new List<StatusReturnProc>();
            DataTable dt = new DataTable();
            try
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateAMC_" + InputParam.LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nUpdateAMCRequest : " + JsonConvert.SerializeObject(InputParam));
                OracleCommand command = new OracleCommand();
                command.Parameters.AddWithValue("in_id", OracleType.VarChar).Value = InputParam.Id;
                command.Parameters.AddWithValue("in_paymentmode", OracleType.VarChar).Value = InputParam.PaymentMode.ToUpper();
                command.Parameters.AddWithValue("in_bankname", OracleType.VarChar).Value = InputParam.BankName.ToUpper();
                command.Parameters.AddWithValue("in_chequeno", OracleType.VarChar).Value = InputParam.ChequeNo;
                command.Parameters.AddWithValue("in_cardno", OracleType.VarChar).Value = InputParam.CardNo;
                command.Parameters.AddWithValue("in_transactionno", OracleType.VarChar).Value = InputParam.TransactionNo;

                //if (InputParam.CustomerSignature == "")
                //{
                //    command.Parameters.AddWithValue("IN_CUSTOMERSIGNATURE", OracleType.Blob).Value = InputParam.CustomerSignature;
                //}
                //else
                //{
                //    string data = InputParam.CustomerSignature;
                //    GetPostedData(ref imageData, ref data);
                //    command.Parameters.AddWithValue("IN_CUSTOMERSIGNATURE", OracleType.Blob).Value = imageData;
                //}

                command.Parameters.AddWithValue("in_total", OracleType.VarChar).Value = InputParam.TCRAMOUNT;
                command.Parameters.Add("data_cursor", OracleType.Cursor).Direction = ParameterDirection.Output;
                command.CommandText = "AMC_UPDATE_PROC";
                command.CommandType = CommandType.StoredProcedure;
                dt = DataClass.GetDataTable(command, ConnectionString);
                //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateAMC" + InputParam.LoginId + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\nData:-------Check:-------- start2: \n" + dt.Rows[0]["errorcode"].ToString() + "_" + dt.Rows[0]["errormessage"].ToString());
                if (dt != null && dt.Rows.Count > 0)
                {
                    int result = Convert.ToInt32(dt.Rows[0]["errorcode"]);
                    File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateAMC_" + InputParam.LoginId + "_" + FormatDate(DateTime.Now) + ".txt"), "\nData:-------UpdateAMC Database Response--------\n result:" + result);

                    //    if (InputParam.PaymentMode.ToUpper() == "DIGITAL")
                    //{
                    //    int result = Convert.ToInt32(dt.Rows[0]["errorcode"]);
                    //    File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateAMC_" + InputParam.LoginId + "_" + FormatDate(DateTime.Now) + ".txt"), "\nData:-------UpdateAMC Database Response--------\n result:" + result);
                    //    if (dt.Rows[0]["errorcode"].ToString() == "1")
                    //    {
                    //        for (int k = 0; k < dt.Rows.Count; k++)
                    //        {
                    //            HLPNO = HLPNO + ((k == 0 || k == dt.Rows.Count) ? "" : ",") + dt.Rows[k]["HLPNO"].ToString();
                    //            PRODUCT = PRODUCT + ((k == 0 || k == dt.Rows.Count) ? "" : ",") + dt.Rows[k]["PRODUCT_CODE"].ToString();
                    //            MODEL = MODEL + ((k == 0 || k == dt.Rows.Count) ? "" : ",") + dt.Rows[k]["MODEL"].ToString();
                    //            SERIALNUMBER = SERIALNUMBER + ((k == 0 || k == dt.Rows.Count) ? "" : ",") + dt.Rows[k]["SERIALNUMBER"].ToString();
                    //        }

                    //        //creating payment url

                    //        string lg_ref_no = InputParam.GROUPID + "1";
                    //        //string url = ConfigurationManager.AppSettings["CREATEPAYMENTURL"].ToString() + "&MERCHANT_ID=" + ConfigurationManager.AppSettings["MERCHANT_ID"].ToString() + "&MERCHANT_ACCESS_CODE=" + ConfigurationManager.AppSettings["MERCHANT_ACCESS_CODE"].ToString() + "&PRODUCT_CODE=" + "&AMOUNT=" + InputParam.TCRAMOUNT.ToString() + "&REFERENCE_NO=" + "EQWEWEE" + "&CUSTOMER_MOBILE_NO=" + dt.Rows[0]["CUSTOMER_MOBILE_NO"].ToString() + "&CUSTOMER_EMAIL_ID=" + dt.Rows[0]["CUSTOMER_EMAIL_ID"].ToString() + "&PRODUCT_DESCRIPTION=abc";
                    //        string url = ConfigurationManager.AppSettings["CREATEPAYMENTURL"].ToString();
                    //        ASCIIEncoding encoding = new ASCIIEncoding();
                    //        //string data = string.Format("MERCHANT_ID={0}&MERCHANT_ACCESS_CODE={1}&PRODUCT_CODE={2}&AMOUNT={3}&REFERENCE_NO={4}&CUSTOMER_MOBILE_NO={5}&CUSTOMER_EMAIL_ID={6}&PRODUCT_DESCRIPTION={7}&UDF_FIELD1{8}&UDF_FIELD2{9}&UDF_FIELD3{10}&UDF_FIELD4{11}", ConfigurationManager.AppSettings["MERCHANT_ID"].ToString(), ConfigurationManager.AppSettings["MERCHANT_ACCESS_CODE"].ToString(), string.Empty, Convert.ToInt64(Convert.ToDecimal(InputParam.TCRAMOUNT) * 100), lg_ref_no, dt.Rows[0]["CUSTOMER_MOBILE_NO"].ToString(), dt.Rows[0]["CUSTOMER_EMAIL_ID"].ToString(), string.Empty, dt.Rows[0]["TCRNO"].ToString(), dt.Rows[0]["PRODUCT_CODE"].ToString(), dt.Rows[0]["MODEL"].ToString(), dt.Rows[0]["SERIALNUMBER"].ToString());
                    //        string data = string.Format("MERCHANT_ID={0}&MERCHANT_ACCESS_CODE={1}&PRODUCT_CODE={2}&AMOUNT={3}&REFERENCE_NO={4}&CUSTOMER_MOBILE_NO={5}&CUSTOMER_EMAIL_ID={6}&PRODUCT_DESCRIPTION={7}&UDF_FIELD1={8}&UDF_FIELD2={9}&UDF_FIELD3={10}&UDF_FIELD4={11}&PAYMENT_MODE={12}", ConfigurationManager.AppSettings["MERCHANT_ID"].ToString(), ConfigurationManager.AppSettings["MERCHANT_ACCESS_CODE"].ToString(), InputParam.PINE_PAYMENT_MODE == "4" ? dt.Rows[0]["PRODUCT_CODE"].ToString() : string.Empty, Convert.ToInt64(Convert.ToDecimal(InputParam.TCRAMOUNT) * 100), lg_ref_no, dt.Rows[0]["CUSTOMER_MOBILE_NO"].ToString(), dt.Rows[0]["CUSTOMER_EMAIL_ID"].ToString(), string.Empty, HLPNO, PRODUCT, MODEL, SERIALNUMBER,InputParam.PINE_PAYMENT_MODE);
                    //        //string data = string.Format("MERCHANT_ID={0}&MERCHANT_ACCESS_CODE={1}&PRODUCT_CODE={2}&AMOUNT={3}&REFERENCE_NO={4}&CUSTOMER_MOBILE_NO={5}&CUSTOMER_EMAIL_ID={6}&PRODUCT_DESCRIPTION={7}", ConfigurationManager.AppSettings["MERCHANT_ID"].ToString(), ConfigurationManager.AppSettings["MERCHANT_ACCESS_CODE"].ToString(), string.Empty, Convert.ToInt64(Convert.ToDecimal(InputParam.TCRAMOUNT) * 100), lg_ref_no, dt.Rows[0]["CUSTOMER_MOBILE_NO"].ToString(), dt.Rows[0]["CUSTOMER_EMAIL_ID"].ToString(), InputParam.LoginId.ToUpper().ToString() + "_" + PRODUCT + "_" + MODEL + "_" + SERIALNUMBER + "_" + HLPNO);
                    //        byte[] bytes = encoding.GetBytes(data);
                    //        File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateAMC_" + InputParam.LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nUpdateAMCPineRequest : " + data);
                    //        //string Result = CommonMethod.CallPinelab(bytes, url);
                    //        string Result = CommonMethod.CallApiPineLab(bytes, url);
                    //        PAYMENT_URL_RESPONSE output = new PAYMENT_URL_RESPONSE();
                    //        output = JsonConvert.DeserializeObject<PAYMENT_URL_RESPONSE>(Result);
                    //        File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateAMC_" + InputParam.LoginId + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\n-------UpdateAMCPineResponse:--------\n" + Result);
                    //        if (output.RESPONSE_CODE == 1)
                    //        {

                    //            OracleCommand urlcommand = new OracleCommand();
                    //            urlcommand.Parameters.AddWithValue("IN_LOGINID", OracleType.VarChar).Value = InputParam.LoginId;
                    //            urlcommand.Parameters.AddWithValue("IN_GROUPID", OracleType.VarChar).Value = InputParam.GROUPID;
                    //            urlcommand.Parameters.AddWithValue("IN_TAG_TYPE", OracleType.VarChar).Value = "AMC";
                    //            urlcommand.Parameters.AddWithValue("IN_RESPONSE_CODE", OracleType.VarChar).Value = output.RESPONSE_CODE;
                    //            urlcommand.Parameters.AddWithValue("IN_RESPONSE_MESSAGE", OracleType.VarChar).Value = output.RESPONSE_MESSAGE;
                    //            urlcommand.Parameters.AddWithValue("IN_PAYMENT_URL", OracleType.VarChar).Value = output.PAYMENT_URL;
                    //            urlcommand.Parameters.AddWithValue("IN_PAYMENT_LINK_ID", OracleType.Int32).Value = output.PAYMENT_LINK_ID;
                    //            urlcommand.Parameters.AddWithValue("IN_PAYMENT_MODE", OracleType.VarChar).Value = InputParam.PINE_PAYMENT_MODE;
                    //            urlcommand.Parameters.AddWithValue("IN_AMOUNT", OracleType.Float).Value = InputParam.TCRAMOUNT;
                    //            urlcommand.Parameters.AddWithValue("IN_REFERENCE_NO", OracleType.VarChar).Value = DBNull.Value;
                    //            urlcommand.Parameters.AddWithValue("IN_LG_TRAN_REF_NO", OracleType.VarChar).Value = lg_ref_no;
                    //            urlcommand.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                    //            urlcommand.CommandText = "INSERT_PAYMENTURL_RESPONSE";
                    //            urlcommand.CommandType = CommandType.StoredProcedure;
                    //            DataTable dtUrlReponse = new DataTable();
                    //            dtUrlReponse = DataClass.GetDataTable(urlcommand, ConnectionString);
                    //            File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateAMC_" + InputParam.LoginId + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\n-------UpdateAMCDatabaseResponse:--------\n" + dtUrlReponse.Rows[0]["ERRORMESSAGE"].ToString());
                    //            if (dtUrlReponse != null && dtUrlReponse.Rows.Count > 0)
                    //            {
                    //                StatusReturnProc objResponse = new StatusReturnProc();
                    //                objResponse.ERRORCODE = dtUrlReponse.Rows[0]["ERRORCODE"].ToString();
                    //                objResponse.ERRORMESSAGE = dtUrlReponse.Rows[0]["ERRORMESSAGE"].ToString();
                    //                objList.Add(objResponse);
                    //            }
                    //        }
                    //        else
                    //        {
                    //            StatusReturnProc objResponse = new StatusReturnProc();
                    //            objResponse.ERRORCODE = dt.Rows[0]["ERRORCODE"].ToString();
                    //            objResponse.ERRORMESSAGE = dt.Rows[0]["ERRORMESSAGE"].ToString() + " Bit link not generated as " + output.RESPONSE_MESSAGE.ToLower().ToString();
                    //            objList.Add(objResponse);
                    //        }
                    //    }

                    //}
                    ValidateLogin(InputParam.LoginId, InputParam.Password);
                    if (InputParam.PaymentMode.ToUpper() == "DIGITAL")
                    {
                        if (dt.Rows[0]["errorcode"].ToString() == "1")
                        {
                            for (int k = 0; k < dt.Rows.Count; k++)
                            {
                                HLPNO = HLPNO + ((k == 0 || k == dt.Rows.Count) ? "" : ",") + dt.Rows[k]["HLPNO"].ToString();
                                PRODUCT = PRODUCT + ((k == 0 || k == dt.Rows.Count) ? "" : ",") + dt.Rows[k]["PRODUCT_CODE"].ToString();
                                MODEL = MODEL + ((k == 0 || k == dt.Rows.Count) ? "" : ",") + dt.Rows[k]["MODEL"].ToString();
                                SERIALNUMBER = SERIALNUMBER + ((k == 0 || k == dt.Rows.Count) ? "" : ",") + dt.Rows[k]["SERIALNUMBER"].ToString();
                            }
                            string lg_ref_no = InputParam.GROUPID + "1";
                            string amount = Convert.ToString(Convert.ToDecimal(InputParam.TCRAMOUNT));
                            PRODUCT = PRODUCT.Replace(".", "-");
                            PRODUCT = PRODUCT.Replace(" ", "");
                            amount = amount.Replace(",", "");
                            MODEL = MODEL.Replace(".", "_");
                            string smsstatus = "{ \"order_no\":\"" + InputParam.GROUPID + "\" }";
                            string emailId = dt.Rows[0]["CUSTOMER_EMAIL_ID"].ToString();
                            string sendType = string.IsNullOrEmpty(emailId) ? "SMS" : "BOTH";
                            //,\"MERCHANT_PARAM1\":\"" + HLPNO + "\",\"MERCHANT_PARAM2\":\"" + PRODUCT + "\",\"MERCHANT_PARAM3\":\"" + MODEL + "\",\"MERCHANT_PARAM4\":\"" + SERIALNUMBER + "\"  dt.Rows[0]["CUSTOMER_MOBILE_NO"].ToString()
                            string url = ConfigurationManager.AppSettings["CREATEPAYMENTURL"].ToString();
                            string data = "{ \"customer_name\":\"" + dt.Rows[0]["CUSTOMERNAME"].ToString() + "\", \"bill_delivery_type\":\"" + sendType + "\",\"customer_mobile_no\":\"" + dt.Rows[0]["CUSTOMER_MOBILE_NO"].ToString() + "\"," +
                                             "\"customer_email_id\":\"" + dt.Rows[0]["CUSTOMER_EMAIL_ID"].ToString() + "\",\"customer_email_subject\":\"Order Payment Request\",\"invoice_description\":\"AMC/TCR\",\"currency\":\"INR\"," +
                                             "\"valid_for\":\"2\",\"valid_type\":\"days\", \"amount\":\"" + amount + "\", \"sub_acc_id\":\" \",\"terms_and_conditions\":\"terms and conditions\"," +
                                             "\"sms_content\":\"Pls call 022-2121212121topayyour LegalEntity_Namebill# Invoice_ID for Invoice_CurrencyInvoice_AmountorpayonlineatPay_Link.\"," +
                                            "\"order_no\":\"" + InputParam.GROUPID + "\",\"merchant_reference_no\":\"" + InputParam.GROUPID + "\",\"merchant_reference_no1\":\"" + HLPNO + "\",\"merchant_reference_no2\":\"" + PRODUCT + "\",\"merchant_reference_no3\":\"" + MODEL + "\" ,\"merchant_reference_no4\":\"" + userBranchName + "\" }";
                            // byte[] bytes = encoding.GetBytes(data);  , PRODUCT, , SERIALNUMBER

                            //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateAMC_" + InputParam.LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nUpdateAMCPineRequest : " + data);
                            //string Result = CommonMethod.CallPinelab(bytes, url);
                            Resultamc = CommonMethod.CallApihdfc(data, url, InputParam.GROUPID, Convert.ToString(InputParam.PINE_PAYMENT_MODE));
                            // string smsresp = CommonMethod.CallApihdfcstatus(smsstatus, url);
                            //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateAMC_" + InputParam.LoginId + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\n-------UpdateAMCPineResponse:--------\n" + Resultamc);
                            Generate_Invoice output = new Generate_Invoice();
                            output = JsonConvert.DeserializeObject<Generate_Invoice>(Resultamc);
                            string suc = output.success;
                            if ((suc).ToLower() == "true")
                            {

                                try
                                {

                                    OracleCommand urlcommand = new OracleCommand();
                                    urlcommand.Parameters.AddWithValue("IN_GROUPID", OracleType.VarChar).Value = InputParam.GROUPID;
                                    urlcommand.Parameters.AddWithValue("p_amount", OracleType.VarChar).Value = Convert.ToDouble(InputParam.TCRAMOUNT);
                                    urlcommand.Parameters.AddWithValue("p_request_DATE", OracleType.DateTime).Value = DateTime.Now;
                                    urlcommand.Parameters.AddWithValue("p_userid", OracleType.VarChar).Value = InputParam.LoginId.ToUpper();
                                    urlcommand.Parameters.AddWithValue("P_TYPE", OracleType.VarChar).Value = "AMC";
                                    urlcommand.Parameters.AddWithValue("p_pine_paymentmode", OracleType.VarChar).Value = Convert.ToString(InputParam.PINE_PAYMENT_MODE);
                                    urlcommand.Parameters.AddWithValue("P_bankresponse", OracleType.VarChar).Value = Resultamc;
                                    urlcommand.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                                    urlcommand.CommandText = "LGCA_HDFC_REQ_PAY_PROC";
                                    urlcommand.CommandType = CommandType.StoredProcedure;
                                    DataTable dtUrlReponse = new DataTable();
                                    dtUrlReponse = DataClass.GetDataTable(urlcommand, ConnectionString);
                                    File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateAMC_" + InputParam.LoginId + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\n-------UpdateAMCDatabaseResponse:--------\n" + dtUrlReponse.Rows[0]["ERRORMESSAGE"].ToString());
                                    StatusReturnProc objResponse = new StatusReturnProc();
                                    objResponse.ERRORCODE = "1";
                                    objResponse.ERRORMESSAGE = Resultamc;
                                    objList.Add(objResponse);
                                }
                                catch (Exception ex)
                                {
                                    File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateAMC_" + InputParam.LoginId + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\n-------LGCA_HDFC_REQ_PAY_PROC:--------\n" + ex.Message + "_" + ex.StackTrace);
                                }
                            }
                        }
                        else
                        {
                            StatusReturnProc objResponse = new StatusReturnProc();
                            objResponse.ERRORCODE = dt.Rows[0]["ERRORCODE"].ToString();
                            objResponse.ERRORMESSAGE = dt.Rows[0]["ERRORMESSAGE"].ToString() + " Bit link not generated as ";
                            objList.Add(objResponse);
                        }

                    }
                    else if (InputParam.PaymentMode.ToUpper() == Convert.ToString("QR Code").ToUpper())
                    {
                        if (dt.Rows[0]["errorcode"].ToString() == "1")
                        {
                            for (int k = 0; k < dt.Rows.Count; k++)
                            {
                                HLPNO = HLPNO + ((k == 0 || k == dt.Rows.Count) ? "" : ",") + dt.Rows[k]["HLPNO"].ToString();
                                PRODUCT = PRODUCT + ((k == 0 || k == dt.Rows.Count) ? "" : ",") + dt.Rows[k]["PRODUCT_CODE"].ToString();
                                MODEL = MODEL + ((k == 0 || k == dt.Rows.Count) ? "" : ",") + dt.Rows[k]["MODEL"].ToString();
                                SERIALNUMBER = SERIALNUMBER + ((k == 0 || k == dt.Rows.Count) ? "" : ",") + dt.Rows[k]["SERIALNUMBER"].ToString();
                            }

                            string url = ConfigurationManager.AppSettings["CREATEPAYMENTURL"].ToString();
                            string amount = Convert.ToString(InputParam.TCRAMOUNT);
                            amount = amount.Replace(",", "");

                            MODEL = MODEL.Replace(".", "_");
                            //string Result = CommonMethod.CallPinelab(bytes, url);
                            Resultamc = CommonMethod.CallApihdfcqrcode(amount, InputParam.GROUPID, HLPNO, PRODUCT, MODEL, userBranchName, InputParam.GROUPID);
                            // File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateAMC_" + InputParam.LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nUpdateAMCPineRequest : " + Resultamc);
                            Generate_Invoice output = new Generate_Invoice();
                            // if (suc == "true")
                            //{
                            try
                            {

                                OracleCommand urlcommand = new OracleCommand();
                                urlcommand.Parameters.AddWithValue("IN_GROUPID", OracleType.VarChar).Value = InputParam.GROUPID;
                                urlcommand.Parameters.AddWithValue("p_amount", OracleType.VarChar).Value = Convert.ToDouble(InputParam.TCRAMOUNT);
                                urlcommand.Parameters.AddWithValue("p_request_DATE", OracleType.DateTime).Value = DateTime.Now;
                                urlcommand.Parameters.AddWithValue("p_userid", OracleType.VarChar).Value = InputParam.LoginId.ToUpper();
                                urlcommand.Parameters.AddWithValue("P_TYPE", OracleType.VarChar).Value = "AMC";
                                urlcommand.Parameters.AddWithValue("p_pine_paymentmode", OracleType.VarChar).Value = Convert.ToString(InputParam.PINE_PAYMENT_MODE);
                                urlcommand.Parameters.AddWithValue("P_bankresponse", OracleType.VarChar).Value = Resultamc;
                                urlcommand.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                                urlcommand.CommandText = "LGCA_HDFC_REQ_PAY_PROC";
                                urlcommand.CommandType = CommandType.StoredProcedure;
                                DataTable dtUrlReponse = new DataTable();
                                dtUrlReponse = DataClass.GetDataTable(urlcommand, ConnectionString);
                                //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateAMC_" + InputParam.LoginId + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\n-------UpdateAMCDatabaseResponse:--------\n" + dtUrlReponse.Rows[0]["ERRORMESSAGE"].ToString());
                                StatusReturnProc objResponse = new StatusReturnProc();
                                objResponse.ERRORCODE = "1";
                                objResponse.ERRORMESSAGE = Resultamc;
                                objList.Add(objResponse);

                                return objList;
                            }
                            catch (Exception ex)
                            {

                            }

                        }
                        else
                        {
                            StatusReturnProc objResponse = new StatusReturnProc();
                            objResponse.ERRORCODE = dt.Rows[0]["ERRORCODE"].ToString();
                            objResponse.ERRORMESSAGE = dt.Rows[0]["ERRORMESSAGE"].ToString() + " Bit link not generated as ";
                            objList.Add(objResponse);
                        }
                    }

                    else
                    {
                        StatusReturnProc objResponse = new StatusReturnProc();
                        objResponse.ERRORCODE = dt.Rows[0]["ERRORCODE"].ToString();
                        objResponse.ERRORMESSAGE = dt.Rows[0]["ERRORMESSAGE"].ToString();
                        objList.Add(objResponse);
                    }
                }
                else
                {
                    StatusReturnProc objResponse = new StatusReturnProc();
                    objResponse.ERRORCODE = "0";
                    objResponse.ERRORMESSAGE = "Please try again.";
                    objList.Add(objResponse);
                }
                try
                {

                    if (dt.Rows[0]["ERRORCODE"].ToString() == "1" && InputParam.PaymentMode.ToUpper() != "DIGITAL")
                    {
                        OracleConnection connection = null;
                        connection = DataClass.CreateConnection(ConnectionString);
                        OracleCommand cmdProcCall = new OracleCommand();
                        cmdProcCall.Connection = connection;
                        cmdProcCall.CommandType = CommandType.StoredProcedure;
                        cmdProcCall.CommandText = "CSNET_LG_AMC_SMS_PROC('" + InputParam.GROUPID + "')";
                        cmdProcCall.ExecuteNonQuery();
                        connection.Close();
                    }
                }
                catch (Exception ex)
                {
                    File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/Logs/UpdateAMCSMS_" + InputParam.LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError : " + ex.Message.ToString());
                }
                return objList;
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateAMC_" + InputParam.LoginId + "_" + FormatDate(DateTime.Now) + ".txt"), "\nData:-------UpdateAMC--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                return null;
            }
        }

        private byte[] GetImageData(string stringInBase64)
        {
            byte[] bytes = System.Convert.FromBase64String(stringInBase64);
            return bytes;
        }

        private void GetPostedData(ref byte[] imageData, ref string Data)
        {
            if (Data.Length == 0)
                return;

            byte[] data = new byte[Data.Length];
            //Request.InputStream.Read(data, 0, (int)Data.Length);
            data = System.Convert.FromBase64String(Data);
            String s = System.Text.ASCIIEncoding.ASCII.GetString(data);

            if (s.Length > 0)
            {
                imageData = new byte[s.Length];
                Array.Copy(data, 0, imageData, 0, s.Length);
            }

        }


        public List<object> GetTcrListLGCM(string LoginId)
        {
            List<object> objList = new List<object>();
            try
            {
                OracleCommand command = new OracleCommand();
                command.Parameters.AddWithValue(":LOGINID", OracleType.VarChar).Value = LoginId.ToUpper();
                //command.CommandText = "SELECT CAST(tcr.ID AS varchar2(30))ID,tcr.GROUPID,tcr.LOGINID,NVL(tcr.TCRNO,'')TCRNO,NVL(tcr.CUSTOMERNAME,'')CUSTOMERNAME,usr.FIRST_NAME||' '||usr.LAST_NAME as ENGINEERNAME,tcr.DISC_REMARKS FROM LG_TCR tcr LEFT JOIN CSNET_MOBILE_USER_MASTER_V usr ON usr.employee_no=tcr.LOGINID WHERE tcr.LOGINID IN(select t.EMPLOYEE_NO from csnet_mobile_user_master_v t, csnet_mobile_user_master_v t1 where t1.employee_no = :LOGINID and t.GSFS_CODE = t1.GSFS_CODE and t.role = 'E') and tcr.ISAPPROVED='P' order by tcr.recordcreationtime";
                command.CommandText = "SELECT CAST(tcr.ID AS varchar2(30))ID,tcr.GROUPID,tcr.LOGINID,NVL(tcr.TCRNO,'')TCRNO,NVL(tcr.CUSTOMERNAME,'')CUSTOMERNAME,usr.FIRST_NAME||' '||usr.LAST_NAME as ENGINEERNAME,tcr.DISC_REMARKS FROM LG_TCR tcr LEFT JOIN CSNET_MOBILE_USER_MASTER_V usr ON usr.employee_no=tcr.LOGINID WHERE tcr.APPROVALID =:LOGINID and tcr.ISAPPROVED='P' order by tcr.recordcreationtime";
                command.CommandType = CommandType.Text;
                DataTable table = DataClass.GetDataTable(command, ConnectionString);

                if (table != null && table.Rows.Count > 0)
                {
                    List<LGTCRByLGCM> lstLGTCRByLGCM = ConvertTo<LGTCRByLGCM>(table);
                    objList.Add(lstLGTCRByLGCM);

                }
                return objList;
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/GetTcrListLGCM" + LoginId + "_" + FormatDate(DateTime.Now) + ".txt"), "\nData:-------LG_TCR_LIST_LGCM--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                return objList;
            }
        }
        public List<object> GetTcrListFilterLGCM(UserTcrFilterModel InputParam)
        {
            //List<object> objList = new List<object>();
            DataTable dt = new DataTable();
            List<object> objList = new List<object>();
            try
            {
                // File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/CheckHDFCPayStatusbefore" + InputParam.LOGINID + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nCheckHDFCPayStatus : " + JsonConvert.SerializeObject(InputParam));
                OracleCommand cmd = new OracleCommand();
                cmd.Parameters.AddWithValue("IN_LOGINID", OracleType.VarChar).Value = InputParam.LoginId;
                cmd.Parameters.AddWithValue("IN_datetype", OracleType.VarChar).Value = InputParam.datetype;
                cmd.Parameters.AddWithValue("IN_fromdate", OracleType.VarChar).Value = InputParam.fromdate;
                cmd.Parameters.AddWithValue("IN_todate", OracleType.VarChar).Value = InputParam.todate;
                cmd.Parameters.AddWithValue("IN_branchcode", OracleType.VarChar).Value = InputParam.branchcode;
                cmd.Parameters.AddWithValue("in_lgccode", OracleType.VarChar).Value = InputParam.lgccode;
                cmd.Parameters.AddWithValue("in_tcrno", OracleType.VarChar).Value = InputParam.tcrno;
                cmd.Parameters.AddWithValue("in_type", OracleType.VarChar).Value = InputParam.Type;
                cmd.Parameters.AddWithValue("in_employeeid", OracleType.VarChar).Value = InputParam.employee_id;
                cmd.Parameters.AddWithValue("in_dis_reason_id", OracleType.VarChar).Value = InputParam.dis_reason_id;
                cmd.Parameters.Add("in_output", OracleType.Cursor).Direction = ParameterDirection.Output;
                cmd.CommandText = "Get_filtertcr";
                cmd.CommandType = CommandType.StoredProcedure;
                dt = DataClass.GetDataTable(cmd, ConnectionString);
                if (dt != null && dt.Rows.Count > 0)
                {
                    List<LGTCRByLGCMModel> lstLGTCRByLGCM = ConvertTo<LGTCRByLGCMModel>(dt);
                    objList.Add(lstLGTCRByLGCM);

                }

                return objList;
            }

            catch (Exception ex)
            {
                //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/CheckHDFCPayStatus" + InputParam.LOGINID + "_" + FormatDate(DateTime.Now) + ".txt"), "\nError:--\n" + ex.Message + "\n" + ex.TargetSite + "\n" + ex.Source);
                return null;
            }
        }

        public List<object> GetLGCMTcrDetail(TCRInputParam InputParam)
        {
            List<object> objList = new List<object>();
            try
            {
                OracleCommand command = new OracleCommand();

                //command.Parameters.AddWithValue(":LOGINID", OracleType.VarChar).Value = InputParam.LoginId.ToUpper();
                command.Parameters.AddWithValue(":TCRNO", OracleType.VarChar).Value = InputParam.TcrNo;
                command.CommandText = "SELECT CAST(tcr.ID AS varchar2(30))ID,tcr.GROUPID,tcr.LOGINID,tcr.JOBNO,usr.FIRST_NAME||' '||usr.LAST_NAME as ENGINEERNAME,NVL(tcr.PRODUCT,'')PRODUCT,NVL(tcr.MODEL,'')MODEL,NVL(tcr.TCRNO,'')TCRNO"
                    + ",CAST(NVL(tcr.TOTAL,0) as varchar2(30))TCRAMOUNT,NVL(tcr.TOTAL_AMOUNT_WITHOUT_DISCOUNT,'')TOTAL_AMOUNT_WITHOUT_DISCOUNT"
                    + ",CAST(tcr.DISC_REASON_ID AS varchar2(30))DISC_REASON_ID"
                    + ",discr.DISCOUNT_REASON,tcr.DISC_REMARKS,"
                + "CAST(tcr.PART_TAX_PERC AS varchar2(30))PART_TAX_PERC"
                + ",CAST(tcr.SERVICECHARGES AS varchar2(30))SERVICECHARGES"
                + ",CAST(tcr.TRANSPORTATIONCHARGES AS varchar2(30))TRANSPORTATIONCHARGES"
                + ",CAST(tcr.OTHERS_CHARGES AS varchar2(30))OTHERS_CHARGES"
                + ",CAST(tcr.GASCHARGES AS varchar2(30))GASCHARGES"
                + ",CAST(tcr.TOTAL_DISC_AMT AS varchar2(30))TOTAL_DISC_AMT"
                + ",(select t.DISCOUNT_PERCENTAGE from csnet_mobile_discount_mst_v t where t.ID=tcr.PART_DISC_ID)PART_DISC"
                + ",(select t.DISCOUNT_PERCENTAGE from csnet_mobile_discount_mst_v t where t.ID=tcr.SERVICE_DISC_ID)SERVICE_DISC"
                + ",(select t.DISCOUNT_PERCENTAGE from csnet_mobile_discount_mst_v t where t.ID=tcr.GAS_DISC_ID)GAS_DISC"
                + ",(select t.DISCOUNT_PERCENTAGE from csnet_mobile_discount_mst_v t where t.ID=tcr.OTHERS_DISC_ID)OTHERS_DISC"
                + ",(select t.DISCOUNT_PERCENTAGE from csnet_mobile_discount_mst_v t where t.ID=tcr.TRANSPORTATION_DISC_ID)TRANSPORTATION_DISC"
                + ",usr.LGC_NAME "
                + "FROM LG_TCR tcr LEFT JOIN CSNET_MOBILE_USER_MASTER_V usr ON usr.employee_no=tcr.LOGINID INNER JOIN csnet_mobile_reason_mst_v discr ON discr.ID=tcr.DISC_REASON_ID WHERE tcr.TCRNO=:TCRNO";
                command.CommandType = CommandType.Text;

                DataTable table = DataClass.GetDataTable(command, ConnectionString);
                if (table != null && table.Rows.Count > 0)
                {
                    List<LGTCRByLGCMDetail> lstLGTCRByLGCMDetail = ConvertTo<LGTCRByLGCMDetail>(table);
                    //(from item in table.AsEnumerable()
                    //                           select new LGTCRByLGCMDetail
                    //                           {
                    //                               ID = Convert.ToString(item.Field<string>("ID")),
                    //                               TCRNO = Convert.ToString(item.Field<string>("TCRNO")),
                    //                               JOBNO = Convert.ToString(item.Field<string>("JOBNO")),
                    //                               GROUPID = Convert.ToString(item.Field<string>("GROUPID")),
                    //                               LOGINID = Convert.ToString(item.Field<string>("LOGINID")),
                    //                               ENGINEERNAME = Convert.ToString(item.Field<string>("ENGINEERNAME")),
                    //                               PRODUCT = Convert.ToString(item.Field<string>("PRODUCT")),
                    //                               MODELNO = Convert.ToString(item.Field<string>("MODEL")),
                    //                               TCRAMOUNT = Convert.ToString(item.Field<string>("TCRAmount")),
                    //                               DISCOUNTID = Convert.ToString(item.Field<string>("DISCOUNTID")),
                    //                               DISC_REASON_ID = Convert.ToString(item.Field<string>("DISC_REASON_ID")),
                    //                               DISC_REMARKS = Convert.ToString(item.Field<string>("DISC_REMARKS"))
                    //                           }).ToList();
                    objList.Add(lstLGTCRByLGCMDetail);
                }
                return objList;
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/GetLGCMTcrDetail" + InputParam.GroupId + "_" + FormatDate(DateTime.Now) + ".txt"), "\nData:-------LG_TCR_LIST_LGCM_DETAIL--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                return objList;
            }
        }


        public List<object> GetChargeByModel(ChargeInputParam InputParam)
        {
            List<object> objList = new List<object>();
            try
            {
                OracleCommand command = new OracleCommand();

                //command.Parameters.AddWithValue(":LOGINID", OracleType.VarChar).Value = InputParam.LoginId.ToUpper();
                command.Parameters.AddWithValue(":MODELCODE", OracleType.VarChar).Value = InputParam.ModelCode.ToUpper();
                command.CommandText = "SELECT MODEL_CODE,ACCESSORY_AMT,INSPECTION_AMT,LABOR_AMOUNT_CI,LABOR_AMOUNT_IH,GAS_AMOUNT_CI,GAS_AMOUNT_IH,TPT_AMOUNT_CI,TPT_AMOUNT_IH,OTHER_AMOUNT_CI_IH,JET_PUMP_AMT,AI_SERVICE_MIN,AI_SERVICE_MAX,AI_OTHER_MIN,AI_OTHER_MAX FROM LGC_OOW_LABOR_TB  WHERE MODEL_CODE=:MODELCODE";
                command.CommandType = CommandType.Text;
                DataTable table = DataClass.GetDataTable(command, ConnectionString);
                if (table != null && table.Rows.Count > 0)
                {
                    List<TCRChargeDetail> lstLGTCRChargeDetail = ConvertTo<TCRChargeDetail>(table);
                    objList.Add(lstLGTCRChargeDetail);
                }
                return objList;
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/GetChargeByModel_" + InputParam.LoginId + "_" + FormatDate(DateTime.Now) + ".txt"), "\nData:-------GetChargeByModel--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                return objList;
            }
        }
        public int SubmitApproval(LGTCRApproval InputParam)
        {
            int Status = 0;
            try
            {
                OracleCommand command = new OracleCommand();
                command.Parameters.AddWithValue(":GROUPID", OracleType.VarChar).Value = InputParam.GroupId;
                command.Parameters.AddWithValue(":DIFFER_REASON_ID", OracleType.VarChar).Value = InputParam.Differ_Reason_Id;
                command.Parameters.AddWithValue(":REMARKS", OracleType.VarChar).Value = InputParam.Remarks;
                command.Parameters.AddWithValue(":STATUS", OracleType.VarChar).Value = InputParam.Status.ToUpper();
                command.Parameters.AddWithValue(":CREATED_BY", OracleType.VarChar).Value = InputParam.LoginId.ToUpper();
                command.CommandText = "Insert into LG_TCR_DISC_APPROVED (GROUPID,DIFFER_REASON_ID,REMARKS,STATUS,CREATED_BY) values (:GROUPID,:DIFFER_REASON_ID,:REMARKS,:STATUS,:CREATED_BY)";
                command.Connection = DataClass.CreateConnection(ConnectionString);
                int result = command.ExecuteNonQuery();
                if (result == 1)
                {
                    OracleCommand cmd = new OracleCommand();
                    cmd.Parameters.AddWithValue(":GROUPID", OracleType.VarChar).Value = InputParam.GroupId;
                    cmd.Parameters.AddWithValue(":STATUS", OracleType.VarChar).Value = InputParam.Status.ToUpper();
                    cmd.CommandText = "UPDATE LG_TCR SET ISAPPROVED=:STATUS WHERE GROUPID=:GROUPID";
                    cmd.Connection = DataClass.CreateConnection(ConnectionString);
                    Status = cmd.ExecuteNonQuery();
                }
                return Status;
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/SubmitApproval" + InputParam.LoginId + "_" + FormatDate(DateTime.Now) + ".txt"), "\nData:-------SubmitApproval--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                return 0;
            }
        }

        #endregion

        #region AMC
        public HLPNumList GetHLPNumber(string LoginId, int seqNo)
        {
            HLPNumList objList = new HLPNumList();
            DataTable table = new DataTable();
            try
            {
                OracleCommand command = new OracleCommand();
                command.Parameters.AddWithValue("IN_LOGINID", OracleType.VarChar).Value = LoginId.ToUpper();
                command.Parameters.AddWithValue("IN_SEQNO", OracleType.Number).Value = seqNo;
                command.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                command.CommandText = "GET_HLPNUMBER";
                command.CommandType = CommandType.StoredProcedure;
                table = DataClass.GetDataTable(command, ConnectionString);

                if (table != null && table.Rows.Count > 0)
                {
                    objList.ListOfHlpNum = (from item in table.AsEnumerable()
                                            select new HLPNum
                                            {
                                                HlpNumber = Convert.ToString(item.Field<string>("HlpNumber"))
                                            }).ToList();

                }
                return objList;
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/GetHLPNumber_" + LoginId + "_" + FormatDate(DateTime.Now) + ".txt"), "\nData:-------LG_TCR_Manager--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                return objList;
            }
        }
        #endregion

        #region exchange/buyback

        public int SubmitExchangeBuyback(ExchangeBuyback InputParam)
        {
            try
            {
                OracleCommand command = new OracleCommand();
                command.Parameters.AddWithValue(":CUSTOMERNAME", OracleType.VarChar).Value = InputParam.CustomerName;
                command.Parameters.AddWithValue(":ADDRESS", OracleType.VarChar).Value = InputParam.Address;
                command.Parameters.AddWithValue(":STATE", OracleType.VarChar).Value = InputParam.State;
                command.Parameters.AddWithValue(":CITY", OracleType.VarChar).Value = InputParam.City;
                command.Parameters.AddWithValue(":REGION", OracleType.VarChar).Value = InputParam.Region;
                command.Parameters.AddWithValue(":POSTALCODE", OracleType.VarChar).Value = InputParam.PostalCode;
                command.Parameters.AddWithValue(":PINCODE", OracleType.VarChar).Value = InputParam.Pincode;
                command.Parameters.AddWithValue(":PHONE", OracleType.VarChar).Value = InputParam.Phone;
                command.Parameters.AddWithValue(":MOBILENO", OracleType.VarChar).Value = InputParam.MobileNo;
                command.Parameters.AddWithValue(":EMAILID", OracleType.VarChar).Value = InputParam.EmailId;
                command.Parameters.AddWithValue(":BRANDNAME", OracleType.VarChar).Value = InputParam.BrandName;
                command.Parameters.AddWithValue(":ISEXCHANGEBUYBACK", OracleType.VarChar).Value = InputParam.IsExchangeBuyback;
                command.Parameters.AddWithValue(":REMARKS", OracleType.VarChar).Value = InputParam.Remarks;
                command.Parameters.AddWithValue(":CREATED_BY", OracleType.VarChar).Value = InputParam.LoginId;
                command.Parameters.AddWithValue(":PRODUCT", OracleType.VarChar).Value = InputParam.PRODUCT;
                command.Parameters.AddWithValue(":CATEGORY", OracleType.VarChar).Value = InputParam.CATEGORY;
                command.Parameters.AddWithValue(":SUBCATEGORY", OracleType.VarChar).Value = InputParam.SUBCATEGORY;
                command.Parameters.AddWithValue(":EXCHPRODUCT", OracleType.VarChar).Value = InputParam.EXCHPRODUCT;
                command.Parameters.AddWithValue(":EXCHCATEGORY", OracleType.VarChar).Value = InputParam.EXCHCATEGORY;
                command.Parameters.AddWithValue(":EXCHSUBCATEGORY", OracleType.VarChar).Value = InputParam.EXCHSUBCATEGORY;
                command.CommandText = "Insert into LG_EXCHANGE_BUYBACK (CUSTOMERNAME,ADDRESS,STATE,CITY,REGION,PINCODE,PHONE,MOBILENO,EMAILID,POSTALCODE,BRANDNAME,ISEXCHANGEBUYBACK,REMARKS,CREATED_BY,PRODUCT,CATEGORY,SUBCATEGORY,EXCHPRODUCT,EXCHCATEGORY,EXCHSUBCATEGORY) values (:CUSTOMERNAME,:ADDRESS,:STATE,:CITY,:REGION,:PINCODE,:PHONE,:MOBILENO,:EMAILID,:POSTALCODE,:BRANDNAME,:ISEXCHANGEBUYBACK,:REMARKS,:CREATED_BY,:PRODUCT,:CATEGORY,:SUBCATEGORY,:EXCHPRODUCT,:EXCHCATEGORY,:EXCHSUBCATEGORY)";
                command.Connection = DataClass.CreateConnection(ConnectionString);
                int result = command.ExecuteNonQuery();
                return result;
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/LG_EXCHANGE_BUYBACK" + InputParam.LoginId + "_" + FormatDate(DateTime.Now) + ".txt"), "\nData:-------EXCHANGE/BUYBACK--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.StackTrace);
                return 0;
            }
        }


        public List<object> GetProducts(string LoginId)
        {
            List<object> objList = new List<object>();
            try
            {
                //Product
                OracleCommand commandProd = new OracleCommand();
                //commandProd.CommandText = "Select CAST(ID AS varchar2(30))ID,PRODUCT,CATEGORY,SUB_CATEGORY FROM csnet_mobile_buy_exe_prd_mst_v WHERE ACTIVE_STATUS='A'";
                commandProd.CommandText = "Select distinct PRODUCT  FROM csnet_mobile_buy_exe_prd_mst_v WHERE ACTIVE_STATUS='A' ORDER BY PRODUCT";
                DataTable tableProduct = DataClass.GetDataTable(commandProd, ConnectionString);

                OracleCommand commandCat = new OracleCommand();
                commandCat.CommandText = "Select distinct PRODUCT,CATEGORY FROM csnet_mobile_buy_exe_prd_mst_v WHERE ACTIVE_STATUS='A' ORDER BY PRODUCT";
                DataTable tableCat = DataClass.GetDataTable(commandCat, ConnectionString);

                OracleCommand commandSubCat = new OracleCommand();
                commandSubCat.CommandText = "Select distinct PRODUCT,CATEGORY,NVL(SUB_CATEGORY,'')SUB_CATEGORY FROM csnet_mobile_buy_exe_prd_mst_v WHERE ACTIVE_STATUS='A' ORDER BY PRODUCT ";
                DataTable tableSubCat = DataClass.GetDataTable(commandSubCat, ConnectionString);

                if (tableProduct != null)
                {
                    List<Products> lstProducts = ConvertTo<Products>(tableProduct);
                    objList.Add(lstProducts);
                }
                if (tableCat != null)
                {
                    List<Category> lstCategory = ConvertTo<Category>(tableCat);
                    objList.Add(lstCategory);
                }
                if (tableSubCat != null)
                {
                    List<SubCategory> lstSubCategory = ConvertTo<SubCategory>(tableSubCat);
                    objList.Add(lstSubCategory);
                }

                return objList;
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/LG_PRODUCT" + LoginId + "_" + FormatDate(DateTime.Now) + ".txt"), "\nData:-------Product List--------\n" + ex.Message + "---" + "_" + ex.InnerException + "_" + ex.StackTrace);
                return objList;
            }
        }

        #endregion

        /// <summary>
        ///  Here, validating User credential
        /// </summary>
        /// <param name="LoginId"></param>
        /// <param name="Password"></param>
        /// <param name="Conn"></param>
        /// <returns></returns>

        public bool ValidateLogin(String LoginId, String Password)
        {
            try
            {
                OracleCommand command = new OracleCommand();
                command.Parameters.AddWithValue(":LOGINID", OracleType.VarChar).Value = LoginId.ToUpper();
                command.Parameters.AddWithValue(":PASSWORD", OracleType.VarChar).Value = Password.ToUpper();
                command.CommandText = "Select * From csnet_mobile_user_master_v Where Upper(EMPLOYEE_NO) = :LOGINID and Upper(PASSWORD) = :PASSWORD and Upper(DELETE_FLAG)='F' and Upper(DISABLE_FLAG)='F'";
                DataTable table = DataClass.GetDataTable(command, ConnectionString);

                if (table.Rows.Count > 0)
                {
                    userBranchName = Convert.ToString(table.Rows[0]["Branch"]);
                    return true;
                }
                else
                {
                    return false;
                }


            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/SubmitRecords_" + LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\nData:-------Validate Login--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                return false;
            }
        }

        public string FormatDate(DateTime dateValue)
        {
            string[] month = new string[] { "JAN ", "FEB ", "MAR ", "APR ", "MAY ", "JUN ", "JUL ", "AUG ", "SEP ", "OCT ", "NOV ", "DEC " };
            DateTime dt = (DateTime)dateValue;
            return month[dt.Month - 1] + dt.Day + " - " + dt.Year;
        }

        public static string EncryptDecrypt(String Value, String Operation)
        {
            try
            {
                OracleCommand Command = new OracleCommand();
                Command.Parameters.Add("IN_VALUE", OracleType.VarChar).Value = Value;
                Command.Parameters.Add("IN_OP", OracleType.VarChar).Value = Operation;
                Command.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                Command.CommandText = "GET_ENC_DEC";
                Command.CommandType = CommandType.StoredProcedure;
                DataTable dtReponse = new DataTable();
                dtReponse = DataClass.GetDataTable(Command, ConnectionString);
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/EncryptDecrypt_" + DateTime.Now.Day.ToString() + "" + DateTime.Now.Month.ToString() + "" + DateTime.Now.Year.ToString() + ".txt"), "\nReponse:-\n" + Convert.ToString(dtReponse.Rows[0]["VALUE"]));
                return Convert.ToString(dtReponse.Rows[0]["VALUE"]);
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/EncryptDecrypt_" + DateTime.Now.Day.ToString() + "" + DateTime.Now.Month.ToString() + "" + DateTime.Now.Year.ToString() + ".txt"), "\nError:-\n" + ex.Message + "\n" + ex.TargetSite + "\n" + ex.Source);
                return Value;
            }
        }

        public static List<T> ConvertTo<T>(DataTable dtTmp) where T : new()
        {
            var dataList = new List<T>();
            const BindingFlags flags = BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic;
            var objFieldNames = (from PropertyInfo aProp in typeof(T).GetProperties(flags)
                                 select new
                                 {
                                     Name = aProp.Name,
                                     Type = Nullable.GetUnderlyingType(aProp.PropertyType) ?? aProp.PropertyType
                                 }).ToList();
            var dataTblFieldNames = (from DataColumn aHeader in dtTmp.Columns
                                     select new { Name = aHeader.ColumnName, Type = aHeader.DataType }).ToList();
            var commonFields = objFieldNames.Intersect(dataTblFieldNames).ToList();
            foreach (DataRow dataRow in dtTmp.AsEnumerable().ToList())
            {
                var aTSource = new T();
                foreach (var aField in commonFields)
                {
                    try
                    {
                        PropertyInfo propertyInfos = aTSource.GetType().GetProperty(aField.Name);
                        propertyInfos.SetValue(aTSource, dataRow[aField.Name], null);
                    }
                    catch (Exception ex)
                    {
                        string exec = ex.Message;
                    }
                }
                dataList.Add(aTSource);
            }
            return dataList;
        }

        #region Payment Gateway

        /// <summary>
        /// This is for Resend SMS and email.
        /// </summary>
        /// <param name="InputParam"></param>
        /// <returns></returns>
        public List<StatusReturnProc> ResendSmsEmail(SENDEMAILSMS_URL_REQUEST InputParam)
        {
            //List<object> objList = new List<object>();
            DataTable dt = new DataTable();
            List<StatusReturnProc> statusReturnList = new List<StatusReturnProc>();
            try
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/ResendSmsEmail_" + InputParam.LOGINID + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nResendSmsEmailRequest : " + JsonConvert.SerializeObject(InputParam));
                OracleCommand cmd = new OracleCommand();
                cmd.Parameters.AddWithValue("IN_GROUPID", OracleType.VarChar).Value = InputParam.GROUPID;
                //cmd.Parameters.AddWithValue("IN_TAG_TYPE", OracleType.VarChar).Value = InputParam.TAG_TYPE.ToUpper();
                cmd.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                cmd.CommandText = "GET_PAYMENT_LINK_ID";
                cmd.CommandType = CommandType.StoredProcedure;
                dt = DataClass.GetDataTable(cmd, ConnectionString);
                if (dt != null && dt.Rows.Count > 0)
                {
                    //string url = ConfigurationManager.AppSettings["RESENDSMSEMAIL"].ToString() + "&MERCHANT_ID=" + ConfigurationManager.AppSettings["MERCHANT_ID"].ToString() + "&MERCHANT_ACCESS_CODE=" + ConfigurationManager.AppSettings["MERCHANT_ACCESS_CODE"].ToString() + "&PAYMENT_LINK_ID="+ Convert.ToInt64(dt.Rows[0]["PAYMENT_LINK_ID"]);
                    string url = ConfigurationManager.AppSettings["RESENDSMSEMAIL"].ToString();
                    ASCIIEncoding encoding = new ASCIIEncoding();
                    string data = string.Format("MERCHANT_ID={0}&MERCHANT_ACCESS_CODE={1}&PAYMENT_LINK_ID={2}", ConfigurationManager.AppSettings["MERCHANT_ID"].ToString(), ConfigurationManager.AppSettings["MERCHANT_ACCESS_CODE"].ToString(), Convert.ToInt64(dt.Rows[0]["PAYMENT_LINK_ID"]));
                    byte[] bytes = encoding.GetBytes(data);
                    File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/ResendSmsEmail_" + InputParam.LOGINID + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nPineLabRequest : " + data);
                    //string Result = CommonMethod.CallPinelab(bytes, url);
                    string Result = CommonMethod.CallApiPineLab(bytes, url);
                    PAYMENT_URL_RESPONSE output = new PAYMENT_URL_RESPONSE();
                    output = JsonConvert.DeserializeObject<PAYMENT_URL_RESPONSE>(Result);

                    File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/ResendSmsEmail_" + InputParam.LOGINID + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nPineLabResponse : " + Result);

                    StatusReturnProc statusReturn = new StatusReturnProc();
                    statusReturn.ERRORCODE = Convert.ToString(output.RESPONSE_CODE);
                    statusReturn.ERRORMESSAGE = Convert.ToString(output.RESPONSE_MESSAGE);
                    statusReturnList.Add(statusReturn);
                }
                return statusReturnList;
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/ResendSmsEmail_" + InputParam.LOGINID + "_" + FormatDate(DateTime.Now) + ".txt"), "\nError:-------ResendSmsEmail--------\n" + ex.Message + "\n" + ex.TargetSite + "\n" + ex.Source);
                return null;
            }
        }

        public List<StatusReturnProc> ResendSmsHDFC(SENDEMAILSMS_URL_REQUEST InputParam)
        {
            string HLPNO = string.Empty;
            string PRODUCT = string.Empty;
            string MODEL = string.Empty;
            string SERIALNUMBER = string.Empty;
            string Resultamc = "";
            List<StatusReturnProc> objList = new List<StatusReturnProc>();
            DataTable dt = new DataTable();
            try
            {
                if (InputParam.type == "AMC")
                {

                    //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/ResendAMCSmsHDFC_" + InputParam.LOGINID + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nUpdateAMCRequest : " + JsonConvert.SerializeObject(InputParam));
                    OracleCommand command = new OracleCommand();
                    command.Parameters.AddWithValue("in_id", OracleType.VarChar).Value = InputParam.Id;
                    command.Parameters.AddWithValue("in_paymentmode", OracleType.VarChar).Value = "DIGITAL";
                    command.Parameters.AddWithValue("in_bankname", OracleType.VarChar).Value = "";
                    command.Parameters.AddWithValue("in_chequeno", OracleType.VarChar).Value = "";
                    command.Parameters.AddWithValue("in_cardno", OracleType.VarChar).Value = "";
                    command.Parameters.AddWithValue("in_transactionno", OracleType.VarChar).Value = "";

                    command.Parameters.AddWithValue("in_total", OracleType.VarChar).Value = InputParam.TCRAMOUNT;
                    command.Parameters.Add("data_cursor", OracleType.Cursor).Direction = ParameterDirection.Output;
                    command.CommandText = "AMC_UPDATE_PROC";
                    command.CommandType = CommandType.StoredProcedure;
                    dt = DataClass.GetDataTable(command, ConnectionString);
                    //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateAMC" + InputParam.LoginId + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\nData:-------Check:-------- start2: \n" + dt.Rows[0]["errorcode"].ToString() + "_" + dt.Rows[0]["errormessage"].ToString());
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        int result = Convert.ToInt32(dt.Rows[0]["errorcode"]);
                        // File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/ResendAMCSmsHDFC_" + InputParam.LOGINID + "_" + FormatDate(DateTime.Now) + ".txt"), "\nData:-------ResendSmsHDFC Database Response--------\n result:" + result);


                        if (dt.Rows[0]["errorcode"].ToString() == "1")
                        {
                            for (int k = 0; k < dt.Rows.Count; k++)
                            {
                                HLPNO = HLPNO + ((k == 0 || k == dt.Rows.Count) ? "" : ",") + dt.Rows[k]["HLPNO"].ToString();
                                PRODUCT = PRODUCT + ((k == 0 || k == dt.Rows.Count) ? "" : ",") + dt.Rows[k]["PRODUCT_CODE"].ToString();
                                MODEL = MODEL + ((k == 0 || k == dt.Rows.Count) ? "" : ",") + dt.Rows[k]["MODEL"].ToString();
                                SERIALNUMBER = SERIALNUMBER + ((k == 0 || k == dt.Rows.Count) ? "" : ",") + dt.Rows[k]["SERIALNUMBER"].ToString();
                            }
                            string lg_ref_no = InputParam.GROUPID + "1";
                            string amount = Convert.ToString(Convert.ToDecimal(InputParam.TCRAMOUNT));
                            amount = amount.Replace(",", "");
                            MODEL = MODEL.Replace(".", "_");
                            if (InputParam.PAYMENTMODE != "4")
                            {
                                InputParam.PAYMENTMODE = "1,3,11";
                            }
                            string smsstatus = "{ \"order_no\":\"" + InputParam.GROUPID + "\" }";
                            string emailId = dt.Rows[0]["CUSTOMER_EMAIL_ID"].ToString();
                            string sendType = string.IsNullOrEmpty(emailId) ? "SMS" : "BOTH";
                            //,\"MERCHANT_PARAM1\":\"" + HLPNO + "\",\"MERCHANT_PARAM2\":\"" + PRODUCT + "\",\"MERCHANT_PARAM3\":\"" + MODEL + "\",\"MERCHANT_PARAM4\":\"" + SERIALNUMBER + "\"
                            string url = ConfigurationManager.AppSettings["CREATEPAYMENTURL"].ToString();
                            string data = "{ \"customer_name\":\"" + dt.Rows[0]["CUSTOMERNAME"].ToString() + "\", \"bill_delivery_type\":\"" + sendType + "\",\"customer_mobile_no\":\"" + dt.Rows[0]["CUSTOMER_MOBILE_NO"].ToString() + "\"," +
                                             "\"customer_email_id\":\"" + dt.Rows[0]["CUSTOMER_EMAIL_ID"].ToString() + "\",\"customer_email_subject\":\"Order Payment Request\",\"invoice_description\":\"AMC/TCR\",\"currency\":\"INR\"," +
                                             "\"valid_for\":\"2\",\"valid_type\":\"days\", \"amount\":\"" + amount + "\", \"sub_acc_id\":\" \",\"terms_and_conditions\":\"terms and conditions\"," +
                                             "\"sms_content\":\"Pls call 022-2121212121topayyour LegalEntity_Namebill# Invoice_ID for Invoice_CurrencyInvoice_AmountorpayonlineatPay_Link.\"," +
                                             "\"order_no\":\"" + InputParam.GROUPID + "\",\"merchant_reference_no\":\"" + InputParam.GROUPID + "\",\"merchant_reference_no1\":\"" + HLPNO + "\",\"merchant_reference_no2\":\"" + PRODUCT + "\",\"merchant_reference_no3\":\"" + MODEL + "\",\"merchant_reference_no4\":\"" + SERIALNUMBER + "\" }";
                            // byte[] bytes = encoding.GetBytes(data);

                            //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/ResendAMCSmsHDFC_" + InputParam.LOGINID + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nResendSmsHDFCRequest : " + data);
                            //string Result = CommonMethod.CallPinelab(bytes, url);
                            Resultamc = CommonMethod.CallApihdfc(data, url, InputParam.GROUPID, InputParam.PAYMENTMODE);
                            // string smsresp = CommonMethod.CallApihdfcstatus(smsstatus, url);
                            // File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/ResendAMCSmsHDFC_" + InputParam.LOGINID + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\n-------ResendSmsHDFC_:--------\n" + Resultamc);
                            Generate_Invoice output = new Generate_Invoice();
                            output = JsonConvert.DeserializeObject<Generate_Invoice>(Resultamc);
                            string suc = output.success;
                            if (suc == "true")
                            {
                                try
                                {
                                    OracleCommand urlcommand = new OracleCommand();
                                    urlcommand.Parameters.AddWithValue("IN_GROUPID", OracleType.VarChar).Value = InputParam.GROUPID;
                                    urlcommand.Parameters.AddWithValue("p_amount", OracleType.VarChar).Value = Convert.ToDouble(InputParam.TCRAMOUNT);
                                    urlcommand.Parameters.AddWithValue("p_request_DATE", OracleType.DateTime).Value = DateTime.Now;
                                    urlcommand.Parameters.AddWithValue("p_userid", OracleType.VarChar).Value = InputParam.LOGINID.ToUpper();
                                    urlcommand.Parameters.AddWithValue("P_TYPE", OracleType.VarChar).Value = "AMC";
                                    urlcommand.Parameters.AddWithValue("p_pine_paymentmode", OracleType.VarChar).Value = InputParam.PAYMENTMODE;
                                    urlcommand.Parameters.AddWithValue("P_bankresponse", OracleType.VarChar).Value = Resultamc;
                                    urlcommand.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                                    urlcommand.CommandText = "LGCA_HDFC_REQ_PAY_PROC";
                                    urlcommand.CommandType = CommandType.StoredProcedure;
                                    DataTable dtUrlReponse = new DataTable();
                                    dtUrlReponse = DataClass.GetDataTable(urlcommand, ConnectionString);
                                    //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/ResendAMCSmsHDFC_" + InputParam.LOGINID + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\n-------ResendSmsHDFC_eResponse:--------\n" + dtUrlReponse.Rows[0]["ERRORMESSAGE"].ToString());
                                    StatusReturnProc objResponse = new StatusReturnProc();
                                    objResponse.ERRORCODE = "1";
                                    objResponse.ERRORMESSAGE = Resultamc;
                                    objList.Add(objResponse);
                                }
                                catch (Exception ex)
                                {
                                    File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/ResendAMCSmsHDFC_" + InputParam.LOGINID + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\n-------LGCA_HDFC_REQ_PAY_PROC:--------\n" + ex.Message + "_" + ex.StackTrace);
                                }
                            }
                        }
                        else
                        {
                            StatusReturnProc objResponse = new StatusReturnProc();
                            objResponse.ERRORCODE = dt.Rows[0]["ERRORCODE"].ToString();
                            objResponse.ERRORMESSAGE = dt.Rows[0]["ERRORMESSAGE"].ToString() + " Bit link not generated as ";
                            objList.Add(objResponse);
                        }

                    }
                    else
                    {
                        StatusReturnProc objResponse = new StatusReturnProc();
                        objResponse.ERRORCODE = dt.Rows[0]["ERRORCODE"].ToString();
                        objResponse.ERRORMESSAGE = dt.Rows[0]["ERRORMESSAGE"].ToString();
                        objList.Add(objResponse);
                    }
                }
                else if (InputParam.type == "ACS")
                {
                    DataTable dtTCR = new DataTable();
                    //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/ResendTCRSmsHDFC_" + InputParam.LOGINID + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nUpdateAMCRequest : " + JsonConvert.SerializeObject(InputParam));
                    OracleCommand command = new OracleCommand();
                    command.Parameters.AddWithValue("in_GROUPID", OracleType.VarChar).Value = InputParam.GROUPID;
                    command.Parameters.Add("data_cursor", OracleType.Cursor).Direction = ParameterDirection.Output;
                    command.CommandText = "GETACS_RESEND_PROC";
                    command.CommandType = CommandType.StoredProcedure;
                    dtTCR = DataClass.GetDataTable(command, ConnectionString);
                    if (dtTCR != null && dtTCR.Rows.Count > 0)
                    {
                        if (dtTCR.Rows[0]["errorcode"].ToString() == "1")
                        {
                            string url = ConfigurationManager.AppSettings["CREATEPAYMENTURL"].ToString();
                            string amount = Convert.ToString(dtTCR.Rows[0]["AMOUNT"].ToString());
                            amount = amount.Replace(",", "");
                            MODEL = dtTCR.Rows[0]["MODEL"].ToString();
                            MODEL = MODEL.Replace(".", "_");
                            // PRODUCT = Convert.ToString(dtTCR.Rows[0]["PRODUCT_CODE"].ToString());
                            // PRODUCT = PRODUCT.Replace(".", "-");
                            string tcrno = Convert.ToString(dtTCR.Rows[0]["TCRNO"].ToString());
                            tcrno = tcrno.Replace("/", "-");

                            string emailId = dtTCR.Rows[0]["CUSTOMER_EMAIL_ID"].ToString();
                            string sendType = string.IsNullOrEmpty(emailId) ? "SMS" : "BOTH";
                            //,\"MERCHANT_PARAM1\":\"" + HLPNO + "\",\"MERCHANT_PARAM2\":\"" + PRODUCT + "\",\"MERCHANT_PARAM3\":\"" + MODEL + "\",\"MERCHANT_PARAM4\":\"" + SERIALNUMBER + "\"  " + dtTCR.Rows[0]["CUSTOMER_MOBILE_NO"].ToString() + "
                            string urll = ConfigurationManager.AppSettings["CREATEPAYMENTURL"].ToString();
                            string data = "{ \"customer_name\":\"" + dtTCR.Rows[0]["CUSTOMERNAME"].ToString() + "\", \"bill_delivery_type\":\"" + sendType + "\",\"customer_mobile_no\":\"" + dtTCR.Rows[0]["CUSTOMER_MOBILE_NO"].ToString() + "\"," +
                                             "\"customer_email_id\":\"" + dtTCR.Rows[0]["CUSTOMER_EMAIL_ID"].ToString() + "\",\"customer_email_subject\":\"Order Payment Request\",\"invoice_description\":\"AMC/TCR\",\"currency\":\"INR\"," +
                                             "\"valid_for\":\"2\",\"valid_type\":\"days\", \"amount\":\"" + amount + "\", \"sub_acc_id\":\" \",\"terms_and_conditions\":\"terms and conditions\"," +
                                             "\"sms_content\":\"Pls call 022-2121212121topayyour LegalEntity_Namebill# Invoice_ID for Invoice_CurrencyInvoice_AmountorpayonlineatPay_Link.\"," +
                                              "\"order_no\":\"" + InputParam.GROUPID + "\",\"merchant_reference_no\":\"" + InputParam.GROUPID + "\",\"merchant_reference_no1\":\"" + tcrno + "\",\"merchant_reference_no2\":\"" + PRODUCT + "\",\"merchant_reference_no3\":\"" + MODEL + "\",\"merchant_reference_no4\":\"" + Convert.ToString(dtTCR.Rows[0]["SERIALNUMBER"].ToString()) + "\" }";

                            // byte[] bytes = encoding.GetBytes(data);                              
                            string Result = CommonMethod.CallApihdfc(data, url, InputParam.GROUPID, "1,3,11");
                            // File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/ResendACSSmsHDFC_" + InputParam.LOGINID + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nPineLabRequest : " + data);
                            //string Result = CommonMethod.CallPinelab(bytes, url);

                            Generate_Invoice output = new Generate_Invoice();
                            output = JsonConvert.DeserializeObject<Generate_Invoice>(Result);
                            //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/ResendACSSmsHDFC_" + InputParam.LOGINID + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nPineLabResponse : " + output);
                            string suc = output.success;
                            if (suc == "true")
                            {
                                try
                                {
                                    OracleCommand urlcommandd = new OracleCommand();
                                    urlcommandd.Parameters.AddWithValue("IN_GROUPID", OracleType.VarChar).Value = InputParam.GROUPID;
                                    urlcommandd.Parameters.AddWithValue("p_amount", OracleType.VarChar).Value = amount;
                                    urlcommandd.Parameters.AddWithValue("p_request_DATE", OracleType.DateTime).Value = DateTime.Now;
                                    urlcommandd.Parameters.AddWithValue("p_userid", OracleType.VarChar).Value = InputParam.LOGINID.ToUpper();
                                    urlcommandd.Parameters.AddWithValue("P_TYPE", OracleType.VarChar).Value = "ACS";
                                    urlcommandd.Parameters.AddWithValue("p_pine_paymentmode", OracleType.VarChar).Value = "1,3,11";
                                    urlcommandd.Parameters.AddWithValue("P_bankresponse", OracleType.VarChar).Value = Result;
                                    urlcommandd.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                                    urlcommandd.CommandText = "LGCA_HDFC_REQ_PAY_PROC";
                                    urlcommandd.CommandType = CommandType.StoredProcedure;
                                    DataTable dtUrlReponsee = new DataTable();
                                    dtUrlReponsee = DataClass.GetDataTable(urlcommandd, ConnectionString);
                                    //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/ResendACSSmsHDFC_" + InputParam.LOGINID + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\nData:-------tcr_partdetail_proc Result:--------\n" + dtTCR.Rows[0]["errorcode"].ToString());
                                    StatusReturnProc objResponse = new StatusReturnProc();
                                    objResponse.ERRORCODE = dtUrlReponsee.Rows[0]["ERRORCODE"].ToString();
                                    objResponse.ERRORMESSAGE = Result;
                                    //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/ResendACSSmsHDFC_" + InputParam.LOGINID + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\nData:-------tcr_afertSave Result:--------\n" + dtUrlReponsee.Rows[0]["ERRORCODE"].ToString());
                                    objList.Add(objResponse);
                                    // return objList;
                                }
                                catch (Exception ex)
                                {
                                    //File.AppendAllText(System.Web.HttpContext.Current.Server..MapPath("~/ErrorLogs/SubmitRecordsError_" + InputParam.LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError(ProcessTCR.cmdProcCall) : " + ex.Message.ToString() + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                                }
                            }
                        }
                        else
                        {
                            //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/ResendACSSmsHDFC_" + InputParam.LOGINID + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError(GETTCR_Detail.cmdProcCall) : " + dtTCR.Rows[0]["errormessage"].ToString());
                            StatusReturnProc objResponse = new StatusReturnProc();
                            objResponse.ERRORCODE = dtTCR.Rows[0]["ERRORCODE"].ToString();
                            objResponse.ERRORMESSAGE = dtTCR.Rows[0]["errormessage"].ToString();
                            objList.Add(objResponse);
                        }

                    }
                    else
                    {
                        File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/ResendACSSmsHDFC_" + InputParam.LOGINID + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError(GETTCR_Detail.cmdProcCall) : NOT RECORD FOUND");
                        StatusReturnProc objResponse = new StatusReturnProc();
                        objResponse.ERRORCODE = "0";
                        objResponse.ERRORMESSAGE = "No Record Found";
                        objList.Add(objResponse);
                    }
                }
                else if (InputParam.type == "MNU")
                {
                    DataTable dtTCR = new DataTable();
                    //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/ResendTCRSmsHDFC_" + InputParam.LOGINID + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nUpdateAMCRequest : " + JsonConvert.SerializeObject(InputParam));
                    OracleCommand command = new OracleCommand();
                    command.Parameters.AddWithValue("in_GROUPID", OracleType.VarChar).Value = InputParam.GROUPID;
                    command.Parameters.Add("data_cursor", OracleType.Cursor).Direction = ParameterDirection.Output;
                    command.CommandText = "GETMNU_RESEND_PROC";
                    command.CommandType = CommandType.StoredProcedure;
                    dtTCR = DataClass.GetDataTable(command, ConnectionString);
                    if (dtTCR != null && dtTCR.Rows.Count > 0)
                    {
                        if (dtTCR.Rows[0]["errorcode"].ToString() == "1")
                        {
                            string url = ConfigurationManager.AppSettings["CREATEPAYMENTURL"].ToString();
                            string amount = Convert.ToString(dtTCR.Rows[0]["AMOUNT"].ToString());
                            amount = amount.Replace(",", "");
                            MODEL = dtTCR.Rows[0]["MODEL"].ToString();
                            MODEL = MODEL.Replace(".", "_");
                            // PRODUCT = Convert.ToString(dtTCR.Rows[0]["PRODUCT_CODE"].ToString());
                            // PRODUCT = PRODUCT.Replace(".", "-");
                            string tcrno = Convert.ToString(dtTCR.Rows[0]["TCRNO"].ToString());
                            tcrno = tcrno.Replace("/", "-");
                            string emailId = dtTCR.Rows[0]["CUSTOMER_EMAIL_ID"].ToString();
                            string sendType = string.IsNullOrEmpty(emailId) ? "SMS" : "BOTH";

                            //,\"MERCHANT_PARAM1\":\"" + HLPNO + "\",\"MERCHANT_PARAM2\":\"" + PRODUCT + "\",\"MERCHANT_PARAM3\":\"" + MODEL + "\",\"MERCHANT_PARAM4\":\"" + SERIALNUMBER + "\"  " + dtTCR.Rows[0]["CUSTOMER_MOBILE_NO"].ToString() + "
                            string urll = ConfigurationManager.AppSettings["CREATEPAYMENTURL"].ToString();
                            string data = "{ \"customer_name\":\"" + dtTCR.Rows[0]["CUSTOMERNAME"].ToString() + "\", \"bill_delivery_type\":\"" + sendType + "\",\"customer_mobile_no\":\"" + dtTCR.Rows[0]["CUSTOMER_MOBILE_NO"].ToString() + "\"," +
                                             "\"customer_email_id\":\"" + dtTCR.Rows[0]["CUSTOMER_EMAIL_ID"].ToString() + "\",\"customer_email_subject\":\"Order Payment Request\",\"invoice_description\":\"AMC/TCR\",\"currency\":\"INR\"," +
                                             "\"valid_for\":\"2\",\"valid_type\":\"days\", \"amount\":\"" + amount + "\", \"sub_acc_id\":\" \",\"terms_and_conditions\":\"terms and conditions\"," +
                                             "\"sms_content\":\"Pls call 022-2121212121topayyour LegalEntity_Namebill# Invoice_ID for Invoice_CurrencyInvoice_AmountorpayonlineatPay_Link.\"," +
                                              "\"order_no\":\"" + InputParam.GROUPID + "\",\"merchant_reference_no\":\"" + InputParam.GROUPID + "\",\"merchant_reference_no1\":\"" + tcrno + "\",\"merchant_reference_no2\":\"" + PRODUCT + "\",\"merchant_reference_no3\":\"" + MODEL + "\",\"merchant_reference_no4\":\"" + Convert.ToString(dtTCR.Rows[0]["SERIALNUMBER"].ToString()) + "\" }";

                            // byte[] bytes = encoding.GetBytes(data);                              
                            string Result = CommonMethod.CallApihdfc(data, url, InputParam.GROUPID, "1,3,11");
                            //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/ResendMNUSmsHDFC_" + InputParam.LOGINID + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nPineLabRequest : " + data);
                            //string Result = CommonMethod.CallPinelab(bytes, url);

                            Generate_Invoice output = new Generate_Invoice();
                            output = JsonConvert.DeserializeObject<Generate_Invoice>(Result);
                            //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/ResendMNUSmsHDFC_" + InputParam.LOGINID + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nPineLabResponse : " + output);
                            string suc = output.success;
                            if (suc == "true")
                            {
                                try
                                {
                                    OracleCommand urlcommandd = new OracleCommand();
                                    urlcommandd.Parameters.AddWithValue("IN_GROUPID", OracleType.VarChar).Value = InputParam.GROUPID;
                                    urlcommandd.Parameters.AddWithValue("p_amount", OracleType.VarChar).Value = amount;
                                    urlcommandd.Parameters.AddWithValue("p_request_DATE", OracleType.DateTime).Value = DateTime.Now;
                                    urlcommandd.Parameters.AddWithValue("p_userid", OracleType.VarChar).Value = InputParam.LOGINID.ToUpper();
                                    urlcommandd.Parameters.AddWithValue("P_TYPE", OracleType.VarChar).Value = "MNU";
                                    urlcommandd.Parameters.AddWithValue("p_pine_paymentmode", OracleType.VarChar).Value = "1,3,11";
                                    urlcommandd.Parameters.AddWithValue("P_bankresponse", OracleType.VarChar).Value = Result;
                                    urlcommandd.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                                    urlcommandd.CommandText = "LGCA_HDFC_REQ_PAY_PROC";
                                    urlcommandd.CommandType = CommandType.StoredProcedure;
                                    DataTable dtUrlReponsee = new DataTable();
                                    dtUrlReponsee = DataClass.GetDataTable(urlcommandd, ConnectionString);
                                    //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/ResendMNUSmsHDFC_" + InputParam.LOGINID + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\nData:-------tcr_partdetail_proc Result:--------\n" + dtTCR.Rows[0]["errorcode"].ToString());
                                    StatusReturnProc objResponse = new StatusReturnProc();
                                    objResponse.ERRORCODE = dtUrlReponsee.Rows[0]["ERRORCODE"].ToString();
                                    objResponse.ERRORMESSAGE = Result;
                                    //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/ResendMNUSmsHDFC_" + InputParam.LOGINID + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\nData:-------tcr_afertSave Result:--------\n" + dtUrlReponsee.Rows[0]["ERRORCODE"].ToString());
                                    objList.Add(objResponse);
                                    // return objList;
                                }
                                catch (Exception ex)
                                {
                                    //File.AppendAllText(System.Web.HttpContext.Current.Server..MapPath("~/ErrorLogs/SubmitRecordsError_" + InputParam.LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError(ProcessTCR.cmdProcCall) : " + ex.Message.ToString() + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                                }
                            }
                        }
                        else
                        {
                            // File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/ResendMNUSmsHDFC_" + InputParam.LOGINID + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError(GETTCR_Detail.cmdProcCall) : " + dtTCR.Rows[0]["errormessage"].ToString());
                            StatusReturnProc objResponse = new StatusReturnProc();
                            objResponse.ERRORCODE = dtTCR.Rows[0]["ERRORCODE"].ToString();
                            objResponse.ERRORMESSAGE = dtTCR.Rows[0]["errormessage"].ToString();
                            objList.Add(objResponse);
                        }

                    }
                    else
                    {
                        File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/ResendMNUSmsHDFC_" + InputParam.LOGINID + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError(GETTCR_Detail.cmdProcCall) : NOT RECORD FOUND");
                        StatusReturnProc objResponse = new StatusReturnProc();
                        objResponse.ERRORCODE = "0";
                        objResponse.ERRORMESSAGE = "No Record Found";
                        objList.Add(objResponse);
                    }
                }
                else
                {
                    DataTable dtTCR = new DataTable();
                    //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/ResendTCRSmsHDFC_" + InputParam.LOGINID + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nUpdateAMCRequest : " + JsonConvert.SerializeObject(InputParam));
                    OracleCommand command = new OracleCommand();
                    command.Parameters.AddWithValue("in_GROUPID", OracleType.VarChar).Value = InputParam.GROUPID;
                    command.Parameters.Add("data_cursor", OracleType.Cursor).Direction = ParameterDirection.Output;
                    command.CommandText = "GETTCR_RESEND_PROC";
                    command.CommandType = CommandType.StoredProcedure;
                    dtTCR = DataClass.GetDataTable(command, ConnectionString);
                    if (dtTCR != null && dtTCR.Rows.Count > 0)
                    {
                        if (dtTCR.Rows[0]["errorcode"].ToString() == "1")
                        {
                            string url = ConfigurationManager.AppSettings["CREATEPAYMENTURL"].ToString();
                            string amount = Convert.ToString(dtTCR.Rows[0]["AMOUNT"].ToString());
                            amount = amount.Replace(",", "");
                            MODEL = dtTCR.Rows[0]["MODEL"].ToString();
                            MODEL = MODEL.Replace(".", "_");
                            // PRODUCT = Convert.ToString(dtTCR.Rows[0]["PRODUCT_CODE"].ToString());
                            // PRODUCT = PRODUCT.Replace(".", "-");
                            string tcrno = Convert.ToString(dtTCR.Rows[0]["TCRNO"].ToString());
                            tcrno = tcrno.Replace("/", "-");
                            string emailId = dtTCR.Rows[0]["CUSTOMER_EMAIL_ID"].ToString();
                            string sendType = string.IsNullOrEmpty(emailId) ? "SMS" : "BOTH";

                            //,\"MERCHANT_PARAM1\":\"" + HLPNO + "\",\"MERCHANT_PARAM2\":\"" + PRODUCT + "\",\"MERCHANT_PARAM3\":\"" + MODEL + "\",\"MERCHANT_PARAM4\":\"" + SERIALNUMBER + "\"  " + dtTCR.Rows[0]["CUSTOMER_MOBILE_NO"].ToString() + "
                            string urll = ConfigurationManager.AppSettings["CREATEPAYMENTURL"].ToString();
                            string data = "{ \"customer_name\":\"" + dtTCR.Rows[0]["CUSTOMERNAME"].ToString() + "\", \"bill_delivery_type\":\"" + sendType + "\",\"customer_mobile_no\":\"" + dtTCR.Rows[0]["CUSTOMER_MOBILE_NO"].ToString() + "\"," +
                                             "\"customer_email_id\":\"" + dtTCR.Rows[0]["CUSTOMER_EMAIL_ID"].ToString() + "\",\"customer_email_subject\":\"Order Payment Request\",\"invoice_description\":\"AMC/TCR\",\"currency\":\"INR\"," +
                                             "\"valid_for\":\"2\",\"valid_type\":\"days\", \"amount\":\"" + amount + "\", \"sub_acc_id\":\" \",\"terms_and_conditions\":\"terms and conditions\"," +
                                             "\"sms_content\":\"Pls call 022-2121212121topayyour LegalEntity_Namebill# Invoice_ID for Invoice_CurrencyInvoice_AmountorpayonlineatPay_Link.\"," +
                                              "\"order_no\":\"" + InputParam.GROUPID + "\",\"merchant_reference_no\":\"" + InputParam.GROUPID + "\",\"merchant_reference_no1\":\"" + tcrno + "\",\"merchant_reference_no2\":\"" + PRODUCT + "\",\"merchant_reference_no3\":\"" + MODEL + "\",\"merchant_reference_no4\":\"" + Convert.ToString(dtTCR.Rows[0]["SERIALNUMBER"].ToString()) + "\" }";

                            // byte[] bytes = encoding.GetBytes(data);                              
                            string Result = CommonMethod.CallApihdfc(data, url, InputParam.GROUPID, "1,3,11");
                            //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/ResendTCRSmsHDFC_" + InputParam.LOGINID + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nPineLabRequest : " + data);
                            //string Result = CommonMethod.CallPinelab(bytes, url);

                            Generate_Invoice output = new Generate_Invoice();
                            output = JsonConvert.DeserializeObject<Generate_Invoice>(Result);
                            //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/ResendTCRSmsHDFC_" + InputParam.LOGINID + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nPineLabResponse : " + output);
                            string suc = output.success;
                            if (suc == "true")
                            {
                                try
                                {
                                    OracleCommand urlcommandd = new OracleCommand();
                                    urlcommandd.Parameters.AddWithValue("IN_GROUPID", OracleType.VarChar).Value = InputParam.GROUPID;
                                    urlcommandd.Parameters.AddWithValue("p_amount", OracleType.VarChar).Value = amount;
                                    urlcommandd.Parameters.AddWithValue("p_request_DATE", OracleType.DateTime).Value = DateTime.Now;
                                    urlcommandd.Parameters.AddWithValue("p_userid", OracleType.VarChar).Value = InputParam.LOGINID.ToUpper();
                                    urlcommandd.Parameters.AddWithValue("P_TYPE", OracleType.VarChar).Value = "TCR";
                                    urlcommandd.Parameters.AddWithValue("p_pine_paymentmode", OracleType.VarChar).Value = "1,3,11";
                                    urlcommandd.Parameters.AddWithValue("P_bankresponse", OracleType.VarChar).Value = Result;
                                    urlcommandd.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                                    urlcommandd.CommandText = "LGCA_HDFC_REQ_PAY_PROC";
                                    urlcommandd.CommandType = CommandType.StoredProcedure;
                                    DataTable dtUrlReponsee = new DataTable();
                                    dtUrlReponsee = DataClass.GetDataTable(urlcommandd, ConnectionString);
                                    // File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/ResendTCRSmsHDFC_" + InputParam.LOGINID + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\nData:-------tcr_partdetail_proc Result:--------\n" + dtTCR.Rows[0]["errorcode"].ToString());
                                    StatusReturnProc objResponse = new StatusReturnProc();
                                    objResponse.ERRORCODE = dtUrlReponsee.Rows[0]["ERRORCODE"].ToString();
                                    objResponse.ERRORMESSAGE = Result;
                                    // File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/ResendTCRSmsHDFC_" + InputParam.LOGINID + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\nData:-------tcr_afertSave Result:--------\n" + dtUrlReponsee.Rows[0]["ERRORCODE"].ToString());
                                    objList.Add(objResponse);
                                    // return objList;
                                }
                                catch (Exception ex)
                                {
                                    //File.AppendAllText(System.Web.HttpContext.Current.Server..MapPath("~/ErrorLogs/SubmitRecordsError_" + InputParam.LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError(ProcessTCR.cmdProcCall) : " + ex.Message.ToString() + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                                }
                            }
                        }
                        else
                        {
                            //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/ResendTCRSmsHDFC_" + InputParam.LOGINID + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError(GETTCR_Detail.cmdProcCall) : " + dtTCR.Rows[0]["errormessage"].ToString());
                            StatusReturnProc objResponse = new StatusReturnProc();
                            objResponse.ERRORCODE = dtTCR.Rows[0]["ERRORCODE"].ToString();
                            objResponse.ERRORMESSAGE = dtTCR.Rows[0]["errormessage"].ToString();
                            objList.Add(objResponse);
                        }

                    }
                    else
                    {
                        File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/ResendTCRSmsHDFC_" + InputParam.LOGINID + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError(GETTCR_Detail.cmdProcCall) : NOT RECORD FOUND");
                        StatusReturnProc objResponse = new StatusReturnProc();
                        objResponse.ERRORCODE = "0";
                        objResponse.ERRORMESSAGE = "No Record Found";
                        objList.Add(objResponse);
                    }
                }


                return objList;
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/ResendAMCTCRSmsHDFC_" + InputParam.LOGINID + "_" + FormatDate(DateTime.Now) + ".txt"), "\nData:-------ResendSmsHDFC_--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                return null;
            }
        }


        /// <summary>
        /// This is for Check Payment Status.
        /// </summary>
        /// <param name="InputParam"></param>
        /// <returns></returns>
        /// 
        public List<StatusReturnProc> CheckHDFCPayStatus(SENDEMAILSMS_URL_REQUEST InputParam)
        {
            //List<object> objList = new List<object>();
            DataTable dt = new DataTable();
            List<StatusReturnProc> statusReturnList = new List<StatusReturnProc>();
            try
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/CheckHDFCPayStatusbefore" + InputParam.LOGINID + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nCheckHDFCPayStatus : " + JsonConvert.SerializeObject(InputParam));
                OracleCommand cmd = new OracleCommand();
                cmd.Parameters.AddWithValue("IN_GROUPID", OracleType.VarChar).Value = InputParam.GROUPID;
                cmd.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                cmd.CommandText = "GET_HDFC_PAY_STAUS";
                cmd.CommandType = CommandType.StoredProcedure;
                dt = DataClass.GetDataTable(cmd, ConnectionString);
                if (dt != null && dt.Rows.Count > 0)
                {
                    File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/CheckHDFCPayStatus" + InputParam.LOGINID + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nCheckHDFCPayStatus : " + Convert.ToString(dt.Rows[0]["errorcode"]));
                    StatusReturnProc statusReturn = new StatusReturnProc();
                    statusReturn.ERRORCODE = Convert.ToString(dt.Rows[0]["errorcode"]);
                    statusReturn.ERRORMESSAGE = Convert.ToString(dt.Rows[0]["errormessage"]);
                    statusReturnList.Add(statusReturn);
                }
                return statusReturnList;
            }

            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/CheckHDFCPayStatus" + InputParam.LOGINID + "_" + FormatDate(DateTime.Now) + ".txt"), "\nError:--\n" + ex.Message + "\n" + ex.TargetSite + "\n" + ex.Source);
                return null;
            }
        }
        public List<StatusReturnProc> CheckPaymentStatus(SENDEMAILSMS_URL_REQUEST InputParam)
        {
            //List<object> objList = new List<object>();
            DataTable dt = new DataTable();
            List<StatusReturnProc> statusReturnList = new List<StatusReturnProc>();
            try
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/CheckPaymentStatus_" + InputParam.LOGINID + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nCheckPaymentRequest : " + JsonConvert.SerializeObject(InputParam));
                OracleCommand cmd = new OracleCommand();
                cmd.Parameters.AddWithValue("IN_GROUPID", OracleType.VarChar).Value = InputParam.GROUPID;
                cmd.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                cmd.CommandText = "GET_PAYMENT_STATUS";
                cmd.CommandType = CommandType.StoredProcedure;
                dt = DataClass.GetDataTable(cmd, ConnectionString);
                if (dt != null && dt.Rows.Count > 0)
                {
                    //string url = ConfigurationManager.AppSettings["GETSTATUS"].ToString() + "&MERCHANT_ID=" + ConfigurationManager.AppSettings["MERCHANT_ID"].ToString() + "&MERCHANT_ACCESS_CODE=" + ConfigurationManager.AppSettings["MERCHANT_ACCESS_CODE"].ToString() + "&REFERENCE_NO=" + InputParam.GROUPID.ToString(); //+ Convert.ToInt64(dt.Rows[0]["PAYMENT_LINK_ID"]);
                    string url = ConfigurationManager.AppSettings["GETSTATUS"].ToString();
                    ASCIIEncoding encoding = new ASCIIEncoding();
                    string data = string.Format("MERCHANT_ID={0}&MERCHANT_ACCESS_CODE={1}&REFERENCE_NO={2}", ConfigurationManager.AppSettings["MERCHANT_ID"].ToString(), ConfigurationManager.AppSettings["MERCHANT_ACCESS_CODE"].ToString(), dt.Rows[0]["LG_REF_NO"].ToString());
                    byte[] bytes = encoding.GetBytes(data);
                    File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/CheckPaymentStatus_" + InputParam.LOGINID + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nPineLabRequest : " + data);
                    //string Result = CommonMethod.CallPinelab(bytes, url);
                    string Result = CommonMethod.CallApiPineLab(bytes, url);
                    UPDATE_PAYMENT_STATUS output = new UPDATE_PAYMENT_STATUS();
                    output = JsonConvert.DeserializeObject<UPDATE_PAYMENT_STATUS>(Result);
                    File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/CheckPaymentStatus_" + InputParam.LOGINID + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nPineLabResponse : " + Result);
                    if (output.RESPONSE_CODE == 1)
                    {

                        OracleCommand cmd1 = new OracleCommand();
                        cmd1.Parameters.AddWithValue("IN_GROUPID", OracleType.VarChar).Value = dt.Rows[0]["LG_REF_NO"].ToString();
                        cmd1.Parameters.AddWithValue("IN_RESPONSE_CODE", OracleType.VarChar).Value = output.RESPONSE_CODE;
                        cmd1.Parameters.AddWithValue("IN_RESPONSE_MESSAGE", OracleType.VarChar).Value = output.RESPONSE_MESSAGE;
                        cmd1.Parameters.AddWithValue("IN_AUTH_CODE", OracleType.VarChar).Value = output.AUTH_CODE;
                        cmd1.Parameters.AddWithValue("IN_REFERENCE_NO", OracleType.VarChar).Value = output.RRN;
                        cmd1.Parameters.AddWithValue("IN_PAYMENT_MODE", OracleType.VarChar).Value = output.PAYMENT_MODE;
                        cmd1.Parameters.AddWithValue("IN_PINE_PG_TRANSACTION_ID", OracleType.VarChar).Value = output.PINE_PG_TRANSACTION_ID;
                        cmd1.Parameters.AddWithValue("IN_ACQUIRER_NAME", OracleType.VarChar).Value = output.ACQUIRER_NAME;
                        cmd1.Parameters.AddWithValue("IN_AMOUNT", OracleType.Float).Value = output.AMOUNT;
                        cmd1.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                        cmd1.CommandText = "UPDATE_PAYMENT_STATUS";
                        cmd1.CommandType = CommandType.StoredProcedure;
                        DataTable dtStatus = new DataTable();
                        dtStatus = DataClass.GetDataTable(cmd1, ConnectionString);
                        File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/CheckPaymentStatus_" + InputParam.LOGINID + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nPineLabResponse : " + dtStatus.Rows[0]["errormessage"].ToString());
                        if (dtStatus.Rows[0]["errorcode"].ToString() == "1")
                        {
                            StatusReturnProc statusReturn = new StatusReturnProc();
                            statusReturn.ERRORCODE = Convert.ToString(output.RESPONSE_CODE);
                            statusReturn.ERRORMESSAGE = Convert.ToString(output.RESPONSE_MESSAGE);
                            statusReturnList.Add(statusReturn);
                            try
                            {
                                if (dtStatus.Rows[0]["amctcr"].ToString() == "AMC")
                                {
                                    OracleConnection conn = new OracleConnection(ConnectionString);
                                    if (conn.State != ConnectionState.Open)
                                        conn.Open();
                                    OracleCommand cmdProcCall = new OracleCommand();
                                    cmdProcCall.Connection = conn;
                                    cmdProcCall.CommandType = CommandType.StoredProcedure;
                                    cmdProcCall.CommandText = "CSNET_LG_AMC_SMS_PROC('" + InputParam.GROUPID + "')";
                                    //cmdProcCall.Parameters.AddWithValue("GroupID", OracleType.VarChar).Value = GroupID;
                                    cmdProcCall.ExecuteNonQuery();
                                    conn.Close();
                                }
                                else if (dtStatus.Rows[0]["amctcr"].ToString() == "TCR")
                                {
                                    OracleConnection conn = new OracleConnection(ConnectionString);
                                    if (conn.State != ConnectionState.Open)
                                        conn.Open();
                                    OracleCommand cmdProcCall = new OracleCommand();
                                    cmdProcCall.Connection = conn;
                                    cmdProcCall.CommandType = CommandType.StoredProcedure;
                                    cmdProcCall.CommandText = "CSNET_LG_TCR_SMS_PROC('" + InputParam.GROUPID + "')";
                                    //cmdProcCall.Parameters.AddWithValue("GroupID", OracleType.VarChar).Value = GroupID;
                                    cmdProcCall.ExecuteNonQuery();
                                    conn.Close();
                                }

                            }
                            catch (Exception ex)
                            {
                                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/Logs/CheckPaymentStatus_" + InputParam.LOGINID + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError(ProcessAMC.cmdProcCall) : " + ex.Message.ToString());
                            }

                        }
                        else
                        {
                            StatusReturnProc statusReturn = new StatusReturnProc();
                            statusReturn.ERRORCODE = Convert.ToString(dt.Rows[0]["errorcode"]);
                            statusReturn.ERRORMESSAGE = Convert.ToString(dt.Rows[0]["errormessage"]);
                            statusReturnList.Add(statusReturn);
                        }
                    }
                    else
                    {
                        StatusReturnProc statusReturn = new StatusReturnProc();
                        statusReturn.ERRORCODE = Convert.ToString(output.RESPONSE_CODE);
                        statusReturn.ERRORMESSAGE = Convert.ToString(output.RESPONSE_MESSAGE);
                        statusReturnList.Add(statusReturn);
                    }
                }
                else
                {
                    StatusReturnProc statusReturn = new StatusReturnProc();
                    statusReturn.ERRORCODE = Convert.ToString(dt.Rows[0]["errorcode"]);
                    statusReturn.ERRORMESSAGE = Convert.ToString(dt.Rows[0]["errormessage"]);
                    statusReturnList.Add(statusReturn);
                }
                return statusReturnList;
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/CheckPaymentStatus_" + InputParam.LOGINID + "_" + FormatDate(DateTime.Now) + ".txt"), "\nError:--\n" + ex.Message + "\n" + ex.TargetSite + "\n" + ex.Source);
                return null;
            }
        }
        public List<StatusReturnProc> CheckQrCodeStatus(SENDEMAILSMS_URL_REQUEST InputParam)
        {
            //List<object> objList = new List<object>();
            DataTable dt = new DataTable();
            List<StatusReturnProc> statusReturnList = new List<StatusReturnProc>();
            try
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/CheckPaymentStatus_" + InputParam.LOGINID + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nCheckPaymentRequest : " + JsonConvert.SerializeObject(InputParam));
                OracleCommand cmd = new OracleCommand();
                cmd.Parameters.AddWithValue("IN_GROUPID", OracleType.VarChar).Value = InputParam.GROUPID;
                cmd.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                cmd.CommandText = "GET_QR_STATUS";
                cmd.CommandType = CommandType.StoredProcedure;
                dt = DataClass.GetDataTable(cmd, ConnectionString);
                if (dt != null && dt.Rows.Count > 0)
                {

                    StatusReturnProc statusReturn = new StatusReturnProc();
                    statusReturn.ERRORCODE = Convert.ToString(dt.Rows[0]["errorcode"]);
                    statusReturn.ERRORMESSAGE = Convert.ToString(dt.Rows[0]["errormessage"]);
                    statusReturnList.Add(statusReturn);
                }
                else
                {
                    StatusReturnProc statusReturn = new StatusReturnProc();
                    statusReturn.ERRORCODE = Convert.ToString(dt.Rows[0]["errorcode"]);
                    statusReturn.ERRORMESSAGE = Convert.ToString(dt.Rows[0]["errormessage"]);
                    statusReturnList.Add(statusReturn);
                }
                return statusReturnList;
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/CheckPaymentStatus_" + InputParam.LOGINID + "_" + FormatDate(DateTime.Now) + ".txt"), "\nError:--\n" + ex.Message + "\n" + ex.TargetSite + "\n" + ex.Source);
                return null;
            }
        }
        /// <summary>
        /// This is for pine lab for status update
        /// </summary>
        /// <param name="InputParam"></param>
        /// <returns></returns>
        public List<ServiceEntityResultModel> RegenrateQrcode(RegenrateModel InputParam)
        {
            //List<object> objList = new List<object>();
            DataTable dt = new DataTable();
            //List<ServiceEntityResultModel> statusReturnList = new List<ServiceEntityResultModel>();
            try
            {
                //Check QR Code Status      
                List<ServiceEntityResultModel> objList = new List<ServiceEntityResultModel>();

                string amount = Convert.ToString(InputParam.TCRAMOUNT);
                amount = amount.Replace(",", "");
                string MODEL = InputParam.MODEL;
                MODEL = MODEL.Replace(".", "_");
                string PRODUCT = InputParam.PRODUCT_CODE;
                PRODUCT = PRODUCT.Replace(".", "-");
                string tcrno = InputParam.TCRNO;
                tcrno = tcrno.Replace("/", "-");
                //string Result = CommonMethod.CallPinelab(bytes, url);
                // File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateDiscount_" + InputParam.LOGINID + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nBeforesave : ");
                string Result = CommonMethod.CallApihdfcqrcode(amount, InputParam.GROUPID, tcrno, PRODUCT, MODEL, userBranchName, InputParam.GROUPID);
                //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateDiscount_" + InputParam.LOGINID + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nPineLabRequest : " + Result);
                Generate_Invoice output = new Generate_Invoice();
                try
                {
                    OracleCommand urlcommandn = new OracleCommand();
                    urlcommandn.Parameters.AddWithValue("IN_GROUPID", OracleType.VarChar).Value = InputParam.GROUPID;
                    urlcommandn.Parameters.AddWithValue("p_amount", OracleType.VarChar).Value = amount;
                    urlcommandn.Parameters.AddWithValue("p_request_DATE", OracleType.DateTime).Value = DateTime.Now;
                    urlcommandn.Parameters.AddWithValue("p_userid", OracleType.VarChar).Value = InputParam.LOGINID.ToUpper();
                    urlcommandn.Parameters.AddWithValue("P_TYPE", OracleType.VarChar).Value = "TCR";
                    urlcommandn.Parameters.AddWithValue("p_pine_paymentmode", OracleType.VarChar).Value = "1,3,12";
                    urlcommandn.Parameters.AddWithValue("P_bankresponse", OracleType.VarChar).Value = Result;
                    urlcommandn.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                    urlcommandn.CommandText = "LGCA_HDFC_REQ_PAY_PROC";
                    urlcommandn.CommandType = CommandType.StoredProcedure;
                    DataTable dtUrlReponses = new DataTable();
                    dtUrlReponses = DataClass.GetDataTable(urlcommandn, ConnectionString);
                    //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateDiscount" + InputParam.LOGINID + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\nData:-------tcr_partdetail_proc Result:--------\n" );
                    ServiceEntityResultModel objResponse = new ServiceEntityResultModel();
                    objResponse.ReturnStatus = 2;
                    objResponse.ReturnMessage = Result;
                    objList.Add(objResponse);
                    return objList;
                }
                catch (Exception ex)
                {
                    ServiceEntityResultModel statusReturn = new ServiceEntityResultModel();
                    statusReturn.ReturnStatus = 0;
                    statusReturn.ReturnMessage = "1";

                    objList.Add(statusReturn);
                    return objList;
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/CheckPaymentStatus_" + InputParam.LOGINID + "_" + FormatDate(DateTime.Now) + ".txt"), "\nError:--\n" + ex.Message + "\n" + ex.TargetSite + "\n" + ex.Source);
                return null;
            }
        }
        public DataTable Getorderid(string GROUPID)
        {
            try
            {
                OracleCommand command = new OracleCommand();
                command.Parameters.AddWithValue("p_GROUPID", OracleType.VarChar).Value = GROUPID;
                command.Parameters.Add("data_cursor", OracleType.Cursor).Direction = ParameterDirection.Output;
                command.CommandText = "GET_ORDERID";
                command.CommandType = CommandType.StoredProcedure;
                DataTable dt = DataClass.GetDataTable(command, ConnectionString);
                return dt;
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/Logs/Getorderid__" + FormatDate(DateTime.Now) + ".txt"), "\nError:--\n" + ex.Message + "\n" + ex.TargetSite + "\n" + ex.Source);
                return null;
            }
        }
        public List<ServiceEntityResultModel> RegenrateamcQrcode(RegenrateAmcModel InputParam)
        {
            string HLPNO = string.Empty;
            string PRODUCT = string.Empty;
            string MODEL = string.Empty;
            string SERIALNUMBER = string.Empty;
            string Resultamc = "";
            string amount = "";
            DataTable dt = new DataTable();
            //List<ServiceEntityResultModel> statusReturnList = new List<ServiceEntityResultModel>();
            try
            {
                List<ServiceEntityResultModel> objList = new List<ServiceEntityResultModel>();
                string firstgroupid = InputParam.GROUPID;
                int lng = InputParam.GROUPID.Length;
                if (lng > 36)
                {
                    string lastCharacter = InputParam.GROUPID.Substring(InputParam.GROUPID.Length - 1);
                    int charLocation = InputParam.GROUPID.IndexOf("_", StringComparison.Ordinal);
                    if (charLocation > 0)
                    {
                        InputParam.GROUPID = InputParam.GROUPID.Substring(0, charLocation);
                    }
                    InputParam.GROUPID = InputParam.GROUPID;
                }
                else
                {
                    InputParam.GROUPID = InputParam.GROUPID;
                }

                OracleCommand command = new OracleCommand();
                command.Parameters.AddWithValue("IN_GROUPID", OracleType.VarChar).Value = InputParam.GROUPID;
                command.Parameters.AddWithValue("IN_LOGINID", OracleType.VarChar).Value = InputParam.LOGINID.ToUpper();
                command.Parameters.Add("data_cursor", OracleType.Cursor).Direction = ParameterDirection.Output;
                command.CommandText = "GET_AMC_HLPNO";
                command.CommandType = CommandType.StoredProcedure;
                dt = DataClass.GetDataTable(command, ConnectionString);
                //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateAMC" + InputParam.LoginId + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\nData:-------Check:-------- start2: \n" + dt.Rows[0]["errorcode"].ToString() + "_" + dt.Rows[0]["errormessage"].ToString());
                if (dt != null && dt.Rows.Count > 0)
                {
                    int result = Convert.ToInt32(dt.Rows[0]["errorcode"]);
                    File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateAMC_" + InputParam.LOGINID + "_" + FormatDate(DateTime.Now) + ".txt"), "\nData:-------UpdateAMC Database Response--------\n result:" + result);
                    if (dt.Rows[0]["errorcode"].ToString() == "1")
                    {
                        for (int k = 0; k < dt.Rows.Count; k++)
                        {
                            HLPNO = HLPNO + ((k == 0 || k == dt.Rows.Count) ? "" : ",") + dt.Rows[k]["HLPNO"].ToString();
                            PRODUCT = PRODUCT + ((k == 0 || k == dt.Rows.Count) ? "" : ",") + dt.Rows[k]["PRODUCT_CODE"].ToString();
                            MODEL = MODEL + ((k == 0 || k == dt.Rows.Count) ? "" : ",") + dt.Rows[k]["MODEL"].ToString();
                            SERIALNUMBER = SERIALNUMBER + ((k == 0 || k == dt.Rows.Count) ? "" : ",") + dt.Rows[k]["SERIALNUMBER"].ToString();
                            if (k == 0)
                            {
                                amount = dt.Rows[0]["amount"].ToString();
                            }
                        }
                        string url = ConfigurationManager.AppSettings["CREATEPAYMENTURL"].ToString();
                        amount = Convert.ToString(amount);
                        amount = amount.Replace(",", "");

                        MODEL = MODEL.Replace(".", "_");
                        //string Result = CommonMethod.CallPinelab(bytes, url);
                        Resultamc = CommonMethod.CallApihdfcqrcode(amount, firstgroupid, HLPNO, PRODUCT, MODEL, userBranchName, firstgroupid);
                        //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateAMC_" + InputParam.LOGINID + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nUpdateAMCPineRequest : " + Resultamc);
                        Generate_Invoice output = new Generate_Invoice();
                        // if (suc == "true")
                        //{
                        try
                        {

                            OracleCommand urlcommand = new OracleCommand();
                            urlcommand.Parameters.AddWithValue("IN_GROUPID", OracleType.VarChar).Value = firstgroupid;
                            urlcommand.Parameters.AddWithValue("p_amount", OracleType.VarChar).Value = amount;
                            urlcommand.Parameters.AddWithValue("p_request_DATE", OracleType.DateTime).Value = DateTime.Now;
                            urlcommand.Parameters.AddWithValue("p_userid", OracleType.VarChar).Value = InputParam.LOGINID.ToUpper();
                            urlcommand.Parameters.AddWithValue("P_TYPE", OracleType.VarChar).Value = "AMC";
                            urlcommand.Parameters.AddWithValue("p_pine_paymentmode", OracleType.VarChar).Value = "1,3,12";
                            urlcommand.Parameters.AddWithValue("P_bankresponse", OracleType.VarChar).Value = Resultamc;
                            urlcommand.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                            urlcommand.CommandText = "LGCA_HDFC_REQ_PAY_PROC";
                            urlcommand.CommandType = CommandType.StoredProcedure;
                            DataTable dtUrlReponse = new DataTable();
                            dtUrlReponse = DataClass.GetDataTable(urlcommand, ConnectionString);
                            //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateAMC_" + InputParam.LOGINID + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\n-------UpdateAMCDatabaseResponse:--------\n" + dtUrlReponse.Rows[0]["ERRORMESSAGE"].ToString());
                            ServiceEntityResultModel objResponse = new ServiceEntityResultModel();
                            objResponse.ReturnStatus = 2;
                            objResponse.ReturnMessage = Resultamc;
                            objList.Add(objResponse);

                            return objList;
                        }
                        catch (Exception ex)
                        {

                        }
                    }
                    else
                    {
                        ServiceEntityResultModel objResponse = new ServiceEntityResultModel();
                        objResponse.ReturnStatus = Convert.ToInt32(dt.Rows[0]["errorcode"]);
                        objResponse.ReturnMessage = dt.Rows[0]["errormessage"].ToString() + " Bit link not generated as ";
                        objList.Add(objResponse);
                    }
                }

                return objList;
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/CheckPaymentStatus_" + InputParam.LOGINID + "_" + FormatDate(DateTime.Now) + ".txt"), "\nError:--\n" + ex.Message + "\n" + ex.TargetSite + "\n" + ex.Source);
                return null;
            }
        }
        public Int32 Updategroupid(string OldGroupid, string newGroupid, string loginid)
        {
            try
            {
                OracleCommand cmd = new OracleCommand();
                DataTable dt = new DataTable();

                cmd.Parameters.AddWithValue("IN_GROUPID_old", OracleType.VarChar).Value = OldGroupid;
                cmd.Parameters.AddWithValue("IN_GROUPID_new", OracleType.VarChar).Value = newGroupid;
                cmd.Parameters.AddWithValue("IN_Loginid", OracleType.VarChar).Value = loginid;

                cmd.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                cmd.CommandText = "UPDATE_PAY_TCR_STATUS";
                cmd.CommandType = CommandType.StoredProcedure;
                dt = DataClass.GetDataTable(cmd, ConnectionString);
                if (dt != null && dt.Rows.Count > 0)
                {
                    File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateGroupid_" + loginid + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nDataBaseResponse : " + dt.Rows[0]["errorcode"].ToString());

                }
                return 1;
            }
            catch (Exception ex)
            {
                return 0;
            }
        }
        public Int32 Updateamcgroupid(string OldGroupid, string newGroupid, string loginid)
        {
            try
            {
                OracleCommand cmd = new OracleCommand();
                DataTable dt = new DataTable();

                cmd.Parameters.AddWithValue("IN_GROUPID_old", OracleType.VarChar).Value = OldGroupid;
                cmd.Parameters.AddWithValue("IN_GROUPID_new", OracleType.VarChar).Value = newGroupid;
                cmd.Parameters.AddWithValue("IN_Loginid", OracleType.VarChar).Value = loginid;

                cmd.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                cmd.CommandText = "UPDATE_PAY_AMC_STATUS";
                cmd.CommandType = CommandType.StoredProcedure;
                dt = DataClass.GetDataTable(cmd, ConnectionString);
                if (dt != null && dt.Rows.Count > 0)
                {
                    File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateGroupid_" + loginid + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nDataBaseResponse : " + dt.Rows[0]["errorcode"].ToString());

                }
                return 1;
            }
            catch (Exception ex)
            {
                return 0;
            }
        }
        public List<StatusReturnProc> UpdatePaymentStatus(UPDATE_PAYMENT_STATUS InputParam)
        {
            List<object> objList = new List<object>();
            DataTable dt = new DataTable();
            string groupId = string.Empty;
            List<StatusReturnProc> statusReturnList = new List<StatusReturnProc>();
            try
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdatePaymentStatus_" + InputParam.LOGINID + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nPineLabRequest : " + JsonConvert.SerializeObject(InputParam));
                OracleCommand cmd = new OracleCommand();
                cmd.Parameters.AddWithValue("IN_GROUPID", OracleType.VarChar).Value = InputParam.REFERENCE_NO;
                //cmd.Parameters.AddWithValue("IN_TAG_TYPE", OracleType.VarChar).Value = InputParam.TAG_TYPE;
                cmd.Parameters.AddWithValue("IN_RESPONSE_CODE", OracleType.VarChar).Value = InputParam.RESPONSE_CODE;
                cmd.Parameters.AddWithValue("IN_RESPONSE_MESSAGE", OracleType.VarChar).Value = InputParam.RESPONSE_MESSAGE;
                cmd.Parameters.AddWithValue("IN_AUTH_CODE", OracleType.VarChar).Value = InputParam.AUTH_CODE;
                cmd.Parameters.AddWithValue("IN_REFERENCE_NO", OracleType.VarChar).Value = InputParam.RRN;
                cmd.Parameters.AddWithValue("IN_PAYMENT_MODE", OracleType.VarChar).Value = InputParam.PAYMENT_MODE;
                cmd.Parameters.AddWithValue("IN_PINE_PG_TRANSACTION_ID", OracleType.VarChar).Value = InputParam.PINE_PG_TRANSACTION_ID;
                cmd.Parameters.AddWithValue("IN_ACQUIRER_NAME", OracleType.VarChar).Value = InputParam.ACQUIRER_NAME;
                cmd.Parameters.AddWithValue("IN_AMOUNT", OracleType.Float).Value = InputParam.AMOUNT / 100;
                cmd.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                cmd.CommandText = "UPDATE_PAYMENT_STATUS";
                cmd.CommandType = CommandType.StoredProcedure;
                dt = DataClass.GetDataTable(cmd, ConnectionString);
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdatePaymentStatus_" + InputParam.LOGINID + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nDataBaseResponse : " + dt.Rows[0]["ERRORMESSAGE"].ToString() + " " + dt.Rows[0]["GROUPID"].ToString());
                if (dt != null && dt.Rows.Count > 0)
                {
                    StatusReturnProc objResponse = new StatusReturnProc();
                    objResponse.ERRORCODE = dt.Rows[0]["ERRORCODE"].ToString();
                    objResponse.ERRORMESSAGE = dt.Rows[0]["ERRORMESSAGE"].ToString();
                    groupId = dt.Rows[0]["GROUPID"].ToString();
                    statusReturnList.Add(objResponse);
                }

                if (InputParam.RESPONSE_CODE == 1 && dt.Rows[0]["ERRORCODE"].ToString() == "1")
                {
                    try
                    {
                        if (dt.Rows[0]["amctcr"].ToString() == "AMC")
                        {
                            OracleConnection conn = new OracleConnection(ConnectionString);
                            if (conn.State != ConnectionState.Open)
                                conn.Open();
                            OracleCommand cmdProcCall = new OracleCommand();
                            cmdProcCall.Connection = conn;
                            cmdProcCall.CommandType = CommandType.StoredProcedure;
                            cmdProcCall.CommandText = "CSNET_LG_AMC_SMS_PROC('" + groupId + "')";
                            //cmdProcCall.Parameters.AddWithValue("GroupID", OracleType.VarChar).Value = GroupID;
                            cmdProcCall.ExecuteNonQuery();
                            conn.Close();
                        }
                        else if (dt.Rows[0]["amctcr"].ToString() == "TCR")
                        {
                            OracleConnection conn = new OracleConnection(ConnectionString);
                            if (conn.State != ConnectionState.Open)
                                conn.Open();
                            OracleCommand cmdProcCall = new OracleCommand();
                            cmdProcCall.Connection = conn;
                            cmdProcCall.CommandType = CommandType.StoredProcedure;
                            cmdProcCall.CommandText = "CSNET_LG_TCR_SMS_PROC('" + groupId + "')";
                            //cmdProcCall.Parameters.AddWithValue("GroupID", OracleType.VarChar).Value = GroupID;
                            cmdProcCall.ExecuteNonQuery();
                            conn.Close();
                        }
                    }
                    catch (Exception ex)
                    {
                        File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/Logs/UpdatePaymentStatus_" + InputParam.LOGINID + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError : " + ex.Message.ToString());
                    }
                }
                return statusReturnList;
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdatePaymentStatus_" + DateTime.Now.Day.ToString() + "" + DateTime.Now.Month.ToString() + "" + DateTime.Now.Year.ToString() + ".txt"), "\nError:-\n" + ex.Message + "\n" + ex.TargetSite + "\n" + ex.Source);
                return null;
            }
        }

        public List<object> GetAMCTCRTransctionList(TransctionListParam InputParam)
        {
            List<object> objList = new List<object>();
            DataTable dt = new DataTable();
            try
            {
                OracleCommand cmd = new OracleCommand();
                cmd.Parameters.AddWithValue("IN_AMCTCRTYPE", OracleType.VarChar).Value = InputParam.AmcOrTcr.ToUpper();
                cmd.Parameters.AddWithValue("IN_LOGINID", OracleType.VarChar).Value = InputParam.LoginId.ToUpper();
                cmd.CommandText = "AMCTCR_GETTRANSACTION_PROC";
                cmd.CommandType = CommandType.StoredProcedure;
                dt = DataClass.GetDataTable(cmd, ConnectionString);
                if (dt != null && dt.Rows.Count > 0)
                {
                    List<AMCTCRTransaction> list = ConvertTo<AMCTCRTransaction>(dt);
                    objList.Add(list);
                }
                return objList;
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/GetAMCTCRTransctionList" + InputParam.LoginId + "_" + FormatDate(DateTime.Now) + ".txt"), "\nData:-------Transaction List--------\n" + ex.Message + "\n" + ex.TargetSite + "\n" + ex.Source);
                return objList;
            }
        }

        public List<StatusReturn> InsertTransactionAMCTCR(TransactionAMCTCR InputParam)
        {
            List<StatusReturn> objList = new List<StatusReturn>();
            DataTable dt = new DataTable();
            try
            {
                OracleCommand cmd = new OracleCommand();
                cmd.Parameters.AddWithValue("@IN_USERID", OracleType.VarChar).Value = InputParam.LoginId.ToUpper();
                cmd.Parameters.AddWithValue("@IN_AMCTCRTYPE", OracleType.VarChar).Value = InputParam.AMCTCRType.ToUpper();
                cmd.Parameters.AddWithValue("@IN_PAYMENTTYPEID", OracleType.Number).Value = InputParam.PaymentTypeId;
                cmd.Parameters.AddWithValue("@IN_PAYMENTPROCESSID", OracleType.Number).Value = InputParam.PaymentProcessId;
                cmd.Parameters.AddWithValue("@IN_PAYMENTMODEID", OracleType.Number).Value = InputParam.PaymentModeId;
                cmd.Parameters.AddWithValue("@IN_PAYMENTSUBMODEID", OracleType.Number).Value = InputParam.PaymentSubModeId;
                cmd.Parameters.AddWithValue("@IN_EMIDURATIONID", OracleType.Number).Value = InputParam.EMIDurationId;
                cmd.Parameters.AddWithValue("@IN_TRANSACTIONNUMBER", OracleType.Number).Value = InputParam.TransactionNumber;
                cmd.CommandText = "AMCTCR_CUSTOMER_TRANS_PROC";
                cmd.CommandType = CommandType.StoredProcedure;
                dt = DataClass.GetDataTable(cmd, ConnectionString);
                if (dt != null && dt.Rows.Count > 0)
                {
                    objList = ConvertTo<StatusReturn>(dt);

                }
                return objList;
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/InsertTransactionAMCTCR" + InputParam.LoginId + "_" + FormatDate(DateTime.Now) + ".txt"), "\nData:-------Transaction List--------\n" + ex.Message + "\n" + ex.TargetSite + "\n" + ex.Source);
                return objList;
            }
        }


        public List<StatusReturn> UpdateTransactionAMCTCR(TransactionAMCTCR InputParam)
        {
            List<StatusReturn> objList = new List<StatusReturn>();
            DataTable dt = new DataTable();
            try
            {
                OracleCommand cmd = new OracleCommand();
                cmd.Parameters.AddWithValue("@IN_USERID", OracleType.VarChar).Value = InputParam.LoginId.ToUpper();
                cmd.Parameters.AddWithValue("@IN_ID", OracleType.Number).Value = InputParam.Id;
                cmd.Parameters.AddWithValue("@IN_PAYMENTTYPEID", OracleType.Number).Value = InputParam.PaymentTypeId;
                cmd.Parameters.AddWithValue("@IN_PAYMENTPROCESSID", OracleType.Number).Value = InputParam.PaymentProcessId;
                cmd.Parameters.AddWithValue("@IN_TRANSACTIONNUMBER", OracleType.VarChar).Value = InputParam.TransactionNumber;
                cmd.CommandText = "AMCTCR_UPDATE_CUST_TRANS_PROC";
                cmd.CommandType = CommandType.StoredProcedure;
                dt = DataClass.GetDataTable(cmd, ConnectionString);
                if (dt != null && dt.Rows.Count > 0)
                {
                    objList = ConvertTo<StatusReturn>(dt);
                }
                return objList;
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateTransactionAMCTCR" + InputParam.LoginId + "_" + FormatDate(DateTime.Now) + ".txt"), "\nData:-------Transaction List--------\n" + ex.Message + "\n" + ex.TargetSite + "\n" + ex.Source);
                return objList;
            }
        }

        #endregion

        #region Capture User Info
        public List<StatusReturn> CaptureUserInfo(CaptureInfo InputParam)
        {
            List<StatusReturn> result = new List<StatusReturn>();
            try
            {
                OracleCommand cmd = new OracleCommand();

                cmd.Parameters.AddWithValue("p_master_application", OracleType.VarChar).Value = InputParam.p_master_application;
                cmd.Parameters.AddWithValue("p_application", OracleType.VarChar).Value = InputParam.p_application;
                cmd.Parameters.AddWithValue("p_menu", OracleType.VarChar).Value = InputParam.p_menu;
                cmd.Parameters.AddWithValue("p_submenu", OracleType.VarChar).Value = InputParam.p_submenu;
                cmd.Parameters.AddWithValue("p_infopage", OracleType.VarChar).Value = InputParam.p_infopage;
                cmd.Parameters.AddWithValue("p_accessed_by", OracleType.VarChar).Value = InputParam.p_accessed_by;
                cmd.Parameters.AddWithValue("p_client_ip", OracleType.VarChar).Value = InputParam.p_client_ip;
                cmd.Parameters.AddWithValue("p_created_by", OracleType.Number).Value = InputParam.p_created_by;
                OracleParameter retval = new OracleParameter("out_id", OracleType.Number);
                retval.Direction = ParameterDirection.Output;
                cmd.Parameters.Add(retval);
                cmd.CommandText = "csnet_menu_utilizaion_pkg.csnet_utilization_proc";
                cmd.CommandType = CommandType.StoredProcedure;

                OracleConnection connection = null;
                connection = DataClass.CreateConnection(ConnectionString);
                cmd.Connection = connection;
                OracleCommand command = new OracleCommand(cmd.CommandText, connection);
                cmd.ExecuteNonQuery();

                StatusReturn objRet = new StatusReturn();

                if (int.Parse(retval.Value.ToString()) >= 0)
                {
                    objRet.ErrorCode = retval.Value.ToString();
                    objRet.ErrorMessagge = "Information submitted successfully.";
                }
                else
                {
                    objRet.ErrorCode = retval.Value.ToString();
                    objRet.ErrorMessagge = "Insertion failed.";
                }

                result.Add(objRet);

                return result;

            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/CaptureUserInfo_" + InputParam.loginid + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\nData:-------Transaction List--------\n" + ex.Message + "\n" + ex.TargetSite + "\n" + ex.Source);
                return result;
            }
        }

        #endregion


        #region E Catalogue / E Brochure for Service Engineers

        /// <summary>
        /// submit enquiry.
        /// </summary>
        /// <param name="InputParam"></param>
        /// <returns></returns>
        public List<StatusReturnProc> SubmitECatalogue(ECatalogeuSubmitParam InputParam)
        {
            List<StatusReturnProc> objList = new List<StatusReturnProc>();
            DataTable dt = new DataTable();
            try
            {
                OracleCommand cmd = new OracleCommand();
                cmd.Parameters.AddWithValue("IN_LOGINID", OracleType.VarChar).Value = InputParam.LoginId.ToUpper();
                cmd.Parameters.AddWithValue("IN_CUSTOMERNAME", OracleType.VarChar).Value = InputParam.CustomerName;
                cmd.Parameters.AddWithValue("IN_CUSTOMERNUMBER", OracleType.VarChar).Value = InputParam.CustomerNumber;
                cmd.Parameters.AddWithValue("IN_CUSTOMEREMAIL", OracleType.VarChar).Value = InputParam.CustomerEmail;
                cmd.Parameters.AddWithValue("IN_PRODUCTID", OracleType.Number).Value = InputParam.ProductId;
                cmd.Parameters.AddWithValue("IN_MODELID", OracleType.Number).Value = InputParam.ModelId;
                cmd.Parameters.AddWithValue("IN_MODELLINK", OracleType.Number).Value = InputParam.ModelLink;
                cmd.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                cmd.CommandText = "INSERT_PRODUCT_ENQUIRY";
                cmd.CommandType = CommandType.StoredProcedure;
                dt = DataClass.GetDataTable(cmd, ConnectionString);
                if (dt != null && dt.Rows.Count > 0)
                {
                    objList = ConvertTo<StatusReturnProc>(dt);
                }
                return objList;
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/SubmitECatalogue_" + InputParam.LoginId + "_" + FormatDate(DateTime.Now) + ".txt"), "\nData:-------Transaction List--------\n" + ex.Message + "\n" + ex.TargetSite + "\n" + ex.Source);
                return objList;
            }
        }

        /// <summary>
        /// getting catalogue model
        /// </summary>
        /// <param name="InputParam"></param>
        /// <returns></returns>
        public ECatalogueSync ECatalogueSyncData(UserLogin InputParam)
        {
            var getList = new ECatalogueSync();
            DataTable dt = new DataTable();
            try
            {
                OracleCommand cmd = new OracleCommand();
                cmd.Parameters.AddWithValue("RESOURCELOGINID", OracleType.VarChar).Value = InputParam.LoginId.ToUpper();
                cmd.Parameters.Add("DETAIL_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                cmd.CommandText = "SSEMS_SYNC_VCARDPRODUCT_PROC";
                cmd.CommandType = CommandType.StoredProcedure;
                dt = DataClass.GetDataTable(cmd, ConnectionString);
                if (dt != null)
                {
                    getList.ListOfProducts =
                    (from item in dt.AsEnumerable()
                     select new ProductsData
                     {
                         ProductId = Convert.ToString(item.Field<string>("PRODUCTID")),
                         ProductName = Convert.ToString(item.Field<string>("PRODUCTNAME")),
                         ModelId = Convert.ToInt64(item.Field<string>("MODELID")),
                         Model = Convert.ToString(item.Field<string>("MODEL")),
                         ModelLink = Convert.ToString(item.Field<string>("MODEL_LINK")),
                     });
                }
                return getList;
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/ECatalogueSyncData_" + InputParam.LoginId + "_" + FormatDate(DateTime.Now) + ".txt"), "\nData:-------Transaction List--------\n" + ex.Message + "\n" + ex.TargetSite + "\n" + ex.Source);
                return getList;
            }
        }

        #endregion


        #region AMC/TCR Customer Pincode validation

        /// <summary>
        /// This is for Pincode validation for customer whether, exist in same state of Engineer or different.
        /// </summary>
        /// <param name="InputParam"></param>
        /// <returns></returns>
        public StatusReturnProc ValidateCustomerPincode(PincodeValidation InputParam)
        {
            StatusReturnProc status = new StatusReturnProc();
            try
            {
                OracleCommand command = new OracleCommand();
                command.Parameters.AddWithValue("LOGINID_P", OracleType.VarChar).Value = InputParam.LoginId.ToUpper();
                command.Parameters.AddWithValue("CUSTOMER_PINCODE_P", OracleType.VarChar).Value = InputParam.CustomerPincode.ToUpper();
                command.Parameters.AddWithValue("rnpnumber_P", OracleType.VarChar).Value = InputParam.rnp.ToUpper();
                command.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                command.CommandText = "AMCTCR_VALIDATION_PINCODE";
                command.CommandType = CommandType.StoredProcedure;

                DataTable table = DataClass.GetDataTable(command, ConnectionString);
                if (table != null && table.Rows.Count > 0)
                {
                    status.ERRORCODE = Convert.ToString(table.Rows[0]["ERRORCODE"]);
                    status.ERRORMESSAGE = Convert.ToString(table.Rows[0]["ERRORMESSAGE"]);
                }
                else
                {
                    status.ERRORCODE = "0";
                    status.ERRORMESSAGE = "Please try again.";
                }
                return status;
            }
            catch (Exception ex)
            {
                status.ERRORCODE = "0";
                status.ERRORMESSAGE = "Please try again.";
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/ValidateCustomerPincode_" + InputParam.LoginId + "_" + FormatDate(DateTime.Now) + ".txt"), "\nData:-------ValidateCustomerPincode--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                return status;
            }
        }

        #endregion

        #region AMC/TCR Customer Pincode validation

        /// <summary>
        /// This is for Pincode validation for customer whether, exist in same state of Engineer or different.
        /// </summary>
        /// <param name="InputParam"></param>
        /// <returns></returns>
        public StatusReturnProc ValidateCustomerDiscount(DiscountValidationModel InputParam)
        {
            StatusReturnProc status = new StatusReturnProc();
            try
            {
                OracleCommand command = new OracleCommand();
                command.Parameters.AddWithValue("LOGINID_P", OracleType.VarChar).Value = InputParam.LoginId.ToUpper();
                command.Parameters.AddWithValue("SERIALNUMBER_P", OracleType.VarChar).Value = InputParam.Serialnumber.ToUpper();
                command.Parameters.AddWithValue("MODEL_P", OracleType.VarChar).Value = InputParam.Model.ToUpper();
                command.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                command.CommandText = "AMCTCR_VALIDATE_DISCOUNT";
                command.CommandType = CommandType.StoredProcedure;

                DataTable table = DataClass.GetDataTable(command, ConnectionString);
                if (table != null && table.Rows.Count > 0)
                {
                    status.ERRORCODE = Convert.ToString(table.Rows[0]["ERRORCODE"]);
                    status.ERRORMESSAGE = Convert.ToString(table.Rows[0]["ERRORMESSAGE"]);
                }
                else
                {
                    status.ERRORCODE = "0";
                    status.ERRORMESSAGE = "Please try again.";
                }
                return status;
            }
            catch (Exception ex)
            {
                status.ERRORCODE = "0";
                status.ERRORMESSAGE = "Please try again.";
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/ValidateCustomerPincode_" + InputParam.LoginId + "_" + FormatDate(DateTime.Now) + ".txt"), "\nData:-------ValidateCustomerPincode--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                return status;
            }
        }

        #endregion
        #region Accessories
        public List<object> GetAccessoriesListByUserId(string LoginId)
        {

            List<object> objList = new List<object>();
            DataTable table = new DataTable();
            try
            {
                OracleCommand command = new OracleCommand();
                command.Parameters.AddWithValue("IN_LOGINID", OracleType.VarChar).Value = LoginId.ToUpper();
                //command.CommandText = "SELECT RNO,ID,TCRNO,GROUPID,CUSTOMERNAME,ISAPPROVED,CAST(COUNT as varchar2(30))COUNT,REMARKS FROM (Select ROW_NUMBER() OVER (PARTITION BY tcr.ID ORDER BY tcr.ID) AS RNO,CAST(tcr.ID AS varchar2(30))ID,tcr.TCRNO,tcr.GROUPID,tcr.CUSTOMERNAME,NVL(tcr.ISAPPROVED,'')ISAPPROVED,(SELECT COUNT(*) FROM LG_TCR_DISC_APPROVED WHERE GROUPID=tcr.GROUPID)COUNT,app.REMARKS From LG_TCR tcr LEFT JOIN LG_TCR_DISC_APPROVED app ON app.GROUPID=tcr.GROUPID WHERE tcr.LOGINID=:LOGINID and tcr.ISAPPROVED IN('P','R','A') ) WHERE COUNT<4 and RNO=1 order by ISAPPROVED desc";
                command.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                command.CommandText = "Get_ACSNOListByUserId";
                command.CommandType = CommandType.StoredProcedure;
                table = DataClass.GetDataTable(command, ConnectionString);

                if (table != null && table.Rows.Count > 0)
                {
                    List<LGAccessoriesRecordByUser> lstOfACS = ConvertTo<LGAccessoriesRecordByUser>(table);
                    objList.Add(lstOfACS);

                }
                return objList;
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/GetAccessoriesListByUserId" + LoginId + "_" + FormatDate(DateTime.Now) + ".txt"), "\nData:-------ACS List--------\n" + ex.Message + "\n" + ex.TargetSite + "\n" + ex.Source);
                return objList;
            }
        }
        public List<object> GetAccessoriesDetailByAcsNO(AccessoriesInputParam InputParam)
        {
            List<object> objList = new List<object>();
            try
            {
                OracleCommand command = new OracleCommand();
                //command.Parameters.AddWithValue(":LOGINID", OracleType.VarChar).Value = InputParam.LoginId.ToUpper();
                //command.Parameters.AddWithValue(":GROUPID", OracleType.VarChar).Value = InputParam.GroupId.ToUpper();
                command.Parameters.AddWithValue(":ACSNO", OracleType.VarChar).Value = InputParam.AcsNo;
                command.CommandText = "SELECT CAST(ID AS varchar2(30))ID,GROUPID,LOGINID,NVL(ACSNO,'')ACSNO,NVL(CUSTOMERNAME,'')CUSTOMERNAME,NVL(ADDRESS,'')ADDRESS,NVL(PINCODE,'')PINCODE,NVL(p_encrypt.decrypt_ssn(PHONERESI),'')PHONERESI,NVL(p_encrypt.decrypt_ssn(MOBILENUMBER),'')MOBILENUMBER,JOBNO,NVL(SERIALNUMBER,'')SERIALNUMBER,NVL(PRODUCT,'')PRODUCT,NVL(MODEL,'')MODEL,NVL(IMEIRSN,'')IMEIRSN,CAST(NVL(VATCST,0) as varchar2(100))VATCST,CAST(NVL(TRANSPORTATIONCHARGES,0) as varchar2(100))TRANSPORTATIONCHARGES,CAST(NVL(SERVICECHARGES,0) as varchar(100))SERVICECHARGES,CAST(NVL(BSTAXPLUSCESS,0) as varchar2(100))BSTAXPLUSCESS,CAST(NVL(TOTAL,0) as varchar2(100))TOTAL,CUSTOMERSIGNATURE,p_encrypt.decrypt_ssn(EMAILID)EMAILID,NVL(PAYMENTMODE,'')PAYMENTMODE,NVL(BANKNAME,'')BANKNAME,NVL(CHEQUENO,'')CHEQUENO,CAST(NVL(CARDNO,0) as varchar2(100))CARDNO,NVL(TRANSACTIONNO,'')TRANSACTIONNO,NVL(GSTIN_NO,'')GSTIN_NO,CAST(DISCOUNTID as varchar2(100))DISCOUNTID,NVL(APPROVALID,'')APPROVALID,NVL(ISAPPROVED,'')ISAPPROVED,CAST(DISC_REASON_ID AS varchar2(30))DISC_REASON_ID,NVL(DISC_REMARKS,'')DISC_REMARKS,NVL(TOTAL_AMOUNT_WITHOUT_DISCOUNT,'')TOTAL_AMOUNT_WITHOUT_DISCOUNT,CAST(NVL(CESS,0) as varchar2(20))CESS,CAST(NVL(GASCHARGES,0) as varchar2(100))GASCHARGES,CAST(NVL(TRANSPORT_CHARGE_CESS,0) as varchar2(50))TRANSPORT_CHARGE_CESS,CAST(NVL(SERVICE_CHARGE_CESS,0) as varchar2(50))SERVICE_CHARGE_CESS,CAST(NVL(GASCHARGE_CESS,0) as varchar2(50))GASCHARGE_CESS,CAST(NVL(PART_DISC_ID,0) as varchar2(50))PART_DISC_ID,CAST(NVL(SERVICECHARGES,0) as varchar2(50))SERVICECHARGES,"
                    + "CAST(NVL(SERVICETYPEID,0) as varchar2(50))SERVICETYPEID,"
                    + "CAST(NVL(SERVICE_TAX_PERC,0) as varchar2(50))SERVICE_TAX_PERC,"
                                        + "CAST(NVL(SERVICE_DISC_ID,0) as varchar2(50))SERVICE_DISC_ID,"
                                        //+"CAST(NVL(GASCHARGES,0) as varchar2(50))GAS_CHARGES,"
                                        + "CAST(NVL(GAS_TAX_PERC,0) as varchar2(50))GAS_TAX_PERC,"
                                        + "CAST(NVL(GAS_DISC_ID,0) as varchar2(50))GAS_DISC_ID,"
                                        + "CAST(NVL(OTHERS_CHARGES,0) as varchar2(50))OTHERS_CHARGES,"
                                        + "CAST(NVL(OTHERS_DISC_ID,0) as varchar2(50))OTHERS_DISC_ID,"
                                        + "CAST(NVL(TOTAL_DISC_AMT,0) as varchar2(50))TOTAL_DISC_AMT,"
                                        //+"CAST(NVL(TRANSPORTATIONCHARGES,0) as varchar2(50))TRANSPORTATION_CHARGES,"                                        
                                        + "CAST(NVL(OTHERS_CHARGE_CESS,0) as varchar2(50))OTHERS_CHARGE_CESS,"
                                        + "CAST(NVL(TRANSPORTATION_TAX_PERC,0) as varchar2(50))TRANSPORTATION_TAX_PERC,"
                                        + "CAST(NVL(PART_CHARGE,0) as varchar2(50))PART_CHARGE,"
                                        + "CAST(NVL(PART_TAX_PERC,0) as varchar2(50))PART_TAX_PERC,"
                                        + "(SELECT usr.FIRST_NAME||' '||usr.LAST_NAME FROM CSNET_MOBILE_USER_MASTER_V usr WHERE usr.employee_no=APPROVALID)APPROVALNAME,"
                                        + "CAST(NVL(TRANSPORTATION_DISC_ID,0) as varchar2(50))TRANSPORTATION_DISC_ID,case when SERIALNUMBER = 'NULL' then 'yes' else 'no' end as missingserialnumber,"
                                        + "CAST(NVL(IS_DELIVERY,0) as varchar2(50)) IS_DELIVERY,CAST(NVL(DELIVERY_CHARGES,0) as varchar2(50)) DELIVERY_CHARGES,CAST(NVL(DELIVERY_TAX,0) as varchar2(50)) DELIVERY_TAX FROM LG_ACS WHERE ACSNO=:ACSNO";
                command.CommandType = CommandType.Text;
                DataTable tableAcs = DataClass.GetDataTable(command, ConnectionString);

                OracleCommand commandPart = new OracleCommand();
                commandPart.Parameters.AddWithValue(":GROUPID", OracleType.VarChar).Value = InputParam.GroupId;
                commandPart.CommandText = "SELECT GROUPID,PARTCODE,DESCRIPTION,CAST(QTY AS varchar2(30))QTY,CAST(UNITPRICE AS varchar2(30))UNITPRICE,CAST(AMOUNT AS varchar2(30))AMOUNT,CAST(TAX_RATE AS varchar2(30))TAXRATE,CAST(TAX_AMOUNT AS varchar2(30))TAXAMOUNT,CAST(TOTAL_AMOUNT AS varchar2(30))TOTALAMOUNT,CAST(CESSAMOUNT AS varchar2(30))CESSAMOUNT FROM LG_ACS_DETAIL WHERE GROUPID=:GROUPID";
                commandPart.CommandType = CommandType.Text;
                DataTable tablePart = DataClass.GetDataTable(commandPart, ConnectionString);

                if (tableAcs != null && tableAcs.Rows.Count > 0)
                {
                    List<LGAccessoriesDetail> lstLGACSDetail = ConvertTo<LGAccessoriesDetail>(tableAcs);
                    objList.Add(lstLGACSDetail);
                }
                if (tablePart != null && tableAcs.Rows.Count > 0)
                {
                    List<LGTCRPartPunch> lstLGACSPartPunch = ConvertTo<LGTCRPartPunch>(tablePart);
                    objList.Add(lstLGACSPartPunch);
                }

                return objList;
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/GetAccessoriesDetailByAcsNO" + InputParam.LoginId + "_" + FormatDate(DateTime.Now) + ".txt"), "\nData:-------LG_ACS_DETAIL--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                return objList;
            }
        }
        public List<StatusReturnProc> UpdateAcsDiscount(LGTCRDiscUpdateParam InputParam)
        {
            List<StatusReturnProc> objList = new List<StatusReturnProc>();
            DataTable dtTCR = new DataTable();
            DataTable dtPart = new DataTable();
            try
            {
                OracleCommand command = new OracleCommand();
                command.Parameters.AddWithValue("IN_ID", OracleType.VarChar).Value = InputParam.Id;
                command.Parameters.AddWithValue("IN_APPROVALID", OracleType.VarChar).Value = InputParam.Approval_Id;
                command.Parameters.AddWithValue("IN_DISCOUNTID", OracleType.VarChar).Value = InputParam.DiscountId;
                command.Parameters.AddWithValue("IN_DISC_REASON_ID", OracleType.VarChar).Value = InputParam.Disc_Reason_Id;
                command.Parameters.AddWithValue("IN_DISC_REMARKS", OracleType.VarChar).Value = InputParam.Disc_Remarks;
                command.Parameters.AddWithValue("IN_ISAPPROVED", OracleType.VarChar).Value = InputParam.IsApproved.ToUpper();
                command.Parameters.AddWithValue("IN_PAYMENTMODE", OracleType.VarChar).Value = InputParam.PaymentMode;
                command.Parameters.AddWithValue("IN_BANKNAME", OracleType.VarChar).Value = InputParam.BankName.ToUpper();
                command.Parameters.AddWithValue("IN_CHEQUENO", OracleType.VarChar).Value = InputParam.ChequeNo;
                command.Parameters.AddWithValue("IN_CARDNO", OracleType.VarChar).Value = InputParam.CardNo;
                command.Parameters.AddWithValue("IN_TRANSACTIONNO", OracleType.VarChar).Value = InputParam.TransactionNo;
                command.Parameters.AddWithValue("IN_GSTIN_NO", OracleType.VarChar).Value = InputParam.GSTIN_NO;
                command.Parameters.AddWithValue("IN_PART_DISC_ID", OracleType.VarChar).Value = InputParam.PART_DISC_ID;
                command.Parameters.AddWithValue("IN_SERVICE_CHARGES", OracleType.VarChar).Value = InputParam.SERVICE_CHARGES;
                command.Parameters.AddWithValue("IN_SERVICE_TAX_PERC", OracleType.VarChar).Value = InputParam.SERVICE_TAX_PERC;
                command.Parameters.AddWithValue("IN_SERVICE_DISC_ID", OracleType.VarChar).Value = InputParam.SERVICE_DISC_ID;
                command.Parameters.AddWithValue("IN_GAS_CHARGES", OracleType.VarChar).Value = InputParam.GAS_CHARGES;
                command.Parameters.AddWithValue("IN_GAS_TAX_PERC", OracleType.VarChar).Value = InputParam.GAS_TAX_PERC;
                command.Parameters.AddWithValue("IN_GAS_DISC_ID", OracleType.VarChar).Value = InputParam.GAS_DISC_ID;
                command.Parameters.AddWithValue("IN_OTHERS_CHARGES", OracleType.VarChar).Value = InputParam.OTHERS_CHARGES;
                command.Parameters.AddWithValue("IN_OTHERS_DISC_ID", OracleType.VarChar).Value = InputParam.OTHERS_DISC_ID;
                command.Parameters.AddWithValue("IN_TOTAL_DISC_AMT", OracleType.VarChar).Value = InputParam.TOTAL_DISC_AMT;
                command.Parameters.AddWithValue("IN_TRANSPORTATION_CHARGES", OracleType.VarChar).Value = InputParam.TRANSPORTATION_CHARGES;
                command.Parameters.AddWithValue("IN_TRANSPORTATION_TAX_PERC", OracleType.VarChar).Value = InputParam.TRANSPORTATION_TAX_PERC;
                command.Parameters.AddWithValue("IN_TRANSPORTATION_DISC_ID", OracleType.VarChar).Value = InputParam.TRANSPORTATION_DISC_ID;
                command.Parameters.AddWithValue("IN_TRANSPORT_CHARGE_CESS", OracleType.VarChar).Value = InputParam.TRANSPORT_CHARGE_CESS;
                command.Parameters.AddWithValue("IN_SERVICE_CHARGE_CESS", OracleType.VarChar).Value = InputParam.SERVICE_CHARGE_CESS;
                command.Parameters.AddWithValue("IN_GASCHARGE_CESS", OracleType.VarChar).Value = InputParam.GASCHARGE_CESS;
                command.Parameters.AddWithValue("IN_OTHERS_CHARGE_CESS", OracleType.VarChar).Value = InputParam.OTHERS_CHARGE_CESS;
                command.Parameters.AddWithValue("IN_IS_DELIVERY", OracleType.VarChar).Value = InputParam.IS_DELIVERY;
                command.Parameters.AddWithValue("IN_DELIVERY_CHARGE", OracleType.VarChar).Value = InputParam.DELIVERY_CHARGE;
                command.Parameters.AddWithValue("IN_DELIVERY_TAX", OracleType.VarChar).Value = InputParam.DELIVERY_TAX;
                //command.Parameters.AddWithValue("IN_TOTAL_WITHOUT_DISCOUNT", OracleType.VarChar).Value = InputParam.total_amount_without_discount;
                //command.Parameters.AddWithValue("GROUPID", OracleType.VarChar).Value = InputParam.GROUPID;
                if (InputParam.CustomerSignature == "")
                {
                    command.Parameters.AddWithValue("IN_CUSTOMERSIGNATURE", OracleType.Blob).Value = InputParam.CustomerSignature;
                }
                else
                {
                    string data = InputParam.CustomerSignature;
                    GetPostedData(ref imageData, ref data);
                    command.Parameters.AddWithValue("IN_CUSTOMERSIGNATURE", OracleType.Blob).Value = imageData;
                }

                command.Parameters.AddWithValue("IN_TOTAL", OracleType.VarChar).Value = InputParam.TCRAMOUNT;
                command.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                command.CommandText = "ACS_UpdateDiscount_proc";
                command.CommandType = CommandType.StoredProcedure;
                dtTCR = DataClass.GetDataTable(command, ConnectionString);
                // File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateDiscount" + InputParam.LoginId + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\nData:-------AMCTCR_UPDATEDISCOUNT_PROC Result:--------\n" + dtTCR.Rows[0]["errorcode"].ToString());
                //Udating part code cess
                ValidateLogin(InputParam.LoginId, InputParam.Password);
                if (Convert.ToInt32(dtTCR.Rows[0]["errorcode"]) == 1)
                {
                    //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateDiscount" + InputParam.LoginId + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\nData:-------tcr_partdetail_proc CAL:--------\n" + InputParam.ListOfPartCode);
                    int resultPart = 0;
                    for (int i = 0; i < InputParam.ListOfPartCode.Count(); i++)
                    {
                        dtPart = new DataTable();
                        OracleCommand commandPart = new OracleCommand();
                        commandPart.Parameters.AddWithValue("IN_GROUPID", OracleType.VarChar).Value = InputParam.GROUPID;
                        commandPart.Parameters.AddWithValue("IN_PARTCODE", OracleType.VarChar).Value = InputParam.ListOfPartCode[i].PARTCODE;
                        commandPart.Parameters.AddWithValue("IN_TAXAMOUNT", OracleType.VarChar).Value = InputParam.ListOfPartCode[i].TAXAMOUNT;
                        commandPart.Parameters.AddWithValue("IN_TOTALAMOUNT", OracleType.VarChar).Value = InputParam.ListOfPartCode[i].TOTALAMOUNT;
                        commandPart.Parameters.AddWithValue("IN_CESSAMOUNT", OracleType.VarChar).Value = InputParam.ListOfPartCode[i].CESSAMOUNT;
                        commandPart.Parameters.AddWithValue("IN_AMOUNT", OracleType.VarChar).Value = InputParam.ListOfPartCode[i].AMOUNT;
                        commandPart.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                        commandPart.CommandText = "ACS_partdetail_proc";
                        commandPart.CommandType = CommandType.StoredProcedure;
                        dtPart = DataClass.GetDataTable(commandPart, ConnectionString);
                        //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateDiscount" + InputParam.LoginId + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\nData:-------tcr_partdetail_proc Result:--------\n" + dtTCR.Rows[0]["errorcode"].ToString());
                        if (Convert.ToInt32(dtPart.Rows[0]["errorcode"]) == 1)
                        {
                            resultPart++;
                        }
                    }


                    // if (resultPart > 0)
                    //  {
                    if ((InputParam.PaymentMode.ToUpper() == "DIGITAL" || InputParam.PaymentMode.ToUpper() == Convert.ToString("QR Code").ToUpper()) && InputParam.IsApproved.ToUpper() == "FS")
                    {
                        string lg_ref_no = InputParam.LG_REF_NO + "1";
                        if (InputParam.PaymentMode.ToUpper() == "DIGITAL")
                        {
                            string url = ConfigurationManager.AppSettings["CREATEPAYMENTURL"].ToString();
                            string amount = Convert.ToString(InputParam.TCRAMOUNT);
                            amount = amount.Replace(",", "");
                            string MODEL = dtTCR.Rows[0]["MODEL"].ToString();
                            MODEL = MODEL.Replace(".", "_");
                            string PRODUCT = Convert.ToString(dtTCR.Rows[0]["PRODUCT_CODE"].ToString());
                            PRODUCT = PRODUCT.Replace(".", "-");
                            string tcrno = Convert.ToString(dtTCR.Rows[0]["TCRNO"].ToString());
                            tcrno = tcrno.Replace("/", "-");
                            string CUSTOMERNAME = Convert.ToString(dtTCR.Rows[0]["CUSTOMERNAME"].ToString());
                            string emailId = dtTCR.Rows[0]["CUSTOMER_EMAIL_ID"].ToString();
                            string sendType = string.IsNullOrEmpty(emailId) ? "SMS" : "BOTH";
                            //,\"MERCHANT_PARAM1\":\"" + HLPNO + "\",\"MERCHANT_PARAM2\":\"" + PRODUCT + "\",\"MERCHANT_PARAM3\":\"" + MODEL + "\",\"MERCHANT_PARAM4\":\"" + SERIALNUMBER + "\"  " + dtTCR.Rows[0]["CUSTOMER_MOBILE_NO"].ToString() + "
                            string urll = ConfigurationManager.AppSettings["CREATEPAYMENTURL"].ToString();
                            string data = "{ \"customer_name\":\"" + CUSTOMERNAME + "\", \"bill_delivery_type\":\"" + sendType + "\",\"customer_mobile_no\":\"" + dtTCR.Rows[0]["CUSTOMER_MOBILE_NO"].ToString() + "\"," +
                                             "\"customer_email_id\":\"" + dtTCR.Rows[0]["CUSTOMER_EMAIL_ID"].ToString() + "\",\"customer_email_subject\":\"Order Payment Request\",\"invoice_description\":\"AMC/TCR\",\"currency\":\"INR\"," +
                                             "\"valid_for\":\"2\",\"valid_type\":\"days\", \"amount\":\"" + amount + "\", \"sub_acc_id\":\" \",\"terms_and_conditions\":\"terms and conditions\"," +
                                             "\"sms_content\":\"Pls call 022-2121212121topayyour LegalEntity_Namebill# Invoice_ID for Invoice_CurrencyInvoice_AmountorpayonlineatPay_Link.\"," +
                            //"\"order_no\":\"" + InputParam.GROUPID + "\",\"merchant_reference_no\":\"" + InputParam.GROUPID + "\",\"merchant_reference_no1\":\""+ HLPNO + "\",\"merchant_reference_no2\":\"2\",\"merchant_reference_no3\":\"3\" }";
                            "\"order_no\":\"" + InputParam.GROUPID + "\",\"merchant_reference_no\":\"" + InputParam.GROUPID + "\",\"merchant_reference_no1\":\"" + tcrno + "\",\"merchant_reference_no2\":\"" + PRODUCT + "\",\"merchant_reference_no3\":\"" + MODEL + "\",\"merchant_reference_no4\":\"" + userBranchName + "\" }";
                            // byte[] bytes = encoding.GetBytes(data);                              
                            string Result = CommonMethod.CallApihdfc(data, url, InputParam.GROUPID, "1,3,11");
                            //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateDiscount_" + InputParam.LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nPineLabRequest : " + data);
                            //string Result = CommonMethod.CallPinelab(bytes, url);

                            Generate_Invoice output = new Generate_Invoice();
                            output = JsonConvert.DeserializeObject<Generate_Invoice>(Result);
                            //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateDiscount_" + InputParam.LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nPineLabResponse : " + output);
                            string suc = output.success;
                            if (suc == "true")
                            {
                                try
                                {
                                    OracleCommand urlcommandd = new OracleCommand();
                                    urlcommandd.Parameters.AddWithValue("IN_GROUPID", OracleType.VarChar).Value = InputParam.GROUPID;
                                    urlcommandd.Parameters.AddWithValue("p_amount", OracleType.VarChar).Value = amount;
                                    urlcommandd.Parameters.AddWithValue("p_request_DATE", OracleType.DateTime).Value = DateTime.Now;
                                    urlcommandd.Parameters.AddWithValue("p_userid", OracleType.VarChar).Value = InputParam.LoginId.ToUpper();
                                    urlcommandd.Parameters.AddWithValue("P_TYPE", OracleType.VarChar).Value = "TCR";
                                    urlcommandd.Parameters.AddWithValue("p_pine_paymentmode", OracleType.VarChar).Value = "1,3,11";
                                    urlcommandd.Parameters.AddWithValue("P_bankresponse", OracleType.VarChar).Value = Result;
                                    urlcommandd.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                                    urlcommandd.CommandText = "LGCA_HDFC_REQ_PAY_PROC";
                                    urlcommandd.CommandType = CommandType.StoredProcedure;
                                    DataTable dtUrlReponsee = new DataTable();
                                    dtUrlReponsee = DataClass.GetDataTable(urlcommandd, ConnectionString);
                                    //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateDiscount" + InputParam.LoginId + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\nData:-------tcr_partdetail_proc Result:--------\n" + dtTCR.Rows[0]["errorcode"].ToString());
                                    StatusReturnProc objResponse = new StatusReturnProc();
                                    objResponse.ERRORCODE = dtUrlReponsee.Rows[0]["ERRORCODE"].ToString();
                                    objResponse.ERRORMESSAGE = Result;
                                    //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateDiscount" + InputParam.LoginId + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\nData:-------tcr_afertSave Result:--------\n" + dtUrlReponsee.Rows[0]["ERRORCODE"].ToString());
                                    objList.Add(objResponse);
                                    // return objList;
                                }
                                catch (Exception ex)
                                {
                                    //File.AppendAllText(System.Web.HttpContext.Current.Server..MapPath("~/ErrorLogs/SubmitRecordsError_" + InputParam.LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError(ProcessTCR.cmdProcCall) : " + ex.Message.ToString() + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                                }
                            }
                        }
                        else if (InputParam.PaymentMode.ToUpper() == Convert.ToString("QR Code").ToUpper())
                        {
                            //Check QR Code Status     

                            string url = ConfigurationManager.AppSettings["CREATEPAYMENTURL"].ToString();
                            string amount = Convert.ToString(InputParam.TCRAMOUNT);
                            amount = amount.Replace(",", "");
                            string MODEL = dtTCR.Rows[0]["MODEL"].ToString();
                            MODEL = MODEL.Replace(".", "_");
                            string PRODUCT = Convert.ToString(dtTCR.Rows[0]["PRODUCT_CODE"].ToString());
                            PRODUCT = PRODUCT.Replace(".", "-");
                            string tcrno = Convert.ToString(dtTCR.Rows[0]["TCRNO"].ToString());
                            tcrno = tcrno.Replace("/", "-");
                            string Result = CommonMethod.CallApihdfcqrcode(amount, InputParam.GROUPID, tcrno, PRODUCT, MODEL, userBranchName, InputParam.GROUPID);
                            Generate_Invoice output = new Generate_Invoice();
                            try
                            {

                                OracleCommand urlcommandn = new OracleCommand();
                                urlcommandn.Parameters.AddWithValue("IN_GROUPID", OracleType.VarChar).Value = InputParam.GROUPID;
                                urlcommandn.Parameters.AddWithValue("p_amount", OracleType.VarChar).Value = amount;
                                urlcommandn.Parameters.AddWithValue("p_request_DATE", OracleType.DateTime).Value = DateTime.Now;
                                urlcommandn.Parameters.AddWithValue("p_userid", OracleType.VarChar).Value = InputParam.LoginId.ToUpper();
                                urlcommandn.Parameters.AddWithValue("P_TYPE", OracleType.VarChar).Value = "TCR";
                                urlcommandn.Parameters.AddWithValue("p_pine_paymentmode", OracleType.VarChar).Value = "1,3,12";
                                urlcommandn.Parameters.AddWithValue("P_bankresponse", OracleType.VarChar).Value = Result;
                                urlcommandn.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                                urlcommandn.CommandText = "LGCA_HDFC_REQ_PAY_PROC";
                                urlcommandn.CommandType = CommandType.StoredProcedure;
                                DataTable dtUrlReponses = new DataTable();
                                dtUrlReponses = DataClass.GetDataTable(urlcommandn, ConnectionString);
                                //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateDiscount" + InputParam.LoginId + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\nData:-------tcr_partdetail_proc Result:--------\n" + dtTCR.Rows[0]["errorcode"].ToString());
                                StatusReturnProc objResponse = new StatusReturnProc();
                                objResponse.ERRORCODE = "1";
                                objResponse.ERRORMESSAGE = Result;
                                objList.Add(objResponse);
                                return objList;
                            }
                            catch (Exception ex)
                            {

                            }
                        }
                    }
                    else
                    {
                        StatusReturnProc objResponse = new StatusReturnProc();
                        objResponse.ERRORCODE = dtPart.Rows[0]["ERRORCODE"].ToString();
                        objResponse.ERRORMESSAGE = dtPart.Rows[0]["ERRORMESSAGE"].ToString();
                        objList.Add(objResponse);
                    }
                    if (dtPart.Rows[0]["errorcode"].ToString() == "1")
                    {
                        if (InputParam.PaymentMode.ToUpper() != "DIGITAL" && InputParam.IsApproved.ToUpper() == "FS")
                        {
                            try
                            {
                                OracleConnection connection = null;
                                connection = DataClass.CreateConnection(ConnectionString);
                                OracleCommand cmdProcCall = new OracleCommand();
                                cmdProcCall.Connection = connection;
                                cmdProcCall.CommandType = CommandType.StoredProcedure;
                                cmdProcCall.CommandText = "SALE_LG_TCR_SMS_PROC('" + InputParam.GROUPID + "')";
                                //cmdProcCall.Parameters.AddWithValue("GroupID", OracleType.VarChar).Value = GroupID;
                                cmdProcCall.ExecuteNonQuery();
                                connection.Close();
                            }
                            catch (Exception ex)
                            {
                                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/Logs/UpdateAcsDiscountSMS_" + InputParam.LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError : " + ex.Message.ToString());
                            }
                        }
                    }
                }
                else
                {
                    StatusReturnProc objResponse = new StatusReturnProc();
                    objResponse.ERRORCODE = dtTCR.Rows[0]["ERRORCODE"].ToString();
                    objResponse.ERRORMESSAGE = dtTCR.Rows[0]["ERRORMESSAGE"].ToString();
                    objList.Add(objResponse);
                }
                return objList;
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateAcsDiscount" + InputParam.LoginId + "_" + FormatDate(DateTime.Now) + ".txt"), "\nData:-------UpdateAMC--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                return null;
            }
        }
        public List<object> GetAcsListLGCM(string LoginId)
        {
            List<object> objList = new List<object>();
            try
            {
                OracleCommand command = new OracleCommand();
                command.Parameters.AddWithValue(":LOGINID", OracleType.VarChar).Value = LoginId.ToUpper();
                //command.CommandText = "SELECT CAST(tcr.ID AS varchar2(30))ID,tcr.GROUPID,tcr.LOGINID,NVL(tcr.TCRNO,'')TCRNO,NVL(tcr.CUSTOMERNAME,'')CUSTOMERNAME,usr.FIRST_NAME||' '||usr.LAST_NAME as ENGINEERNAME,tcr.DISC_REMARKS FROM LG_TCR tcr LEFT JOIN CSNET_MOBILE_USER_MASTER_V usr ON usr.employee_no=tcr.LOGINID WHERE tcr.LOGINID IN(select t.EMPLOYEE_NO from csnet_mobile_user_master_v t, csnet_mobile_user_master_v t1 where t1.employee_no = :LOGINID and t.GSFS_CODE = t1.GSFS_CODE and t.role = 'E') and tcr.ISAPPROVED='P' order by tcr.recordcreationtime";
                command.CommandText = "SELECT CAST(tcr.ID AS varchar2(30))ID,tcr.GROUPID,tcr.LOGINID,NVL(tcr.acsno,'')ACSNO,NVL(tcr.CUSTOMERNAME,'')CUSTOMERNAME,usr.FIRST_NAME||' '||usr.LAST_NAME as ENGINEERNAME,tcr.DISC_REMARKS FROM lg_acs tcr LEFT JOIN CSNET_MOBILE_USER_MASTER_V usr ON usr.employee_no=tcr.LOGINID WHERE tcr.APPROVALID =:LOGINID and tcr.ISAPPROVED='P' order by tcr.recordcreationtime";
                command.CommandType = CommandType.Text;
                DataTable table = DataClass.GetDataTable(command, ConnectionString);

                if (table != null && table.Rows.Count > 0)
                {
                    List<LGACSByLGCM> lstLGACSByLGCM = ConvertTo<LGACSByLGCM>(table);
                    objList.Add(lstLGACSByLGCM);

                }
                return objList;
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/GetACSListLGCM" + LoginId + "_" + FormatDate(DateTime.Now) + ".txt"), "\nData:-------LG_TCR_LIST_LGCM--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                return objList;
            }
        }
        public List<object> GetACSListFilterLGCM(UserACSFilterModel InputParam)
        {
            //List<object> objList = new List<object>();
            DataTable dt = new DataTable();
            List<object> objList = new List<object>();
            try
            {
                // File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/CheckHDFCPayStatusbefore" + InputParam.LOGINID + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nCheckHDFCPayStatus : " + JsonConvert.SerializeObject(InputParam));
                OracleCommand cmd = new OracleCommand();
                cmd.Parameters.AddWithValue("IN_LOGINID", OracleType.VarChar).Value = InputParam.LoginId;
                cmd.Parameters.AddWithValue("IN_datetype", OracleType.VarChar).Value = InputParam.datetype;
                cmd.Parameters.AddWithValue("IN_fromdate", OracleType.VarChar).Value = InputParam.fromdate;
                cmd.Parameters.AddWithValue("IN_todate", OracleType.VarChar).Value = InputParam.todate;
                cmd.Parameters.AddWithValue("IN_branchcode", OracleType.VarChar).Value = InputParam.branchcode;
                cmd.Parameters.AddWithValue("in_lgccode", OracleType.VarChar).Value = InputParam.lgccode;
                cmd.Parameters.AddWithValue("in_ACS", OracleType.VarChar).Value = InputParam.acsno;
                cmd.Parameters.AddWithValue("in_type", OracleType.VarChar).Value = InputParam.Type;
                cmd.Parameters.AddWithValue("in_employeeid", OracleType.VarChar).Value = InputParam.employee_id;
                cmd.Parameters.AddWithValue("in_dis_reason_id", OracleType.VarChar).Value = InputParam.dis_reason_id;
                cmd.Parameters.Add("in_output", OracleType.Cursor).Direction = ParameterDirection.Output;
                cmd.CommandText = "Get_filteracs";
                cmd.CommandType = CommandType.StoredProcedure;
                dt = DataClass.GetDataTable(cmd, ConnectionString);
                if (dt != null && dt.Rows.Count > 0)
                {
                    List<LGACSByLGCMModel> lstLGACSByLGCM = ConvertTo<LGACSByLGCMModel>(dt);
                    objList.Add(lstLGACSByLGCM);

                }

                return objList;
            }

            catch (Exception ex)
            {
                //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/CheckHDFCPayStatus" + InputParam.LOGINID + "_" + FormatDate(DateTime.Now) + ".txt"), "\nError:--\n" + ex.Message + "\n" + ex.TargetSite + "\n" + ex.Source);
                return null;
            }
        }
        public List<object> GetLGCMACSDetail(TCRInputParam InputParam)
        {
            List<object> objList = new List<object>();
            try
            {
                OracleCommand command = new OracleCommand();

                //command.Parameters.AddWithValue(":LOGINID", OracleType.VarChar).Value = InputParam.LoginId.ToUpper();
                command.Parameters.AddWithValue(":ACSNO", OracleType.VarChar).Value = InputParam.TcrNo;
                command.CommandText = "SELECT CAST(tcr.ID AS varchar2(30))ID,tcr.GROUPID,tcr.LOGINID,tcr.JOBNO,usr.FIRST_NAME||' '||usr.LAST_NAME as ENGINEERNAME,NVL(tcr.PRODUCT,'')PRODUCT,NVL(tcr.MODEL,'')MODEL,NVL(tcr.ACSNO,'')ACSNO"
                    + ",CAST(NVL(tcr.TOTAL,0) as varchar2(30))TCRAMOUNT,NVL(tcr.TOTAL_AMOUNT_WITHOUT_DISCOUNT,'')TOTAL_AMOUNT_WITHOUT_DISCOUNT"
                    + ",CAST(tcr.DISC_REASON_ID AS varchar2(30))DISC_REASON_ID"
                    + ",discr.DISCOUNT_REASON,tcr.DISC_REMARKS,"
                + "CAST(tcr.PART_TAX_PERC AS varchar2(30))PART_TAX_PERC"
                + ",CAST(tcr.SERVICECHARGES AS varchar2(30))SERVICECHARGES"
                + ",CAST(tcr.TRANSPORTATIONCHARGES AS varchar2(30))TRANSPORTATIONCHARGES"
                + ",CAST(tcr.OTHERS_CHARGES AS varchar2(30))OTHERS_CHARGES"
                + ",CAST(tcr.GASCHARGES AS varchar2(30))GASCHARGES"
                + ",CAST(tcr.TOTAL_DISC_AMT AS varchar2(30))TOTAL_DISC_AMT"
                + ",(select t.DISCOUNT_PERCENTAGE from csnet_mobile_discount_mst_v t where t.ID=tcr.PART_DISC_ID)PART_DISC"
                + ",(select t.DISCOUNT_PERCENTAGE from csnet_mobile_discount_mst_v t where t.ID=tcr.SERVICE_DISC_ID)SERVICE_DISC"
                + ",(select t.DISCOUNT_PERCENTAGE from csnet_mobile_discount_mst_v t where t.ID=tcr.GAS_DISC_ID)GAS_DISC"
                + ",(select t.DISCOUNT_PERCENTAGE from csnet_mobile_discount_mst_v t where t.ID=tcr.OTHERS_DISC_ID)OTHERS_DISC"
                + ",(select t.DISCOUNT_PERCENTAGE from csnet_mobile_discount_mst_v t where t.ID=tcr.TRANSPORTATION_DISC_ID)TRANSPORTATION_DISC"
                + ",usr.LGC_NAME "
                + "FROM LG_ACS tcr LEFT JOIN CSNET_MOBILE_USER_MASTER_V usr ON usr.employee_no=tcr.LOGINID INNER JOIN csnet_mobile_reason_mst_v discr ON discr.ID=tcr.DISC_REASON_ID WHERE tcr.ACSNO=:ACSNO";
                command.CommandType = CommandType.Text;

                DataTable table = DataClass.GetDataTable(command, ConnectionString);
                if (table != null && table.Rows.Count > 0)
                {
                    List<LGACSByLGCMDetail> lstLGACSByLGCMDetail = ConvertTo<LGACSByLGCMDetail>(table);

                    objList.Add(lstLGACSByLGCMDetail);
                }
                return objList;
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/GetLGCMACSDetail" + InputParam.GroupId + "_" + FormatDate(DateTime.Now) + ".txt"), "\nData:-------LG_TCR_LIST_LGCM_DETAIL--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                return objList;
            }
        }
        public int SubmitACSApproval(LGTCRApproval InputParam)
        {
            int Status = 0;
            try
            {
                OracleCommand command = new OracleCommand();
                command.Parameters.AddWithValue(":GROUPID", OracleType.VarChar).Value = InputParam.GroupId;
                command.Parameters.AddWithValue(":DIFFER_REASON_ID", OracleType.VarChar).Value = InputParam.Differ_Reason_Id;
                command.Parameters.AddWithValue(":REMARKS", OracleType.VarChar).Value = InputParam.Remarks;
                command.Parameters.AddWithValue(":STATUS", OracleType.VarChar).Value = InputParam.Status.ToUpper();
                command.Parameters.AddWithValue(":CREATED_BY", OracleType.VarChar).Value = InputParam.LoginId.ToUpper();
                command.CommandText = "Insert into LG_TCR_DISC_APPROVED (GROUPID,DIFFER_REASON_ID,REMARKS,STATUS,CREATED_BY) values (:GROUPID,:DIFFER_REASON_ID,:REMARKS,:STATUS,:CREATED_BY)";
                command.Connection = DataClass.CreateConnection(ConnectionString);
                int result = command.ExecuteNonQuery();
                if (result == 1)
                {
                    OracleCommand cmd = new OracleCommand();
                    cmd.Parameters.AddWithValue(":GROUPID", OracleType.VarChar).Value = InputParam.GroupId;
                    cmd.Parameters.AddWithValue(":STATUS", OracleType.VarChar).Value = InputParam.Status.ToUpper();
                    cmd.CommandText = "UPDATE LG_TCR SET ISAPPROVED=:STATUS WHERE GROUPID=:GROUPID";
                    cmd.Connection = DataClass.CreateConnection(ConnectionString);
                    Status = cmd.ExecuteNonQuery();
                }
                return Status;
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/SubmitApproval" + InputParam.LoginId + "_" + FormatDate(DateTime.Now) + ".txt"), "\nData:-------SubmitApproval--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                return 0;
            }
        }
        Int64 AcsDisId = 0;
        Int64 GetLastAcsID()
        {

            OracleCommand cmd = new OracleCommand();
            DataTable dt = new DataTable();
            cmd.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
            cmd.CommandText = "GET_ACSDISC_NO";
            cmd.CommandType = CommandType.StoredProcedure;
            var datatable = DataClass.GetDataTable(cmd, ConnectionString);

            dt = DataClass.GetDataTable(cmd, ConnectionString);
            if (dt != null && dt.Rows.Count > 0)
            {
                AcsDisId = Convert.ToInt32(dt.Rows[0]["acsid"]);
                //cmdProcCall.Parameters.AddWithValue("GroupID", OracleType.VarChar).Value = GroupID;               
            }
            return AcsDisId;
        }
        public int SubmitAcsApproval(LGTCRApproval InputParam)
        {
            int Status = 0;
            try
            {
                GetLastAcsID();
                OracleCommand command = new OracleCommand();
                command.Parameters.AddWithValue(":GROUPID", OracleType.VarChar).Value = InputParam.GroupId;
                command.Parameters.AddWithValue(":DIFFER_REASON_ID", OracleType.VarChar).Value = InputParam.Differ_Reason_Id;
                command.Parameters.AddWithValue(":REMARKS", OracleType.VarChar).Value = InputParam.Remarks;
                command.Parameters.AddWithValue(":STATUS", OracleType.VarChar).Value = InputParam.Status.ToUpper();
                command.Parameters.AddWithValue(":CREATED_BY", OracleType.VarChar).Value = InputParam.LoginId.ToUpper();
                command.CommandText = "Insert into LG_ACS_DISC_APPROVED (ID,GROUPID,DIFFER_REASON_ID,REMARKS,STATUS,CREATED_BY) values (:AcsDisId,:GROUPID,:DIFFER_REASON_ID,:REMARKS,:STATUS,:CREATED_BY)";
                command.Connection = DataClass.CreateConnection(ConnectionString);
                int result = command.ExecuteNonQuery();
                if (result == 1)
                {
                    OracleCommand cmd = new OracleCommand();
                    cmd.Parameters.AddWithValue(":GROUPID", OracleType.VarChar).Value = InputParam.GroupId;
                    cmd.Parameters.AddWithValue(":STATUS", OracleType.VarChar).Value = InputParam.Status.ToUpper();
                    cmd.CommandText = "UPDATE LG_ACS SET ISAPPROVED=:STATUS WHERE GROUPID=:GROUPID";
                    cmd.Connection = DataClass.CreateConnection(ConnectionString);
                    Status = cmd.ExecuteNonQuery();
                }
                return Status;
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/SubmitAcsApproval" + InputParam.LoginId + "_" + FormatDate(DateTime.Now) + ".txt"), "\nData:-------SubmitAcsApproval--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                return 0;
            }
        }
        #endregion
        #region Manual
        public List<object> GetManualListByUserId(string LoginId)
        {

            List<object> objList = new List<object>();
            DataTable table = new DataTable();
            try
            {
                OracleCommand command = new OracleCommand();
                command.Parameters.AddWithValue("IN_LOGINID", OracleType.VarChar).Value = LoginId.ToUpper();
                //command.CommandText = "SELECT RNO,ID,TCRNO,GROUPID,CUSTOMERNAME,ISAPPROVED,CAST(COUNT as varchar2(30))COUNT,REMARKS FROM (Select ROW_NUMBER() OVER (PARTITION BY tcr.ID ORDER BY tcr.ID) AS RNO,CAST(tcr.ID AS varchar2(30))ID,tcr.TCRNO,tcr.GROUPID,tcr.CUSTOMERNAME,NVL(tcr.ISAPPROVED,'')ISAPPROVED,(SELECT COUNT(*) FROM LG_TCR_DISC_APPROVED WHERE GROUPID=tcr.GROUPID)COUNT,app.REMARKS From LG_TCR tcr LEFT JOIN LG_TCR_DISC_APPROVED app ON app.GROUPID=tcr.GROUPID WHERE tcr.LOGINID=:LOGINID and tcr.ISAPPROVED IN('P','R','A') ) WHERE COUNT<4 and RNO=1 order by ISAPPROVED desc";
                command.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                command.CommandText = "Get_MNUNOListByUserId";
                command.CommandType = CommandType.StoredProcedure;
                table = DataClass.GetDataTable(command, ConnectionString);

                if (table != null && table.Rows.Count > 0)
                {
                    List<LGManualRecordByUser> lstOfACS = ConvertTo<LGManualRecordByUser>(table);
                    objList.Add(lstOfACS);

                }
                return objList;
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/GetManualListByUserId" + LoginId + "_" + FormatDate(DateTime.Now) + ".txt"), "\nData:-------MNU List--------\n" + ex.Message + "\n" + ex.TargetSite + "\n" + ex.Source);
                return objList;
            }
        }
        public List<object> GetManualDetailByMnuNO(ManualInputParam InputParam)
        {
            List<object> objList = new List<object>();
            try
            {
                OracleCommand command = new OracleCommand();
                //command.Parameters.AddWithValue(":LOGINID", OracleType.VarChar).Value = InputParam.LoginId.ToUpper();
                //command.Parameters.AddWithValue(":GROUPID", OracleType.VarChar).Value = InputParam.GroupId.ToUpper();
                command.Parameters.AddWithValue(":MANUAL_NO", OracleType.VarChar).Value = InputParam.MnuNo;
                command.CommandText = "SELECT CAST(ID AS varchar2(30))ID,GROUPID,LOGINID,NVL(MANUAL_NO,'')MANUAL_NO,NVL(CUSTOMERNAME,'')CUSTOMERNAME,NVL(ADDRESS,'')ADDRESS,NVL(PINCODE,'')PINCODE,NVL(p_encrypt.decrypt_ssn(PHONERESI),'')PHONERESI,NVL(p_encrypt.decrypt_ssn(MOBILENUMBER),'')MOBILENUMBER,JOBNO,NVL(SERIALNUMBER,'')SERIALNUMBER,NVL(PRODUCT,'')PRODUCT,NVL(MODEL,'')MODEL,NVL(IMEIRSN,'')IMEIRSN,CAST(NVL(VATCST,0) as varchar2(100))VATCST,CAST(NVL(TRANSPORTATIONCHARGES,0) as varchar2(100))TRANSPORTATIONCHARGES,CAST(NVL(SERVICECHARGES,0) as varchar(100))SERVICECHARGES,CAST(NVL(BSTAXPLUSCESS,0) as varchar2(100))BSTAXPLUSCESS,CAST(NVL(TOTAL,0) as varchar2(100))TOTAL,CUSTOMERSIGNATURE,p_encrypt.decrypt_ssn(EMAILID)EMAILID,NVL(PAYMENTMODE,'')PAYMENTMODE,NVL(BANKNAME,'')BANKNAME,NVL(CHEQUENO,'')CHEQUENO,CAST(NVL(CARDNO,0) as varchar2(100))CARDNO,NVL(TRANSACTIONNO,'')TRANSACTIONNO,NVL(GSTIN_NO,'')GSTIN_NO,CAST(DISCOUNTID as varchar2(100))DISCOUNTID,NVL(APPROVALID,'')APPROVALID,NVL(ISAPPROVED,'')ISAPPROVED,CAST(DISC_REASON_ID AS varchar2(30))DISC_REASON_ID,NVL(DISC_REMARKS,'')DISC_REMARKS,NVL(TOTAL_AMOUNT_WITHOUT_DISCOUNT,'')TOTAL_AMOUNT_WITHOUT_DISCOUNT,CAST(NVL(CESS,0) as varchar2(20))CESS,CAST(NVL(GASCHARGES,0) as varchar2(100))GASCHARGES,CAST(NVL(TRANSPORT_CHARGE_CESS,0) as varchar2(50))TRANSPORT_CHARGE_CESS,CAST(NVL(SERVICE_CHARGE_CESS,0) as varchar2(50))SERVICE_CHARGE_CESS,CAST(NVL(GASCHARGE_CESS,0) as varchar2(50))GASCHARGE_CESS,CAST(NVL(PART_DISC_ID,0) as varchar2(50))PART_DISC_ID,CAST(NVL(SERVICECHARGES,0) as varchar2(50))SERVICECHARGES,"
                    + "CAST(NVL(SERVICETYPEID,0) as varchar2(50))SERVICETYPEID,"
                    + "CAST(NVL(SERVICE_TAX_PERC,0) as varchar2(50))SERVICE_TAX_PERC,"
                                        + "CAST(NVL(SERVICE_DISC_ID,0) as varchar2(50))SERVICE_DISC_ID,"
                                        //+"CAST(NVL(GASCHARGES,0) as varchar2(50))GAS_CHARGES,"
                                        + "CAST(NVL(GAS_TAX_PERC,0) as varchar2(50))GAS_TAX_PERC,"
                                        + "CAST(NVL(GAS_DISC_ID,0) as varchar2(50))GAS_DISC_ID,"
                                        + "CAST(NVL(OTHERS_CHARGES,0) as varchar2(50))OTHERS_CHARGES,"
                                        + "CAST(NVL(OTHERS_DISC_ID,0) as varchar2(50))OTHERS_DISC_ID,"
                                        + "CAST(NVL(TOTAL_DISC_AMT,0) as varchar2(50))TOTAL_DISC_AMT,"
                                        //+"CAST(NVL(TRANSPORTATIONCHARGES,0) as varchar2(50))TRANSPORTATION_CHARGES,"                                        
                                        + "CAST(NVL(OTHERS_CHARGE_CESS,0) as varchar2(50))OTHERS_CHARGE_CESS,"
                                        + "CAST(NVL(TRANSPORTATION_TAX_PERC,0) as varchar2(50))TRANSPORTATION_TAX_PERC,"
                                        + "CAST(NVL(PART_CHARGE,0) as varchar2(50))PART_CHARGE,"
                                        + "CAST(NVL(PART_TAX_PERC,0) as varchar2(50))PART_TAX_PERC,"
                                        + "(SELECT usr.FIRST_NAME||' '||usr.LAST_NAME FROM CSNET_MOBILE_USER_MASTER_V usr WHERE usr.employee_no=APPROVALID)APPROVALNAME,"
                                        + "CAST(NVL(TRANSPORTATION_DISC_ID,0) as varchar2(50))TRANSPORTATION_DISC_ID,case when SERIALNUMBER = 'NULL' then 'yes' else 'no' end as missingserialnumber FROM LG_MANUAL_BILLING WHERE MANUAL_NO=:MANUAL_NO";
                command.CommandType = CommandType.Text;
                DataTable tableMnu = DataClass.GetDataTable(command, ConnectionString);

                OracleCommand commandPart = new OracleCommand();
                commandPart.Parameters.AddWithValue(":GROUPID", OracleType.VarChar).Value = InputParam.GroupId;
                commandPart.CommandText = "SELECT GROUPID,PARTCODE,DESCRIPTION,CAST(QTY AS varchar2(30))QTY,CAST(UNITPRICE AS varchar2(30))UNITPRICE,CAST(AMOUNT AS varchar2(30))AMOUNT,CAST(TAX_RATE AS varchar2(30))TAXRATE,CAST(TAX_AMOUNT AS varchar2(30))TAXAMOUNT,CAST(TOTAL_AMOUNT AS varchar2(30))TOTALAMOUNT,CAST(CESSAMOUNT AS varchar2(30))CESSAMOUNT FROM LG_MANUAL_BILLING_DETAIL WHERE GROUPID=:GROUPID";
                commandPart.CommandType = CommandType.Text;
                DataTable tablePart = DataClass.GetDataTable(commandPart, ConnectionString);

                if (tableMnu != null && tableMnu.Rows.Count > 0)
                {
                    List<LGManualDetail> lstLGACSDetail = ConvertTo<LGManualDetail>(tableMnu);
                    objList.Add(lstLGACSDetail);
                }
                if (tablePart != null && tableMnu.Rows.Count > 0)
                {
                    List<LGTCRPartPunch> lstLGACSPartPunch = ConvertTo<LGTCRPartPunch>(tablePart);
                    objList.Add(lstLGACSPartPunch);
                }

                return objList;
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/GetManualDetailByMnuNO" + InputParam.LoginId + "_" + FormatDate(DateTime.Now) + ".txt"), "\nData:-------LG_MANUAL_BILLING_DETAIL--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                return objList;
            }
        }
        public List<StatusReturnProc> UpdateManDiscount(LGTCRDiscUpdateParam InputParam)
        {
            List<StatusReturnProc> objList = new List<StatusReturnProc>();
            DataTable dtTCR = new DataTable();
            DataTable dtPart = new DataTable();
            try
            {
                OracleCommand command = new OracleCommand();
                command.Parameters.AddWithValue("IN_ID", OracleType.VarChar).Value = InputParam.Id;
                command.Parameters.AddWithValue("IN_APPROVALID", OracleType.VarChar).Value = InputParam.Approval_Id;
                command.Parameters.AddWithValue("IN_DISCOUNTID", OracleType.VarChar).Value = InputParam.DiscountId;
                command.Parameters.AddWithValue("IN_DISC_REASON_ID", OracleType.VarChar).Value = InputParam.Disc_Reason_Id;
                command.Parameters.AddWithValue("IN_DISC_REMARKS", OracleType.VarChar).Value = InputParam.Disc_Remarks;
                command.Parameters.AddWithValue("IN_ISAPPROVED", OracleType.VarChar).Value = InputParam.IsApproved.ToUpper();
                command.Parameters.AddWithValue("IN_PAYMENTMODE", OracleType.VarChar).Value = InputParam.PaymentMode;
                command.Parameters.AddWithValue("IN_BANKNAME", OracleType.VarChar).Value = InputParam.BankName.ToUpper();
                command.Parameters.AddWithValue("IN_CHEQUENO", OracleType.VarChar).Value = InputParam.ChequeNo;
                command.Parameters.AddWithValue("IN_CARDNO", OracleType.VarChar).Value = InputParam.CardNo;
                command.Parameters.AddWithValue("IN_TRANSACTIONNO", OracleType.VarChar).Value = InputParam.TransactionNo;
                command.Parameters.AddWithValue("IN_GSTIN_NO", OracleType.VarChar).Value = InputParam.GSTIN_NO;
                command.Parameters.AddWithValue("IN_PART_DISC_ID", OracleType.VarChar).Value = InputParam.PART_DISC_ID;
                command.Parameters.AddWithValue("IN_SERVICE_CHARGES", OracleType.VarChar).Value = InputParam.SERVICE_CHARGES;
                command.Parameters.AddWithValue("IN_SERVICE_TAX_PERC", OracleType.VarChar).Value = InputParam.SERVICE_TAX_PERC;
                command.Parameters.AddWithValue("IN_SERVICE_DISC_ID", OracleType.VarChar).Value = InputParam.SERVICE_DISC_ID;
                command.Parameters.AddWithValue("IN_GAS_CHARGES", OracleType.VarChar).Value = InputParam.GAS_CHARGES;
                command.Parameters.AddWithValue("IN_GAS_TAX_PERC", OracleType.VarChar).Value = InputParam.GAS_TAX_PERC;
                command.Parameters.AddWithValue("IN_GAS_DISC_ID", OracleType.VarChar).Value = InputParam.GAS_DISC_ID;
                command.Parameters.AddWithValue("IN_OTHERS_CHARGES", OracleType.VarChar).Value = InputParam.OTHERS_CHARGES;
                command.Parameters.AddWithValue("IN_OTHERS_DISC_ID", OracleType.VarChar).Value = InputParam.OTHERS_DISC_ID;
                command.Parameters.AddWithValue("IN_TOTAL_DISC_AMT", OracleType.VarChar).Value = InputParam.TOTAL_DISC_AMT;
                command.Parameters.AddWithValue("IN_TRANSPORTATION_CHARGES", OracleType.VarChar).Value = InputParam.TRANSPORTATION_CHARGES;
                command.Parameters.AddWithValue("IN_TRANSPORTATION_TAX_PERC", OracleType.VarChar).Value = InputParam.TRANSPORTATION_TAX_PERC;
                command.Parameters.AddWithValue("IN_TRANSPORTATION_DISC_ID", OracleType.VarChar).Value = InputParam.TRANSPORTATION_DISC_ID;
                command.Parameters.AddWithValue("IN_TRANSPORT_CHARGE_CESS", OracleType.VarChar).Value = InputParam.TRANSPORT_CHARGE_CESS;
                command.Parameters.AddWithValue("IN_SERVICE_CHARGE_CESS", OracleType.VarChar).Value = InputParam.SERVICE_CHARGE_CESS;
                command.Parameters.AddWithValue("IN_GASCHARGE_CESS", OracleType.VarChar).Value = InputParam.GASCHARGE_CESS;
                command.Parameters.AddWithValue("IN_OTHERS_CHARGE_CESS", OracleType.VarChar).Value = InputParam.OTHERS_CHARGE_CESS;
                //command.Parameters.AddWithValue("IN_TOTAL_WITHOUT_DISCOUNT", OracleType.VarChar).Value = InputParam.total_amount_without_discount;
                //command.Parameters.AddWithValue("GROUPID", OracleType.VarChar).Value = InputParam.GROUPID;
                if (InputParam.CustomerSignature == "")
                {
                    command.Parameters.AddWithValue("IN_CUSTOMERSIGNATURE", OracleType.Blob).Value = InputParam.CustomerSignature;
                }
                else
                {
                    string data = InputParam.CustomerSignature;
                    GetPostedData(ref imageData, ref data);
                    command.Parameters.AddWithValue("IN_CUSTOMERSIGNATURE", OracleType.Blob).Value = imageData;
                }

                command.Parameters.AddWithValue("IN_TOTAL", OracleType.VarChar).Value = InputParam.TCRAMOUNT;
                command.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                command.CommandText = "MNU_UpdateDiscount_proc";
                command.CommandType = CommandType.StoredProcedure;
                dtTCR = DataClass.GetDataTable(command, ConnectionString);
                // File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateDiscount" + InputParam.LoginId + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\nData:-------AMCTCR_UPDATEDISCOUNT_PROC Result:--------\n" + dtTCR.Rows[0]["errorcode"].ToString());
                //Udating part code cess
                ValidateLogin(InputParam.LoginId, InputParam.Password);
                if (Convert.ToInt32(dtTCR.Rows[0]["errorcode"]) == 1)
                {
                    //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateDiscount" + InputParam.LoginId + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\nData:-------tcr_partdetail_proc CAL:--------\n" + InputParam.ListOfPartCode);
                    int resultPart = 0;
                    for (int i = 0; i < InputParam.ListOfPartCode.Count(); i++)
                    {
                        dtPart = new DataTable();
                        OracleCommand commandPart = new OracleCommand();
                        commandPart.Parameters.AddWithValue("IN_GROUPID", OracleType.VarChar).Value = InputParam.GROUPID;
                        commandPart.Parameters.AddWithValue("IN_PARTCODE", OracleType.VarChar).Value = InputParam.ListOfPartCode[i].PARTCODE;
                        commandPart.Parameters.AddWithValue("IN_TAXAMOUNT", OracleType.VarChar).Value = InputParam.ListOfPartCode[i].TAXAMOUNT;
                        commandPart.Parameters.AddWithValue("IN_TOTALAMOUNT", OracleType.VarChar).Value = InputParam.ListOfPartCode[i].TOTALAMOUNT;
                        commandPart.Parameters.AddWithValue("IN_CESSAMOUNT", OracleType.VarChar).Value = InputParam.ListOfPartCode[i].CESSAMOUNT;
                        commandPart.Parameters.AddWithValue("IN_AMOUNT", OracleType.VarChar).Value = InputParam.ListOfPartCode[i].AMOUNT;
                        commandPart.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                        commandPart.CommandText = "MNU_partdetail_proc";
                        commandPart.CommandType = CommandType.StoredProcedure;
                        dtPart = DataClass.GetDataTable(commandPart, ConnectionString);
                        //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateDiscount" + InputParam.LoginId + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\nData:-------tcr_partdetail_proc Result:--------\n" + dtTCR.Rows[0]["errorcode"].ToString());
                        if (Convert.ToInt32(dtPart.Rows[0]["errorcode"]) == 1)
                        {
                            resultPart++;
                        }
                    }


                    // if (resultPart > 0)
                    //  {
                    if ((InputParam.PaymentMode.ToUpper() == "DIGITAL" || InputParam.PaymentMode.ToUpper() == Convert.ToString("QR Code").ToUpper()) && InputParam.IsApproved.ToUpper() == "FS")
                    {
                        string lg_ref_no = InputParam.LG_REF_NO + "1";
                        if (InputParam.PaymentMode.ToUpper() == "DIGITAL")
                        {
                            string url = ConfigurationManager.AppSettings["CREATEPAYMENTURL"].ToString();
                            string amount = Convert.ToString(InputParam.TCRAMOUNT);
                            amount = amount.Replace(",", "");
                            string MODEL = dtTCR.Rows[0]["MODEL"].ToString();
                            MODEL = MODEL.Replace(".", "_");
                            string PRODUCT = Convert.ToString(dtTCR.Rows[0]["PRODUCT_CODE"].ToString());
                            PRODUCT = PRODUCT.Replace(".", "-");
                            string tcrno = Convert.ToString(dtTCR.Rows[0]["TCRNO"].ToString());
                            tcrno = tcrno.Replace("/", "-");
                            string CUSTOMERNAME = Convert.ToString(dtTCR.Rows[0]["CUSTOMERNAME"].ToString());
                            string emailId = dtTCR.Rows[0]["CUSTOMER_EMAIL_ID"].ToString();
                            string sendType = string.IsNullOrEmpty(emailId) ? "SMS" : "BOTH";
                            //,\"MERCHANT_PARAM1\":\"" + HLPNO + "\",\"MERCHANT_PARAM2\":\"" + PRODUCT + "\",\"MERCHANT_PARAM3\":\"" + MODEL + "\",\"MERCHANT_PARAM4\":\"" + SERIALNUMBER + "\"  " + dtTCR.Rows[0]["CUSTOMER_MOBILE_NO"].ToString() + "
                            string urll = ConfigurationManager.AppSettings["CREATEPAYMENTURL"].ToString();
                            string data = "{ \"customer_name\":\"" + CUSTOMERNAME + "\", \"bill_delivery_type\":\"" + sendType + "\",\"customer_mobile_no\":\"" + dtTCR.Rows[0]["CUSTOMER_MOBILE_NO"].ToString() + "\"," +
                                             "\"customer_email_id\":\"" + dtTCR.Rows[0]["CUSTOMER_EMAIL_ID"].ToString() + "\",\"customer_email_subject\":\"Order Payment Request\",\"invoice_description\":\"AMC/TCR\",\"currency\":\"INR\"," +
                                             "\"valid_for\":\"2\",\"valid_type\":\"days\", \"amount\":\"" + amount + "\", \"sub_acc_id\":\" \",\"terms_and_conditions\":\"terms and conditions\"," +
                                             "\"sms_content\":\"Pls call 022-2121212121topayyour LegalEntity_Namebill# Invoice_ID for Invoice_CurrencyInvoice_AmountorpayonlineatPay_Link.\"," +
                            //"\"order_no\":\"" + InputParam.GROUPID + "\",\"merchant_reference_no\":\"" + InputParam.GROUPID + "\",\"merchant_reference_no1\":\""+ HLPNO + "\",\"merchant_reference_no2\":\"2\",\"merchant_reference_no3\":\"3\" }";
                            "\"order_no\":\"" + InputParam.GROUPID + "\",\"merchant_reference_no\":\"" + InputParam.GROUPID + "\",\"merchant_reference_no1\":\"" + tcrno + "\",\"merchant_reference_no2\":\"" + PRODUCT + "\",\"merchant_reference_no3\":\"" + MODEL + "\",\"merchant_reference_no4\":\"" + userBranchName + "\" }";
                            // byte[] bytes = encoding.GetBytes(data);                              
                            string Result = CommonMethod.CallApihdfc(data, url, InputParam.GROUPID, "1,3,11");
                            //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateDiscount_" + InputParam.LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nPineLabRequest : " + data);
                            //string Result = CommonMethod.CallPinelab(bytes, url);

                            Generate_Invoice output = new Generate_Invoice();
                            output = JsonConvert.DeserializeObject<Generate_Invoice>(Result);
                            //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateDiscount_" + InputParam.LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nPineLabResponse : " + output);
                            string suc = output.success;
                            if (suc == "true")
                            {
                                try
                                {
                                    OracleCommand urlcommandd = new OracleCommand();
                                    urlcommandd.Parameters.AddWithValue("IN_GROUPID", OracleType.VarChar).Value = InputParam.GROUPID;
                                    urlcommandd.Parameters.AddWithValue("p_amount", OracleType.VarChar).Value = amount;
                                    urlcommandd.Parameters.AddWithValue("p_request_DATE", OracleType.DateTime).Value = DateTime.Now;
                                    urlcommandd.Parameters.AddWithValue("p_userid", OracleType.VarChar).Value = InputParam.LoginId.ToUpper();
                                    urlcommandd.Parameters.AddWithValue("P_TYPE", OracleType.VarChar).Value = "TCR";
                                    urlcommandd.Parameters.AddWithValue("p_pine_paymentmode", OracleType.VarChar).Value = "1,3,11";
                                    urlcommandd.Parameters.AddWithValue("P_bankresponse", OracleType.VarChar).Value = Result;
                                    urlcommandd.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                                    urlcommandd.CommandText = "LGCA_HDFC_REQ_PAY_PROC";
                                    urlcommandd.CommandType = CommandType.StoredProcedure;
                                    DataTable dtUrlReponsee = new DataTable();
                                    dtUrlReponsee = DataClass.GetDataTable(urlcommandd, ConnectionString);
                                    //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateDiscount" + InputParam.LoginId + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\nData:-------tcr_partdetail_proc Result:--------\n" + dtTCR.Rows[0]["errorcode"].ToString());
                                    StatusReturnProc objResponse = new StatusReturnProc();
                                    objResponse.ERRORCODE = dtUrlReponsee.Rows[0]["ERRORCODE"].ToString();
                                    objResponse.ERRORMESSAGE = Result;
                                    //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateDiscount" + InputParam.LoginId + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\nData:-------tcr_afertSave Result:--------\n" + dtUrlReponsee.Rows[0]["ERRORCODE"].ToString());
                                    objList.Add(objResponse);
                                    // return objList;
                                }
                                catch (Exception ex)
                                {
                                    //File.AppendAllText(System.Web.HttpContext.Current.Server..MapPath("~/ErrorLogs/SubmitRecordsError_" + InputParam.LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError(ProcessTCR.cmdProcCall) : " + ex.Message.ToString() + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                                }
                            }
                        }
                        else if (InputParam.PaymentMode.ToUpper() == Convert.ToString("QR Code").ToUpper())
                        {
                            //Check QR Code Status     

                            string url = ConfigurationManager.AppSettings["CREATEPAYMENTURL"].ToString();
                            string amount = Convert.ToString(InputParam.TCRAMOUNT);
                            amount = amount.Replace(",", "");
                            string MODEL = dtTCR.Rows[0]["MODEL"].ToString();
                            MODEL = MODEL.Replace(".", "_");
                            string PRODUCT = Convert.ToString(dtTCR.Rows[0]["PRODUCT_CODE"].ToString());
                            PRODUCT = PRODUCT.Replace(".", "-");
                            string tcrno = Convert.ToString(dtTCR.Rows[0]["TCRNO"].ToString());
                            tcrno = tcrno.Replace("/", "-");
                            string Result = CommonMethod.CallApihdfcqrcode(amount, InputParam.GROUPID, tcrno, PRODUCT, MODEL, userBranchName, InputParam.GROUPID);
                            Generate_Invoice output = new Generate_Invoice();
                            try
                            {

                                OracleCommand urlcommandn = new OracleCommand();
                                urlcommandn.Parameters.AddWithValue("IN_GROUPID", OracleType.VarChar).Value = InputParam.GROUPID;
                                urlcommandn.Parameters.AddWithValue("p_amount", OracleType.VarChar).Value = amount;
                                urlcommandn.Parameters.AddWithValue("p_request_DATE", OracleType.DateTime).Value = DateTime.Now;
                                urlcommandn.Parameters.AddWithValue("p_userid", OracleType.VarChar).Value = InputParam.LoginId.ToUpper();
                                urlcommandn.Parameters.AddWithValue("P_TYPE", OracleType.VarChar).Value = "TCR";
                                urlcommandn.Parameters.AddWithValue("p_pine_paymentmode", OracleType.VarChar).Value = "1,3,12";
                                urlcommandn.Parameters.AddWithValue("P_bankresponse", OracleType.VarChar).Value = Result;
                                urlcommandn.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                                urlcommandn.CommandText = "LGCA_HDFC_REQ_PAY_PROC";
                                urlcommandn.CommandType = CommandType.StoredProcedure;
                                DataTable dtUrlReponses = new DataTable();
                                dtUrlReponses = DataClass.GetDataTable(urlcommandn, ConnectionString);
                                //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateDiscount" + InputParam.LoginId + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\nData:-------tcr_partdetail_proc Result:--------\n" + dtTCR.Rows[0]["errorcode"].ToString());
                                StatusReturnProc objResponse = new StatusReturnProc();
                                objResponse.ERRORCODE = "1";
                                objResponse.ERRORMESSAGE = Result;
                                objList.Add(objResponse);
                                return objList;
                            }
                            catch (Exception ex)
                            {

                            }
                        }
                    }
                    else
                    {
                        StatusReturnProc objResponse = new StatusReturnProc();
                        objResponse.ERRORCODE = dtPart.Rows[0]["ERRORCODE"].ToString();
                        objResponse.ERRORMESSAGE = dtPart.Rows[0]["ERRORMESSAGE"].ToString();
                        objList.Add(objResponse);
                    }
                    if (dtPart.Rows[0]["errorcode"].ToString() == "1")
                    {
                        if (InputParam.PaymentMode.ToUpper() != "DIGITAL" && InputParam.IsApproved.ToUpper() == "FS")
                        {
                            try
                            {
                                OracleConnection connection = null;
                                connection = DataClass.CreateConnection(ConnectionString);
                                OracleCommand cmdProcCall = new OracleCommand();
                                cmdProcCall.Connection = connection;
                                cmdProcCall.CommandType = CommandType.StoredProcedure;
                                cmdProcCall.CommandText = "MANUAL_LG_TCR_SMS_PROC('" + InputParam.GROUPID + "')";
                                //cmdProcCall.Parameters.AddWithValue("GroupID", OracleType.VarChar).Value = GroupID;
                                cmdProcCall.ExecuteNonQuery();
                                connection.Close();
                            }
                            catch (Exception ex)
                            {
                                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/Logs/UpdateManDiscountSMS_" + InputParam.LoginId + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nError : " + ex.Message.ToString());
                            }
                        }
                    }
                }
                else
                {
                    StatusReturnProc objResponse = new StatusReturnProc();
                    objResponse.ERRORCODE = dtTCR.Rows[0]["ERRORCODE"].ToString();
                    objResponse.ERRORMESSAGE = dtTCR.Rows[0]["ERRORMESSAGE"].ToString();
                    objList.Add(objResponse);
                }
                return objList;
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateManDiscount" + InputParam.LoginId + "_" + FormatDate(DateTime.Now) + ".txt"), "\nData:-------UpdateAMC--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                return null;
            }
        }
        public List<object> GetMnuListLGCM(string LoginId)
        {
            List<object> objList = new List<object>();
            try
            {
                OracleCommand command = new OracleCommand();
                command.Parameters.AddWithValue(":LOGINID", OracleType.VarChar).Value = LoginId.ToUpper();
                //command.CommandText = "SELECT CAST(tcr.ID AS varchar2(30))ID,tcr.GROUPID,tcr.LOGINID,NVL(tcr.TCRNO,'')TCRNO,NVL(tcr.CUSTOMERNAME,'')CUSTOMERNAME,usr.FIRST_NAME||' '||usr.LAST_NAME as ENGINEERNAME,tcr.DISC_REMARKS FROM LG_TCR tcr LEFT JOIN CSNET_MOBILE_USER_MASTER_V usr ON usr.employee_no=tcr.LOGINID WHERE tcr.LOGINID IN(select t.EMPLOYEE_NO from csnet_mobile_user_master_v t, csnet_mobile_user_master_v t1 where t1.employee_no = :LOGINID and t.GSFS_CODE = t1.GSFS_CODE and t.role = 'E') and tcr.ISAPPROVED='P' order by tcr.recordcreationtime";
                command.CommandText = "SELECT CAST(tcr.ID AS varchar2(30))ID,tcr.GROUPID,tcr.LOGINID,NVL(tcr.manual_no,'')MANUALNO,NVL(tcr.CUSTOMERNAME,'')CUSTOMERNAME,usr.FIRST_NAME||' '||usr.LAST_NAME as ENGINEERNAME,tcr.DISC_REMARKS FROM lg_manual_billing tcr LEFT JOIN CSNET_MOBILE_USER_MASTER_V usr ON usr.employee_no=tcr.LOGINID WHERE tcr.APPROVALID =:LOGINID and tcr.ISAPPROVED='P' order by tcr.recordcreationtime";
                command.CommandType = CommandType.Text;
                DataTable table = DataClass.GetDataTable(command, ConnectionString);

                if (table != null && table.Rows.Count > 0)
                {
                    List<LGMNUByLGCM> lstLGMNUByLGCM = ConvertTo<LGMNUByLGCM>(table);
                    objList.Add(lstLGMNUByLGCM);

                }
                return objList;
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/GetACSListLGCM" + LoginId + "_" + FormatDate(DateTime.Now) + ".txt"), "\nData:-------LG_TCR_LIST_LGCM--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                return objList;
            }
        }
        public List<object> GetMNUListFilterLGCM(UserMNUilterModel InputParam)
        {
            //List<object> objList = new List<object>();
            DataTable dt = new DataTable();
            List<object> objList = new List<object>();
            try
            {
                // File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/CheckHDFCPayStatusbefore" + InputParam.LOGINID + "_" + FormatDate(CurrentDate) + ".txt"), "\r\nCheckHDFCPayStatus : " + JsonConvert.SerializeObject(InputParam));
                OracleCommand cmd = new OracleCommand();
                cmd.Parameters.AddWithValue("IN_LOGINID", OracleType.VarChar).Value = InputParam.LoginId;
                cmd.Parameters.AddWithValue("IN_datetype", OracleType.VarChar).Value = InputParam.datetype;
                cmd.Parameters.AddWithValue("IN_fromdate", OracleType.VarChar).Value = InputParam.fromdate;
                cmd.Parameters.AddWithValue("IN_todate", OracleType.VarChar).Value = InputParam.todate;
                cmd.Parameters.AddWithValue("IN_branchcode", OracleType.VarChar).Value = InputParam.branchcode;
                cmd.Parameters.AddWithValue("in_lgccode", OracleType.VarChar).Value = InputParam.lgccode;
                cmd.Parameters.AddWithValue("in_MNUno", OracleType.VarChar).Value = InputParam.MNUno;
                cmd.Parameters.AddWithValue("in_type", OracleType.VarChar).Value = InputParam.Type;
                cmd.Parameters.AddWithValue("in_employeeid", OracleType.VarChar).Value = InputParam.employee_id;
                cmd.Parameters.AddWithValue("in_dis_reason_id", OracleType.VarChar).Value = InputParam.dis_reason_id;
                cmd.Parameters.Add("in_output", OracleType.Cursor).Direction = ParameterDirection.Output;
                cmd.CommandText = "Get_filtermnu";
                cmd.CommandType = CommandType.StoredProcedure;
                dt = DataClass.GetDataTable(cmd, ConnectionString);
                if (dt != null && dt.Rows.Count > 0)
                {
                    List<LGMNUByLGCMModel> lstLGMNUByLGCM = ConvertTo<LGMNUByLGCMModel>(dt);
                    objList.Add(lstLGMNUByLGCM);

                }

                return objList;
            }

            catch (Exception ex)
            {
                //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/CheckHDFCPayStatus" + InputParam.LOGINID + "_" + FormatDate(DateTime.Now) + ".txt"), "\nError:--\n" + ex.Message + "\n" + ex.TargetSite + "\n" + ex.Source);
                return null;
            }
        }
        public List<object> GetLGCMMNUDetail(TCRInputParam InputParam)
        {
            List<object> objList = new List<object>();
            try
            {
                OracleCommand command = new OracleCommand();

                //command.Parameters.AddWithValue(":LOGINID", OracleType.VarChar).Value = InputParam.LoginId.ToUpper();
                command.Parameters.AddWithValue(":manual_no", OracleType.VarChar).Value = InputParam.TcrNo;
                command.CommandText = "SELECT CAST(tcr.ID AS varchar2(30))ID,tcr.GROUPID,tcr.LOGINID,tcr.JOBNO,usr.FIRST_NAME||' '||usr.LAST_NAME as ENGINEERNAME,NVL(tcr.PRODUCT,'')PRODUCT,NVL(tcr.MODEL,'')MODEL,NVL(tcr.manual_no,'')MNUNO"
                    + ",CAST(NVL(tcr.TOTAL,0) as varchar2(30))TCRAMOUNT,NVL(tcr.TOTAL_AMOUNT_WITHOUT_DISCOUNT,'')TOTAL_AMOUNT_WITHOUT_DISCOUNT"
                    + ",CAST(tcr.DISC_REASON_ID AS varchar2(30))DISC_REASON_ID"
                    + ",discr.DISCOUNT_REASON,tcr.DISC_REMARKS,"
                + "CAST(tcr.PART_TAX_PERC AS varchar2(30))PART_TAX_PERC"
                + ",CAST(tcr.SERVICECHARGES AS varchar2(30))SERVICECHARGES"
                + ",CAST(tcr.TRANSPORTATIONCHARGES AS varchar2(30))TRANSPORTATIONCHARGES"
                + ",CAST(tcr.OTHERS_CHARGES AS varchar2(30))OTHERS_CHARGES"
                + ",CAST(tcr.GASCHARGES AS varchar2(30))GASCHARGES"
                + ",CAST(tcr.TOTAL_DISC_AMT AS varchar2(30))TOTAL_DISC_AMT"
                + ",(select t.DISCOUNT_PERCENTAGE from csnet_mobile_discount_mst_v t where t.ID=tcr.PART_DISC_ID)PART_DISC"
                + ",(select t.DISCOUNT_PERCENTAGE from csnet_mobile_discount_mst_v t where t.ID=tcr.SERVICE_DISC_ID)SERVICE_DISC"
                + ",(select t.DISCOUNT_PERCENTAGE from csnet_mobile_discount_mst_v t where t.ID=tcr.GAS_DISC_ID)GAS_DISC"
                + ",(select t.DISCOUNT_PERCENTAGE from csnet_mobile_discount_mst_v t where t.ID=tcr.OTHERS_DISC_ID)OTHERS_DISC"
                + ",(select t.DISCOUNT_PERCENTAGE from csnet_mobile_discount_mst_v t where t.ID=tcr.TRANSPORTATION_DISC_ID)TRANSPORTATION_DISC"
                + ",usr.LGC_NAME "
                + "FROM lg_manual_billing tcr LEFT JOIN CSNET_MOBILE_USER_MASTER_V usr ON usr.employee_no=tcr.LOGINID INNER JOIN csnet_mobile_reason_mst_v discr ON discr.ID=tcr.DISC_REASON_ID WHERE tcr.manual_no=:manual_no";
                command.CommandType = CommandType.Text;

                DataTable table = DataClass.GetDataTable(command, ConnectionString);
                if (table != null && table.Rows.Count > 0)
                {
                    List<LGACSByLGCMDetail> lstLGACSByLGCMDetail = ConvertTo<LGACSByLGCMDetail>(table);

                    objList.Add(lstLGACSByLGCMDetail);
                }
                return objList;
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/GetLGCMMNUDetail" + InputParam.GroupId + "_" + FormatDate(DateTime.Now) + ".txt"), "\nData:-------LG_TCR_LIST_LGCM_DETAIL--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                return objList;
            }
        }
        Int64 MnuDisId = 0;
        Int64 GetLastMnuiD()
        {

            OracleCommand cmd = new OracleCommand();
            DataTable dt = new DataTable();
            cmd.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
            cmd.CommandText = "GET_MNUDISC_NO";
            cmd.CommandType = CommandType.StoredProcedure;
            var datatable = DataClass.GetDataTable(cmd, ConnectionString);

            dt = DataClass.GetDataTable(cmd, ConnectionString);
            if (dt != null && dt.Rows.Count > 0)
            {
                MnuDisId = Convert.ToInt32(dt.Rows[0]["acsid"]);
                //cmdProcCall.Parameters.AddWithValue("GroupID", OracleType.VarChar).Value = GroupID;               
            }
            return MnuDisId;
        }
        public int SubmitMNUApproval(LGTCRApproval InputParam)
        {
            int Status = 0;
            try
            {
                GetLastMnuiD();
                OracleCommand command = new OracleCommand();
                command.Parameters.AddWithValue(":MnuDisId", OracleType.Int32).Value = MnuDisId;
                command.Parameters.AddWithValue(":GROUPID", OracleType.VarChar).Value = InputParam.GroupId;
                command.Parameters.AddWithValue(":DIFFER_REASON_ID", OracleType.VarChar).Value = InputParam.Differ_Reason_Id;
                command.Parameters.AddWithValue(":REMARKS", OracleType.VarChar).Value = InputParam.Remarks;
                command.Parameters.AddWithValue(":STATUS", OracleType.VarChar).Value = InputParam.Status.ToUpper();
                command.Parameters.AddWithValue(":CREATED_BY", OracleType.VarChar).Value = InputParam.LoginId.ToUpper();
                command.CommandText = "Insert into LG_MNU_DISC_APPROVED (ID,GROUPID,DIFFER_REASON_ID,REMARKS,STATUS,CREATED_BY) values (:MnuDisId,:GROUPID,:DIFFER_REASON_ID,:REMARKS,:STATUS,:CREATED_BY)";
                command.Connection = DataClass.CreateConnection(ConnectionString);
                int result = command.ExecuteNonQuery();
                if (result == 1)
                {
                    OracleCommand cmd = new OracleCommand();
                    cmd.Parameters.AddWithValue(":GROUPID", OracleType.VarChar).Value = InputParam.GroupId;
                    cmd.Parameters.AddWithValue(":STATUS", OracleType.VarChar).Value = InputParam.Status.ToUpper();
                    cmd.CommandText = "UPDATE LG_MANUAL_BILLING SET ISAPPROVED=:STATUS WHERE GROUPID=:GROUPID";
                    cmd.Connection = DataClass.CreateConnection(ConnectionString);
                    Status = cmd.ExecuteNonQuery();
                }
                return Status;
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/SubmitMnuApproval" + InputParam.LoginId + "_" + FormatDate(DateTime.Now) + ".txt"), "\nData:-------SubmitMnuApproval--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                return 0;
            }
        }
        #endregion
        public List<StatusReturnProc> SaveUserGPS(UserGPSModel InputParam)
        {
            List<StatusReturnProc> objList = new List<StatusReturnProc>();
            DataTable dtTCR = new DataTable();
            DataTable dtPart = new DataTable();
            try
            {
                OracleCommand command = new OracleCommand();
                command.Parameters.AddWithValue("P_UserId", OracleType.VarChar).Value = InputParam.LoginId;
                command.Parameters.AddWithValue("P_Remarks", OracleType.VarChar).Value = "Ok";
                command.Parameters.AddWithValue("P_PERMISSION_1", OracleType.VarChar).Value = InputParam.permission_1;
                command.Parameters.AddWithValue("P_PERMISSION_2", OracleType.VarChar).Value = InputParam.permission_2;
                command.Parameters.AddWithValue("P_TIMESTAMP", OracleType.VarChar).Value = InputParam.Timestamp;
                command.Parameters.Add("DETAIL_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                command.CommandText = "User_GPS_Location_Proc";
                command.CommandType = CommandType.StoredProcedure;
                dtTCR = DataClass.GetDataTable(command, ConnectionString);

                StatusReturnProc objResponse = new StatusReturnProc();
                objResponse.ERRORCODE = dtTCR.Rows[0]["ERRORCODE"].ToString();
                objResponse.ERRORMESSAGE = dtTCR.Rows[0]["ERRORMESSAGE"].ToString();
                objList.Add(objResponse);


                return objList;
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateManDiscount" + InputParam.LoginId + "_" + FormatDate(DateTime.Now) + ".txt"), "\nData:-------UpdateAMC--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                return null;
            }
        }
    }
    }