using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.OracleClient;
using System.Configuration;
using System.Data;
using System.Text;
using System.IO;
using Newtonsoft.Json.Linq;
using LGAMCTCR.ServiceMethod;

namespace LGAMCTCR
{
    public partial class SyncPartDetailsNew : System.Web.UI.Page
    {
        String LoginId;
        String Password;
        String resourceId;
        String g_XMLMessageResponse;
        String CHAIR;
        string json = "";
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                string ConnectionString = ConfigurationManager.AppSettings["ConnectionString"];
                OracleConnection conn = new OracleConnection(ConnectionString);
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
                CHAIR = (string)jsond["CHAIR"];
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
                OracleCommand command = new OracleCommand();

                command.Parameters.AddWithValue(":LOGINID", OracleType.VarChar).Value = LoginId.ToUpper();
                command.Parameters.AddWithValue(":PASSWORD", OracleType.VarChar).Value = Password.ToUpper();
                command.CommandText = "Select * From csnet_mobile_user_master_v Where Upper(EMPLOYEE_NO) = :LOGINID and Upper(PASSWORD) = :PASSWORD and Upper(DELETE_FLAG)='F' and Upper(DISABLE_FLAG)='F'";

                DataTable table = DataClass.GetData(command, Conn);

                if (table.Rows.Count > 0)
                    return true;
                else
                    return false;
            }
            catch (Exception ex)
            {
                return false;
            }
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

        string EscapeXmlReservedChar(string str)
        {
            return str.Replace("&", "&amp;").Replace("\"", "&quot;").Replace("'", "&apos;").Replace("<", "&lt;").Replace(">", "&gt;");
        }

        public void GetXML(String LoginId, string ConnectionString, OracleConnection Conn)
        {
            try
            {
                StringBuilder sb = new StringBuilder();

                string qry = "Select PART_NO, PART_DESC, TAX_RATE, UNIT_PRICE,EXCLUSION_FLAG,ACS_FLAG,MANU_FLAG from CSNET_MOBILE_PART_MASTER_V"; //,ACS_FLAG,MANU_FLAG

                OracleCommand Cmd = new OracleCommand(qry);
                DataTable dt = new DataTable();
                dt = DataClass.GetData(Cmd, Conn);

                sb.Append("<?xml version=\"1.0\"?>");
                sb.Append("<PartDetails>");

                if (dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        string PART_NO = dt.Rows[i]["PART_NO"].ToString();
                        string PART_DESC = dt.Rows[i]["PART_DESC"].ToString();
                        string TAX_RATE = dt.Rows[i]["TAX_RATE"].ToString();
                        string UNIT_PRICE = dt.Rows[i]["UNIT_PRICE"].ToString();
                        string EXCLUSION_FLAG = dt.Rows[i]["EXCLUSION_FLAG"].ToString();
                        string ACS_FLAG = dt.Rows[i]["ACS_FLAG"].ToString();
                        string MANU_FLAG = dt.Rows[i]["MANU_FLAG"].ToString();

                        sb.Append("<Row ID=\"" + EscapeXmlReservedChar((i + 1).ToString()) + "\" ");
                        sb.Append("PART_NO=\"" + EscapeXmlReservedChar(PART_NO) + "\" ");
                        sb.Append("PART_DESC=\"" + EscapeXmlReservedChar(PART_DESC) + "\" ");
                        sb.Append("TAX_RATE=\"" + EscapeXmlReservedChar(TAX_RATE) + "\" ");
                        sb.Append("UNIT_PRICE=\"" + EscapeXmlReservedChar(UNIT_PRICE) + "\" ");
                        sb.Append("EXCLUSION_FLAG=\"" + EscapeXmlReservedChar(EXCLUSION_FLAG) + "\" ");
                        sb.Append("ACS_FLAG=\"" + EscapeXmlReservedChar(ACS_FLAG) + "\" ");
                        sb.Append("MANU_FLAG=\"" + EscapeXmlReservedChar(MANU_FLAG) + "\"/>");
                    }

                    sb.Append("</PartDetails>");
                    Response.Write(sb.ToString());
                }
                else
                {
                    sb.Append("</PartDetails>");
                    Response.Write(sb.ToString());
                }
            }
            catch (Exception ex)
            {
                ErrorMessageXML(ex.Message.ToString());
            }
        }
    }
}