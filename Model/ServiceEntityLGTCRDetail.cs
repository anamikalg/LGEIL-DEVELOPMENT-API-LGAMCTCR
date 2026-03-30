using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LGAMCTCR.Model
{
    public class ServiceEntityLGTCRDetail
    {
    }


    #region TCR Detail

    public class ServiceEntityResult
    {
        public int ReturnStatus { get; set; }
        public string ReturnMessage { get; set; }
    }

    public class UserLogin
    {
        public string LoginId { get; set; }
        public string Password { get; set; }
        public string CHAIR { get; set; }

    }

    public class LGTCRDetail
    {
        public string ID { get; set; }
        public string GROUPID { get; set; }
        public string LOGINID { get; set; }
        public string TCRNO { get; set; }
        public string CUSTOMERNAME { get; set; }
        public string ADDRESS { get; set; }
        public string PINCODE { get; set; }
        public string PHONERESI { get; set; }
        public string MOBILENUMBER { get; set; }
        public string EMAILID { get; set; }
        public string JOBNO { get; set; }
        public string SERIALNUMBER { get; set; }
        public string PRODUCT { get; set; }
        public string MODEL { get; set; }
        public string IMEIRSN { get; set; }
        public string VATCST { get; set; }
        public string TRANSPORTATIONCHARGES { get; set; }
        public string SERVICECHARGES { get; set; }
        public string BSTAXPLUSCESS { get; set; }
        public string TOTAL { get; set; }
        public string PAYMENTMODE { get; set; }
        public string BANKNAME { get; set; }
        public string CHEQUENO { get; set; }
        public string CARDNO { get; set; }
        public string TRANSACTIONNO { get; set; }
        public string GSTIN_NO { get; set; }
        public string DISCOUNTID { get; set; }
        public string APPROVALID { get; set; }
        public string ISAPPROVED { get; set; }
        public string DISC_REASON_ID { get; set; }
        public string DISC_REMARKS { get; set; }
        public string TOTAL_AMOUNT_WITHOUT_DISCOUNT { get; set; }
        public string CESS { get; set; }
        public string GASCHARGES { get; set; }
        public string TRANSPORT_CHARGE_CESS { get; set; }
        public string SERVICE_CHARGE_CESS { get; set; }
        public string GASCHARGE_CESS { get; set; }
        public string OTHERS_CHARGE_CESS { get; set; }

        //New 10 desc 2019 CR

        public string PART_CHARGE { get; set; }
        public string PART_TAX_PERC { get; set; }
        public string PART_DISC_ID { get; set; }
        public string SERVICE_TAX_PERC { get; set; }
        public string SERVICE_DISC_ID { get; set; }
        public string GAS_TAX_PERC { get; set; }
        public string GAS_DISC_ID { get; set; }
        public string OTHERS_CHARGES { get; set; }
        public string OTHERS_DISC_ID { get; set; }
        public string TOTAL_DISC_AMT { get; set; }
        public string TRANSPORTATION_TAX_PERC { get; set; }
        public string TRANSPORTATION_DISC_ID { get; set; }
        public string SERVICETYPEID { get; set; }
        public string APPROVALNAME { get; set; }
        public string MISSINGSERIALNUMBER { get; set; }
    }

    public class LGTCRPartPunch
    {
        public string GROUPID { get; set; }
        public string PARTCODE { get; set; }
        public string DESCRIPTION { get; set; }
        public string QTY { get; set; }
        public string UNITPRICE { get; set; }
        public string AMOUNT { get; set; }
        public string TAXRATE { get; set; }
        public string TAXAMOUNT { get; set; }
        public string TOTALAMOUNT { get; set; }
        public string CESSAMOUNT { get; set; }
    }


    public class LGTCRByUser
    {
        public string ID { get; set; }
        public string TCRNO { get; set; }
        public string GROUPID { get; set; }
        public string CUSTOMERNAME { get; set; }
        public string ISAPPROVED { get; set; }
        public string COUNT { get; set; }
        public string REMARKS { get; set; }
        public string PAYMENT_STATUS { get; set; }
        public string PAYMENT_STATUS_CODE { get; set; }
        public string LG_REF_NO { get; set; }
        public string APPROVALNAME { get; set; }
    }

    public class LGAMCByUser
    {
        public string ID { get; set; }
        public string HLPNO { get; set; }
        public string GROUPID { get; set; }
        public string CUSTOMERNAME { get; set; }
        public string PAYMENT_STATUS { get; set; }
        public string PAYMENT_STATUS_CODE { get; set; }
        public string AMOUNT { get; set; }
        public string PINE_PAYMENT_MODE { get; set; }
        public string PAYMENTMODE { get; set; }
        public string LG_REF_NO { get; set; }
    }

    public class LGAMCByGroupId
    {
        public string ID { get; set; }
        public string CUSTOMERNAME { get; set; }
        public string ADDRESS { get; set; }
        public string PINCODE { get; set; }
        public string PHONERESI { get; set; }
        public string MOBILENUMBER { get; set; }
        public string EMAILID { get; set; }
        public string AMOUNT { get; set; }
        public string PAYMENTMODE { get; set; }
        public string BANKNAME { get; set; }
        public string CHEQUENO { get; set; }
        public string CARDNO { get; set; }
        public string CUSTOMERSIGNATURE { get; set; }
        public string GROUPID { get; set; }
        public string TRANSACTIONNO { get; set; }
        public string HLPNO { get; set; }
        public string PRODUCT { get; set; }
        public string MODEL { get; set; }
        public string SERIALNUMBER { get; set; }
        public string DATEOFPURCHASE { get; set; }
        public string HLPPLANCODE { get; set; }
        public string AMCSTARTDATE { get; set; }
        public string AMCENDDATE { get; set; }
        public string AMCPRICE { get; set; }
        public string TAXRATE { get; set; }
        public string TAXPRICE { get; set; }
        public string SUBTOTAL { get; set; }
        public string DISCOUNTRATE { get; set; }
        public string DISCOUNTPRICE { get; set; }
        public string TOTAL { get; set; }
        public string SURCHARGERATE { get; set; }
        public string SURCHARGEPRICE { get; set; }
        public string OPTIONS { get; set; }
        public string CESS { get; set; }
        public string CESSAMOUNT { get; set; }
        public string GSTTIN { get; set; }
    }


    public class LGTCRDiscUpdateParam
    {
        public string Id { get; set; }
        public string DiscountId { get; set; }
        public string Approval_Id { get; set; }
        public string Disc_Reason_Id { get; set; }
        public string Disc_Remarks { get; set; }
        public string LoginId { get; set; }
        public string Password { get; set; }
        public string IsApproved { get; set; }
        public string PaymentMode { get; set; }
        public string BankName { get; set; }
        public string ChequeNo { get; set; }
        public string CardNo { get; set; }
        public string TransactionNo { get; set; }
        public string GSTIN_NO { get; set; }
        public string CustomerSignature { get; set; }
        public string total_amount_without_discount { get; set; }
        public string TCRAMOUNT { get; set; }
        public string GROUPID { get; set; }
        public string PINE_PAYMENT_MODE { get; set; }
        public string LG_REF_NO { get; set; }
        //new param CR 10 Dec 2019
        public string PART_CHARGE { get; set; }
        public string PART_TAX_PERC { get; set; }
        public string PART_DISC_ID { get; set; }
        public string SERVICE_CHARGES { get; set; }
        public string SERVICE_TAX_PERC { get; set; }
        public string SERVICE_DISC_ID { get; set; }
        public string GAS_CHARGES { get; set; }
        public string GAS_TAX_PERC { get; set; }
        public string GAS_DISC_ID { get; set; }
        public string OTHERS_CHARGES { get; set; }
        public string OTHERS_DISC_ID { get; set; }
        public string TOTAL_DISC_AMT { get; set; }
        public string TRANSPORTATION_CHARGES { get; set; }
        public string TRANSPORTATION_TAX_PERC { get; set; }
        public string TRANSPORTATION_DISC_ID { get; set; }
        public string TRANSPORT_CHARGE_CESS { get; set; }
        public string SERVICE_CHARGE_CESS { get; set; }
        public string GASCHARGE_CESS { get; set; }
        public string OTHERS_CHARGE_CESS { get; set; }
        public string IS_DELIVERY { get; set; }
        public string DELIVERY_CHARGE { get; set; }
        public string DELIVERY_TAX { get; set; }
        public List<PartCodeDetail> ListOfPartCode { get; set; }
        public string CHAIR { get; set; }
        public LGTCRDiscUpdateParam()
        {
            ListOfPartCode = new List<PartCodeDetail>();
        }
    }

    public class PartCodeDetail
    {
        public string PARTCODE { get; set; }
        public string TAXAMOUNT { get; set; }
        public string TOTALAMOUNT { get; set; }
        public string CESSAMOUNT { get; set; }
        public string AMOUNT { get; set; }
    }

    public class LGAMCUpdateParam
    {
        public string Id { get; set; }
        public string LoginId { get; set; }
        public string Password { get; set; }
        public string PaymentMode { get; set; }
        public string BankName { get; set; }
        public string ChequeNo { get; set; }
        public string CardNo { get; set; }
        public string TransactionNo { get; set; }
        public string CustomerSignature { get; set; }
        public string TCRAMOUNT { get; set; }
        public string GROUPID { get; set; }
        public string PINE_PAYMENT_MODE { get; set; }
        public string LG_REF_NO { get; set; }
        public string CHAIR { get; set; }
    }

    public class TCRInputParam
    {
        public string TcrNo { get; set; }
        public string GroupId { get; set; }
        public string LoginId { get; set; }
        public string Password { get; set; }
        public string CHAIR { get; set; }
    }

    public class ChargeInputParam
    {
        public string ModelCode { get; set; }
        public string LoginId { get; set; }
        public string Password { get; set; }
        public string CHAIR { get; set; }
    }

    public class TCRChargeDetail
    {
        public string MODEL_CODE { get; set; }
        public string ACCESSORY_AMT { get; set; }
        public string INSPECTION_AMT { get; set; }
        public string LABOR_AMOUNT_CI { get; set; }
        public string LABOR_AMOUNT_IH { get; set; }
        public string GAS_AMOUNT_CI { get; set; }
        public string GAS_AMOUNT_IH { get; set; }
        public string TPT_AMOUNT_CI { get; set; }
        public string TPT_AMOUNT_IH { get; set; }
        public string OTHER_AMOUNT_CI_IH { get; set; }
        public string JET_PUMP_AMT { get; set; }
        public string AI_SERVICE_MIN { get; set; }
        public string AI_SERVICE_MAX { get; set; }
        public string AI_OTHER_MIN { get; set; }
        public string AI_OTHER_MAX { get; set; }
    }

    public class PincodeValidation
    {
        public string LoginId { get; set; }
        public string Password { get; set; }
        public string CustomerPincode { get; set; }
        public string rnp { get; set; }
        public string CHAIR { get; set; }
        //public string estimate { get; set; }

    }
    public class DiscountValidationModel
    {
        public string LoginId { get; set; }
        public string Password { get; set; }
        public string Serialnumber { get; set; }
        public string Model { get; set; }
        public string CHAIR { get; set; }

    }
    #endregion

    #region TCR Approval

    public class LGTCRByLGCM
    {
        public string ID { get; set; }
        public string TCRNO { get; set; }
        public string GROUPID { get; set; }
        public string LOGINID { get; set; }
        public string CUSTOMERNAME { get; set; }
        public string ENGINEERNAME { get; set; }
        public string DISC_REMARKS { get; set; }
    }
    public class LGTCRByLGCMModel
    {
        public string ID { get; set; }
        public string TCRNO { get; set; }
        public string GROUPID { get; set; }
        public string LOGINID { get; set; }
        public string CUSTOMERNAME { get; set; }
        public string ENGINEERNAME { get; set; }
        public string DISC_REMARKS { get; set; }
        public string LGC_NAME { get; set; }
        public string DISCOUNT_REASON { get; set; }
       
    }



    public class LGTCRByLGCMDetail
    {
        public string ID { get; set; }
        public string TCRNO { get; set; }
        public string GROUPID { get; set; }
        public string JOBNO { get; set; }
        public string ENGINEERNAME { get; set; }
        public string PRODUCT { get; set; }
        public string MODEL { get; set; }
        public string TCRAMOUNT { get; set; }
        public string TOTAL_AMOUNT_WITHOUT_DISCOUNT { get; set; }
        public string DISCOUNTID { get; set; }
        public string DISCOUNT_PERCENTAGE { get; set; }
        public string DISC_REASON_ID { get; set; }
        public string DISCOUNT_REASON { get; set; }
        public string DISC_REMARKS { get; set; }
        public string LOGINID { get; set; }
        //New 
        public string PART_TAX_PERC { get; set; }
        public string SERVICECHARGES { get; set; }
        public string GASCHARGES { get; set; }
        public string OTHERS_CHARGES { get; set; }
        public string TOTAL_DISC_AMT { get; set; }
        public string TRANSPORTATIONCHARGES { get; set; }
        public string LGC_NAME { get; set; }
        public string PART_DISC { get; set; }
        public string SERVICE_DISC { get; set; }
        public string GAS_DISC { get; set; }
        public string OTHERS_DISC { get; set; }
        public string TRANSPORTATION_DISC { get; set; }
    }

    public class LGTCRByLGCMDetailList
    {
        public List<LGTCRByLGCMDetail> ListOfTCRLGCMDetail { get; set; }

        public LGTCRByLGCMDetailList()
        {
            ListOfTCRLGCMDetail = new List<LGTCRByLGCMDetail>();
        }
    }

    public class LGTCRApproval
    {
        public string GroupId { get; set; }
        public string Differ_Reason_Id { get; set; }
        public string Remarks { get; set; }
        public string Status { get; set; }
        public string LoginId { get; set; }
        public string Password { get; set; }
        public string CHAIR { get; set; }
    }

    public class LGTCM
    {
        public string APPROVALMANAGERID { get; set; }
        public string APPROVALMANAGER { get; set; }
    }

    public class HLPNum
    {
        public string HlpNumber { get; set; }
    }

    public class HLPNumList
    {
        public List<HLPNum> ListOfHlpNum { get; set; }

        public HLPNumList()
        {
            ListOfHlpNum = new List<HLPNum>();
        }
    }

    public class HLPparam
    {
        public int SeqNo { get; set; }
        public string LoginId { get; set; }
        public string Password { get; set; }
        public string CHAIR { get; set; }
    }

    #endregion

    #region Exchange/Buyback

    public class ExchangeBuyback
    {
        public string CustomerName { get; set; }
        public string Address { get; set; }
        public string State { get; set; }
        public string City { get; set; }
        public string Region { get; set; }
        public string Pincode { get; set; }
        public string Phone { get; set; }
        public string MobileNo { get; set; }
        public string EmailId { get; set; }
        public string PostalCode { get; set; }
        //public int ProductId { get; set; }
        public string BrandName { get; set; }
        public string Remarks { get; set; }
        public string LoginId { get; set; }
        public string Password { get; set; }
        public string IsExchangeBuyback { get; set; }
        //public int ExchangeProductId { get; set; }
        public string PRODUCT { get; set; }
        public string CATEGORY { get; set; }
        public string SUBCATEGORY { get; set; }
        public string EXCHPRODUCT { get; set; }
        public string EXCHCATEGORY { get; set; }
        public string EXCHSUBCATEGORY { get; set; }
        public string CHAIR { get; set; }
    }

    /// <summary>
    /// For product list
    /// </summary>
    public class Products
    {
        public string PRODUCT { get; set; }
    }

    public class ProductList
    {
        public List<Products> ListOfProduct { get; set; }

        public ProductList()
        {
            ListOfProduct = new List<Products>();
        }
    }


    /// <summary>
    /// For Category
    /// </summary>
    public class Category
    {
        public string PRODUCT { get; set; }
        public string CATEGORY { get; set; }
    }

    public class CategoryList
    {
        public List<Category> ListOfCategory { get; set; }

        public CategoryList()
        {
            ListOfCategory = new List<Category>();
        }
    }

    /// <summary>
    /// For SubCategory
    /// </summary>
    public class SubCategory
    {
        public string PRODUCT { get; set; }
        public string CATEGORY { get; set; }
        public string SUB_CATEGORY { get; set; }
    }

    public class SubCategoryList
    {
        public List<SubCategory> ListOfSubCategory { get; set; }

        public SubCategoryList()
        {
            ListOfSubCategory = new List<SubCategory>();
        }
    }


    #endregion

    #region Payment Gateway

    public class PAYMENT_URL_RESPONSE
    {
        public int RESPONSE_CODE { get; set; }
        public string RESPONSE_MESSAGE { get; set; }
        public Int64 PAYMENT_LINK_ID { get; set; }
        public string PAYMENT_URL { get; set; }
    }

    public class SENDEMAILSMS_URL_REQUEST
    {
        public string LOGINID { get; set; }
        public string PASSWORD { get; set; }
        public string GROUPID { get; set; }
        public string TAG_TYPE { get; set; }
        public string Id { get; set; }
        public string TCRAMOUNT { get; set; }
        public string type { get; set; }
        public string PAYMENTMODE { get; set; }
        public string CHAIR { get; set; }

    }
    public class SENDEMAILQR_STATUS
    {
        public string LOGINID { get; set; }
        public string PASSWORD { get; set; }
        public string GROUPID { get; set; }
        public string CHAIR { get; set; }
    }
    public class RegenrateModel
    {
        public string LOGINID { get; set; }
        public string PASSWORD { get; set; }
        public string GROUPID { get; set; }
        public string MODEL { get; set; }
        public string PRODUCT_CODE { get; set; }
        public string TCRNO { get; set; }
        public string TCRAMOUNT { get; set; }
        public string checkstatus { get; set; }
        public string CHAIR { get; set; }

    }
    public class RegenrateAmcModel
    {
        public string LOGINID { get; set; }
        public string PASSWORD { get; set; }
        public string GROUPID { get; set; }
        public string HLPNO { get; set; }
        public string PRODUCT { get; set; }
        public string MODEL { get; set; }
        public string amount { get; set; }
        public string checkstatus { get; set; }
        public string CHAIR { get; set; }
    }
    public class UPDATE_PAYMENT_STATUS
    {
        public string LOGINID { get; set; }
        public string PASSWORD { get; set; }
        public string REFERENCE_NO { get; set; }
        //public string TAG_TYPE { get; set; }
        public int RESPONSE_CODE { get; set; }
        public string RESPONSE_MESSAGE { get; set; }
        public string AUTH_CODE { get; set; }
        public string RRN { get; set; }
        public int PAYMENT_MODE { get; set; }
        public Int64 PINE_PG_TRANSACTION_ID { get; set; }
        public string ACQUIRER_NAME { get; set; }
        public Int64 AMOUNT { get; set; }
        public Int64 MERCHANT_ID { get; set; }
        public string CHAIR { get; set; }

    }

    /// <summary>
    /// For Transaction list of AMC/TCR.
    /// </summary>
    public class AMCTCRTransaction
    {
        public string Id { get; set; }
        public string AMCTCRType { get; set; }
        public string PaymentTypeId { get; set; }
        public string PaymentType { get; set; }
        public string PaymentProcessId { get; set; }
        public string PaymentProcess { get; set; }
        public string PaymentModeId { get; set; }
        public string PaymentMode { get; set; }
        public string PaymentSubModeId { get; set; }
        public string PaymentSubMode { get; set; }
        public string EMIDurationId { get; set; }
        public string EMIDuration { get; set; }
        public string TransactionNumber { get; set; }
        public string LoginId { get; set; }
        public string Password { get; set; }
    }

    public class AMCTCRTransactionList
    {
        public List<AMCTCRTransaction> ListOfTransactionAMCTCR { get; set; }

        public AMCTCRTransactionList()
        {
            ListOfTransactionAMCTCR = new List<AMCTCRTransaction>();
        }
    }

    /// <summary>
    /// For insertion Transaction of AMC/TCR.
    /// </summary>
    public class TransactionAMCTCR
    {
        public int Id { get; set; }
        public string AMCTCRType { get; set; }
        public int PaymentTypeId { get; set; }
        public int PaymentProcessId { get; set; }
        public int PaymentModeId { get; set; }
        public int PaymentSubModeId { get; set; }
        public int EMIDurationId { get; set; }
        public string TransactionNumber { get; set; }
        public string LoginId { get; set; }
        public string Password { get; set; }
        public string CHAIR { get; set; }
    }

    public class TransactionAMCTCRList
    {
        public List<TransactionAMCTCR> TransactionAMCTCR { get; set; }

        public TransactionAMCTCRList()
        {
            TransactionAMCTCR = new List<TransactionAMCTCR>();
        }
    }

    public class TransctionListParam
    {
        public string AmcOrTcr { get; set; }
        public string LoginId { get; set; }
        public string Password { get; set; }
        public string CHAIR { get; set; }
    }

    public class StatusReturn
    {
        public string ErrorCode { get; set; }
        public string ErrorMessagge { get; set; }
    }

    public class StatusReturnProc
    {
        public string ERRORCODE { get; set; }
        public string ERRORMESSAGE { get; set; }
        public string orderstatus { get; set; }
        public string bankrefno { get; set; }
        public string success { get; set; }
        public string order_status { get; set; }
        public string order_bank_ref_no { get; set; }
        public string order_gross_amt { get; set; }
        public string datetime { get; set; }
    }
    public class OrResponde
    {
        public string success { get; set; }
        public string order_status { get; set; }
        public string order_bank_ref_no { get; set; }
        public string order_gross_amt { get; set; }
        public DateTime? ORDER_DATE_TIME { get; set; }


    }
    public class ServiceEntityResultModel
    {
        public int ReturnStatus { get; set; }
        public string ReturnMessage { get; set; }
        public string orderstatus { get; set; }
        public string bankrefno { get; set; }
        public string amount { get; set; }
        public string datetime { get; set; }

    }
    #endregion

    #region Capture user info param
    public class CaptureInfo
    {
        public string p_master_application { get; set; }
        public string p_application { get; set; }
        public string p_menu { get; set; }
        public string p_submenu { get; set; }
        public string p_infopage { get; set; }
        public string p_accessed_by { get; set; }
        public string p_client_ip { get; set; }
        public decimal p_created_by { get; set; }
        public string loginid { get; set; }
        public string password { get; set; }
        public string CHAIR { get; set; }

    }

    #endregion

    #region E Catalogue / E Brochure for Service Engineers
    public class ECatalogueSync
    {
        public IEnumerable<ProductsData> ListOfProducts { get; set; }
    }

    public class ProductsData
    {
        public string ProductId { get; set; }
        public string ProductName { get; set; }
        public Int64 ModelId { get; set; }
        public string Model { get; set; }
        public string ModelLink { get; set; }
    }


    public class ProductsCat
    {
        public string ProductId { get; set; }
        public string ProductName { get; set; }
        public List<Models> ListOfModel { get; set; }

        public ProductsCat()
        {
            ListOfModel = new List<Models>();
        }
    }

    public class Models
    {
        public Int64 ModelId { get; set; }
        public string Model { get; set; }
        public string ModelLink { get; set; }
    }

    public class ECatalogeuSubmitParam
    {
        public string LoginId { get; set; }
        public string Password { get; set; }
        public string CustomerName { get; set; }
        public string CustomerNumber { get; set; }
        public string CustomerEmail { get; set; }
        public int ProductId { get; set; }
        public int ModelId { get; set; }
        public string ModelLink { get; set; }
        public string CHAIR { get; set; }
    }

    public class ECatalogeuSubmitParamList
    {
        public List<ECatalogeuSubmitParam> ListOfParam { get; set; }

        public ECatalogeuSubmitParamList()
        {
            ListOfParam = new List<ECatalogeuSubmitParam>();
        }
    }

    #endregion

    #region HDFC PAYMENT GATWAY  INEGRATION
    public class Generate_Invoice
    {
        public string success { get; set; }
        public string data { get; set; }      
    }
    public class Generate_Invoice_Res
    {
        public string Generate_Invoice_Result { get; set; }
        public string tiny_url { get; set; }
        public string invoice_id { get; set; }
        public string qr_code { get; set; }
        public string invoice_status { get; set; }

    }
    #endregion

    public class UserTcrFilterModel
    {
        public string LoginId { get; set; }
        public string Password { get; set; }
        public string datetype { get; set; }
        public string fromdate  { get; set; }
        public string todate  { get; set; }
        public string branchcode { get; set; }
        public string lgccode { get; set; }
        public string tcrno { get; set; }
        public string employee_id { get; set; }
        public string Type { get; set; }
        public string dis_reason_id { get; set; }
        public string CHAIR { get; set; }

    }

    public class LGAccessoriesRecordByUser
    {
        public string ID { get; set; }
        public string ACSNO { get; set; }
        public string GROUPID { get; set; }
        public string CUSTOMERNAME { get; set; }
        public string ISAPPROVED { get; set; }
        public string COUNT { get; set; }
        public string REMARKS { get; set; }
        public string PAYMENT_STATUS { get; set; }
        public string PAYMENT_STATUS_CODE { get; set; }
        public string ACS_REF_NO { get; set; }
        public string APPROVALNAME { get; set; }
        public string IS_DELIVERY { get; set; }
        public string DELIVERY_CHARGES { get; set; }
        public string DELIVERY_TAX { get; set; } 
    }
    public class LGManualRecordByUser
    {
        public string ID { get; set; }
        public string MNUNO { get; set; }
        public string GROUPID { get; set; }
        public string CUSTOMERNAME { get; set; }
        public string ISAPPROVED { get; set; }
        public string COUNT { get; set; }
        public string REMARKS { get; set; }
        public string PAYMENT_STATUS { get; set; }
        public string PAYMENT_STATUS_CODE { get; set; }
        public string MNU_REF_NO { get; set; }
        public string APPROVALNAME { get; set; }
    }
    public class AccessoriesInputParam
    {
        public string AcsNo { get; set; }
        public string GroupId { get; set; }
        public string LoginId { get; set; }
        public string Password { get; set; }
        public string CHAIR { get; set; }
    }
    public class ManualInputParam
    {
        public string MnuNo { get; set; }
        public string GroupId { get; set; }
        public string LoginId { get; set; }
        public string Password { get; set; }
        public string CHAIR { get; set; }
    }
    public class LGAccessoriesDetail
    {
        public string ID { get; set; }
        public string GROUPID { get; set; }
        public string LOGINID { get; set; }
        public string ACSNO { get; set; }
        public string CUSTOMERNAME { get; set; }
        public string ADDRESS { get; set; }
        public string PINCODE { get; set; }
        public string PHONERESI { get; set; }
        public string MOBILENUMBER { get; set; }
        public string EMAILID { get; set; }
        public string JOBNO { get; set; }
        public string SERIALNUMBER { get; set; }
        public string PRODUCT { get; set; }
        public string MODEL { get; set; }
        public string IMEIRSN { get; set; }
        public string VATCST { get; set; }
        public string TRANSPORTATIONCHARGES { get; set; }
        public string SERVICECHARGES { get; set; }
        public string BSTAXPLUSCESS { get; set; }
        public string TOTAL { get; set; }
        public string PAYMENTMODE { get; set; }
        public string BANKNAME { get; set; }
        public string CHEQUENO { get; set; }
        public string CARDNO { get; set; }
        public string TRANSACTIONNO { get; set; }
        public string GSTIN_NO { get; set; }
        public string DISCOUNTID { get; set; }
        public string APPROVALID { get; set; }
        public string ISAPPROVED { get; set; }
        public string DISC_REASON_ID { get; set; }
        public string DISC_REMARKS { get; set; }
        public string TOTAL_AMOUNT_WITHOUT_DISCOUNT { get; set; }
        public string CESS { get; set; }
        public string GASCHARGES { get; set; }
        public string TRANSPORT_CHARGE_CESS { get; set; }
        public string SERVICE_CHARGE_CESS { get; set; }
        public string GASCHARGE_CESS { get; set; }
        public string OTHERS_CHARGE_CESS { get; set; }

        //New 10 desc 2019 CR

        public string PART_CHARGE { get; set; }
        public string PART_TAX_PERC { get; set; }
        public string PART_DISC_ID { get; set; }
        public string SERVICE_TAX_PERC { get; set; }
        public string SERVICE_DISC_ID { get; set; }
        public string GAS_TAX_PERC { get; set; }
        public string GAS_DISC_ID { get; set; }
        public string OTHERS_CHARGES { get; set; }
        public string OTHERS_DISC_ID { get; set; }
        public string TOTAL_DISC_AMT { get; set; }
        public string TRANSPORTATION_TAX_PERC { get; set; }
        public string TRANSPORTATION_DISC_ID { get; set; }
        public string SERVICETYPEID { get; set; }
        public string APPROVALNAME { get; set; }
        public string MISSINGSERIALNUMBER { get; set; }
        public string IS_DELIVERY { get; set; }
        public string DELIVERY_CHARGES { get; set; }
        public string DELIVERY_TAX { get; set; }
    }
    public class LGManualDetail
    {
        public string ID { get; set; }
        public string GROUPID { get; set; }
        public string LOGINID { get; set; }
        public string MANUAL_NO { get; set; }
        public string CUSTOMERNAME { get; set; }
        public string ADDRESS { get; set; }
        public string PINCODE { get; set; }
        public string PHONERESI { get; set; }
        public string MOBILENUMBER { get; set; }
        public string EMAILID { get; set; }
        public string JOBNO { get; set; }
        public string SERIALNUMBER { get; set; }
        public string PRODUCT { get; set; }
        public string MODEL { get; set; }
        public string IMEIRSN { get; set; }
        public string VATCST { get; set; }
        public string TRANSPORTATIONCHARGES { get; set; }
        public string SERVICECHARGES { get; set; }
        public string BSTAXPLUSCESS { get; set; }
        public string TOTAL { get; set; }
        public string PAYMENTMODE { get; set; }
        public string BANKNAME { get; set; }
        public string CHEQUENO { get; set; }
        public string CARDNO { get; set; }
        public string TRANSACTIONNO { get; set; }
        public string GSTIN_NO { get; set; }
        public string DISCOUNTID { get; set; }
        public string APPROVALID { get; set; }
        public string ISAPPROVED { get; set; }
        public string DISC_REASON_ID { get; set; }
        public string DISC_REMARKS { get; set; }
        public string TOTAL_AMOUNT_WITHOUT_DISCOUNT { get; set; }
        public string CESS { get; set; }
        public string GASCHARGES { get; set; }
        public string TRANSPORT_CHARGE_CESS { get; set; }
        public string SERVICE_CHARGE_CESS { get; set; }
        public string GASCHARGE_CESS { get; set; }
        public string OTHERS_CHARGE_CESS { get; set; }

        //New 10 desc 2019 CR

        public string PART_CHARGE { get; set; }
        public string PART_TAX_PERC { get; set; }
        public string PART_DISC_ID { get; set; }
        public string SERVICE_TAX_PERC { get; set; }
        public string SERVICE_DISC_ID { get; set; }
        public string GAS_TAX_PERC { get; set; }
        public string GAS_DISC_ID { get; set; }
        public string OTHERS_CHARGES { get; set; }
        public string OTHERS_DISC_ID { get; set; }
        public string TOTAL_DISC_AMT { get; set; }
        public string TRANSPORTATION_TAX_PERC { get; set; }
        public string TRANSPORTATION_DISC_ID { get; set; }
        public string SERVICETYPEID { get; set; }
        public string APPROVALNAME { get; set; }
        public string MISSINGSERIALNUMBER { get; set; }

    }
    public class LGACSByLGCM
    {
        public string ID { get; set; }
        public string ACSNO { get; set; }
        public string GROUPID { get; set; }
        public string LOGINID { get; set; }
        public string CUSTOMERNAME { get; set; }
        public string ENGINEERNAME { get; set; }
        public string DISC_REMARKS { get; set; }
    }
    public class LGMNUByLGCM
    {
        public string ID { get; set; }
        public string MANUALNO { get; set; }
        public string GROUPID { get; set; }
        public string LOGINID { get; set; }
        public string CUSTOMERNAME { get; set; }
        public string ENGINEERNAME { get; set; }
        public string DISC_REMARKS { get; set; }
    }
    public class LGACSByLGCMModel
    {
        public string ID { get; set; }
        public string ACSNO { get; set; }
        public string GROUPID { get; set; }
        public string LOGINID { get; set; }
        public string CUSTOMERNAME { get; set; }
        public string ENGINEERNAME { get; set; }
        public string DISC_REMARKS { get; set; }
        public string LGC_NAME { get; set; }
        public string DISCOUNT_REASON { get; set; }

    }
    public class LGMNUByLGCMModel
    {
        public string ID { get; set; }
        public string MANUALNO { get; set; }
        public string GROUPID { get; set; }
        public string LOGINID { get; set; }
        public string CUSTOMERNAME { get; set; }
        public string ENGINEERNAME { get; set; }
        public string DISC_REMARKS { get; set; }
        public string LGC_NAME { get; set; }
        public string DISCOUNT_REASON { get; set; }

    }
    public class UserMNUilterModel
    {
        public string LoginId { get; set; }
        public string Password { get; set; }
        public string datetype { get; set; }
        public string fromdate { get; set; }
        public string todate { get; set; }
        public string branchcode { get; set; }
        public string lgccode { get; set; }
        public string MNUno { get; set; }
        public string employee_id { get; set; }
        public string Type { get; set; }
        public string dis_reason_id { get; set; }
        public string CHAIR { get; set; }

    }
    public class UserACSFilterModel
    {
        public string LoginId { get; set; }
        public string Password { get; set; }
        public string datetype { get; set; }
        public string fromdate { get; set; }
        public string todate { get; set; }
        public string branchcode { get; set; }
        public string lgccode { get; set; }
        public string acsno { get; set; }
        public string employee_id { get; set; }
        public string Type { get; set; }
        public string dis_reason_id { get; set; }
        public string CHAIR { get; set; }


    }
    public class LGACSByLGCMDetail
    {
        public string ID { get; set; }
        public string ACSNO { get; set; }
        public string GROUPID { get; set; }
        public string JOBNO { get; set; }
        public string ENGINEERNAME { get; set; }
        public string PRODUCT { get; set; }
        public string MODEL { get; set; }
        public string TCRAMOUNT { get; set; }
        public string TOTAL_AMOUNT_WITHOUT_DISCOUNT { get; set; }
        public string DISCOUNTID { get; set; }
        public string DISCOUNT_PERCENTAGE { get; set; }
        public string DISC_REASON_ID { get; set; }
        public string DISCOUNT_REASON { get; set; }
        public string DISC_REMARKS { get; set; }
        public string LOGINID { get; set; }
        //New 
        public string PART_TAX_PERC { get; set; }
        public string SERVICECHARGES { get; set; }
        public string GASCHARGES { get; set; }
        public string OTHERS_CHARGES { get; set; }
        public string TOTAL_DISC_AMT { get; set; }
        public string TRANSPORTATIONCHARGES { get; set; }
        public string LGC_NAME { get; set; }
        public string PART_DISC { get; set; }
        public string SERVICE_DISC { get; set; }
        public string GAS_DISC { get; set; }
        public string OTHERS_DISC { get; set; }
        public string TRANSPORTATION_DISC { get; set; }
    }
    public class ACSInputParam
    {
        public string ACSNo { get; set; }
        public string GroupId { get; set; }
        public string LoginId { get; set; }
        public string Password { get; set; }
    }
    public class LGMNUByLGCMDetail
    {
        public string ID { get; set; }
        public string MNUNO { get; set; }
        public string GROUPID { get; set; }
        public string JOBNO { get; set; }
        public string ENGINEERNAME { get; set; }
        public string PRODUCT { get; set; }
        public string MODEL { get; set; }
        public string TCRAMOUNT { get; set; }
        public string TOTAL_AMOUNT_WITHOUT_DISCOUNT { get; set; }
        public string DISCOUNTID { get; set; }
        public string DISCOUNT_PERCENTAGE { get; set; }
        public string DISC_REASON_ID { get; set; }
        public string DISCOUNT_REASON { get; set; }
        public string DISC_REMARKS { get; set; }
        public string LOGINID { get; set; }
        //New 
        public string PART_TAX_PERC { get; set; }
        public string SERVICECHARGES { get; set; }
        public string GASCHARGES { get; set; }
        public string OTHERS_CHARGES { get; set; }
        public string TOTAL_DISC_AMT { get; set; }
        public string TRANSPORTATIONCHARGES { get; set; }
        public string LGC_NAME { get; set; }
        public string PART_DISC { get; set; }
        public string SERVICE_DISC { get; set; }
        public string GAS_DISC { get; set; }
        public string OTHERS_DISC { get; set; }
        public string TRANSPORTATION_DISC { get; set; }
    }
    public class UserGPSModel
    {
        public string LoginId { get; set; }
        public string Password { get; set; }
        public string Remarks { get; set; }
        public string permission_1 { get; set; }
        public string permission_2 { get; set; }
        public DateTime Timestamp { get; set; }
    }
    
}