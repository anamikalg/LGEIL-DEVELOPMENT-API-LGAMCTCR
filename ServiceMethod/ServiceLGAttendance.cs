using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;
using LGAMCTCR.Model;
using System.IO;
using System.Data.OracleClient;
using System.Data;

namespace LGAMCTCR.ServiceMethod
{
    public class ServiceLGAttendance
    {
        public static string ConnectionString = ConfigurationManager.AppSettings["ConnectionStringATT"];
        public static string ConnString = ConfigurationManager.AppSettings["ConnectionString"]; 
        DateTime CurrentDate;

        #region Attendance
        public List<StatusReturnProc> InsertAttendance(InsertAttendanceParam InputParam)
        {
            List<StatusReturnProc> result = new List<StatusReturnProc>();
            try
            {
                    OracleCommand cmd = new OracleCommand();
                    cmd.Parameters.AddWithValue("IN_LOGINID", OracleType.VarChar).Value = InputParam.LOGINID.ToUpper();
                    cmd.Parameters.AddWithValue("IN_ATTENDANCE_TYPE_ID", OracleType.Number).Value = InputParam.ATTENDANCE_TYPE_ID;
                    cmd.Parameters.AddWithValue("IN_INOUT_TIME", OracleType.VarChar).Value = InputParam.IN_OUT_TIME;
                    cmd.Parameters.AddWithValue("IN_OUT_LOCATION", OracleType.VarChar).Value = InputParam.IN_OUT_LOCATION;
                    cmd.Parameters.AddWithValue("IN_OUT_REMARKS", OracleType.VarChar).Value = InputParam.IN_OUT_REMARKS;
                    cmd.Parameters.AddWithValue("IN_LATITUDE", OracleType.VarChar).Value = InputParam.LATITUDE;
                    cmd.Parameters.AddWithValue("IN_LONGITUDE", OracleType.VarChar).Value = InputParam.LONGITUDE;
                    cmd.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;

                    cmd.CommandText = "AMCTCR_INSERT_ATT_PROC";
                    cmd.CommandType = CommandType.StoredProcedure;
                    var datatable = DataClass.GetDataTable(cmd,ConnectionString);

                    if (datatable.Rows.Count > 0 || datatable != null)
                    {
                        result = CommonMethod.ConvertTo<StatusReturnProc>(datatable);
                    }            

                return result;
               
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/InsertAttendance_" + InputParam.LOGINID + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\nData:-------Transaction List--------\n" + ex.Message + "\n" + ex.TargetSite + "\n" + ex.Source);
                return result;
            }
            
        }

        public List<object> GetAttendanceForApproval(ApprovalListParam InputParam)
        {
            List<object> objList = new List<object>();
            DataTable dt = new DataTable();
            try
            {
                OracleCommand cmd = new OracleCommand();
                cmd.Parameters.AddWithValue("IN_ISAPPROVALPENDING", OracleType.VarChar).Value = InputParam.IsApprovalPending;
                cmd.Parameters.AddWithValue("IN_FROM", OracleType.VarChar).Value = InputParam.From;
                cmd.Parameters.AddWithValue("IN_TO", OracleType.VarChar).Value = InputParam.To;
                cmd.Parameters.AddWithValue("IN_LOGINID", OracleType.VarChar).Value = InputParam.LOGINID.ToUpper();
                cmd.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                cmd.CommandText = "AMCTCR_GET_ATT_MAN_PROC";
                cmd.CommandType = CommandType.StoredProcedure;
                dt = DataClass.GetDataTable(cmd, ConnectionString);
                if (dt != null && dt.Rows.Count > 0)
                {
                    File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/GetAttendanceForApproval_" + InputParam.LOGINID + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\nData:-------GetAttendanceForApproval List--------\n" + dt.Rows[0][1]);
                    List<AttendaceApproval> list = CommonMethod.ConvertTo<AttendaceApproval>(dt);
                    objList.Add(list);
                }
                return objList;
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/GetAttendanceForApproval_" + InputParam.LOGINID + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\nData:-------GetAttendanceForApproval List--------\n" + ex.Message + "\n" + ex.TargetSite + "\n" + ex.Source);
                return objList;
            }
        }

        public List<StatusReturnProc> AttendanceApprovalRejection(AttendanceApprovalManagerListParam InputParam)
        {
            List<StatusReturnProc> result = new List<StatusReturnProc>();
            int count = 0;
            try
            {
                for (int i = 0; i < InputParam.ListOfAttendanceApproved.Count(); i++)
                {
                    //InputParam.ListOfAttendanceApproved[i].LOGINID = CommonMethod.DcriptLoginid(InputParam.ListOfAttendanceApproved[i].LOGINID, InputParam.ListOfAttendanceApproved[i].CHAIR);
                    OracleCommand cmd = new OracleCommand();
                    cmd.Parameters.AddWithValue("IN_LOGINID", OracleType.VarChar).Value = InputParam.ListOfAttendanceApproved[i].LOGINID.ToUpper();
                    cmd.Parameters.AddWithValue("IN_REQUEST_ID", OracleType.VarChar).Value = InputParam.ListOfAttendanceApproved[i].IN_REQUEST_ID;
                    cmd.Parameters.AddWithValue("IN_APPROVER_ID", OracleType.VarChar).Value = InputParam.ListOfAttendanceApproved[i].IN_APPROVER_ID;
                    cmd.Parameters.AddWithValue("IN_EMP_ID", OracleType.VarChar).Value = InputParam.ListOfAttendanceApproved[i].IN_EMP_ID;
                    cmd.Parameters.AddWithValue("IN_ISAPPROVED", OracleType.VarChar).Value = InputParam.ListOfAttendanceApproved[i].IN_ISAPPROVED;
                    cmd.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                    cmd.CommandText = "AMCTCR_APPROVE_ATT_PROC";
                    cmd.CommandType = CommandType.StoredProcedure;
                    var datatable = DataClass.GetDataTable(cmd, ConnectionString);

                    if (datatable.Rows.Count > 0 || datatable != null)
                    {
                        count++;
                        //CommonMethod.ConvertTo<StatusReturnProc>(datatable);
                    }


                }

                StatusReturnProc response = new StatusReturnProc();

                if (count > 0)
                {
                    response.ERRORMESSAGE = "Approved/Rejected Successfully.";
                    response.ERRORCODE = "1";
                }
                else
                {
                    response.ERRORMESSAGE = "Please try again.";
                    response.ERRORCODE = "0";
                }

                result.Add(response);
                

                return result;

            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/AttendanceApprovalRejection_" + InputParam.ListOfAttendanceApproved[0].LOGINID + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\nData:-------AttendanceApprovalRejection--------\n" + ex.Message + "\n" + ex.TargetSite + "\n" + ex.Source);
                return result;
            }

        }

        public List<object> GetSEAttendanceList(SEAttendanceListParam InputParam)
        {
            List<object> objList = new List<object>();
            DataTable dt = new DataTable();
            try
            {
                OracleCommand cmd = new OracleCommand();
                cmd.Parameters.AddWithValue("IN_FROM", OracleType.VarChar).Value = InputParam.From;
                cmd.Parameters.AddWithValue("IN_TO", OracleType.VarChar).Value = InputParam.To;
                cmd.Parameters.AddWithValue("IN_LOGINID", OracleType.VarChar).Value = InputParam.LOGINID.ToUpper();
                cmd.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                cmd.CommandText = "AMCTCR_GET_SE_ATT_PROC";
                cmd.CommandType = CommandType.StoredProcedure;
                dt = DataClass.GetDataTable(cmd, ConnectionString);
                if (dt != null && dt.Rows.Count > 0)
                {
                    List<SEAttendance> list = CommonMethod.ConvertTo<SEAttendance>(dt);
                    objList.Add(list);
                }
                return objList;
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/GetSEAttendanceList_" + InputParam.LOGINID + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\nData:-------SE Attendance List--------\n" + ex.Message + "\n" + ex.TargetSite + "\n" + ex.Source);
                return objList;
            }
        }

        public List<StatusReturnProc> SEAttendanceRecompose(SEAttendanceRecomposeParam InputParam)
        {
            List<StatusReturnProc> result = new List<StatusReturnProc>();
            try
            {
                OracleCommand cmd = new OracleCommand();
                cmd.Parameters.AddWithValue("IN_LOGINID", OracleType.VarChar).Value = InputParam.LOGINID.ToUpper();
                cmd.Parameters.AddWithValue("IN_ATTENDANCE_TYPE_ID", OracleType.Number).Value = InputParam.IN_ATTENDANCE_TYPE_ID;
                cmd.Parameters.AddWithValue("IN_INOUT_TIME", OracleType.VarChar).Value = InputParam.IN_OUT_TIME;
                cmd.Parameters.AddWithValue("IN_REQUEST_ID", OracleType.Number).Value = InputParam.IN_REQUEST_ID;
                cmd.Parameters.AddWithValue("IN_OUT_REMARKS", OracleType.VarChar).Value = InputParam.IN_OUT_REMARKS;
                cmd.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                cmd.CommandText = "AMCTCR_RECOMPOSE_ATT_PROC";
                cmd.CommandType = CommandType.StoredProcedure;
                var datatable = DataClass.GetDataTable(cmd, ConnectionString);

                if (datatable.Rows.Count > 0 || datatable != null)
                {
                    result = CommonMethod.ConvertTo<StatusReturnProc>(datatable);
                }

                return result;

            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/SEAttendanceRecompose_" + InputParam.LOGINID + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\nData:-------SEAttendanceRecompose--------\n" + ex.Message + "\n" + ex.TargetSite + "\n" + ex.Source);
                return result;
            }

        }

        #endregion

        #region Leave Application

        /// <summary>
        /// This is for leave application se.
        /// </summary>
        /// <param name="InputParam"></param>
        /// <returns></returns>
        public List<StatusReturnProc> SELeaveApplication(SELeaveApplicationParam InputParam)
        {
            List<StatusReturnProc> result = new List<StatusReturnProc>();
            try
            {
                OracleCommand cmd = new OracleCommand();
                cmd.Parameters.AddWithValue("IN_LOGINID", OracleType.VarChar).Value = InputParam.LOGINID.ToUpper();
                cmd.Parameters.AddWithValue("IN_FROM", OracleType.VarChar).Value = InputParam.From;
                cmd.Parameters.AddWithValue("IN_TO", OracleType.VarChar).Value = InputParam.To;
                cmd.Parameters.AddWithValue("IN_ATTEN_ID", OracleType.Number).Value = InputParam.LEAVE_TYPE_ID;
                cmd.Parameters.AddWithValue("IN_REMARKS", OracleType.VarChar).Value = InputParam.REMARKS;
                cmd.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                cmd.CommandText = "AMCTCR_LEAVE_INSERT_PROC";
                cmd.CommandType = CommandType.StoredProcedure;
                var datatable = DataClass.GetDataTable(cmd, ConnectionString);

                if (datatable.Rows.Count > 0 || datatable != null)
                {
                    result = CommonMethod.ConvertTo<StatusReturnProc>(datatable);
                }

                return result;

            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/SELeaveApplication_" + InputParam.LOGINID + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\nData:-------SELeaveApplication--------\n" + ex.Message + "\n" + ex.TargetSite + "\n" + ex.Source);
                return result;
            }

        }


        /// <summary>
        /// This is for Leave application list SE.
        /// </summary>
        /// <param name="InputParam"></param>
        /// <returns></returns>
        public List<object> GetLeaveApprovalListSE(SEAttendanceListParam InputParam)
        {
            List<object> objList = new List<object>();
            DataTable dt = new DataTable();
            try
            {
                OracleCommand cmd = new OracleCommand();
                cmd.Parameters.AddWithValue("IN_LOGINID", OracleType.VarChar).Value = InputParam.LOGINID.ToUpper();
                cmd.Parameters.AddWithValue("IN_FROM", OracleType.VarChar).Value = InputParam.From;
                cmd.Parameters.AddWithValue("IN_TO", OracleType.VarChar).Value = InputParam.To;
                cmd.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                cmd.CommandText = "AMCTCR_GET_LEAVE_SE_PROC";
                cmd.CommandType = CommandType.StoredProcedure;
                dt = DataClass.GetDataTable(cmd, ConnectionString);
                if (dt != null && dt.Rows.Count > 0)
                {
                    List<SELeaveApplication> list = CommonMethod.ConvertTo<SELeaveApplication>(dt);
                    objList.Add(list);
                }
                return objList;
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/GetLeaveApprovalListSE_" + InputParam.LOGINID + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\nData:-------Leave Approval List SE--------\n" + ex.Message + "\n" + ex.TargetSite + "\n" + ex.Source);
                return objList;
            }
        }


        /// <summary>
        /// This is for leave application list for Manager.
        /// </summary>
        /// <param name="InputParam"></param>
        /// <returns></returns>
        public List<object> GetLeaveApprovalListMAN(ApprovalListParam InputParam)
        {
            List<object> objList = new List<object>();
            DataTable dt = new DataTable();
            try
            {
                OracleCommand cmd = new OracleCommand();
                cmd.Parameters.AddWithValue("IN_FROM", OracleType.VarChar).Value = InputParam.From;
                cmd.Parameters.AddWithValue("IN_TO", OracleType.VarChar).Value = InputParam.To;
                cmd.Parameters.AddWithValue("IN_LOGINID", OracleType.VarChar).Value = InputParam.LOGINID.ToUpper();
                cmd.Parameters.AddWithValue("IN_ISAPPROVALPENDING", OracleType.VarChar).Value = InputParam.IsApprovalPending.ToUpper();                
                cmd.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                cmd.CommandText = "AMCTCR_GET_LEAVE_MAN_PROC";
                cmd.CommandType = CommandType.StoredProcedure;
                dt = DataClass.GetDataTable(cmd, ConnectionString);
                //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/GetLeaveApprovalListMAN_" + InputParam.LOGINID + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\nData:-------Leave Approval List--------\n" + dt.Rows[0][4].ToString() + " Parameter:" + InputParam.IsApprovalPending);
                if (dt != null && dt.Rows.Count > 0)
                {
                    //File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/GetLeaveApprovalListMAN_" + InputParam.LOGINID + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\nData:-------Leave Approval List--------\n" + dt.Rows[0][4].ToString() + " Parameter:" + InputParam.IsApprovalPending);
                    List<LeaveApprovalMan> list = CommonMethod.ConvertTo<LeaveApprovalMan>(dt);
                    objList.Add(list);
                }
                return objList;
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/GetLeaveApprovalListMAN_" + InputParam.LOGINID + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\nData:-------Leave Approval List--------\n" + ex.Message + "\n" + ex.TargetSite + "\n" + ex.Source);
                return objList;
            }
        }

        /// <summary>
        /// This is for accept/reject leave.
        /// </summary>
        /// <param name="InputParam"></param>
        /// <returns></returns>
        public List<StatusReturnProc> ManagerLeaveApproval(ManagerLeaveApprovalListParam InputParam)
        {
            List<StatusReturnProc> result = new List<StatusReturnProc>();
            int count = 0;
            try
            {
                for (int i = 0; i < InputParam.ListOfLeaveApprove.Count; i++)
                {
                    InputParam.ListOfLeaveApprove[i].LOGINID = CommonMethod.DcriptLoginid(InputParam.ListOfLeaveApprove[i].LOGINID, InputParam.ListOfLeaveApprove[i].CHAIR);
                    OracleCommand cmd = new OracleCommand();
                    cmd.Parameters.AddWithValue("IN_LOGINID", OracleType.VarChar).Value = InputParam.ListOfLeaveApprove[i].LOGINID.ToUpper();
                    cmd.Parameters.AddWithValue("IN_APPROVER_ID", OracleType.Number).Value = InputParam.ListOfLeaveApprove[i].IN_APPROVER_ID;
                    cmd.Parameters.AddWithValue("IN_EMP_ID", OracleType.Number).Value = InputParam.ListOfLeaveApprove[i].IN_EMP_ID;
                    cmd.Parameters.AddWithValue("IN_REQUEST_ID", OracleType.Number).Value = InputParam.ListOfLeaveApprove[i].IN_REQUEST_ID;
                    cmd.Parameters.AddWithValue("IN_ISAPPROVED", OracleType.VarChar).Value = InputParam.ListOfLeaveApprove[i].IN_ISAPPROVED;
                    cmd.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                    cmd.CommandText = "AMCTCR_APPROVE_LEAVE_PROC";
                    cmd.CommandType = CommandType.StoredProcedure;
                    var datatable = DataClass.GetDataTable(cmd, ConnectionString);

                    if (datatable.Rows.Count > 0 || datatable != null)
                    {
                        count++;
                        //result = CommonMethod.ConvertTo<StatusReturnProc>(datatable);
                    } 
                }

                StatusReturnProc response = new StatusReturnProc();

                if (count > 0)
                {
                    response.ERRORMESSAGE = "Approved/Rejected Successfully.";
                    response.ERRORCODE = "1";
                }
                else
                {
                    response.ERRORMESSAGE = "Please try again.";
                    response.ERRORCODE = "0";
                }

                result.Add(response);
               

                return result;

            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/ManagerLeaveApproval_" + InputParam.ListOfLeaveApprove[0].LOGINID + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\nData:-------ManagerLeaveApproval--------\n" + ex.Message + "\n" + ex.TargetSite + "\n" + ex.Source);
                return result;
            }

        }

        public List<object> GetLeaveType(string LoginId)
        {
            List<object> objList = new List<object>();
            DataTable dt = new DataTable();
            try
            {
                OracleCommand cmd = new OracleCommand();
                cmd.Parameters.AddWithValue("IN_LOGINID", OracleType.VarChar).Value = LoginId.ToUpper();
                cmd.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                cmd.CommandText = "AMCTCR_GET_LEAVE_TYPE";
                cmd.CommandType = CommandType.StoredProcedure;
                dt = DataClass.GetDataTable(cmd, ConnectionString);
                if (dt != null && dt.Rows.Count > 0)
                {
                    List<LeaveType> list = CommonMethod.ConvertTo<LeaveType>(dt);
                    objList.Add(list);
                }
                return objList;
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/GetLeaveType_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\nData:-------Leave Approval List SE--------\n" + ex.Message + "\n" + ex.TargetSite + "\n" + ex.Source);
                return objList;
            }
        }

        #endregion
        #region HlpPlanCode
        public List<object> HlpAmcCategory(HlpAmcCategoryModel InputParam)
        {
            List<object> objList = new List<object>();
            DataTable dt = new DataTable();
            try
            {
                OracleCommand cmd = new OracleCommand();
                cmd.Parameters.AddWithValue("P_USERID", OracleType.VarChar).Value = InputParam.LOGINID.ToUpper();               
                cmd.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                cmd.CommandText = "GET_Hlp_Amc_Cat";
                cmd.CommandType = CommandType.StoredProcedure;
                var datatable = DataClass.GetDataTable(cmd, ConnString);

                dt = DataClass.GetDataTable(cmd, ConnString);
                if (dt != null && dt.Rows.Count > 0)
                {
                    List<AMCCATEGORYMODEL> list = CommonMethod.ConvertTo<AMCCATEGORYMODEL>(dt);
                    objList.Add(list);
                }
                return objList;



            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/Hlpplancode_" + InputParam.LOGINID + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\nData:-------Hlpplancode--------\n" + ex.Message + "\n" + ex.TargetSite + "\n" + ex.Source);
                return objList;
            }

        }
        public List<object> HlpAmcsubCategory(HlpAmcCategoryModel InputParam)
        {
            List<object> objList = new List<object>();
            DataTable dt = new DataTable();
            try
            {
                OracleCommand cmd = new OracleCommand();
                cmd.Parameters.AddWithValue("P_USERID", OracleType.VarChar).Value = InputParam.LOGINID.ToUpper();
                cmd.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                cmd.CommandText = "GET_Hlp_Amc_subCat";
                cmd.CommandType = CommandType.StoredProcedure;
                var datatable = DataClass.GetDataTable(cmd, ConnString);

                dt = DataClass.GetDataTable(cmd, ConnString);
                if (dt != null && dt.Rows.Count > 0)
                {
                    List<AMCSUBCATEGORYMODEL> list = CommonMethod.ConvertTo<AMCSUBCATEGORYMODEL>(dt);
                    objList.Add(list);
                }
                return objList;



            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/Hlpplancode_" + InputParam.LOGINID + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\nData:-------Hlpplancode--------\n" + ex.Message + "\n" + ex.TargetSite + "\n" + ex.Source);
                return objList;
            }

        }
        public List<object> Hlpplancode(HlpPlanModel InputParam)
        {
            List<object> objList = new List<object>();
            DataTable dt = new DataTable();
            try
            {
                OracleCommand cmd = new OracleCommand();
                cmd.Parameters.AddWithValue("P_USERID", OracleType.VarChar).Value = InputParam.LOGINID.ToUpper();
                cmd.Parameters.AddWithValue("P_ROLE", OracleType.VarChar).Value = InputParam.ROLE;
                cmd.Parameters.AddWithValue("P_HLPNUMBER", OracleType.Int32).Value = InputParam.HLPNumber;
                cmd.Parameters.AddWithValue("P_PRODUCT_TYPE", OracleType.VarChar).Value = InputParam.PRODUCT_TYPE.ToUpper();
                cmd.Parameters.AddWithValue("P_PLAN_CODE", OracleType.VarChar).Value = InputParam.PLAN_CODE.ToUpper();
                cmd.Parameters.AddWithValue("P_CATEGORY", OracleType.VarChar).Value = InputParam.CATEGORY.ToUpper();
                cmd.Parameters.AddWithValue("P_SUB_CATEGORY", OracleType.VarChar).Value = InputParam.SUB_CATEGORY.ToUpper();
                cmd.Parameters.AddWithValue("P_PRODUCT", OracleType.VarChar).Value = InputParam.PRODUCT.ToUpper();
                cmd.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                cmd.CommandText = "GET_HLPPLAN_CODE";
                cmd.CommandType = CommandType.StoredProcedure;
                var datatable = DataClass.GetDataTable(cmd, ConnString);  

                dt = DataClass.GetDataTable(cmd, ConnString);
                if (dt != null && dt.Rows.Count > 0)
                {
                    List<HlpPlanAMC_TYPESModel> list = CommonMethod.ConvertTo<HlpPlanAMC_TYPESModel>(dt);
                    objList.Add(list);
                }
                return objList;

            

            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/Hlpplancode_" + InputParam.LOGINID + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\nData:-------Hlpplancode--------\n" + ex.Message + "\n" + ex.TargetSite + "\n" + ex.Source);
                return objList;
            }

        }
        public List<object> GetAcsno(HlpAmcCategoryModel InputParam)
        {
            List<object> objList = new List<object>();
            DataTable dt = new DataTable();
            try
            {
                OracleCommand cmd = new OracleCommand();
                cmd.Parameters.AddWithValue("P_USERID", OracleType.VarChar).Value = InputParam.LOGINID.ToUpper();
                cmd.Parameters.AddWithValue("P_GROUPID", OracleType.VarChar).Value = InputParam.GROUPID.ToUpper();
                cmd.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                cmd.CommandText = "GET_ACS_NUMBER";
                cmd.CommandType = CommandType.StoredProcedure;
                var datatable = DataClass.GetDataTable(cmd, ConnString);

                dt = DataClass.GetDataTable(cmd, ConnString);
                if (dt != null && dt.Rows.Count > 0)
                {
                    List<ACSMODEL> list = CommonMethod.ConvertTo<ACSMODEL>(dt);
                    objList.Add(list);
                }
                return objList;
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/GetAcsno_" + InputParam.LOGINID + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\nData:-------Hlpplancode--------\n" + ex.Message + "\n" + ex.TargetSite + "\n" + ex.Source);
                return objList;
            }

        }
        public List<object> GetManualBilling(HlpAmcCategoryModel InputParam)
        {
            List<object> objList = new List<object>();
            DataTable dt = new DataTable();
            try
            {
                OracleCommand cmd = new OracleCommand();
                cmd.Parameters.AddWithValue("P_USERID", OracleType.VarChar).Value = InputParam.LOGINID.ToUpper();
                cmd.Parameters.AddWithValue("P_GROUPID", OracleType.VarChar).Value = InputParam.GROUPID.ToUpper();
                cmd.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                cmd.CommandText = "GET_MANUAL_BILLING";
                cmd.CommandType = CommandType.StoredProcedure;
                var datatable = DataClass.GetDataTable(cmd, ConnString);

                dt = DataClass.GetDataTable(cmd, ConnString);
                if (dt != null && dt.Rows.Count > 0)
                {
                    List<MANUALMODEL> list = CommonMethod.ConvertTo<MANUALMODEL>(dt);
                    objList.Add(list);
                }
                return objList;
            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/GetManualBilling_" + InputParam.LOGINID + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\nData:-------Hlpplancode--------\n" + ex.Message + "\n" + ex.TargetSite + "\n" + ex.Source);
                return objList;
            }

        }
        #endregion
        public List<StatusReturnProc> UploadMissingSrNo(UploadMissingSrNoModel InputParam)
        {
            List<StatusReturnProc> result = new List<StatusReturnProc>();
            try
            {
                byte[] datas = Convert.FromBase64String(InputParam.IMAGESERIAL);//new byte[Request.InputStream.Length];
                string FilePath = "", FileName = "",  Routpath = "";
                System.Drawing.Image image;
                using (MemoryStream ms = new MemoryStream(datas))
                {
                    var path = HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["MissingSrNoImage"]);
                    image = System.Drawing.Image.FromStream(ms);
                    System.Drawing.Image img = image.GetThumbnailImage(200, 260, null, IntPtr.Zero);
                    var NewFileName = Path.GetFileName(InputParam.RNPNUMBER+"_" + DateTime.UtcNow.Ticks + ".Jpeg");
                    FileName = NewFileName;
                    var fullPath = Path.Combine(path, NewFileName);
                    // file.SaveAs(fullPath);
                    Routpath = Path.Combine(ConfigurationManager.AppSettings["MissingSrNoImage"].ToString(), NewFileName);
                    img.Save(fullPath, System.Drawing.Imaging.ImageFormat.Jpeg);
                    FilePath = Routpath.Replace("~", "");
                }
                OracleCommand cmd = new OracleCommand();
                cmd.Parameters.AddWithValue("IN_LOGINID", OracleType.VarChar).Value = InputParam.LOGINID.ToUpper();
                cmd.Parameters.AddWithValue("IN_RNPNUMBER", OracleType.VarChar).Value = InputParam.RNPNUMBER;
                cmd.Parameters.AddWithValue("IN_FilePath", OracleType.VarChar).Value = FilePath;
                cmd.Parameters.AddWithValue("IN_FileName", OracleType.VarChar).Value = FileName;
                cmd.Parameters.AddWithValue("IN_SrNo", OracleType.VarChar).Value = InputParam.ImageSerialNumber;
                cmd.Parameters.Add("DATA_CURSOR", OracleType.Cursor).Direction = ParameterDirection.Output;
                cmd.CommandText = "UploadMissingSrNo_PROC";
                cmd.CommandType = CommandType.StoredProcedure;
                var datatable = DataClass.GetDataTable(cmd, ConnString);

                if (datatable.Rows.Count > 0 || datatable != null)
                {
                    result = CommonMethod.ConvertTo<StatusReturnProc>(datatable);
                }

                return result;

            }
            catch (Exception ex)
            {
                File.AppendAllText(System.Web.HttpContext.Current.Server.MapPath("~/ErrorLogs/SELeaveApplication_" + InputParam.LOGINID + "_" + CommonMethod.FormatDate(DateTime.Now) + ".txt"), "\nData:-------SELeaveApplication--------\n" + ex.Message + "\n" + ex.TargetSite + "\n" + ex.Source);
                return result;
            }

        }
        private void SaveByteArrayAsImage(string imageData)
        {
            try
            {
                //  byte[] bytes = Convert.FromBase64String("R0lGODlhAQABAIAAAAAAAAAAACH5BAAAAAAALAAAAAABAAEAAAICTAEAOw==");
                byte[] datas = Convert.FromBase64String(imageData);//new byte[Request.InputStream.Length];

                System.Drawing.Image image;
                using (MemoryStream ms = new MemoryStream(datas))
                {
                    var path = HttpContext.Current.Server.MapPath(ConfigurationManager.AppSettings["MissingSrNoImage"]);
                    image = System.Drawing.Image.FromStream(ms);
                    System.Drawing.Image img = image.GetThumbnailImage(200, 260, null, IntPtr.Zero);
                    var NewFileName = Path.GetFileName("RNP123_" + DateTime.UtcNow.Ticks+ ".Jpeg");
                    var fullPath = Path.Combine(path, NewFileName);
                   // file.SaveAs(fullPath);
                   // fullPath = Path.Combine(ConfigurationManager.AppSettings["Reciptpath"].ToString(), NewFileName);
                    img.Save(fullPath, System.Drawing.Imaging.ImageFormat.Jpeg);
                }

                //image.Save(@"D:\Debugbook\LG\API\APP_API\LG_Apps_api\AMC\Upload\SerialImage\", System.Drawing.Imaging.ImageFormat.Gif);
                //    ms, ImageFormat.Jpeg
            }
            catch (Exception ex)
            { }
        }
    }
}