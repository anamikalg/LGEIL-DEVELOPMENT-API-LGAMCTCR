using LGAMCTCR.ServiceMethod;
using Newtonsoft.Json.Linq;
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
    public partial class ModelPriceAPI : System.Web.UI.Page
    {
        String LoginId;
        String Password;
        string Model;
        string Role = "";
        OracleConnection conn;
        String CHAIR;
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
                System.IO.Stream objInputStream = Request.InputStream;

                string json = "";
                if (HttpContext.Current.Request.InputStream.Length > 0)
                {
                    HttpContext.Current.Request.InputStream.Position = 0;
                    using (var inputStream = new StreamReader(HttpContext.Current.Request.InputStream))
                    {
                        json = inputStream.ReadToEnd();
                    }
                }
                JObject jsond = JObject.Parse(json);
                LoginId = (string)jsond["LOGINID"];
                Password = (string)jsond["PASSWORD"];
                Model = (string)jsond["MODEL"];
                CHAIR = (string)jsond["CHAIR"];
                if (LoginId != null)
                    LoginId = LoginId;
                else
                {
                    Response.Write("<ERROR>Parameter \"Loginid\" is missing.</ERROR>");
                    return;
                }

                if (Password != null)
                    Password = Password;
                else
                {
                    Response.Write("<ERROR>Parameter \"Password\" is missing.</ERROR>");
                    return;
                }

                if (Model != null)
                    Model = Model;
                else
                {
                    Response.Write("<ERROR>Parameter \"Model Code\" is missing.</ERROR>");
                    return;
                }

                try
                {
                    File.AppendAllText(Server.MapPath("~/XMLFiles/PriceAPI_" + LoginId + ".txt"), "\nRequest : " + Request.QueryString.ToString());
                }
                catch { }
                LoginId = CommonMethod.DcriptLoginid(LoginId, CHAIR);
                Password = CommonMethod.DcriptLoginid(Password, CHAIR);
                bool valid = ValidateLogin(LoginId, Password,  conn);

                if (!valid)
                    Response.Write("<ERROR>Invalid username and/or password. Please enter again.</ERROR>");
                else
                {
                    String XMLDATA = GenerateXMLResponse(conn, Model);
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

        String GenerateXMLResponse(OracleConnection Connection, string modelCode)
        {
            DataTable ModelData = new DataTable();
            OracleCommand cmdModelData = new OracleCommand(@"Select CMATMV.MODEL_CODE,CMATMV.PRODUCT1_CODE,CMAPMV.PRICE,CMATMV.PRODUCT3_CODE," +
                " CMATMV.SERVICE_TECHNICAL_GRADE_CODE,CMAPMV.OFFER_PRICE"
                +" from CSNET_MOBILE_TCR_MST_V CMATMV" +
                " inner join CSNET_MOBILE_AMC_PRICE_MST_V CMAPMV on CMATMV.PRODUCT3_CODE=CMAPMV.PRODUCT_CODE" +
                " and CMATMV.SERVICE_TECHNICAL_GRADE_CODE=CMAPMV.TEHNICAL_GRADE" +
                " where UPPER(CMATMV.STATUS_CODE)='ACTIVE' and UPPER(CMAPMV.ENABLED_FLAG)='Y' " +// and (CMATMV.AMC_TCR_FLAG='1' OR CMATMV.AMC_TCR_FLAG='3')
                @"and CMATMV.MODEL_CODE='" + modelCode + "'" +
                @"ORDER BY CMATMV.PRODUCT1_CODE,CMATMV.MODEL_CODE,CMATMV.MODEL_DESC");

            ModelData = DataClass.GetData(cmdModelData, Connection);

            StringBuilder sb = new StringBuilder();
            //sb.Append("<?xml version=\"1.0\"?>");
            //sb.Append("<SyncData>");
            //sb.Append("<Data Name=\"ModelPrice\">");
            sb.Append(EscapeXmlReservedChar(GetModelDataXML(ModelData)));
            //sb.Append("</Data>");
            //sb.Append("</SyncData>");

            return sb.ToString();
        }

        private string GetModelDataXML(DataTable ModelData)
        {
            StringBuilder sb = new StringBuilder();           

            //sb.Append("<?xml version=\"1.0\"?>");
            //sb.Append("<ModelPriceStatus Name=\"Status\">");

            if (ModelData != null && ModelData.Rows.Count > 0)
            {
                sb.Append("Yes");
            }
            else
            {
                sb.Append("No");
            }

            //sb.Append("</ModelPriceStatus>");

            return sb.ToString();
        }

        string EscapeXmlReservedChar(string str)
        {
            return str.Replace("&", "&amp;").Replace("\"", "&quot;").Replace("'", "&apos;").Replace("<", "&lt;").Replace(">", "&gt;");
        }
    }
}