using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OracleClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LGAMCTCR
{
    public partial class AMCPdfAPI : System.Web.UI.Page
    {
        String LoginId;
        String Password;
        string Role = "";
        OracleConnection conn;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                string ConnectionString = ConfigurationManager.AppSettings["ConnectionString"];
                conn = new OracleConnection(ConnectionString);

                if (conn.State != ConnectionState.Open)
                    conn.Open();
            }
            catch (Exception ex)
            {
                Response.Write("<ERROR>Error in creating connection.</ERROR>");
                return;
            }

            try
            {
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

                try
                {
                    File.AppendAllText(Server.MapPath("~/XMLFiles/Submit_" + LoginId + ".txt"), "\nRequest : " + Request.QueryString.ToString());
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
            }
            catch
            {
                return false;
            }
        }

        String GenerateXMLResponse(OracleConnection Connection)
        {
            DataTable dtLGAMC = new DataTable();
            //OracleCommand cmdLGAMC = new OracleCommand(@"Select LA.CUSTOMERNAME,LA.GROUPID from LG_AMC LA Where  TO_CHAR (LA.RECORDCREATIONTIME, 'MM/DD/YYYY')=TO_CHAR (SYSDATE, 'MM/DD/YYYY')");
            OracleCommand cmdLGAMC = new OracleCommand(@"Select LA.CUSTOMERNAME,LA.GROUPID from LG_AMC LA Where  TO_CHAR (LA.RECORDCREATIONTIME, 'MM/DD/YYYY')=TO_CHAR (SYSDATE, 'MM/DD/YYYY') and LA.LOGINID='" + LoginId + "'");
            dtLGAMC = DataClass.GetData(cmdLGAMC, Connection);

            StringBuilder sb = new StringBuilder();
            sb.Append("<?xml version=\"1.0\"?>");
            sb.Append("<SyncData>");
            sb.Append("<Data Name=\"LGAMC\">");
            sb.Append(EscapeXmlReservedChar(GetTCRTaxListXML(dtLGAMC)));
            sb.Append("</Data>");
            sb.Append("</SyncData>");

            return sb.ToString();
        }

        string EscapeXmlReservedChar(string str)
        {
            return str.Replace("&", "&amp;").Replace("\"", "&quot;").Replace("'", "&apos;").Replace("<", "&lt;").Replace(">", "&gt;");
        }

        String GetTCRTaxListXML(DataTable dtLGAMC)
        {
            //string sPdfFolderPath = ConfigurationManager.AppSettings["PdfFolderPath"];
            string sCreatePdfPath = ConfigurationManager.AppSettings["CreatePdfPath"];
            string sDownloadPdfPath = ConfigurationManager.AppSettings["DownloadPdfPath"];
            //List<string> _lstFileGroupId = new List<string>();

            //foreach (string s in Directory.GetFiles(sPdfFolderPath, "*.pdf").Select(Path.GetFileName))
            //{
            //    _lstFileGroupId.Add(s);
            //}

            StringBuilder sb = new StringBuilder();
            StringBuilder modelList = new StringBuilder();

            sb.Append("<?xml version=\"1.0\"?>");
            sb.Append("<DataList Name=\"LGAMCDataList\">");

            //for (int i = 0; i < _lstFileGroupId.Count; i++)
            //{
            //    for (int j = 0; j < dtLGAMC.Rows.Count; j++)
            //    {
            //        if (_lstFileGroupId[i].Contains(dtLGAMC.Rows[j]["GROUPID"].ToString()))
            //        {
            //            sb.Append("<LGAMC Id=\"" + dtLGAMC.Rows[j]["GROUPID"].ToString() + "\" Name=\"" + sCreatePdfPath + _lstFileGroupId[i] + "\" />");
            //            break;
            //        }
            //    }
            //}

            for (int j = 0; j < dtLGAMC.Rows.Count; j++)
            {
                sb.Append("<LGAMC Id=\"" + dtLGAMC.Rows[j]["CUSTOMERNAME"].ToString() + "\" Name=\"" + sCreatePdfPath + "?groupId=" + dtLGAMC.Rows[j]["GROUPID"].ToString() + "\" DownloadUrl=\"" + sDownloadPdfPath + "?groupId=" + dtLGAMC.Rows[j]["GROUPID"].ToString() + "\"/>");
            }

            sb.Append("</DataList>");

            return sb.ToString();
        }
    }
}