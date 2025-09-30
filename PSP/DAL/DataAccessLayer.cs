using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

public class DataAccessLayer
{
    // Connection string from the Web.config file
    private string connectionString = ConfigurationManager.ConnectionStrings["connPSP_CHRUCH1"].ToString();

    // Method to execute stored procedure and return a DataTable
    public DataTable ExecuteStoredProcedure(string storedProcedureName, SqlParameter[] parameters)
    {
        DataTable dataTable = new DataTable();

        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            using (SqlCommand cmd = new SqlCommand(storedProcedureName, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                // Add parameters to the command
                if (parameters != null)
                {
                    cmd.Parameters.AddRange(parameters);
                }

                try
                {
                    conn.Open();
                    SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd);
                    dataAdapter.Fill(dataTable);
                }
                catch (Exception ex)
                {
                    // Handle the exception (log, rethrow, etc.)
                    throw new Exception("Error executing stored procedure", ex);
                }
            }
        }

        return dataTable;
    }

    // Method to execute stored procedure that does not return data (e.g., Insert/Update/Delete)
    public int ExecuteNonQueryStoredProcedure(string storedProcedureName, SqlParameter[] parameters)
    {
        int result = 0;

        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            using (SqlCommand cmd = new SqlCommand(storedProcedureName, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                // Add parameters to the command
                if (parameters != null)
                {
                    cmd.Parameters.AddRange(parameters);
                }

                try
                {
                    conn.Open();
                    result = cmd.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    // Handle the exception (log, rethrow, etc.)
                    throw new Exception("Error executing stored procedure", ex);
                }
            }
        }

        return result;
    }
}
