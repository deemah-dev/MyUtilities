using Microsoft.Data.SqlClient;
using System.Data;
using System;

namespace CommonDataAccess
{
    public static class CommonCRUD
    {
        public static DataTable GetAll(string ConnectionString, string cmdText)
        {
            SqlConnection connection = new SqlConnection(ConnectionString);
            SqlCommand command = new SqlCommand(cmdText, connection);

            DataTable dataTable = new DataTable();

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dataTable.Load(reader);
                }
                reader.Close();
            }
            catch (Exception)
            {

            }
            finally
            {
                connection.Close();
            }
            return dataTable;
        }

        public static bool ExecuteNonQuery(SqlConnection connection, SqlCommand command, string cmdText)
        {
            int rowAffected = 0;
            bool success = false;
            try
            {
                connection.Open();
                rowAffected = command.ExecuteNonQuery();
                success = (rowAffected > 0);
            }
            catch (Exception)
            {

            }
            finally
            {
                connection.Close();
            }
            return success;
        }

        public static SqlDataReader? ExecuteReader(SqlConnection connection, SqlCommand command)
        {
            SqlDataReader? reader = command.ExecuteReader();
            try
            {
                connection.Open();
                if (!reader.HasRows) reader = null;
            }
            catch (Exception)
            {

            }
            finally
            {
                connection.Close();
            }
            return reader;
        }
    }
}
