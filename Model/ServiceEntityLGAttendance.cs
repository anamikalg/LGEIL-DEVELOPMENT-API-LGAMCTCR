using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace LGAMCTCR.Model
{
    public class ServiceEntityLGAttendance
    {
    }

    public class InsertAttendanceParam
    {
        public string LOGINID { get; set; }
        public string PASSWORD { get; set; }
        public int ATTENDANCE_TYPE_ID { get; set; }
        public string IN_OUT_TIME { get; set; }
        public string IN_OUT_LOCATION { get; set; }
        public string IN_OUT_REMARKS { get; set; }
        public string LATITUDE { get; set; }
        public string LONGITUDE { get; set; }
        public string CHAIR { get; set; }
    }

    public class ApprovalListParam
    {
        public string LOGINID { get; set; }
        public string PASSWORD { get; set; }
        public string IsApprovalPending { get; set; }
        public string From { get; set; }
        public string To { get; set; }
        public string CHAIR { get; set; }
    }

    public class AttendaceApproval
    {
        public decimal REQUEST_ID { get; set; }
        public decimal EMP_ID { get; set; }
        public decimal APPROVER_ID { get; set; }
        public string EMP_NAME { get; set; }
        public string EMP_CODE { get; set; }
        public string DIVISION { get; set; }
        public string DEPARTMENT { get; set; }
        public string DESIGNATION { get; set; }
        public string ATTENDANCE_TYPE { get; set; }
        public string ATTENDANCE_TIME { get; set; }
        public string GPSLOCATION { get; set; }
        public string IN_OUT_REMARKS { get; set; }
        public string STATUS { get; set; }
    }

    public class AttendaceApprovalList
    {
        public List<AttendaceApproval> ListOfAttendance { get; set; }

        public AttendaceApprovalList()
        {
            ListOfAttendance = new List<AttendaceApproval>();
        }
    }

    public class AttendanceApprovalManagerParam
    {
        public string LOGINID { get; set; }
        public string PASSWORD { get; set; }
        public string IN_APPROVER_ID { get; set; }
        public string IN_EMP_ID { get; set; }
        public string IN_REQUEST_ID { get; set; }
        public string IN_ISAPPROVED { get; set; }
        public string CHAIR { get; set; }
    }

    public class AttendanceApprovalManagerListParam
    {
        public List<AttendanceApprovalManagerParam> ListOfAttendanceApproved { get; set; }

        public AttendanceApprovalManagerListParam()
        {
            ListOfAttendanceApproved = new List<AttendanceApprovalManagerParam>();
        }
    }

    public class SEAttendanceListParam
    {
        public string LOGINID { get; set; }
        public string PASSWORD { get; set; }
        public string From { get; set; }
        public string To { get; set; }
        public string CHAIR { get; set; }
    }


    public class SEAttendance
    {
        public decimal REQUEST_ID { get; set; }
        public decimal EMP_ID { get; set; }
        public decimal APPROVER_ID { get; set; }
        public string APPROVER_NAME { get; set; }
        public string ATTENDANCE_TYPE { get; set; }
        public string ATTENDANCE_TIME { get; set; }
        public string IN_OUT_LOCATION { get; set; }
        public string IN_OUT_REMARKS { get; set; }
        public string STATUS { get; set; }
        public string ATTENDANCE_STATUS { get; set; }
    }

    public class SEAttendanceList
    {
        public List<SEAttendance> ListOfAttendance { get; set; }

        public SEAttendanceList()
        {
            ListOfAttendance = new List<SEAttendance>();
        }
    }

    public class SEAttendanceRecomposeParam
    {
        public string LOGINID { get; set; }
        public string PASSWORD { get; set; }
        public int IN_ATTENDANCE_TYPE_ID { get; set; }
        public string IN_OUT_TIME { get; set; }
        public int IN_REQUEST_ID { get; set; }
        public int IN_ORG_CODE { get; set; }
        public string IN_OUT_REMARKS { get; set; }
        public string CHAIR { get; set; }
    }

    public class SELeaveApplicationParam
    {
        public string LOGINID { get; set; }
        public string PASSWORD { get; set; }
        public string From { get; set; }
        public string To { get; set; }
        public int LEAVE_TYPE_ID { get; set; }
        public string REMARKS { get; set; }
        public string CHAIR { get; set; }
    }

    public class LeaveApprovalListParam
    {
        public string LOGINID { get; set; }
        public string PASSWORD { get; set; }
        public string CHAIR { get; set; }
    }

    public class SELeaveApplication
    {
        public decimal REQUEST_ID { get; set; }
        public decimal EMP_ID { get; set; }
        public decimal APPROVER_ID { get; set; }
        public string APPROVER_NAME { get; set; }
        public string FROM_DATE { get; set; }
        public string TO_DATE { get; set; }
        public string LEAVE_TYPE { get; set; }
        public string REMARKS { get; set; }
        public string STATUS { get; set; }
    }

    public class SELeaveapplicationList
    {
        public List<SELeaveApplication> ListOfLeaveApplicationSE { get; set; }

        public SELeaveapplicationList()
        {
            ListOfLeaveApplicationSE = new List<SELeaveApplication>();
        }
    }
       

    public class LeaveApprovalMan
    {
        public decimal REQUEST_ID { get; set; }
        public decimal EMP_ID { get; set; }
        public decimal APPROVER_ID { get; set; }
        public string EMP_NAME { get; set; }
        public string EMP_CODE { get; set; }
        public string DIVISION { get; set; }
        public string DEPARTMENT { get; set; }
        public string DESIGNATION { get; set; }
        public string FROM_DATE { get; set; }
        public string TO_DATE { get; set; }
        public string LEAVE_TYPE { get; set; }
        public string REMARKS { get; set; }
        public string STATUS { get; set; }
    }

    public class LeaveApprovalManList
    {
        public List<LeaveApprovalMan> ListOfLeaveApplication { get; set; }

        public LeaveApprovalManList()
        {
            ListOfLeaveApplication = new List<LeaveApprovalMan>();
        }
    }

    public class ManagerLeaveApprovalParam
    {
        public string LOGINID { get; set; }
        public string PASSWORD { get; set; }
        public decimal IN_APPROVER_ID { get; set; }
        public decimal IN_EMP_ID { get; set; }
        public decimal IN_REQUEST_ID { get; set; }
        public string IN_ISAPPROVED { get; set; }
        public string CHAIR { get; set; }
    }

    public class ManagerLeaveApprovalListParam
    {
        public List<ManagerLeaveApprovalParam> ListOfLeaveApprove { get; set; }

        public ManagerLeaveApprovalListParam()
        {
            ListOfLeaveApprove = new List<ManagerLeaveApprovalParam>();
        }
    }

    public class LeaveType
    {
        public decimal ORG_ID { get; set; }
        public decimal ATTEN_ID { get; set; }
        public string ATTEN_TYPE { get; set; }
        public string ATTEN_CODE { get; set; }
        public string ATTEN_DESCRIPTION { get; set; }
    }

    public class LeaveTypeList
    {
        public List<LeaveType> ListOfLeaveType { get; set; }

        public LeaveTypeList()
        {
            ListOfLeaveType = new List<LeaveType>();
        }
        
    }

    public class HlpPlanModel
    {
        public string LOGINID { get; set; }
        public string PASSWORD { get; set; }
        public Int32? HLPNumber { get; set; }
        public string ROLE { get; set; }
        public string PRODUCT_TYPE { get; set; }
        public string PLAN_CODE { get; set; }
        public string CATEGORY { get; set; }
        public string SUB_CATEGORY { get; set; }
        public string PRODUCT { get; set; }
        public string CHAIR { get; set; }
    }
    public class HlpPlanAMC_TYPESModel
    {
        public string AMC_TYPE { get; set; }
        public string AMC_DESCRIPTION { get; set; }
        public string PERIOD { get; set; }
        public string OFFER_FLAG { get; set; }
    }
    public class HlpAmcCategoryModel
    {
        public string LOGINID { get; set; }
        public string PASSWORD { get; set; }
        public string GROUPID { get; set; }
        public string CHAIR { get; set; }
    }
    public class AMCCATEGORYMODEL
    {
        public string AMC_CATEGORY { get; set; }
        
    }
    public class AMCSUBCATEGORYMODEL
    {
        public string AMC_SUB_CAT { get; set; }

    }
    public class ACSMODEL
    {
        public string ACSNO { get; set; }

    }
    public class MANUALMODEL
    {
        public string MANUAL_NO { get; set; }

    }
    public class UploadMissingSrNoModel
    {
        public string LOGINID { get; set; }
        public string PASSWORD { get; set; }
        public string RNPNUMBER { get; set; }
        public string IMAGESERIAL{ get; set; }
        public string ImageSerialNumber { get; set; }
        public string CHAIR { get; set; }
    }

}