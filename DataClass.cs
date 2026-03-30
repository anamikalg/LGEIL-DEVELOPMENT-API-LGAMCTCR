using System;
using System.Data;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Data.OracleClient;

namespace LGAMCTCR
{
    public class DataClass
    {
        public DataClass()
        { }

        /// <summary>
        /// Execute the sql command and return the data table
        /// </summary>
        /// <param name="strCommand">get a SqlCommand</param>
        /// <returns>DataTable dt</returns>
        public static DataTable GetData(OracleCommand strCommand, OracleConnection Connection)
        {
            OracleConnection connection = null;
            try
            {
                connection = Connection;
                strCommand.Connection = connection;
                OracleDataAdapter dataAdapter = new OracleDataAdapter(strCommand);
                DataTable dt = new DataTable();
                dataAdapter.Fill(dt);
                return dt;  
            }
            catch (Exception ex)
            {
                throw ex;
            }
            //finally
            //{
            //    if (connection != null)
            //    {
            //        connection.Close();
            //    }
            //}
        }

        /// <summary>
        /// Executes a transaction on a sql server database
        /// </summary>
        /// <param name="sqlCommands">
        /// The array of sql commands to execute
        /// </param>
        public static bool ExecuteTransaction(OracleCommand[] Commands, OracleConnection connection)
        {
            bool commandSucceed = false;
            OracleTransaction transaction = null;
            try
            {
                if (connection.State != ConnectionState.Open)
                    connection.Open();

                transaction = connection.BeginTransaction();

                for (int i = 0; i < Commands.Length; i++)
                {
                    Commands[i].Connection = connection;
                    Commands[i].Transaction = transaction;
                    Commands[i].ExecuteNonQuery();
                }
                commandSucceed = true;
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                commandSucceed = false;
                throw ex;
            }
            finally
            {
                if (transaction != null)
                    transaction.Commit();

                if (connection != null)
                {
                    connection.Close();
                }
            }
            return commandSucceed;
        }

        public static object ExecuteScalarCommand(OracleCommand cmd, OracleConnection connection)
        {
            Object result;
            try
            {
                cmd.Connection = connection;
                cmd.CommandTimeout = 150;
                result = cmd.ExecuteScalar();
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Executes the non-query
        /// </summary>
        /// <param name="strCommand">The non-query sql command to execute</param>
        public static void ExecuteNonQuery(OracleCommand strCommand, OracleConnection connection)
        {
            try
            {
                strCommand.Connection = connection;
                OracleCommand command = new OracleCommand(strCommand.CommandText, connection);
                command.CommandTimeout = 150;
                command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                //if (connection != null)
                //{
                //    connection.Close();
                //}
            }
        }


        /// <summary>
        /// Execute the sql command and return the data table
        /// </summary>
        /// <param name="strCommand">get a SqlCommand</param>
        /// <returns>DataTable dt</returns>
        public static DataTable GetDataTable(OracleCommand strCommand, string ConnString)
        {
            OracleConnection connection = null;
            try
            {
                connection = CreateConnection(ConnString);
                strCommand.Connection = connection;
                OracleDataAdapter dataAdapter = new OracleDataAdapter(strCommand);
                DataTable dt = new DataTable();
                dataAdapter.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (connection != null)
                {
                    connection.Close();
                }
            }
        }


        /// <summary>
        /// Execute the sql command and return the data table
        /// </summary>
        /// <param name="strCommand">get a SqlCommand</param>
        /// <returns>DataTable dt</returns>
        public static DataSet GetDataSet(OracleCommand strCommand, string ConnString)
        {
            OracleConnection connection = null;
            try
            {
                connection = CreateConnection(ConnString);
                strCommand.Connection = connection;
                OracleDataAdapter dataAdapter = new OracleDataAdapter(strCommand);
                DataSet dt = new DataSet();
                dataAdapter.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (connection != null)
                {
                    connection.Close();
                }
            }
        }

       

        /// <summary>
        /// Executes the non-query
        /// </summary>
        /// <param name="strCommand">The non-query sql command to execute</param>
        public static void CustomExecuteNonQuery(OracleCommand strCommand, string ConnString)
        {
            OracleConnection connection = null;
            try
            {
                connection = CreateConnection(ConnString);
                strCommand.Connection = connection;
                OracleCommand command = new OracleCommand(strCommand.CommandText, connection);
                command.CommandTimeout = 150;
                command.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (connection != null)
                {
                    connection.Close();
                }
            }
        }



     

        public static OracleConnection CreateConnection(string ConnectionString)
        {
            OracleConnection conn = new OracleConnection(ConnectionString);
            if (conn.State != ConnectionState.Open)
                conn.Open();
            return conn;
        }

        public static OracleConnection CloseConnection(string ConnectionString)
        {
            OracleConnection conn = new OracleConnection(ConnectionString);
            if (conn.State == ConnectionState.Open)
                conn.Close();
            return conn;
        }

    }
}
