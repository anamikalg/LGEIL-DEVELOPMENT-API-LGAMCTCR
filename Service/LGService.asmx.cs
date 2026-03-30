using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.IO;
using System.Configuration;
using LGAMCTCR.Model;
using LGAMCTCR.ServiceMethod;
using System.Web.Script.Services;
using Newtonsoft.Json;
using System.Net;
using System.Text;
using Newtonsoft.Json.Linq;
using System.Globalization;
using System.Data;

namespace LGAMCTCR.Service
{
    /// <summary>
    /// Summary description for LGService
    /// </summary>
    [WebService(Namespace = "LGService")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    [System.Web.Script.Services.ScriptService]
    public class LGService : System.Web.Services.WebService
    {
        #region TCR
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string GetTcrListByUserId(UserLogin Data)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            List<object> objList = new List<object>();
            try
            {
                Data.LoginId = CommonMethod.DcriptLoginid(Data.LoginId, Data.CHAIR);
                Data.Password = CommonMethod.DcriptLoginid(Data.Password, Data.CHAIR);
                if (objLGTCRDetail.ValidateLogin(Data.LoginId, Data.Password))
                {
                    objList = objLGTCRDetail.GetTcrListByUserId(Data.LoginId);
                    if (objList != null && objList.Count > 0)
                    {
                        objServiceEntityResult.ReturnStatus = 1;
                        objServiceEntityResult.ReturnMessage = "List of TCR";
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = 0;
                        objServiceEntityResult.ReturnMessage = "No Record Found.";
                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user.";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/TCRList" + Data.LoginId + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------TCR List--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Please try again.";
            }

            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            dataResult.Add("ListofTCR", objList);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }
        #region RNP
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string GetRNPIsExist(UserLogin Data)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            List<object> objList = new List<object>();
            try
            {
                Data.LoginId = CommonMethod.DcriptLoginid(Data.LoginId, Data.CHAIR);
                Data.Password = CommonMethod.DcriptLoginid(Data.Password, Data.CHAIR);
                // if (objLGTCRDetail.ValidateLogin(Data.LoginId, Data.Password))
                // {
                Int32 rnpno = objLGTCRDetail.GetRNPIsExist(Data.LoginId);
                    if (rnpno==1)
                    {
                        objServiceEntityResult.ReturnStatus = 1;
                        objServiceEntityResult.ReturnMessage = "List of TCR";
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = 0;
                        objServiceEntityResult.ReturnMessage = "No Record Found.";
                    }
               // }
               // else
               // {
               //     objServiceEntityResult.ReturnStatus = 0;
               //     objServiceEntityResult.ReturnMessage = "Invalid user.";
               // }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/TCRList" + Data.LoginId + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------TCR List--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Please try again.";
            }

            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);           
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }
        #endregion
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string GetAMCListByUserId(UserLogin Data)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            List<object> objList = new List<object>();
            try
            {
                Data.LoginId = CommonMethod.DcriptLoginid(Data.LoginId, Data.CHAIR);
                Data.Password = CommonMethod.DcriptLoginid(Data.Password, Data.CHAIR);
                if (objLGTCRDetail.ValidateLogin(Data.LoginId, Data.Password))
                {
                    objList = objLGTCRDetail.GetAMCListByUserId(Data.LoginId);
                    if (objList != null)
                    {
                        objServiceEntityResult.ReturnStatus = 1;
                        objServiceEntityResult.ReturnMessage = "List of AMC";
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = 0;
                        objServiceEntityResult.ReturnMessage = "No Record Found.";
                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/AMCList" + Data.LoginId + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------TCR List--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Please try again.";
            }

            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            dataResult.Add("ListofAMC", objList);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }


        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string GetTcrDetailByTcrNO(TCRInputParam InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            List<object> objList = new List<object>();
            try
            {
                InputParam.LoginId = CommonMethod.DcriptLoginid(InputParam.LoginId, InputParam.CHAIR);
                InputParam.Password = CommonMethod.DcriptLoginid(InputParam.Password, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.LoginId, InputParam.Password))
                {
                    objList = objLGTCRDetail.GetTcrDetailByTcrNO(InputParam);
                    if (objList != null)
                    {
                        objServiceEntityResult.ReturnStatus = 1;
                        objServiceEntityResult.ReturnMessage = "TCR Detail";
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = 0;
                        objServiceEntityResult.ReturnMessage = "No Record Found.";
                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/GetTCRDetail" + InputParam.LoginId + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------TCR Detail--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Please try again.";
            }

            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            dataResult.Add("TCRDetail", objList[0]);
            dataResult.Add("TCRPartDetail", objList[1]);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }


        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string GetAMCDetailByGroupId(UserLogin Data)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            List<object> objList = new List<object>();
            try
            {
                Data.LoginId = CommonMethod.DcriptLoginid(Data.LoginId, Data.CHAIR);
                Data.Password = CommonMethod.DcriptLoginid(Data.Password, Data.CHAIR);
                if (objLGTCRDetail.ValidateLogin(Data.LoginId, Data.Password))
                {
                    objList = objLGTCRDetail.GetAMCDetailByGroupId(Data.LoginId);
                    if (objList != null && objList.Count > 0)
                    {
                        objServiceEntityResult.ReturnStatus = 1;
                        objServiceEntityResult.ReturnMessage = "List of AMC Detail";
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = 0;
                        objServiceEntityResult.ReturnMessage = "No Record Found.";
                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user.";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/AMCListDetail" + Data.LoginId + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------TCR List--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Please try again.";
            }

            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            dataResult.Add("ListofAMCDetail", objList);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string UpdateDiscount(LGTCRDiscUpdateParam InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            List<StatusReturnProc> returnStatus = new List<StatusReturnProc>();
            int result =0;
            
            try
            {
                InputParam.LoginId = CommonMethod.DcriptLoginid(InputParam.LoginId, InputParam.CHAIR);
                InputParam.Password = CommonMethod.DcriptLoginid(InputParam.Password, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.LoginId, InputParam.Password))
                {
                    
                    //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateDiscount" + InputParam.LoginId + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nData:-------UpdateDiscount--------\n start LGSMX:");
                    returnStatus = objLGTCRDetail.UpdateDiscount(InputParam);
                    if (returnStatus != null)
                    {
                        objServiceEntityResult.ReturnStatus = Convert.ToInt32(returnStatus.FirstOrDefault().ERRORCODE);
                        objServiceEntityResult.ReturnMessage = returnStatus.FirstOrDefault().ERRORMESSAGE;
                    }
                    else
                    {
                        //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateDiscount" + InputParam.LoginId + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nData:-------UpdateDiscount--------\n result:" + result + "Base64Right: " + result);
                        objServiceEntityResult.ReturnStatus = 0;
                        objServiceEntityResult.ReturnMessage = "Please try again.";
                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateDiscount" + InputParam.LoginId + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------UpdateDiscount--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Invalid user";
            }

            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string UpdateAMC(LGAMCUpdateParam InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            List<StatusReturnProc> returnStatus = new List<StatusReturnProc>();
            int result = 0;

            try
            {
                InputParam.LoginId = CommonMethod.DcriptLoginid(InputParam.LoginId, InputParam.CHAIR);
                InputParam.Password = CommonMethod.DcriptLoginid(InputParam.Password, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.LoginId, InputParam.Password))
                {
                    //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateAMC_" + InputParam.LoginId + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nData:-------UpdateDiscount--------\n start LGSMX:");
                    returnStatus = objLGTCRDetail.UpdateAMC(InputParam);
                    if (returnStatus != null)
                    {
                        objServiceEntityResult.ReturnStatus = Convert.ToInt32(returnStatus.FirstOrDefault().ERRORCODE);
                        objServiceEntityResult.ReturnMessage = returnStatus.FirstOrDefault().ERRORMESSAGE;
                    }
                    else
                    {
                        //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateAMC_" + InputParam.LoginId + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nData:-------UpdateDiscount--------\n result:" + result + "Base64Right: " + result);
                        objServiceEntityResult.ReturnStatus = 0;
                        objServiceEntityResult.ReturnMessage = "Please try again.";
                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateAMC_" + InputParam.LoginId + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------UpdateDiscount--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Please try again.";
            }

            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string GetTcrListLGCM(UserLogin InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            List<object> objList = new List<object>();
            try
            {
                InputParam.LoginId = CommonMethod.DcriptLoginid(InputParam.LoginId, InputParam.CHAIR);
                InputParam.Password = CommonMethod.DcriptLoginid(InputParam.Password, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.LoginId, InputParam.Password))
                {
                    objList = objLGTCRDetail.GetTcrListLGCM(InputParam.LoginId);
                    if (objList != null)
                    {
                        objServiceEntityResult.ReturnStatus = 1;
                        objServiceEntityResult.ReturnMessage = "LGCM TCR List";
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = 0;
                        objServiceEntityResult.ReturnMessage = "No Record Found.";
                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/GetTCRListForLGCM" + InputParam.LoginId + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------TCR List--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Please try again.";
            }

            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            dataResult.Add("TCR List", objList);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string GetTcrListFilterLGCM(UserTcrFilterModel InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            List<object> objList = new List<object>();
            try
            {
                InputParam.LoginId = CommonMethod.DcriptLoginid(InputParam.LoginId, InputParam.CHAIR);
                InputParam.Password = CommonMethod.DcriptLoginid(InputParam.Password, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.LoginId, InputParam.Password))
                {
                    objList = objLGTCRDetail.GetTcrListFilterLGCM(InputParam);
                    if (objList != null)
                    {
                        objServiceEntityResult.ReturnStatus = 1;
                        objServiceEntityResult.ReturnMessage = "LGCM TCR List";
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = 0;
                        objServiceEntityResult.ReturnMessage = "No Record Found.";
                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/GetTCRListForLGCM" + InputParam.LoginId + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------TCR List--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Please try again.";
            }

            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            dataResult.Add("TCR List", objList);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string GetApprovalManager(UserLogin InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            List<object> objList = new List<object>();
            try
            {
                InputParam.LoginId = CommonMethod.DcriptLoginid(InputParam.LoginId, InputParam.CHAIR);
                InputParam.Password = CommonMethod.DcriptLoginid(InputParam.Password, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.LoginId, InputParam.Password))
                {
                    objList = objLGTCRDetail.GetApprovalManager(InputParam.LoginId);
                    if (objList != null && objList.Count > 0)
                    {
                        objServiceEntityResult.ReturnStatus = 1;
                        objServiceEntityResult.ReturnMessage = "Approval Manager";
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = 0;
                        objServiceEntityResult.ReturnMessage = "No Record Found.";
                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Please try again.";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/GetApprovalManager" + InputParam.LoginId + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------LG_TCR_Manager--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Invalid user";
            }

            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            dataResult.Add("ApprovalManager", objList);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }


        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string GetLGCMTcrDetail(TCRInputParam InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            List<object> objList = new List<object>();
            try
            {
                InputParam.LoginId = CommonMethod.DcriptLoginid(InputParam.LoginId, InputParam.CHAIR);
                InputParam.Password = CommonMethod.DcriptLoginid(InputParam.Password, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.LoginId, InputParam.Password))
                {                    
                    objList = objLGTCRDetail.GetLGCMTcrDetail(InputParam);                 
                    if (objList != null)
                    {                        
                        objServiceEntityResult.ReturnStatus = 1;
                        objServiceEntityResult.ReturnMessage = "LGCM TCR Detail";
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = 0;
                        objServiceEntityResult.ReturnMessage = "No Record Found.";
                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/GetLGCMTcrDetail" + InputParam.LoginId + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------TCR Detail--------" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Please try again.";
            }

            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            dataResult.Add("TCRDetail", objList);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }


        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string GetChargeByModel(ChargeInputParam InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            List<object> objList = new List<object>();
            try
            {
                InputParam.LoginId = CommonMethod.DcriptLoginid(InputParam.LoginId, InputParam.CHAIR);
                InputParam.Password = CommonMethod.DcriptLoginid(InputParam.Password, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.LoginId, InputParam.Password))
                {
                    objList = objLGTCRDetail.GetChargeByModel(InputParam);
                    if (objList != null)
                    {
                        objServiceEntityResult.ReturnStatus = 1;
                        objServiceEntityResult.ReturnMessage = "TCR Charge";
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = 0;
                        objServiceEntityResult.ReturnMessage = "No Record Found.";
                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/GetChargeByModel_" + InputParam.LoginId + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------GetChargeByModel--------" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Please try again.";
            }

            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            dataResult.Add("TCRChargeDetail", objList);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string SubmitApproval(LGTCRApproval InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();

            try
            {
                InputParam.LoginId = CommonMethod.DcriptLoginid(InputParam.LoginId, InputParam.CHAIR);
                InputParam.Password = CommonMethod.DcriptLoginid(InputParam.Password, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.LoginId, InputParam.Password))
                {
                    int result = objLGTCRDetail.SubmitApproval(InputParam);
                    if (result == 1)
                    {
                        objServiceEntityResult.ReturnStatus = 1;
                        objServiceEntityResult.ReturnMessage = "Data saved successfully.";
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = 0;
                        objServiceEntityResult.ReturnMessage = "Please try again.";
                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/SubmitTCRApproval" + InputParam.LoginId + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------TCR Approval--------" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Please try again.";
            }

            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }

        #endregion

        #region AMC

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string GetHLPNumber(HLPparam InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            HLPNumList objList = new HLPNumList();
            try
            {
                InputParam.LoginId = CommonMethod.DcriptLoginid(InputParam.LoginId, InputParam.CHAIR);
                InputParam.Password = CommonMethod.DcriptLoginid(InputParam.Password, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.LoginId, InputParam.Password))
                {
                    objList = objLGTCRDetail.GetHLPNumber(InputParam.LoginId,InputParam.SeqNo);
                    if (objList != null)
                    {
                        objServiceEntityResult.ReturnStatus = 1;
                        objServiceEntityResult.ReturnMessage = "HLP No. List";
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = 0;
                        objServiceEntityResult.ReturnMessage = "No Record Found.";
                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/GetHLPNumber_" + InputParam.LoginId + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------TCR List--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Please try again.";
            }

            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            dataResult.Add("HLP Numbers", objList);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }

        #endregion


        #region Exchange/BuyBack

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string SubmitExchangeBuyback(ExchangeBuyback InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();            
            try
            {
                InputParam.LoginId = CommonMethod.DcriptLoginid(InputParam.LoginId, InputParam.CHAIR);
                InputParam.Password = CommonMethod.DcriptLoginid(InputParam.Password, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.LoginId, InputParam.Password))
                {
                    int result = objLGTCRDetail.SubmitExchangeBuyback(InputParam);
                    if (result== 1)
                    {
                        objServiceEntityResult.ReturnStatus = 1;
                        objServiceEntityResult.ReturnMessage = "Data saved successfully.";
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = 0;
                        objServiceEntityResult.ReturnMessage = "Please try again.";
                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/LG_EXCHANGE_BUYBACK" + InputParam.LoginId + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------EXCHANGE/BUYBACK--------" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Please try again.";
            }

            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string GetProducts(UserLogin InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            List<object> objList = new List<object>();
            try
            {
                InputParam.LoginId = CommonMethod.DcriptLoginid(InputParam.LoginId, InputParam.CHAIR);
                InputParam.Password = CommonMethod.DcriptLoginid(InputParam.Password, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.LoginId, InputParam.Password))
                {
                    objList = objLGTCRDetail.GetProducts(InputParam.LoginId);
                    if (objList != null)
                    {
                        objServiceEntityResult.ReturnStatus = 1;
                        objServiceEntityResult.ReturnMessage = "List of Product";
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = 0;
                        objServiceEntityResult.ReturnMessage = "No Record Found.";
                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/GetProducts" + InputParam.LoginId + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------Product List--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Please try again.";
            }

            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            dataResult.Add("ListOfProducts", objList[0]);
            dataResult.Add("ListOfCategory", objList[1]);
            dataResult.Add("ListOfSubCategory", objList[2]);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }

        #endregion


        #region Payment gateway

        /// <summary>
        /// This is for resend sms email.
        /// </summary>
        /// <param name="InputParam"></param>
        /// <returns></returns>
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string ResendSmsEmail(SENDEMAILSMS_URL_REQUEST InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            List<StatusReturnProc> returnStatus = new List<StatusReturnProc>();
            try
            {
                InputParam.LOGINID = CommonMethod.DcriptLoginid(InputParam.LOGINID, InputParam.CHAIR);
                InputParam.PASSWORD = CommonMethod.DcriptLoginid(InputParam.PASSWORD, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.LOGINID, InputParam.PASSWORD))
                {
                    // returnStatus = objLGTCRDetail.ResendSmsEmail(InputParam);
                    returnStatus = objLGTCRDetail.ResendSmsHDFC(InputParam);
                    if (returnStatus != null)
                    {
                        objServiceEntityResult.ReturnStatus = Convert.ToInt32(returnStatus.FirstOrDefault().ERRORCODE);
                        objServiceEntityResult.ReturnMessage = returnStatus.FirstOrDefault().ERRORMESSAGE;
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = 0;
                        objServiceEntityResult.ReturnMessage = "Please try again.";
                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/ResendSmsHDFC_" + InputParam.LOGINID + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------ResendSmsHDFC Detail--------" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Please try again.";
            }

            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string CheckPaymentStatus(SENDEMAILSMS_URL_REQUEST InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            List<StatusReturnProc> objList = new List<StatusReturnProc>();
            try
            {
                InputParam.LOGINID = CommonMethod.DcriptLoginid(InputParam.LOGINID, InputParam.CHAIR);
                InputParam.PASSWORD = CommonMethod.DcriptLoginid(InputParam.PASSWORD, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.LOGINID, InputParam.PASSWORD))
                {
                    objList = objLGTCRDetail.CheckPaymentStatus(InputParam);
                    if (objList != null)
                    {
                        objServiceEntityResult.ReturnStatus = Convert.ToInt32(objList.FirstOrDefault().ERRORCODE);
                        objServiceEntityResult.ReturnMessage = objList.FirstOrDefault().ERRORMESSAGE;
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = 0;
                        objServiceEntityResult.ReturnMessage = "Please try again.";
                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/CheckPaymentStatus_" + InputParam.LOGINID + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------TCR Detail--------" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Please try again.";
            }

            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string CheckHDFCPayStatus(SENDEMAILSMS_URL_REQUEST InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            List<StatusReturnProc> objList = new List<StatusReturnProc>();
            try
            {
                InputParam.LOGINID = CommonMethod.DcriptLoginid(InputParam.LOGINID, InputParam.CHAIR);
                InputParam.PASSWORD = CommonMethod.DcriptLoginid(InputParam.PASSWORD, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.LOGINID, InputParam.PASSWORD))
                {
                    objList = objLGTCRDetail.CheckHDFCPayStatus(InputParam);
                    if (objList != null)
                    {
                        objServiceEntityResult.ReturnStatus = Convert.ToInt32(objList.FirstOrDefault().ERRORCODE);
                        objServiceEntityResult.ReturnMessage = objList.FirstOrDefault().ERRORMESSAGE;
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = 0;
                        objServiceEntityResult.ReturnMessage = "Please try again.";
                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/CheckHDFCPayStatus" + InputParam.LOGINID + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------TCR Detail--------" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Please try again.";
            }

            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string CheckQrCodeStatus(SENDEMAILSMS_URL_REQUEST InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            List<StatusReturnProc> objList = new List<StatusReturnProc>();
            try
            {
                InputParam.LOGINID = CommonMethod.DcriptLoginid(InputParam.LOGINID, InputParam.CHAIR);
                InputParam.PASSWORD = CommonMethod.DcriptLoginid(InputParam.PASSWORD, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.LOGINID, InputParam.PASSWORD))
                {
                    objList = objLGTCRDetail.CheckQrCodeStatus(InputParam);
                    if (objList != null)
                    {
                        objServiceEntityResult.ReturnStatus = Convert.ToInt32(objList.FirstOrDefault().ERRORCODE);
                        objServiceEntityResult.ReturnMessage = objList.FirstOrDefault().ERRORMESSAGE;
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = 0;
                        objServiceEntityResult.ReturnMessage = "Please try again.";
                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/CheckPaymentStatus_" + InputParam.LOGINID + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------QR Code--------" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Please try again.";
            }

            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }
       [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public string Getgroupid()
        {
            // if (!String.IsNullOrWhiteSpace(text))
            //{
            string text = "09a4ebc5-e953-4fdc-a8ec-7cc026308fc0_1";
            int lng = text.Length;
            string stopAt = "_";
                int charLocation = text.IndexOf(stopAt, StringComparison.Ordinal);

                if (charLocation > 0)
                {
                    return text.Substring(0, charLocation);
                }
            //}

            return String.Empty;
        }
      
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public string QrPaymentStatus(SENDEMAILQR_STATUS InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceEntityResultModel objServiceEntityResult = new ServiceEntityResultModel();
            List<StatusReturnProc> objList = new List<StatusReturnProc>();
            try
            {
                InputParam.LOGINID = CommonMethod.DcriptLoginid(InputParam.LOGINID, InputParam.CHAIR);
                InputParam.PASSWORD = CommonMethod.DcriptLoginid(InputParam.PASSWORD, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.LOGINID, InputParam.PASSWORD))
                {
                    string data = "{ \"order_no\":\""+ InputParam.GROUPID+ "\"}";
                    string Result = CommonMethod.QrPaymentStatus(data,"");
                  
                    if (Result != null)
                    {
                        string order_bank_ref_no = "";
                        string order_status = "";
                        string amount = "";
                        DateTime dateon=DateTime.Now;



                        var dict = JsonConvert.DeserializeObject<Dictionary<string, Object>>(Result);
                        //var list = JsonConvert.DeserializeObject<OrResponde>(Result);
                        foreach (var kv in dict)
                        {
                            Console.WriteLine(kv.Key + ":" + kv.Value);
                            if (kv.Key == "data")
                            {
                                string dt = Convert.ToString(kv.Value);
                                var list = JsonConvert.DeserializeObject<OrResponde>(dt);
                                order_bank_ref_no = list.order_bank_ref_no;
                                order_status = list.order_status;
                                amount = list.order_gross_amt;
                                dateon = Convert.ToDateTime(list.ORDER_DATE_TIME);
                            }
                           
                            }
                        
                        StatusReturnProc statusReturn = new StatusReturnProc();
                        objServiceEntityResult.ReturnStatus = 1;
                        objServiceEntityResult.ReturnMessage = "ok";
                        objServiceEntityResult.orderstatus = order_status;
                        objServiceEntityResult.bankrefno = order_bank_ref_no;
                        objServiceEntityResult.amount = amount;
                        objServiceEntityResult.datetime = dateon.ToString("dd MMMM yyyy HH:mm:ss"); //dateon("dd MMMM yyyy");
                      

                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = 0;
                        objServiceEntityResult.ReturnMessage = "Please try again.";
                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/CheckPaymentStatus_" + InputParam.LOGINID + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------QR Code--------" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Please try again.";
            }

            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }
        /// <summary>
        /// This is for pine lab for status update.
        /// </summary>
        /// <param name="InputParam"></param>
        /// <returns></returns>
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public string RegenrateQrcode(RegenrateModel InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceEntityResultModel objServiceEntityResult = new ServiceEntityResultModel();
            List<ServiceEntityResultModel> objList = new List<ServiceEntityResultModel>();
            try
            {
                int chkstatus = 0;
                string data = "";
                DateTime dateon = DateTime.Now;
                string Result = "";
                InputParam.LOGINID = CommonMethod.DcriptLoginid(InputParam.LOGINID, InputParam.CHAIR);
                InputParam.PASSWORD = CommonMethod.DcriptLoginid(InputParam.PASSWORD, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.LOGINID, InputParam.PASSWORD))
                {
                    string FirstGropid = InputParam.GROUPID;
                    int lng = InputParam.GROUPID.Length;
                    if (lng > 36 && InputParam.checkstatus == "0")
                    {
                        string lastCharacter = InputParam.GROUPID.Substring(InputParam.GROUPID.Length - 1);
                        int charLocation = InputParam.GROUPID.IndexOf("_", StringComparison.Ordinal);
                        if (charLocation > 0)
                        {
                            InputParam.GROUPID = InputParam.GROUPID.Substring(0, charLocation);
                        }
                        string GROUPIDs = InputParam.GROUPID;
                        Int32 tlng = Convert.ToInt32(Convert.ToInt32(lastCharacter) - 1);
                        Int32 QrLngh = Convert.ToInt32(ConfigurationManager.AppSettings["QrCodeLength"]);

                        for (int i = 0; i <= tlng; i++)
                        {
                            if (i == 0)
                            {
                                InputParam.GROUPID = InputParam.GROUPID;
                            }
                            else
                            {
                                InputParam.GROUPID = GROUPIDs + "_" + i;
                            }
                            data = "{ \"order_no\":\"" + InputParam.GROUPID + "\"}";
                            Result = CommonMethod.QrPaymentStatus(data, "");
                            if (Result != "")
                            {
                                string order_bank_ref_no = "";
                                string order_status = "";
                                string amount = "";
                                var dict = JsonConvert.DeserializeObject<Dictionary<string, Object>>(Result);
                                //var list = JsonConvert.DeserializeObject<OrResponde>(Result);
                                foreach (var kv in dict)
                                {
                                    Console.WriteLine(kv.Key + ":" + kv.Value);
                                    if (kv.Key == "data")
                                    {
                                        string dt = Convert.ToString(kv.Value);
                                        var list = JsonConvert.DeserializeObject<OrResponde>(dt);
                                        order_bank_ref_no = list.order_bank_ref_no;
                                        order_status = list.order_status;
                                        amount = list.order_gross_amt;
                                        dateon = Convert.ToDateTime(list.ORDER_DATE_TIME);
                                    }
                                }

                                if (chkstatus == 0)
                                {
                                    if (order_status.ToUpper() == Convert.ToString("Shipped").ToUpper() || order_status.ToUpper() == Convert.ToString("Successful").ToUpper() || order_status.ToUpper() == Convert.ToString("Success").ToUpper())
                                    {
                                        Int32 ii = objLGTCRDetail.Updategroupid(GROUPIDs, InputParam.GROUPID, InputParam.LOGINID);
                                        objServiceEntityResult.ReturnStatus = 1;
                                        objServiceEntityResult.ReturnMessage = "ok";
                                        objServiceEntityResult.orderstatus = order_status;
                                        objServiceEntityResult.bankrefno = order_bank_ref_no;
                                        objServiceEntityResult.amount = amount;
                                        objServiceEntityResult.datetime = dateon.ToString("dd MMMM yyyy HH:mm:ss"); //dateon("dd MMMM yyyy");
                                        chkstatus = 1;
                                                                                                                    // Dictionary<string, object> dataResultsn = new Dictionary<string, object>();
                                                                                                                    // dataResultsn.Add("Result", objServiceEntityResult);
                                                                                                                    // string dataResultsns = JsonConvert.SerializeObject(dataResultsn);
                                                                                                                    // return dataResultsns;
                                    }
                                }
                               

                            }
                        } // End Of Loop
                        if(chkstatus!=1)
                        {
                            if (tlng == QrLngh)
                            {
                                objServiceEntityResult.ReturnStatus = 3;
                                objServiceEntityResult.ReturnMessage = "Pending";
                                objServiceEntityResult.orderstatus = "";
                                objServiceEntityResult.bankrefno = "";
                                objServiceEntityResult.amount = "";
                                objServiceEntityResult.datetime = dateon.ToString("dd MMMM yyyy HH:mm:ss"); //dateon("dd MMMM yyyy");
                                Dictionary<string, object> dataResults = new Dictionary<string, object>();
                                dataResults.Add("Result", objServiceEntityResult);
                                string returnResults = JsonConvert.SerializeObject(dataResults);
                            }
                            else
                            {


                                InputParam.GROUPID = FirstGropid;
                                objList = objLGTCRDetail.RegenrateQrcode(InputParam);
                                objServiceEntityResult.ReturnStatus = objList[0].ReturnStatus;
                                objServiceEntityResult.ReturnMessage = objList[0].ReturnMessage;
                                objServiceEntityResult.orderstatus = objList[0].orderstatus;
                                objServiceEntityResult.bankrefno = objList[0].bankrefno;
                                objServiceEntityResult.amount = objList[0].amount;
                                objServiceEntityResult.datetime = dateon.ToString("dd MMMM yyyy HH:mm:ss"); //dateon("dd MMMM yyyy");
                                Dictionary<string, object> dataResults = new Dictionary<string, object>();
                                dataResults.Add("Result", objServiceEntityResult);
                                string returnResults = JsonConvert.SerializeObject(dataResults);
                                return returnResults;
                            }
                        }
                        
                    }
                    else if (InputParam.checkstatus == "3")
                    {
                        lng = InputParam.GROUPID.Length;
                        if (lng > 36)
                        {
                            string lastCharacter = InputParam.GROUPID.Substring(InputParam.GROUPID.Length - 1);
                            int charLocation = InputParam.GROUPID.IndexOf("_", StringComparison.Ordinal);
                            if (charLocation > 0)
                            {
                                InputParam.GROUPID = InputParam.GROUPID.Substring(0, charLocation);
                            }
                        }
                        DataTable dt = objLGTCRDetail.Getorderid(InputParam.GROUPID);
                        File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/Logs/Getorderid__.txt"), "\nError:--\n" + dt.Rows.Count );

                        if (dt != null && dt.Rows.Count > 0)
                        {
                            for (int k = 0; k < dt.Rows.Count; k++)
                            {
                                data = "{ \"order_no\":\"" + dt.Rows[k]["order_id"].ToString() + "\"}";
                                Result = CommonMethod.QrPaymentStatus(data, "");
                                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/Logs/Getorderid__.txt"), "\nError:--\n" + Result+ "_order_id:- "+dt.Rows[k]["order_id"].ToString()+"");
                                if (Result != "")
                                {
                                    string order_bank_ref_no = "";
                                    string order_status = "";
                                    string amount = "";
                                    var dict = JsonConvert.DeserializeObject<Dictionary<string, Object>>(Result);
                                    //var list = JsonConvert.DeserializeObject<OrResponde>(Result);
                                    foreach (var kv in dict)
                                    {
                                        Console.WriteLine(kv.Key + ":" + kv.Value);
                                        if (kv.Key == "data")
                                        {
                                            string dts = Convert.ToString(kv.Value);
                                            var list = JsonConvert.DeserializeObject<OrResponde>(dts);
                                            order_bank_ref_no = list.order_bank_ref_no;
                                            order_status = list.order_status;
                                            amount = list.order_gross_amt;
                                            dateon = Convert.ToDateTime(list.ORDER_DATE_TIME);
                                        }
                                    }
                                    if (order_status.ToUpper() == Convert.ToString("Shipped").ToUpper() || order_status.ToUpper() == Convert.ToString("Successful").ToUpper() || order_status.ToUpper() == Convert.ToString("Success").ToUpper())
                                    {                                    
                                        Int32 ii = objLGTCRDetail.Updategroupid(InputParam.GROUPID, dt.Rows[k]["order_id"].ToString(), InputParam.LOGINID);
                                        objServiceEntityResult.ReturnStatus = 1;
                                        objServiceEntityResult.ReturnMessage = "ok";
                                        objServiceEntityResult.orderstatus = order_status;
                                        objServiceEntityResult.bankrefno = order_bank_ref_no;
                                        objServiceEntityResult.amount = amount;
                                        objServiceEntityResult.datetime = dateon.ToString("dd MMMM yyyy HH:mm:ss"); //dateon("dd MMMM yyyy");
                                        Dictionary<string, object> dataResultsn = new Dictionary<string, object>();
                                        dataResultsn.Add("Result", objServiceEntityResult);
                                        string dataResultsns = JsonConvert.SerializeObject(dataResultsn);
                                        return dataResultsns;
                                    }
                                    else
                                    {
                                        objServiceEntityResult.ReturnStatus = 3;
                                        objServiceEntityResult.ReturnMessage = "Pending";
                                        objServiceEntityResult.orderstatus = "";
                                        objServiceEntityResult.bankrefno = "";
                                        objServiceEntityResult.amount = "";
                                        objServiceEntityResult.datetime = dateon.ToString("dd MMMM yyyy HH:mm:ss"); //dateon("dd MMMM yyyy");
                                        Dictionary<string, object> dataResults = new Dictionary<string, object>();
                                        dataResults.Add("Result", objServiceEntityResult);
                                        string returnResults = JsonConvert.SerializeObject(dataResults);
                                    }


                                }
                                else
                                {
                                    objServiceEntityResult.ReturnStatus = 3;
                                    objServiceEntityResult.ReturnMessage = "Pending";
                                    objServiceEntityResult.orderstatus = "";
                                    objServiceEntityResult.bankrefno = "";
                                    objServiceEntityResult.amount = "";
                                    objServiceEntityResult.datetime = dateon.ToString("dd MMMM yyyy HH:mm:ss"); //dateon("dd MMMM yyyy");
                                    Dictionary<string, object> dataResults = new Dictionary<string, object>();
                                    dataResults.Add("Result", objServiceEntityResult);
                                    string returnResults = JsonConvert.SerializeObject(dataResults);

                                }
                            }
                        }
                        else
                        {
                            objServiceEntityResult.ReturnStatus = 3;
                            objServiceEntityResult.ReturnMessage = "Pending";
                            objServiceEntityResult.orderstatus = "";
                            objServiceEntityResult.bankrefno = "";
                            objServiceEntityResult.amount = "";
                            objServiceEntityResult.datetime = dateon.ToString("dd MMMM yyyy HH:mm:ss"); //dateon("dd MMMM yyyy");
                            Dictionary<string, object> dataResults = new Dictionary<string, object>();
                            dataResults.Add("Result", objServiceEntityResult);
                            string returnResults = JsonConvert.SerializeObject(dataResults);
                            return returnResults;


                        }
                    }
                    else
                    {
                        string lastCharacter = InputParam.GROUPID.Substring(InputParam.GROUPID.Length - 1);
                        int charLocation = InputParam.GROUPID.IndexOf("_", StringComparison.Ordinal);
                        if (charLocation > 0)
                        {
                            InputParam.GROUPID = InputParam.GROUPID.Substring(0, charLocation);
                        }
                        string GROUPIDs = InputParam.GROUPID;
                        Int32 tlng = Convert.ToInt32(Convert.ToInt32(lastCharacter));
                        for (int i = 0; i <= tlng; i++)
                        {
                            if (i == 0)
                            {
                                InputParam.GROUPID = InputParam.GROUPID;
                            }
                            else
                            {
                                InputParam.GROUPID = GROUPIDs + "_" + i;
                            }
                            data = "{ \"order_no\":\"" + InputParam.GROUPID + "\"}";
                            Result = CommonMethod.QrPaymentStatus(data, "");
                            if (Result != "")
                            {
                                string order_bank_ref_no = "";
                                string order_status = "";
                                string amount = "";
                                var dict = JsonConvert.DeserializeObject<Dictionary<string, Object>>(Result);
                                //var list = JsonConvert.DeserializeObject<OrResponde>(Result);
                                foreach (var kv in dict)
                                {
                                    Console.WriteLine(kv.Key + ":" + kv.Value);
                                    if (kv.Key == "data")
                                    {
                                        string dt = Convert.ToString(kv.Value);
                                        var list = JsonConvert.DeserializeObject<OrResponde>(dt);
                                        order_bank_ref_no = list.order_bank_ref_no;
                                        order_status = list.order_status;
                                        amount = list.order_gross_amt;
                                        dateon = Convert.ToDateTime(list.ORDER_DATE_TIME);
                                    }
                                }
                                if(chkstatus==0)
                                {
                                    if (order_status.ToUpper() == Convert.ToString("Shipped").ToUpper() || order_status.ToUpper() == Convert.ToString("Successful").ToUpper() || order_status.ToUpper() == Convert.ToString("Success").ToUpper())
                                    {
                                        Int32 ii = objLGTCRDetail.Updategroupid(GROUPIDs, InputParam.GROUPID, InputParam.LOGINID);
                                        objServiceEntityResult.ReturnStatus = 1;
                                        objServiceEntityResult.ReturnMessage = "ok";
                                        objServiceEntityResult.orderstatus = order_status;
                                        objServiceEntityResult.bankrefno = order_bank_ref_no;
                                        objServiceEntityResult.amount = amount;
                                        objServiceEntityResult.datetime = dateon.ToString("dd MMMM yyyy HH:mm:ss"); //dateon("dd MMMM yyyy");
                                        chkstatus = 1;
                                        // Dictionary<string, object> dataResultsn = new Dictionary<string, object>();
                                        // dataResultsn.Add("Result", objServiceEntityResult);
                                        // string dataResultsns = JsonConvert.SerializeObject(dataResultsn);
                                        // return dataResultsns;
                                    }
                                }
                                



                            }
                        } // End Of Loop
                        if(chkstatus!=1)
                        {
                            objServiceEntityResult.ReturnStatus = 3;
                            objServiceEntityResult.ReturnMessage = "Pending";
                            objServiceEntityResult.orderstatus = "";
                            objServiceEntityResult.bankrefno = "";
                            objServiceEntityResult.amount = "";
                            objServiceEntityResult.datetime = dateon.ToString("dd MMMM yyyy HH:mm:ss"); //dateon("dd MMMM yyyy");
                            Dictionary<string, object> dataResultsnp = new Dictionary<string, object>();
                            dataResultsnp.Add("Result", objServiceEntityResult);
                            string dataResultsnsd = JsonConvert.SerializeObject(dataResultsnp);
                            return dataResultsnsd;
                        }
                        



                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/CheckPaymentStatus_" + InputParam.LOGINID + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------QR Code--------" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Please try again.";
            }
            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }
        /// <summary>
        /// This is for pine lab for status update.
        /// </summary>
        /// <param name="InputParam"></param>
        /// <returns></returns>
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public string RegenrateAmcQrcode(RegenrateAmcModel InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceEntityResultModel objServiceEntityResult = new ServiceEntityResultModel();
            List<ServiceEntityResultModel> objList = new List<ServiceEntityResultModel>();
            try
            {
                DateTime dateon = DateTime.Now;
                string data = "";
                string Result = "";
                int chkstatus = 0;
                InputParam.LOGINID = CommonMethod.DcriptLoginid(InputParam.LOGINID, InputParam.CHAIR);
                InputParam.PASSWORD = CommonMethod.DcriptLoginid(InputParam.PASSWORD, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.LOGINID, InputParam.PASSWORD))
                {
                    string FirstGropid = InputParam.GROUPID;
                    int lng = InputParam.GROUPID.Length;
                    if (lng > 36 && InputParam.checkstatus == "0")
                    {
                        string lastCharacter = InputParam.GROUPID.Substring(InputParam.GROUPID.Length - 1);
                        int charLocation = InputParam.GROUPID.IndexOf("_", StringComparison.Ordinal);
                        if (charLocation > 0)
                        {
                            InputParam.GROUPID = InputParam.GROUPID.Substring(0, charLocation);
                        }
                        string GROUPIDs = InputParam.GROUPID;
                        Int32 tlng = Convert.ToInt32(Convert.ToInt32(lastCharacter) -1);
                       Int32 QrLngh= Convert.ToInt32 (ConfigurationManager.AppSettings["QrCodeLength"]);
                        for (int i = 0; i <= tlng; i++)
                        {
                            if (i == 0)
                            {
                                InputParam.GROUPID = InputParam.GROUPID;
                            }
                            else
                            {
                                InputParam.GROUPID = GROUPIDs + "_" + i;
                            }
                            data = "{ \"order_no\":\"" + InputParam.GROUPID + "\"}";
                            Result = CommonMethod.QrPaymentStatus(data, "");
                            if (Result != "")
                            {
                                string order_bank_ref_no = "";
                                string order_status = "";
                                string amount = "";
                                var dict = JsonConvert.DeserializeObject<Dictionary<string, Object>>(Result);
                                //var list = JsonConvert.DeserializeObject<OrResponde>(Result);
                                foreach (var kv in dict)
                                {
                                    Console.WriteLine(kv.Key + ":" + kv.Value);
                                    if (kv.Key == "data")
                                    {
                                        string dt = Convert.ToString(kv.Value);
                                        var list = JsonConvert.DeserializeObject<OrResponde>(dt);
                                        order_bank_ref_no = list.order_bank_ref_no;
                                        order_status = list.order_status;
                                        amount = list.order_gross_amt;
                                        dateon = Convert.ToDateTime(list.ORDER_DATE_TIME);
                                    }
                                }
                                if(chkstatus==0)
                                {
                                    if (order_status.ToUpper() == Convert.ToString("Shipped").ToUpper() || order_status.ToUpper() == Convert.ToString("Successful").ToUpper() || order_status.ToUpper() == Convert.ToString("Success").ToUpper())
                                    {
                                        Int32 ii = objLGTCRDetail.Updateamcgroupid(GROUPIDs, InputParam.GROUPID, InputParam.LOGINID);
                                        objServiceEntityResult.ReturnStatus = 1;
                                        objServiceEntityResult.ReturnMessage = "ok";
                                        objServiceEntityResult.orderstatus = order_status;
                                        objServiceEntityResult.bankrefno = order_bank_ref_no;
                                        objServiceEntityResult.amount = amount;
                                        objServiceEntityResult.datetime = dateon.ToString("dd MMMM yyyy HH:mm:ss"); //dateon("dd MMMM yyyy");
                                        chkstatus = 1;
                                       // Dictionary<string, object> dataResultsn = new Dictionary<string, object>();
                                       // dataResultsn.Add("Result", objServiceEntityResult);
                                       // string dataResultsns = JsonConvert.SerializeObject(dataResultsn);
                                       // return dataResultsns;
                                    }
                                }
                               

                            }
                        } // End Of Loop
                        if (chkstatus != 1)
                        {
                            if (tlng == QrLngh)
                            {
                                objServiceEntityResult.ReturnStatus = 3;
                                objServiceEntityResult.ReturnMessage = "Pending";
                                objServiceEntityResult.orderstatus = "";
                                objServiceEntityResult.bankrefno = "";
                                objServiceEntityResult.amount = "";
                                objServiceEntityResult.datetime = dateon.ToString("dd MMMM yyyy HH:mm:ss"); //dateon("dd MMMM yyyy");
                                Dictionary<string, object> dataResults = new Dictionary<string, object>();
                                dataResults.Add("Result", objServiceEntityResult);
                                string returnResults = JsonConvert.SerializeObject(dataResults);
                            }
                            else
                            {
                                InputParam.GROUPID = FirstGropid;
                                objList = objLGTCRDetail.RegenrateamcQrcode(InputParam);
                                objServiceEntityResult.ReturnStatus = objList[0].ReturnStatus;
                                objServiceEntityResult.ReturnMessage = objList[0].ReturnMessage;
                                objServiceEntityResult.orderstatus = objList[0].orderstatus;
                                objServiceEntityResult.bankrefno = objList[0].bankrefno;
                                objServiceEntityResult.amount = objList[0].amount;
                                objServiceEntityResult.datetime = dateon.ToString("dd MMMM yyyy HH:mm:ss"); //dateon("dd MMMM yyyy");
                                Dictionary<string, object> dataResults = new Dictionary<string, object>();
                                dataResults.Add("Result", objServiceEntityResult);
                                string returnResults = JsonConvert.SerializeObject(dataResults);
                            }
                        }
                        
                    }
                    else if(InputParam.checkstatus == "3")
                    {                  
                         lng = InputParam.GROUPID.Length;
                        if (lng > 36)
                        {
                            string lastCharacter = InputParam.GROUPID.Substring(InputParam.GROUPID.Length - 1);
                            int charLocation = InputParam.GROUPID.IndexOf("_", StringComparison.Ordinal);
                            if (charLocation > 0)
                            {
                                InputParam.GROUPID = InputParam.GROUPID.Substring(0, charLocation);
                            }
                        }
                        DataTable dt=      objLGTCRDetail.Getorderid(InputParam.GROUPID);
                        //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/Logs/GetorderidAMC__.txt"), "\nError:--\n" + dt.Rows.Count);
                        if (dt != null && dt.Rows.Count > 0)
                        {
                            for (int k = 0; k < dt.Rows.Count; k++)
                            {
                                data = "{ \"order_no\":\"" + dt.Rows[k]["order_id"].ToString() + "\"}";
                               // File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/Logs/GetorderidAMC__.txt"), "\nError:--\n" + dt.Rows[k]["order_id"].ToString());
                                Result = CommonMethod.QrPaymentStatus(data, "");
                                //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/Logs/GetorderidAMC__.txt"), "\nError:--\n" + Result);

                                if (Result != "")
                                {
                                    string order_bank_ref_no = "";
                                    string order_status = "";
                                    string amount = "";
                                    var dict = JsonConvert.DeserializeObject<Dictionary<string, Object>>(Result);
                                    //var list = JsonConvert.DeserializeObject<OrResponde>(Result);
                                    foreach (var kv in dict)
                                    {
                                        Console.WriteLine(kv.Key + ":" + kv.Value);
                                        if (kv.Key == "data")
                                        {
                                            string dts = Convert.ToString(kv.Value);
                                            var list = JsonConvert.DeserializeObject<OrResponde>(dts);
                                            order_bank_ref_no = list.order_bank_ref_no;
                                            order_status = list.order_status;
                                            amount = list.order_gross_amt;
                                            dateon = Convert.ToDateTime(list.ORDER_DATE_TIME);
                                        }
                                    }
                                    if (order_status.ToUpper() == Convert.ToString("Shipped").ToUpper() || order_status.ToUpper() == Convert.ToString("Successful").ToUpper() || order_status.ToUpper() == Convert.ToString("Success").ToUpper())
                                    {
                                        Int32 ii = objLGTCRDetail.Updateamcgroupid(InputParam.GROUPID, dt.Rows[k]["order_id"].ToString(), InputParam.LOGINID);
                                        objServiceEntityResult.ReturnStatus = 1;
                                        objServiceEntityResult.ReturnMessage = "ok";
                                        objServiceEntityResult.orderstatus = order_status;
                                        objServiceEntityResult.bankrefno = order_bank_ref_no;
                                        objServiceEntityResult.amount = amount;
                                        objServiceEntityResult.datetime = dateon.ToString("dd MMMM yyyy HH:mm:ss"); //dateon("dd MMMM yyyy");
                                        Dictionary<string, object> dataResultsn = new Dictionary<string, object>();
                                        dataResultsn.Add("Result", objServiceEntityResult);
                                        string dataResultsns = JsonConvert.SerializeObject(dataResultsn);
                                        return dataResultsns;
                                    }
                                    else
                                    {
                                        objServiceEntityResult.ReturnStatus = 3;
                                        objServiceEntityResult.ReturnMessage = "Pending";
                                        objServiceEntityResult.orderstatus = "";
                                        objServiceEntityResult.bankrefno = "";
                                        objServiceEntityResult.amount = "";
                                        objServiceEntityResult.datetime = dateon.ToString("dd MMMM yyyy HH:mm:ss"); //dateon("dd MMMM yyyy");
                                        Dictionary<string, object> dataResults = new Dictionary<string, object>();
                                        dataResults.Add("Result", objServiceEntityResult);
                                        string returnResults = JsonConvert.SerializeObject(dataResults);
                                    }
                                    

                                }
                                else
                                {
                                    objServiceEntityResult.ReturnStatus = 3;
                                    objServiceEntityResult.ReturnMessage = "Pending";
                                    objServiceEntityResult.orderstatus = "";
                                    objServiceEntityResult.bankrefno = "";
                                    objServiceEntityResult.amount = "";
                                    objServiceEntityResult.datetime = dateon.ToString("dd MMMM yyyy HH:mm:ss"); //dateon("dd MMMM yyyy");
                                    Dictionary<string, object> dataResults = new Dictionary<string, object>();
                                    dataResults.Add("Result", objServiceEntityResult);
                                    string returnResults = JsonConvert.SerializeObject(dataResults);
                                   
                                }
                            }
                        }
                        else
                        {
                                objServiceEntityResult.ReturnStatus = 3;
                                objServiceEntityResult.ReturnMessage = "Pending";
                                objServiceEntityResult.orderstatus = "";
                                objServiceEntityResult.bankrefno = "";
                                objServiceEntityResult.amount = "";
                                objServiceEntityResult.datetime = dateon.ToString("dd MMMM yyyy HH:mm:ss"); //dateon("dd MMMM yyyy");
                                Dictionary<string, object> dataResults = new Dictionary<string, object>();
                                dataResults.Add("Result", objServiceEntityResult);
                                string returnResults = JsonConvert.SerializeObject(dataResults);
                                return returnResults;


                        }
                    }
                    else
                    {
                        string lastCharacter = InputParam.GROUPID.Substring(InputParam.GROUPID.Length - 1);
                        int charLocation = InputParam.GROUPID.IndexOf("_", StringComparison.Ordinal);
                        if (charLocation > 0)
                        {
                            InputParam.GROUPID = InputParam.GROUPID.Substring(0, charLocation);
                        }
                        string GROUPIDs = InputParam.GROUPID;
                        Int32 tlng = Convert.ToInt32(Convert.ToInt32(lastCharacter));
                        for (int i = 0; i <= tlng; i++)
                        {
                            if (i == 0)
                            {
                                InputParam.GROUPID = InputParam.GROUPID;
                            }
                            else
                            {
                                InputParam.GROUPID = GROUPIDs + "_" + i;
                            }
                            data = "{ \"order_no\":\"" + InputParam.GROUPID + "\"}";
                            Result = CommonMethod.QrPaymentStatus(data, "");
                            if (Result != "")
                            {
                                string order_bank_ref_no = "";
                                string order_status = "";
                                string amount = "";
                                var dict = JsonConvert.DeserializeObject<Dictionary<string, Object>>(Result);
                                //var list = JsonConvert.DeserializeObject<OrResponde>(Result);
                                foreach (var kv in dict)
                                {
                                    Console.WriteLine(kv.Key + ":" + kv.Value);
                                    if (kv.Key == "data")
                                    {
                                        string dt = Convert.ToString(kv.Value);
                                        var list = JsonConvert.DeserializeObject<OrResponde>(dt);
                                        order_bank_ref_no = list.order_bank_ref_no;
                                        order_status = list.order_status;
                                        amount = list.order_gross_amt;
                                        dateon = Convert.ToDateTime(list.ORDER_DATE_TIME);
                                    }
                                }
                                if (chkstatus == 0)
                                {
                                    if (order_status.ToUpper() == Convert.ToString("Shipped").ToUpper() || order_status.ToUpper() == Convert.ToString("Successful").ToUpper() || order_status.ToUpper() == Convert.ToString("Success").ToUpper())
                                    {
                                        Int32 ii = objLGTCRDetail.Updateamcgroupid(GROUPIDs, InputParam.GROUPID, InputParam.LOGINID);
                                        objServiceEntityResult.ReturnStatus = 1;
                                        objServiceEntityResult.ReturnMessage = "ok";
                                        objServiceEntityResult.orderstatus = order_status;
                                        objServiceEntityResult.bankrefno = order_bank_ref_no;
                                        objServiceEntityResult.amount = amount;
                                        objServiceEntityResult.datetime = dateon.ToString("dd MMMM yyyy HH:mm:ss"); //dateon("dd MMMM yyyy");
                                        chkstatus = 1;
                                      //  Dictionary<string, object> dataResultsn = new Dictionary<string, object>();
                                      //  dataResultsn.Add("Result", objServiceEntityResult);
                                      //  string dataResultsns = JsonConvert.SerializeObject(dataResultsn);
                                      //  return dataResultsns;
                                    }
                                }
                               

                            }
                        } // End Of Loop

                      if(chkstatus!=1)
                        {
                            objServiceEntityResult.ReturnStatus = 3;
                            objServiceEntityResult.ReturnMessage = "Pending";
                            objServiceEntityResult.orderstatus = "";
                            objServiceEntityResult.bankrefno = "";
                            objServiceEntityResult.amount = "";
                            objServiceEntityResult.datetime = dateon.ToString("dd MMMM yyyy HH:mm:ss"); //dateon("dd MMMM yyyy");
                            Dictionary<string, object> dataResults = new Dictionary<string, object>();
                            dataResults.Add("Result", objServiceEntityResult);
                            string returnResults = JsonConvert.SerializeObject(dataResults);
                        }
                     
                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/CheckPaymentStatus_" + InputParam.LOGINID + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------QR Code--------" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Please try again.";
            }
            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }
        /// <summary>
        /// This is for pine lab for status update.
        /// </summary>
        /// <param name="InputParam"></param>
        /// <returns></returns>
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Json)]
        public string UpdatePaymentStatus(string RESPONSE_CODE, string RESPONSE_MESSAGE, string AUTH_CODE, string RRN, string PINE_PG_TRANSACTION_ID, string ACQUIRER_NAME, string REFERENCE_NO, string AMOUNT, string MERCHANT_ID, string PAYMENT_MODE)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            List<StatusReturnProc> objList = new List<StatusReturnProc>();
            UPDATE_PAYMENT_STATUS InputParam =new UPDATE_PAYMENT_STATUS();
            InputParam.RESPONSE_CODE = Convert.ToInt32(RESPONSE_CODE);
            InputParam.RESPONSE_MESSAGE = Convert.ToString(RESPONSE_MESSAGE);
            InputParam.AUTH_CODE = Convert.ToString(AUTH_CODE);
            InputParam.RRN = Convert.ToString(RRN);
            InputParam.PINE_PG_TRANSACTION_ID = Convert.ToInt64(PINE_PG_TRANSACTION_ID);
            InputParam.ACQUIRER_NAME = Convert.ToString(ACQUIRER_NAME);
            InputParam.REFERENCE_NO = Convert.ToString(REFERENCE_NO);
            InputParam.AMOUNT = Convert.ToInt64(AMOUNT);
            InputParam.MERCHANT_ID = Convert.ToInt64(MERCHANT_ID);
            InputParam.PAYMENT_MODE = Convert.ToInt32(PAYMENT_MODE);
            try
            {
                InputParam.LOGINID = CommonMethod.DcriptLoginid(InputParam.LOGINID, InputParam.CHAIR);
                InputParam.PASSWORD = CommonMethod.DcriptLoginid(InputParam.PASSWORD, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin("IL000001ADMIN", "LGINDIA123"))
                {
                    if (MERCHANT_ID == ConfigurationManager.AppSettings["MERCHANT_ID"].ToString())
                    {
                        objList = objLGTCRDetail.UpdatePaymentStatus(InputParam);
                        if (objList != null)
                        {
                            objServiceEntityResult.ReturnStatus = Convert.ToInt32(objList.FirstOrDefault().ERRORCODE);
                            objServiceEntityResult.ReturnMessage = objList.FirstOrDefault().ERRORMESSAGE;
                        }
                        else
                        {
                            objServiceEntityResult.ReturnStatus = 0;
                            objServiceEntityResult.ReturnMessage = "Please try again.";
                        }
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = 0;
                        objServiceEntityResult.ReturnMessage = "Wrong merchant id.";
                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdatePaymentStatus_" + InputParam.LOGINID + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------TCR Detail--------" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Please try again.";
            }

            //Dictionary<string, object> dataResult = new Dictionary<string, object>();
            //dataResult.Add("Result", objServiceEntityResult);
            string returnResult = JsonConvert.SerializeObject(objServiceEntityResult);
            return returnResult;
        }

        /// <summary>
        /// This is for getting detail for transaction by LoginId.
        /// </summary>
        /// <param name="InputParam"></param>
        /// <returns></returns>
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string GetCustomerTransactionList(TransctionListParam InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            List<object> objList = new List<object>();
            try
            {
                InputParam.LoginId = CommonMethod.DcriptLoginid(InputParam.LoginId, InputParam.CHAIR);
                InputParam.Password = CommonMethod.DcriptLoginid(InputParam.Password, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.LoginId, InputParam.Password))
                {
                    objList = objLGTCRDetail.GetAMCTCRTransctionList(InputParam);
                    if (objList != null)
                    {
                        objServiceEntityResult.ReturnStatus = 1;
                        objServiceEntityResult.ReturnMessage = "AMC TCR transaction list";
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = 0;
                        objServiceEntityResult.ReturnMessage = "No Record Found.";
                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/GetCustomerTransactionList" + InputParam.LoginId + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------TCR Detail--------" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Invalid user";
            }

            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            dataResult.Add("AMCTCRTransactionList", objList);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }

        /// <summary>
        /// This is for insert transaction detail.
        /// </summary>
        /// <param name="InputParam"></param>
        /// <returns></returns>
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string InsertTranDetail(TransactionAMCTCR InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            List<StatusReturn> returnStatus = new List<StatusReturn>();
            int result = 0;
            try
            {
                InputParam.LoginId = CommonMethod.DcriptLoginid(InputParam.LoginId, InputParam.CHAIR);
                InputParam.Password = CommonMethod.DcriptLoginid(InputParam.Password, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.LoginId, InputParam.Password))
                {
                    returnStatus = objLGTCRDetail.InsertTransactionAMCTCR(InputParam);
                    if (returnStatus.FirstOrDefault().ErrorCode == "1")
                    {
                        objServiceEntityResult.ReturnStatus = Convert.ToInt32(returnStatus.FirstOrDefault().ErrorCode);
                        objServiceEntityResult.ReturnMessage = returnStatus.FirstOrDefault().ErrorMessagge;
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = Convert.ToInt32(returnStatus.FirstOrDefault().ErrorCode);
                        objServiceEntityResult.ReturnMessage = returnStatus.FirstOrDefault().ErrorMessagge;
                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/InsertTranDetail" + InputParam.LoginId + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------UpdateDiscount--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Invalid user";
            }

            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }

        /// <summary>
        /// This is for update transaction detail.
        /// </summary>
        /// <param name="InputParam"></param>
        /// <returns></returns>
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string UpdateTransactionDetail(TransactionAMCTCR InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            List<StatusReturn> returnStatus = new List<StatusReturn>();
            int result = 0;
            try
            {
                InputParam.LoginId = CommonMethod.DcriptLoginid(InputParam.LoginId, InputParam.CHAIR);
                InputParam.Password = CommonMethod.DcriptLoginid(InputParam.Password, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.LoginId, InputParam.Password))
                {
                    returnStatus = objLGTCRDetail.UpdateTransactionAMCTCR(InputParam);
                    if (returnStatus.FirstOrDefault().ErrorCode == "1")
                    {
                        objServiceEntityResult.ReturnStatus = Convert.ToInt32(returnStatus.FirstOrDefault().ErrorCode);
                        objServiceEntityResult.ReturnMessage = returnStatus.FirstOrDefault().ErrorMessagge;
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = Convert.ToInt32(returnStatus.FirstOrDefault().ErrorCode);
                        objServiceEntityResult.ReturnMessage = returnStatus.FirstOrDefault().ErrorMessagge;
                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/InsertTranDetail" + InputParam.LoginId + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------UpdateDiscount--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Invalid user";
            }

            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }

        #endregion

        #region Attendance Module

        /// <summary>
        /// This is for Insert attendance time in and time out.
        /// </summary>
        /// <param name="InputParam"></param>
        /// <returns></returns>
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string InsertAttendance(InsertAttendanceParam InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            ServiceLGAttendance objServiceLGAttendance=new ServiceLGAttendance();
            List<StatusReturnProc> returnStatus = new List<StatusReturnProc>();
            try
            {
                InputParam.LOGINID = CommonMethod.DcriptLoginid(InputParam.LOGINID, InputParam.CHAIR);
                InputParam.PASSWORD = CommonMethod.DcriptLoginid(InputParam.PASSWORD, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.LOGINID, InputParam.PASSWORD))
                {
                    returnStatus = objServiceLGAttendance.InsertAttendance(InputParam);
                    if (returnStatus.FirstOrDefault().ERRORCODE == "1")
                    {
                        objServiceEntityResult.ReturnStatus = Convert.ToInt32(returnStatus.FirstOrDefault().ERRORCODE);
                        objServiceEntityResult.ReturnMessage = returnStatus.FirstOrDefault().ERRORMESSAGE;
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = Convert.ToInt32(returnStatus.FirstOrDefault().ERRORCODE);
                        objServiceEntityResult.ReturnMessage = returnStatus.FirstOrDefault().ERRORMESSAGE;
                    }
                }
                else
                {
               
                        objServiceEntityResult.ReturnStatus = 0;
                        objServiceEntityResult.ReturnMessage = "Invalid user";                    
                }              
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/InsertAttendance_" + InputParam.LOGINID + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------InsertAttendance--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Please try again.";
            }
            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            return JsonConvert.SerializeObject(dataResult); 
        }

        /// <summary>
        /// This is for GetAttendanceForApproval.
        /// </summary>
        /// <param name="InputParam"></param>
        /// <returns></returns>
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string GetAttendanceForApproval(ApprovalListParam InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceLGAttendance objServiceLGAttendance = new ServiceLGAttendance();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            List<object> objList = new List<object>();
            try
            {
                InputParam.LOGINID = CommonMethod.DcriptLoginid(InputParam.LOGINID, InputParam.CHAIR);
                InputParam.PASSWORD = CommonMethod.DcriptLoginid(InputParam.PASSWORD, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.LOGINID, InputParam.PASSWORD))
                {
                    objList = objServiceLGAttendance.GetAttendanceForApproval(InputParam);
                    if (objList != null)
                    {
                        objServiceEntityResult.ReturnStatus = 1;
                        objServiceEntityResult.ReturnMessage = "Attendance approval list";
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = 0;
                        objServiceEntityResult.ReturnMessage = "No Record Found.";
                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/GetAttendanceForApproval_" + InputParam.LOGINID + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------GetCustomerTransactionList--------" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Invalid user";
            }

            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            dataResult.Add("AttendanceForApprovalList", objList);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }


        /// <summary>
        /// This is for Insert attendance time in and time out.
        /// </summary>
        /// <param name="InputParam"></param>
        /// <returns></returns>
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string AttendanceApprovalRejection(AttendanceApprovalManagerListParam InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            ServiceLGAttendance objServiceLGAttendance = new ServiceLGAttendance();
            List<StatusReturnProc> returnStatus = new List<StatusReturnProc>();
            try
            {
               // InputParam.ListOfAttendanceApproved[0].LOGINID = CommonMethod.DcriptLoginid(InputParam.ListOfAttendanceApproved[0].LOGINID, InputParam.ListOfAttendanceApproved[0].CHAIR);
               // InputParam.ListOfAttendanceApproved[0].PASSWORD = CommonMethod.DcriptLoginid(InputParam.ListOfAttendanceApproved[0].PASSWORD, InputParam.ListOfAttendanceApproved[0].CHAIR);

               if (objLGTCRDetail.ValidateLogin(InputParam.ListOfAttendanceApproved[0].LOGINID, InputParam.ListOfAttendanceApproved[0].PASSWORD))
               {
                    returnStatus = objServiceLGAttendance.AttendanceApprovalRejection(InputParam);
                    if (returnStatus.FirstOrDefault().ERRORCODE == "1")
                    {
                        objServiceEntityResult.ReturnStatus = Convert.ToInt32(returnStatus.FirstOrDefault().ERRORCODE);
                        objServiceEntityResult.ReturnMessage = returnStatus.FirstOrDefault().ERRORMESSAGE;
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = Convert.ToInt32(returnStatus.FirstOrDefault().ERRORCODE);
                        objServiceEntityResult.ReturnMessage = returnStatus.FirstOrDefault().ERRORMESSAGE;
                    }
                 }
                 else
                 {

                    objServiceEntityResult.ReturnStatus = 0;
                     objServiceEntityResult.ReturnMessage = "Invalid user";
                 }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/AttendanceApprovalRejection_" + InputParam.ListOfAttendanceApproved[0].LOGINID + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------AttendanceApprovalRejection--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Please try again.";
            }
            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            return JsonConvert.SerializeObject(dataResult);
        }


        /// <summary>
        /// This is for Get SE Attendance List.
        /// </summary>
        /// <param name="InputParam"></param>
        /// <returns></returns>
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string GetSEAttendanceList(SEAttendanceListParam InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceLGAttendance objServiceLGAttendance = new ServiceLGAttendance();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            List<object> objList = new List<object>();
            try
            {
                InputParam.LOGINID = CommonMethod.DcriptLoginid(InputParam.LOGINID, InputParam.CHAIR);
                InputParam.PASSWORD = CommonMethod.DcriptLoginid(InputParam.PASSWORD, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.LOGINID, InputParam.PASSWORD))
                {
                    objList = objServiceLGAttendance.GetSEAttendanceList(InputParam);
                    if (objList != null)
                    {
                        objServiceEntityResult.ReturnStatus = 1;
                        objServiceEntityResult.ReturnMessage = "SE Attendance list";
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = 0;
                        objServiceEntityResult.ReturnMessage = "No Record Found.";
                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/GetSEAttendanceList_" + InputParam.LOGINID + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------GetSEAttendanceList--------" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Invalid user";
            }

            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            dataResult.Add("SEAttendanceList", objList);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }

        /// <summary>
        /// This is for SE Attendance Recompose TIME in and out.
        /// </summary>
        /// <param name="InputParam"></param>
        /// <returns></returns>
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string SEAttendanceRecompose(SEAttendanceRecomposeParam InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            ServiceLGAttendance objServiceLGAttendance = new ServiceLGAttendance();
            List<StatusReturnProc> returnStatus = new List<StatusReturnProc>();
            try
            {
                InputParam.LOGINID = CommonMethod.DcriptLoginid(InputParam.LOGINID, InputParam.CHAIR);
                InputParam.PASSWORD = CommonMethod.DcriptLoginid(InputParam.PASSWORD, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.LOGINID, InputParam.PASSWORD))
                {
                    returnStatus = objServiceLGAttendance.SEAttendanceRecompose(InputParam);
                    if (returnStatus.FirstOrDefault().ERRORCODE == "1")
                    {
                        objServiceEntityResult.ReturnStatus = Convert.ToInt32(returnStatus.FirstOrDefault().ERRORCODE);
                        objServiceEntityResult.ReturnMessage = returnStatus.FirstOrDefault().ERRORMESSAGE;
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = Convert.ToInt32(returnStatus.FirstOrDefault().ERRORCODE);
                        objServiceEntityResult.ReturnMessage = returnStatus.FirstOrDefault().ERRORMESSAGE;
                    }
                }
                else
                {

                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/AttendanceApprovalRejection_" + InputParam.LOGINID + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------AttendanceApprovalRejection--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Please try again.";
            }
            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            return JsonConvert.SerializeObject(dataResult);
        }


    #endregion

        #region Leave Module

        /// <summary>
        /// This is for SE Attendance Recompose TIME in and out.
        /// </summary>
        /// <param name="InputParam"></param>
        /// <returns></returns>
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string SELeaveApplication(SELeaveApplicationParam InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            ServiceLGAttendance objServiceLGAttendance = new ServiceLGAttendance();
            List<StatusReturnProc> returnStatus = new List<StatusReturnProc>();
            try
            {
                InputParam.LOGINID = CommonMethod.DcriptLoginid(InputParam.LOGINID, InputParam.CHAIR);
                InputParam.PASSWORD = CommonMethod.DcriptLoginid(InputParam.PASSWORD, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.LOGINID, InputParam.PASSWORD))
                {
                    returnStatus = objServiceLGAttendance.SELeaveApplication(InputParam);
                    if (returnStatus.FirstOrDefault().ERRORCODE == "1")
                    {
                        objServiceEntityResult.ReturnStatus = Convert.ToInt32(returnStatus.FirstOrDefault().ERRORCODE);
                        objServiceEntityResult.ReturnMessage = returnStatus.FirstOrDefault().ERRORMESSAGE;
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = Convert.ToInt32(returnStatus.FirstOrDefault().ERRORCODE);
                        objServiceEntityResult.ReturnMessage = returnStatus.FirstOrDefault().ERRORMESSAGE;
                    }
                }
                else
                {

                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/AttendanceApprovalRejection_" + InputParam.LOGINID + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------AttendanceApprovalRejection--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Please try again.";
            }
            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            return JsonConvert.SerializeObject(dataResult);
        }

        /// <summary>
        /// This is for Get SE Leave Approval List.
        /// </summary>
        /// <param name="InputParam"></param>
        /// <returns></returns>
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string GetLeaveApprovalListSE(SEAttendanceListParam InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceLGAttendance objServiceLGAttendance = new ServiceLGAttendance();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            List<object> objList = new List<object>();
            try
            {
                InputParam.LOGINID = CommonMethod.DcriptLoginid(InputParam.LOGINID, InputParam.CHAIR);
                InputParam.PASSWORD = CommonMethod.DcriptLoginid(InputParam.PASSWORD, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.LOGINID, InputParam.PASSWORD))
                {
                    objList = objServiceLGAttendance.GetLeaveApprovalListSE(InputParam);
                    if (objList != null)
                    {
                        objServiceEntityResult.ReturnStatus = 1;
                        objServiceEntityResult.ReturnMessage = "SE Leave Application list";
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = 0;
                        objServiceEntityResult.ReturnMessage = "No Record Found.";
                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/GetLeaveApprovalListSE_" + InputParam.LOGINID + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------Leave Approval List SE--------" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Invalid user";
            }

            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            dataResult.Add("LeaveApplicationList", objList);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }

        /// <summary>
        /// This is for Get SE Attendance List.
        /// </summary>
        /// <param name="InputParam"></param>
        /// <returns></returns>
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string GetLeaveApprovalListMAN(ApprovalListParam InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceLGAttendance objServiceLGAttendance = new ServiceLGAttendance();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            List<object> objList = new List<object>();
            try
            {
                InputParam.LOGINID = CommonMethod.DcriptLoginid(InputParam.LOGINID, InputParam.CHAIR);
                InputParam.PASSWORD = CommonMethod.DcriptLoginid(InputParam.PASSWORD, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.LOGINID, InputParam.PASSWORD))
                {
                    objList = objServiceLGAttendance.GetLeaveApprovalListMAN(InputParam);
                    if (objList != null)
                    {
                        objServiceEntityResult.ReturnStatus = 1;
                        objServiceEntityResult.ReturnMessage = "SE Leave Application list";
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = 0;
                        objServiceEntityResult.ReturnMessage = "No Record Found.";
                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/GetLeaveApprovalListMAN_" + InputParam.LOGINID + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------Leave Approval List--------" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Invalid user";
            }

            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            dataResult.Add("LeaveApprovalList", objList);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }


        /// <summary>
        /// This is for Manager Leave Approval.
        /// </summary>
        /// <param name="InputParam"></param>
        /// <returns></returns>
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string ManagerLeaveApproval(ManagerLeaveApprovalListParam InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            ServiceLGAttendance objServiceLGAttendance = new ServiceLGAttendance();
            List<StatusReturnProc> returnStatus = new List<StatusReturnProc>();
            try
            {
                InputParam.ListOfLeaveApprove[0].LOGINID = CommonMethod.DcriptLoginid(InputParam.ListOfLeaveApprove[0].LOGINID, InputParam.ListOfLeaveApprove[0].CHAIR);
                InputParam.ListOfLeaveApprove[0].PASSWORD = CommonMethod.DcriptLoginid(InputParam.ListOfLeaveApprove[0].PASSWORD, InputParam.ListOfLeaveApprove[0].CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.ListOfLeaveApprove[0].LOGINID, InputParam.ListOfLeaveApprove[0].PASSWORD))
                {
                    returnStatus = objServiceLGAttendance.ManagerLeaveApproval(InputParam);
                    if (returnStatus.FirstOrDefault().ERRORCODE == "1")
                    {
                        objServiceEntityResult.ReturnStatus = Convert.ToInt32(returnStatus.FirstOrDefault().ERRORCODE);
                        objServiceEntityResult.ReturnMessage = returnStatus.FirstOrDefault().ERRORMESSAGE;
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = Convert.ToInt32(returnStatus.FirstOrDefault().ERRORCODE);
                        objServiceEntityResult.ReturnMessage = returnStatus.FirstOrDefault().ERRORMESSAGE;
                    }
                }
                else
                {

                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/ManagerLeaveApproval_" + InputParam.ListOfLeaveApprove[0].LOGINID + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------Manager Leave Approval--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Please try again.";
            }
            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            return JsonConvert.SerializeObject(dataResult);
        }



       

        /// <summary>
        /// This is for Get SE Leave Approval List.
        /// </summary>
        /// <param name="InputParam"></param>
        /// <returns></returns>
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string GetLeaveType(LeaveApprovalListParam InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceLGAttendance objServiceLGAttendance = new ServiceLGAttendance();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            List<object> objList = new List<object>();
            try
            {
                InputParam.LOGINID = CommonMethod.DcriptLoginid(InputParam.LOGINID, InputParam.CHAIR);
                InputParam.PASSWORD = CommonMethod.DcriptLoginid(InputParam.PASSWORD, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.LOGINID, InputParam.PASSWORD))
                {
                    objList = objServiceLGAttendance.GetLeaveType(InputParam.LOGINID);
                    if (objList != null)
                    {
                        objServiceEntityResult.ReturnStatus = 1;
                        objServiceEntityResult.ReturnMessage = "Leave type list.";
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = 0;
                        objServiceEntityResult.ReturnMessage = "No Record Found.";
                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/GetLeaveType_" + InputParam.LOGINID + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------Leave Approval List SE--------" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Invalid user";
            }

            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            dataResult.Add("LeaveTypeList", objList);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }

        #endregion

        #region Capture user information

        /// <summary>
        /// This is for Capture Use rInfo detail.
        /// </summary>
        /// <param name="InputParam"></param>
        /// <returns></returns>
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string CaptureUserInfo(CaptureInfo InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            List<StatusReturn> returnStatus = new List<StatusReturn>();
            int result = 0;
            try
            {
                InputParam.loginid = CommonMethod.DcriptLoginid(InputParam.loginid, InputParam.CHAIR);
                InputParam.password = CommonMethod.DcriptLoginid(InputParam.password, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.loginid, InputParam.password))
                {
                    returnStatus = objLGTCRDetail.CaptureUserInfo(InputParam);
                    if (returnStatus.FirstOrDefault().ErrorCode == "1")
                    {
                        objServiceEntityResult.ReturnStatus = Convert.ToInt32(returnStatus.FirstOrDefault().ErrorCode);
                        objServiceEntityResult.ReturnMessage = returnStatus.FirstOrDefault().ErrorMessagge;
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = Convert.ToInt32(returnStatus.FirstOrDefault().ErrorCode);
                        objServiceEntityResult.ReturnMessage = returnStatus.FirstOrDefault().ErrorMessagge;
                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/CapturUserInfo" + InputParam.loginid + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------UpdateDiscount--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Invalid user";
            }

            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }

        #endregion

        #region
        /// <summary>
        /// here we calling pielab apis.
        /// </summary>
        /// <param name="bytes"></param>
        /// <param name="APIUrl"></param>
        /// <returns></returns>
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string CallPinelab(string GroupId)
        {
            string result = string.Empty;
            try
            {
                //string GroupId = "c99ab108 - 171e-4053 - a8c9 - 6d62fe1d3a431",
                string url = ConfigurationManager.AppSettings["CREATEPAYMENTURL"].ToString();
                ASCIIEncoding encoding = new ASCIIEncoding();
                //string data = string.Format("MERCHANT_ID={0}&MERCHANT_ACCESS_CODE={1}&PRODUCT_CODE={2}&AMOUNT={3}&REFERENCE_NO={4}&CUSTOMER_MOBILE_NO={5}&CUSTOMER_EMAIL_ID={6}&PRODUCT_DESCRIPTION={7}&UDF_FIELD1{8}&UDF_FIELD2{9}&UDF_FIELD3{10}&UDF_FIELD4{11}", ConfigurationManager.AppSettings["MERCHANT_ID"].ToString(), ConfigurationManager.AppSettings["MERCHANT_ACCESS_CODE"].ToString(), string.Empty, Convert.ToInt64(Convert.ToDecimal(InputParam.TCRAMOUNT) * 100), lg_ref_no, dt.Rows[0]["CUSTOMER_MOBILE_NO"].ToString(), dt.Rows[0]["CUSTOMER_EMAIL_ID"].ToString(), string.Empty, dt.Rows[0]["TCRNO"].ToString(), dt.Rows[0]["PRODUCT_CODE"].ToString(), dt.Rows[0]["MODEL"].ToString(), dt.Rows[0]["SERIALNUMBER"].ToString());
                string data = string.Format("MERCHANT_ID={0}&MERCHANT_ACCESS_CODE={1}&PRODUCT_CODE={2}&AMOUNT={3}&REFERENCE_NO={4}&CUSTOMER_MOBILE_NO={5}&CUSTOMER_EMAIL_ID={6}&PRODUCT_DESCRIPTION={7}&UDF_FIELD1={8}&UDF_FIELD2={9}&UDF_FIELD3={10}&UDF_FIELD4={11}", ConfigurationManager.AppSettings["MERCHANT_ID"].ToString(), ConfigurationManager.AppSettings["MERCHANT_ACCESS_CODE"].ToString(), string.Empty, 400, GroupId, "9871897699", "noor.alam@vfrst.com", string.Empty, "", "", "", "");
                //string data = string.Format("MERCHANT_ID={0}&MERCHANT_ACCESS_CODE={1}&PRODUCT_CODE={2}&AMOUNT={3}&REFERENCE_NO={4}&CUSTOMER_MOBILE_NO={5}&CUSTOMER_EMAIL_ID={6}&PRODUCT_DESCRIPTION={7}", ConfigurationManager.AppSettings["MERCHANT_ID"].ToString(), ConfigurationManager.AppSettings["MERCHANT_ACCESS_CODE"].ToString(), string.Empty, Convert.ToInt64(Convert.ToDecimal(InputParam.TCRAMOUNT) * 100), lg_ref_no, dt.Rows[0]["CUSTOMER_MOBILE_NO"].ToString(), dt.Rows[0]["CUSTOMER_EMAIL_ID"].ToString(), InputParam.LoginId.ToUpper().ToString() + "_" + PRODUCT + "_" + MODEL + "_" + SERIALNUMBER + "_" + HLPNO);
                byte[] bytes = encoding.GetBytes(data);
                HttpWebRequest httpRequest = (HttpWebRequest)WebRequest.Create(url);
                httpRequest.Method = "POST";
                httpRequest.ContentType = "application/x-www-form-urlencoded";
                httpRequest.ContentLength = bytes.Length;
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls; //| SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
                //System.Net.ServicePointManager.Expect100Continue = true;
                httpRequest.KeepAlive = true;
                Stream reqStream = httpRequest.GetRequestStream();
                reqStream.Write(bytes, 0, bytes.Length);
                reqStream.Close();
                WebResponse response = httpRequest.GetResponse();
                Stream resStream = response.GetResponseStream();
                StreamReader reader = new StreamReader(resStream);
                result = reader.ReadToEnd();
                resStream.Dispose();
                reader.Dispose();

            }
            catch (Exception ex)
            {
                System.IO.File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/CallPinelab.txt"), "\nCallPinelab:" + ex.Message + "------" + ex.TargetSite + "----------------------" + ex.Source);
                //new LogError().ServiceError(ex.Message, ex.StackTrace.ToString());                   
            }
            return JsonConvert.SerializeObject(result);
        }
        #endregion


        #region E Catalogue / E Brochure for Service Engineers

        /// <summary>
        /// Submit info
        /// </summary>
        /// <param name="InputParam"></param>
        /// <returns></returns>
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string SubmitECatalogue(ECatalogeuSubmitParam InputParam)
        { 
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            List<StatusReturnProc> returnStatus = new List<StatusReturnProc>();
            int result = 0;
            try
            {
                InputParam.LoginId = CommonMethod.DcriptLoginid(InputParam.LoginId, InputParam.CHAIR);
                InputParam.Password = CommonMethod.DcriptLoginid(InputParam.Password, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.LoginId, InputParam.Password))
                {
                    returnStatus = objLGTCRDetail.SubmitECatalogue(InputParam);
                    if (returnStatus.FirstOrDefault().ERRORCODE == "1")
                    {
                        objServiceEntityResult.ReturnStatus = Convert.ToInt32(returnStatus.FirstOrDefault().ERRORCODE);
                        objServiceEntityResult.ReturnMessage = returnStatus.FirstOrDefault().ERRORMESSAGE;
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = Convert.ToInt32(returnStatus.FirstOrDefault().ERRORCODE);
                        objServiceEntityResult.ReturnMessage = returnStatus.FirstOrDefault().ERRORMESSAGE;
                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/SubmitECatalogue_" + InputParam.LoginId + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------UpdateDiscount--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Invalid user";
            }

            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Data", objServiceEntityResult);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }

        /// <summary>
        /// Getting products for e catalogue.
        /// </summary>
        /// <param name="InputParam"></param>
        /// <returns></returns>
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string ECatalogueSyncData(UserLogin InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            ECatalogueSync objList = new ECatalogueSync();
            try
            {
                InputParam.LoginId = CommonMethod.DcriptLoginid(InputParam.LoginId, InputParam.CHAIR);
                InputParam.Password = CommonMethod.DcriptLoginid(InputParam.Password, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.LoginId, InputParam.Password))
                {
                    objList = objLGTCRDetail.ECatalogueSyncData(InputParam);
                    if (objList != null)
                    {
                        objServiceEntityResult.ReturnStatus = 1;
                        objServiceEntityResult.ReturnMessage = "List of Products";
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = 0;
                        objServiceEntityResult.ReturnMessage = "No Record Found.";
                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/ECatalogueSyncData_" + InputParam.LoginId + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------TCR Detail--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Please try again.";
            }

            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            dataResult.Add("Data", objList);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }
        #endregion

        #region AMC/TCR Customer Pincode validation

        /// <summary>
        /// This is for Pincode validation for customer whether, exist in same state of Engineer or different.
        /// </summary>
        /// <param name="InputParam"></param>
        /// <returns></returns>
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string ValidateCustomerPincode(PincodeValidation InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            StatusReturnProc returnStatus = new StatusReturnProc();
            try
            {
                //if(InputParam.estimate == "Y")
                //{
                //    objServiceEntityResult.ReturnStatus = 2;
                //    objServiceEntityResult.ReturnMessage = "Customer exists same state of service center.";
                //}
                // else 
                InputParam.LoginId = CommonMethod.DcriptLoginid(InputParam.LoginId, InputParam.CHAIR);
                InputParam.Password = CommonMethod.DcriptLoginid(InputParam.Password, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.LoginId, InputParam.Password))
                {
                       returnStatus = objLGTCRDetail.ValidateCustomerPincode(InputParam);

                        objServiceEntityResult.ReturnStatus = Convert.ToInt32(returnStatus.ERRORCODE);
                        objServiceEntityResult.ReturnMessage = returnStatus.ERRORMESSAGE;                   
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/ValidateCustomerPincode" + InputParam.LoginId + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------ValidateCustomerPincode_--------" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 5;
                objServiceEntityResult.ReturnMessage = "Please try again.";
            }

            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }
        #endregion
        #region Discount SERIALNUMBER_P 90 Days

        /// <summary>
        /// This is for Discount SERIALNUMBER 90 Days.
        /// </summary>
        /// <param name="InputParam"></param>
        /// <returns></returns>
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string ValidateCustomerDiscount(DiscountValidationModel InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            StatusReturnProc returnStatus = new StatusReturnProc();
            try
            {
                InputParam.LoginId = CommonMethod.DcriptLoginid(InputParam.LoginId, InputParam.CHAIR);
                InputParam.Password = CommonMethod.DcriptLoginid(InputParam.Password, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.LoginId, InputParam.Password))
                {
                    returnStatus = objLGTCRDetail.ValidateCustomerDiscount(InputParam);

                    objServiceEntityResult.ReturnStatus = Convert.ToInt32(returnStatus.ERRORCODE);
                    objServiceEntityResult.ReturnMessage = returnStatus.ERRORMESSAGE;
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/ValidateCustomerDiscount" + InputParam.LoginId + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------ValidateCustomerDiscount--------" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 2;
                objServiceEntityResult.ReturnMessage = "Please try again.";
            }

            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }
        #endregion

        #region Get HLP PlanCode
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string HlpAmcCategory(HlpAmcCategoryModel InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceLGAttendance objServiceLGAttendance = new ServiceLGAttendance();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            List<object> objList = new List<object>();
            try
            {
                InputParam.LOGINID = CommonMethod.DcriptLoginid(InputParam.LOGINID, InputParam.CHAIR);
                InputParam.PASSWORD = CommonMethod.DcriptLoginid(InputParam.PASSWORD, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.LOGINID, InputParam.PASSWORD))
                {
                    objList = objServiceLGAttendance.HlpAmcCategory(InputParam);
                    if (objList != null)
                    {
                        objServiceEntityResult.ReturnStatus = 1;
                        objServiceEntityResult.ReturnMessage = "HLP PLANCODE list";
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = 0;
                        objServiceEntityResult.ReturnMessage = "No Record Found.";
                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/Hlpplancode" + InputParam.LOGINID + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------GetSEAttendanceList--------" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Invalid user";
            }

            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            dataResult.Add("AMCCATEGORYLIST", objList);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string HlpAmcsubCategory(HlpAmcCategoryModel InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceLGAttendance objServiceLGAttendance = new ServiceLGAttendance();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            List<object> objList = new List<object>();
            try
            {
                InputParam.LOGINID = CommonMethod.DcriptLoginid(InputParam.LOGINID, InputParam.CHAIR);
                InputParam.PASSWORD = CommonMethod.DcriptLoginid(InputParam.PASSWORD, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.LOGINID, InputParam.PASSWORD))
                {
                    objList = objServiceLGAttendance.HlpAmcsubCategory(InputParam);
                    if (objList != null)
                    {
                        objServiceEntityResult.ReturnStatus = 1;
                        objServiceEntityResult.ReturnMessage = "HLP PLANCODE list";
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = 0;
                        objServiceEntityResult.ReturnMessage = "No Record Found.";
                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/Hlpplancode" + InputParam.LOGINID + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------GetSEAttendanceList--------" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Invalid user";
            }

            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            dataResult.Add("AMCSUBCATEGORYLIST", objList);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string Hlpplancode(HlpPlanModel InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceLGAttendance objServiceLGAttendance = new ServiceLGAttendance();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            List<object> objList = new List<object>();
            try
            {
                InputParam.LOGINID = CommonMethod.DcriptLoginid(InputParam.LOGINID, InputParam.CHAIR);
                InputParam.PASSWORD = CommonMethod.DcriptLoginid(InputParam.PASSWORD, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.LOGINID, InputParam.PASSWORD))
                {
                    objList = objServiceLGAttendance.Hlpplancode(InputParam);
                    if (objList != null)
                    {
                        objServiceEntityResult.ReturnStatus = 1;
                        objServiceEntityResult.ReturnMessage = "HLP PLANCODE list";
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = 0;
                        objServiceEntityResult.ReturnMessage = "No Record Found.";
                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/Hlpplancode" + InputParam.LOGINID + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------GetSEAttendanceList--------" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Invalid user";
            }

            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            dataResult.Add("HLPPLANList", objList);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }

        #endregion


        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string Acsno(HlpAmcCategoryModel InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceLGAttendance objServiceLGAttendance = new ServiceLGAttendance();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            List<object> objList = new List<object>();
            try
            {
                InputParam.LOGINID = CommonMethod.DcriptLoginid(InputParam.LOGINID, InputParam.CHAIR);
                InputParam.PASSWORD = CommonMethod.DcriptLoginid(InputParam.PASSWORD, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.LOGINID, InputParam.PASSWORD))
                {
                    objList = objServiceLGAttendance.GetAcsno(InputParam);
                    if (objList != null)
                    {
                        objServiceEntityResult.ReturnStatus = 1;
                        objServiceEntityResult.ReturnMessage = "ACSNO list";
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = 0;
                        objServiceEntityResult.ReturnMessage = "No Record Found.";
                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/Hlpplancode" + InputParam.LOGINID + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------GetSEAttendanceList--------" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Invalid user";
            }

            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            dataResult.Add("ACSNO", objList);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string Manualbillig(HlpAmcCategoryModel InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceLGAttendance objServiceLGAttendance = new ServiceLGAttendance();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            List<object> objList = new List<object>();
            try
            {
                InputParam.LOGINID = CommonMethod.DcriptLoginid(InputParam.LOGINID, InputParam.CHAIR);
                InputParam.PASSWORD = CommonMethod.DcriptLoginid(InputParam.PASSWORD, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.LOGINID, InputParam.PASSWORD))
                {
                    objList = objServiceLGAttendance.GetManualBilling(InputParam);
                    if (objList != null)
                    {
                        objServiceEntityResult.ReturnStatus = 1;
                        objServiceEntityResult.ReturnMessage = "MANUAL list";
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = 0;
                        objServiceEntityResult.ReturnMessage = "No Record Found.";
                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/Hlpplancode" + InputParam.LOGINID + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------GetSEAttendanceList--------" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Invalid user";
            }

            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            dataResult.Add("MNUNO", objList);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }

        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string UploadMissingSrNo(UploadMissingSrNoModel InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceLGAttendance objServiceLGAttendance = new ServiceLGAttendance();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            List<StatusReturnProc> returnStatus = new List<StatusReturnProc>();
            List<object> objList = new List<object>();
            try
            {
                InputParam.LOGINID = CommonMethod.DcriptLoginid(InputParam.LOGINID, InputParam.CHAIR);
                InputParam.PASSWORD = CommonMethod.DcriptLoginid(InputParam.PASSWORD, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.LOGINID, InputParam.PASSWORD))
                {
                    returnStatus = objServiceLGAttendance.UploadMissingSrNo(InputParam);
                    if (returnStatus.FirstOrDefault().ERRORCODE == "1")
                    {
                        objServiceEntityResult.ReturnStatus = Convert.ToInt32(returnStatus.FirstOrDefault().ERRORCODE);
                        objServiceEntityResult.ReturnMessage = returnStatus.FirstOrDefault().ERRORMESSAGE;
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = Convert.ToInt32(returnStatus.FirstOrDefault().ERRORCODE);
                        objServiceEntityResult.ReturnMessage = returnStatus.FirstOrDefault().ERRORMESSAGE;
                    }                    
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UploadMissingSrNo" + InputParam.LOGINID + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------GetSEAttendanceList--------" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Invalid user";
            }

            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);           
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }
        

        #region Accessories
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string GetAccessoriesListByUserId(UserLogin Data)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            List<object> objList = new List<object>();
            try
            {
                Data.LoginId = CommonMethod.DcriptLoginid(Data.LoginId, Data.CHAIR);
                Data.Password = CommonMethod.DcriptLoginid(Data.Password, Data.CHAIR);
                if (objLGTCRDetail.ValidateLogin(Data.LoginId, Data.Password))
                {
                    objList = objLGTCRDetail.GetAccessoriesListByUserId(Data.LoginId);
                    if (objList != null && objList.Count > 0)
                    {
                        objServiceEntityResult.ReturnStatus = 1;
                        objServiceEntityResult.ReturnMessage = "List of Accessories";
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = 0;
                        objServiceEntityResult.ReturnMessage = "No Record Found.";
                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user.";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/AccessoriesList" + Data.LoginId + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------Accessories List--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Please try again.";
            }

            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            dataResult.Add("ListofAccessories", objList);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string GetAccessoriesDetailByAcsNO(AccessoriesInputParam InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            List<object> objList = new List<object>();
            try
            {
                InputParam.LoginId = CommonMethod.DcriptLoginid(InputParam.LoginId, InputParam.CHAIR);
                InputParam.Password = CommonMethod.DcriptLoginid(InputParam.Password, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.LoginId, InputParam.Password))
                {
                    objList = objLGTCRDetail.GetAccessoriesDetailByAcsNO(InputParam);
                    if (objList != null)
                    {
                        objServiceEntityResult.ReturnStatus = 1;
                        objServiceEntityResult.ReturnMessage = "Accessories Detail";
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = 0;
                        objServiceEntityResult.ReturnMessage = "No Record Found.";
                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/GetAccessoriesDetailByAcsNO" + InputParam.LoginId + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------ACS Detail--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Please try again.";
            }

            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            dataResult.Add("ACSDetail", objList[0]);
            dataResult.Add("ACSPartDetail", objList[1]);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string UpdateAcsDiscount(LGTCRDiscUpdateParam InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            List<StatusReturnProc> returnStatus = new List<StatusReturnProc>();
            int result = 0;
            try
            {
                InputParam.LoginId = CommonMethod.DcriptLoginid(InputParam.LoginId, InputParam.CHAIR);
                InputParam.Password = CommonMethod.DcriptLoginid(InputParam.Password, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.LoginId, InputParam.Password))
                {
                    returnStatus = objLGTCRDetail.UpdateAcsDiscount(InputParam);
                    if (returnStatus != null)
                    {
                        objServiceEntityResult.ReturnStatus = Convert.ToInt32(returnStatus.FirstOrDefault().ERRORCODE);
                        objServiceEntityResult.ReturnMessage = returnStatus.FirstOrDefault().ERRORMESSAGE;
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = 0;
                        objServiceEntityResult.ReturnMessage = "Please try again.";
                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateAcsDiscount" + InputParam.LoginId + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------UpdateAcsDiscount--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Invalid user";
            }
            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string GetAcsListLGCM(UserLogin InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            List<object> objList = new List<object>();
            try
            {
                InputParam.LoginId = CommonMethod.DcriptLoginid(InputParam.LoginId, InputParam.CHAIR);
                InputParam.Password = CommonMethod.DcriptLoginid(InputParam.Password, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.LoginId, InputParam.Password))
                {
                    objList = objLGTCRDetail.GetAcsListLGCM(InputParam.LoginId);
                    if (objList != null)
                    {
                        objServiceEntityResult.ReturnStatus = 1;
                        objServiceEntityResult.ReturnMessage = "LGCM ACS List";
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = 0;
                        objServiceEntityResult.ReturnMessage = "No Record Found.";
                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/GetACSListForLGCM" + InputParam.LoginId + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------TCR List--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Please try again.";
            }

            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            dataResult.Add("ACS List", objList);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string GetACSListFilterLGCM(UserACSFilterModel InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            List<object> objList = new List<object>();
            try
            {
                InputParam.LoginId = CommonMethod.DcriptLoginid(InputParam.LoginId, InputParam.CHAIR);
                InputParam.Password = CommonMethod.DcriptLoginid(InputParam.Password, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.LoginId, InputParam.Password))
                {
                    objList = objLGTCRDetail.GetACSListFilterLGCM(InputParam);
                    if (objList != null)
                    {
                        objServiceEntityResult.ReturnStatus = 1;
                        objServiceEntityResult.ReturnMessage = "LGCM ACS List";
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = 0;
                        objServiceEntityResult.ReturnMessage = "No Record Found.";
                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/GetACSListForLGCM" + InputParam.LoginId + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------TCR List--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Please try again.";
            }

            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            dataResult.Add("ACS List", objList);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string GetLGCMACSDetail(TCRInputParam InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            List<object> objList = new List<object>();
            try
            {
                InputParam.LoginId = CommonMethod.DcriptLoginid(InputParam.LoginId, InputParam.CHAIR);
                InputParam.Password = CommonMethod.DcriptLoginid(InputParam.Password, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.LoginId, InputParam.Password))
                {
                    objList = objLGTCRDetail.GetLGCMACSDetail(InputParam);
                    if (objList != null)
                    {
                        objServiceEntityResult.ReturnStatus = 1;
                        objServiceEntityResult.ReturnMessage = "LGCM ACS Detail";
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = 0;
                        objServiceEntityResult.ReturnMessage = "No Record Found.";
                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/GetLGCMACSDetail" + InputParam.LoginId + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------TCR Detail--------" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Please try again.";
            }

            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            dataResult.Add("ACSDetail", objList);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }
      
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string SubmitACSApproval(LGTCRApproval InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();

            try
            {
                InputParam.LoginId = CommonMethod.DcriptLoginid(InputParam.LoginId, InputParam.CHAIR);
                InputParam.Password = CommonMethod.DcriptLoginid(InputParam.Password, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.LoginId, InputParam.Password))
                {
                    int result = objLGTCRDetail.SubmitAcsApproval(InputParam);
                    if (result == 1)
                    {
                        objServiceEntityResult.ReturnStatus = 1;
                        objServiceEntityResult.ReturnMessage = "Data saved successfully.";
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = 0;
                        objServiceEntityResult.ReturnMessage = "Please try again.";
                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/SubmitACSApproval" + InputParam.LoginId + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------ACS Approval--------" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Please try again.";
            }

            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }

        #endregion
        #region Manual
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string GetManualListByUserId(UserLogin Data)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            List<object> objList = new List<object>();
            try
            {
                Data.LoginId = CommonMethod.DcriptLoginid(Data.LoginId, Data.CHAIR);
                Data.Password = CommonMethod.DcriptLoginid(Data.Password, Data.CHAIR);
                if (objLGTCRDetail.ValidateLogin(Data.LoginId, Data.Password))
                {
                    objList = objLGTCRDetail.GetManualListByUserId(Data.LoginId);
                    if (objList != null && objList.Count > 0)
                    {
                        objServiceEntityResult.ReturnStatus = 1;
                        objServiceEntityResult.ReturnMessage = "List of Manual";
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = 0;
                        objServiceEntityResult.ReturnMessage = "No Record Found.";
                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user.";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/ManualList" + Data.LoginId + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------Manual List--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Please try again.";
            }

            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            dataResult.Add("ListofManual", objList);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string GetManualDetailByMnuNO(ManualInputParam InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            List<object> objList = new List<object>();
            try
            {
                InputParam.LoginId = CommonMethod.DcriptLoginid(InputParam.LoginId, InputParam.CHAIR);
                InputParam.Password = CommonMethod.DcriptLoginid(InputParam.Password, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.LoginId, InputParam.Password))
                {
                    objList = objLGTCRDetail.GetManualDetailByMnuNO(InputParam);
                    if (objList != null)
                    {
                        objServiceEntityResult.ReturnStatus = 1;
                        objServiceEntityResult.ReturnMessage = "Manual Detail";
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = 0;
                        objServiceEntityResult.ReturnMessage = "No Record Found.";
                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/GetManualDetailByMnuNO" + InputParam.LoginId + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------MNU Detail--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Please try again.";
            }

            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            dataResult.Add("ManualDetail", objList[0]);
            dataResult.Add("ManualPartDetail", objList[1]);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string UpdateManualDiscount(LGTCRDiscUpdateParam InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            List<StatusReturnProc> returnStatus = new List<StatusReturnProc>();
            int result = 0;
            try
            {
                InputParam.LoginId = CommonMethod.DcriptLoginid(InputParam.LoginId, InputParam.CHAIR);
                InputParam.Password = CommonMethod.DcriptLoginid(InputParam.Password, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.LoginId, InputParam.Password))
                {
                    returnStatus = objLGTCRDetail.UpdateManDiscount(InputParam);
                    if (returnStatus != null)
                    {
                        objServiceEntityResult.ReturnStatus = Convert.ToInt32(returnStatus.FirstOrDefault().ERRORCODE);
                        objServiceEntityResult.ReturnMessage = returnStatus.FirstOrDefault().ERRORMESSAGE;
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = 0;
                        objServiceEntityResult.ReturnMessage = "Please try again.";
                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateAcsDiscount" + InputParam.LoginId + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------UpdateAcsDiscount--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Invalid user";
            }
            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string GetMnuListLGCM(UserLogin InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            List<object> objList = new List<object>();
            try
            {
                InputParam.LoginId = CommonMethod.DcriptLoginid(InputParam.LoginId, InputParam.CHAIR);
                InputParam.Password = CommonMethod.DcriptLoginid(InputParam.Password, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.LoginId, InputParam.Password))
                {
                    objList = objLGTCRDetail.GetMnuListLGCM(InputParam.LoginId);
                    if (objList != null)
                    {
                        objServiceEntityResult.ReturnStatus = 1;
                        objServiceEntityResult.ReturnMessage = "LGCM Manual List";
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = 0;
                        objServiceEntityResult.ReturnMessage = "No Record Found.";
                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/GetMnuListForLGCM" + InputParam.LoginId + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------TCR List--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Please try again.";
            }

            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            dataResult.Add("Manual List", objList);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string GetMNUListFilterLGCM(UserMNUilterModel InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            List<object> objList = new List<object>();
            try
            {
                InputParam.LoginId = CommonMethod.DcriptLoginid(InputParam.LoginId, InputParam.CHAIR);
                InputParam.Password = CommonMethod.DcriptLoginid(InputParam.Password, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.LoginId, InputParam.Password))
                {
                    objList = objLGTCRDetail.GetMNUListFilterLGCM(InputParam);
                    if (objList != null)
                    {
                        objServiceEntityResult.ReturnStatus = 1;
                        objServiceEntityResult.ReturnMessage = "LGCM MNU List";
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = 0;
                        objServiceEntityResult.ReturnMessage = "No Record Found.";
                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/GetMNUListForLGCM" + InputParam.LoginId + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------TCR List--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Please try again.";
            }

            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            dataResult.Add("MNU List", objList);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string GetLGCMMNUDetail(TCRInputParam InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            List<object> objList = new List<object>();
            try
            {
                InputParam.LoginId = CommonMethod.DcriptLoginid(InputParam.LoginId, InputParam.CHAIR);
                InputParam.Password = CommonMethod.DcriptLoginid(InputParam.Password, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.LoginId, InputParam.Password))
                {
                    objList = objLGTCRDetail.GetLGCMMNUDetail(InputParam);
                    if (objList != null)
                    {
                        objServiceEntityResult.ReturnStatus = 1;
                        objServiceEntityResult.ReturnMessage = "LGCM MNU Detail";
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = 0;
                        objServiceEntityResult.ReturnMessage = "No Record Found.";
                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/GetLGCMMNUDetail" + InputParam.LoginId + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------TCR Detail--------" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Please try again.";
            }

            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            dataResult.Add("MNUDetail", objList);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string SubmitMNUApproval(LGTCRApproval InputParam)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();

            try
            {
                InputParam.LoginId = CommonMethod.DcriptLoginid(InputParam.LoginId, InputParam.CHAIR);
                InputParam.Password = CommonMethod.DcriptLoginid(InputParam.Password, InputParam.CHAIR);
                if (objLGTCRDetail.ValidateLogin(InputParam.LoginId, InputParam.Password))
                {
                    int result = objLGTCRDetail.SubmitMNUApproval(InputParam);
                    if (result == 1)
                    {
                        objServiceEntityResult.ReturnStatus = 1;
                        objServiceEntityResult.ReturnMessage = "Data saved successfully.";
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = 0;
                        objServiceEntityResult.ReturnMessage = "Please try again.";
                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/XMLFiles/SubmitMNUApproval" + InputParam.LoginId + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------MNU Approval--------" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Please try again.";
            }

            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }
        #endregion
        #region UserGPS
        [WebMethod]
        [ScriptMethod(ResponseFormat = ResponseFormat.Xml)]
        public string SaveUserGPS(UserGPSModel Data)
        {
            ServiceLGTCRDetail objLGTCRDetail = new ServiceLGTCRDetail();
            ServiceEntityResult objServiceEntityResult = new ServiceEntityResult();
            List<StatusReturnProc> returnStatus = new List<StatusReturnProc>(); 
            try
            {
               
                if (objLGTCRDetail.ValidateLogin(Data.LoginId, Data.Password))
                {
                    returnStatus = objLGTCRDetail.SaveUserGPS(Data);
                    if (returnStatus != null)
                    {
                        objServiceEntityResult.ReturnStatus = Convert.ToInt32(returnStatus.FirstOrDefault().ERRORCODE);
                        objServiceEntityResult.ReturnMessage = returnStatus.FirstOrDefault().ERRORMESSAGE;
                    }
                    else
                    {
                        objServiceEntityResult.ReturnStatus = 0;
                        objServiceEntityResult.ReturnMessage = "Please try again.";
                    }
                }
                else
                {
                    objServiceEntityResult.ReturnStatus = 0;
                    objServiceEntityResult.ReturnMessage = "Invalid user";
                }
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/UpdateAcsDiscount" + Data.LoginId + "_" + objLGTCRDetail.FormatDate(DateTime.Now) + ".txt"), "\nService:-------UpdateAcsDiscount--------\n" + ex.Message + "_" + ex.InnerException + "_" + ex.Source + "_" + ex.StackTrace);
                objServiceEntityResult.ReturnStatus = 0;
                objServiceEntityResult.ReturnMessage = "Invalid user";
            }
            Dictionary<string, object> dataResult = new Dictionary<string, object>();
            dataResult.Add("Result", objServiceEntityResult);
            string returnResult = JsonConvert.SerializeObject(dataResult);
            return returnResult;
        }
        #endregion
    }
}
