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

namespace LGAMCTCR
{
    public partial class SyncAssetConf : System.Web.UI.Page
    {
        String LoginId;
        String Password;
        String resourceId;
        String g_XMLMessageResponse;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                string ConnectionString = ConfigurationManager.AppSettings["ConnectionString"];
                OracleConnection conn = new OracleConnection(ConnectionString);

                if (Request.QueryString["LoginId"] != null)
                    LoginId = Request.QueryString["LoginId"];
                else
                {
                    Response.Write("<ERROR>Parameter \"Loginid\" is missing.</ERROR>");
                    return;
                }

                if (Request.QueryString["Password"] != null)
                    Password = Request.QueryString["Password"];
                else
                {
                    Response.Write("<ERROR>Parameter \"Password\" is missing.</ERROR>");
                    return;
                }

                bool valid = ValidateLogin(LoginId, Password, conn);
                //bool valid = true;

                if (valid)
                {
                    GetXML(LoginId.ToUpper(), ConnectionString, conn);
                }
                else
                {
                    Response.Write(getErrorMessage("Invalid username and/or password. Please enter again."));
                }

            }
            catch (Exception ex)
            {
                File.AppendAllText(Server.MapPath("~/Logs/SyncAssetConf.txt"), "\nException : " + ex.Message.ToString() + "\nRecord : " + LoginId + "," + ex.Message + ",," + LoginId);
                ErrorMessageXML(ex.Message.ToString());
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


        public void GetXML(String LoginId, string ConnectionString, OracleConnection Conn)
        {
            try
            {
                StringBuilder sb = new StringBuilder();

                //string qry = "SELECT * FROM (Select RN.NOTIFICATION from Resource_Notifications rn" +
                //             " Where RN.RESOURCEID=:RESOURCEID" +
                //             " order by RN.CREATION_DATE desc) Where rownum<=20";

                //OracleCommand Cmd = new OracleCommand(qry);
                //Cmd.Parameters.AddWithValue(":RESOURCEID", OracleType.VarChar).Value = LoginId;

                string qry = "select rec_id, asset_code, asset_name, alloc_qty, ok_qty, defect_qty" +
                            " from CSNET_LGC_ASSET_CNFM_v where engg_code=:RESOURCEID and active_batch = 'Y'" +
                            " order by asset_code";

                OracleCommand Cmd = new OracleCommand(qry);
                Cmd.Parameters.AddWithValue(":RESOURCEID", OracleType.VarChar).Value = LoginId;
                DataTable dt = new DataTable();
                dt = DataClass.GetData(Cmd, Conn);

                sb.Append("<?xml version=\"1.0\"?>");
                sb.Append("<AssetConf>");

                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        string rec_id = dt.Rows[i]["rec_id"].ToString();
                        string asset_code = dt.Rows[i]["asset_code"].ToString();
                        string asset_name = dt.Rows[i]["asset_name"].ToString();
                        string alloc_qty = dt.Rows[i]["alloc_qty"].ToString();
                        string ok_qty = dt.Rows[i]["ok_qty"].ToString();
                        string defect_qty = dt.Rows[i]["defect_qty"].ToString();

                        sb.Append("<Row ID=\"" + EscapeXmlReservedChar((i + 1).ToString()) + "\" ");
                        sb.Append("rec_id=\"" + EscapeXmlReservedChar(rec_id) + "\" ");
                        sb.Append("assect_code=\"" + EscapeXmlReservedChar(asset_code) + "\" ");
                        sb.Append("assect_name=\"" + EscapeXmlReservedChar(asset_name) + "\" ");
                        sb.Append("alloc_qty=\"" + EscapeXmlReservedChar(alloc_qty) + "\" ");
                        sb.Append("ok_qty=\"" + EscapeXmlReservedChar(ok_qty) + "\" ");
                        sb.Append("defect_qty=\"" + EscapeXmlReservedChar(defect_qty) + "\"/>");
                        
                    }

                    sb.Append("</AssetConf>");
                    Response.Write(sb.ToString());
                }
                else
                {
                    sb.Append("</AssetConf>");
                    Response.Write(sb.ToString());
                }
            }
            catch (Exception ex)
            {
                ErrorMessageXML(ex.Message.ToString());
            }
        }

        string EscapeXmlReservedChar(string str)
        {
            return str.Replace("&", "&amp;").Replace("\"", "&quot;").Replace("'", "&apos;").Replace("<", "&lt;").Replace(">", "&gt;");
        }

        private string getErrorMessage(String Message)
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("<?xml version=\"1.0\"?>");
            sb.Append("<ServerResponse>");
            sb.Append("<Result>");
            sb.Append("FAIL");
            sb.Append("</Result>");
            sb.Append("<Message>" + Message);
            sb.Append("</Message>");
            sb.Append("<Dashboard>");
            sb.Append("</Dashboard>");
            sb.Append("<Processes>");
            sb.Append("</Processes>");
            sb.Append("<Mobile>");
            sb.Append("</Mobile>");
            sb.Append("</ServerResponse>");

            return sb.ToString();
        }

        private void ErrorMessageXML(String Message)
        {
            g_XMLMessageResponse = "<ERROR>" + Message + "</ERROR>";
        }

        private string[] getProfile(string LoginId, OracleConnection Conn)
        {
            try
            {
                OracleCommand command = new OracleCommand(" Select USERTYPE from SSEMS_AM_LOGIN_VIEW Where Upper(resourceuserId) = :resourceid");
                command.Parameters.AddWithValue(":resourceid", OracleType.VarChar).Value = LoginId;

                DataTable table1 = DataClass.GetData(command, Conn);
                string[] Data = new String[2];

                if (table1.Rows.Count > 0)
                {
                    Data[0] = LoginId;
                    Data[1] = table1.Rows[0]["USERTYPE"].ToString();
                }
                return Data;
            }
            catch (Exception e)
            {
                ErrorMessageXML(e.Message.ToString());
                return null;
            }
        }

        private string getResourceId(string LoginId, OracleConnection conn)
        {
            string resourceUserId = "";
            try
            {
                OracleCommand command = new OracleCommand("Select RESOURCEID,MOBILENUMBER From TB_RESOURCE_MOBILE_V Where Upper(RESOURCEUSERID) = '" + LoginId.ToUpper() + "'");
                DataTable table = DataClass.GetData(command, conn);

                if (table.Rows.Count > 0)
                {
                    resourceUserId = table.Rows[0]["RESOURCEID"].ToString();
                }
                else
                    return "0";

                return resourceUserId;

            }
            catch (Exception e)
            {
                ErrorMessageXML(e.Message.ToString());
                return "0";
            }
        }
    }
}
