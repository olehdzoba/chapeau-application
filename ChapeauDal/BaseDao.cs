using System;
using System.Data.SqlClient;
using System.Configuration;
using System.Data;

namespace ChapeauDAL
{
    public abstract class BaseDao
    {
        private SqlDataAdapter adapter;
        private SqlConnection connection;

        public BaseDao()
        {
            connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ChapeauDatabase"].ConnectionString);
            adapter = new SqlDataAdapter();
        }

        protected SqlConnection OpenConnection()
        {
            try
            {
                if (connection.State == ConnectionState.Closed || connection.State == ConnectionState.Broken)
                {
                    connection.Open();
                }
            }
            catch
            {
                throw;
            }
            return connection;
        }

        private void CloseConnection()
        {
            connection.Close();
        }

        protected object ExecuteEditQuery(string query, SqlParameter[] sqlParameters, bool isReturningId = false)
        {
            SqlCommand command = new SqlCommand();

            try
            {
                command.Connection = OpenConnection();
                command.CommandText = isReturningId ? query + "; SELECT SCOPE_IDENTITY();" : query;
                command.Parameters.AddRange(sqlParameters);
                adapter.InsertCommand = command;

                if (isReturningId) return command.ExecuteScalar();
                
                command.ExecuteNonQuery();
                return null;
            }
            catch
            {
                throw;
            }
            finally
            {
                CloseConnection();
            }
        }

        protected DataTable ExecuteSelectQuery(string query, params SqlParameter[] sqlParameters)
        {
            SqlCommand command = new SqlCommand();
            DataTable dataTable;
            DataSet dataSet = new DataSet();

            try
            {
                command.Connection = OpenConnection();
                command.CommandText = query;
                command.Parameters.AddRange(sqlParameters);
                command.ExecuteNonQuery();
                adapter.SelectCommand = command;
                adapter.Fill(dataSet);
                dataTable = dataSet.Tables[0];
            }
            catch
            {
                throw;
            }
            finally
            {
                CloseConnection();
            }

            return dataTable;
        }
    }
}