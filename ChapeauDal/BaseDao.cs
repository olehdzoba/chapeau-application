using System;
using System.Data.SqlClient;
using System.Configuration;
using System.Data;
using ChapeauModel;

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

        private SqlConnection OpenConnection()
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

        private async Task<SqlConnection> OpenConnectionAsync()
        {
            try
            {
                // each async request requires new connection
                SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings["ChapeauDatabase"].ConnectionString);
                await connection.OpenAsync();
                return connection;
            }
            catch
            {
                throw;
            }
        }

        private async void CloseConnectionAsync(SqlConnection asyncConnection)
        {
            await asyncConnection.CloseAsync();
        }

        protected int ExecuteEditQuery(string query, SqlParameter[] sqlParameters)
        {
            SqlCommand command = new SqlCommand();

            try
            {
                command.Connection = OpenConnection();
                command.CommandText = query + "; SELECT SCOPE_IDENTITY();";
                command.Parameters.AddRange(sqlParameters);
                adapter.InsertCommand = command;

                object scalar = command.ExecuteScalar();

                if (DBNull.Value.Equals(scalar)) return -1;
                return decimal.ToInt32((decimal)scalar);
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

        protected async Task<DataTable> ExecuteSelectQueryAsync(string query, params SqlParameter[] sqlParameters)
        {
            SqlCommand command = new SqlCommand();
            DataTable dataTable;
            DataSet dataSet = new DataSet();

            try
            {
                command.Connection = await OpenConnectionAsync();
                command.CommandText = query;
                command.Parameters.AddRange(sqlParameters);
                await command.ExecuteNonQueryAsync();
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
                CloseConnectionAsync(command.Connection);
            }

            return dataTable;
        }

    }
}