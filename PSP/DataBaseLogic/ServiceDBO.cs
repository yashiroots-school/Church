using PSP.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace PSP.DataBaseLogic
{
    public class ServiceDBO
    {
        static string connectionStringName;
        private int id;
        private int v;

        public ServiceDBO(string coonectionName, int type)
        {

            if (type == 0)
            {


                switch (coonectionName)
                {
                    case "1":
                        connectionStringName = "connPSP_CHRUCH1";
                        break;
                    case "2":
                        connectionStringName = "connPSP_CHRUCH2";
                        break;
                    case "3":
                        connectionStringName = "connPSP_CHRUCH3";
                        break;
                    case "4":
                        connectionStringName = "connPSP_CHRUCH4";
                        break;
                    default:
                        connectionStringName = "connPSP_CHRUCH5";
                        break;

                }
            }
            else if (type == 1)
            {

            }
            else
            {

            }
        }

        public ServiceDBO(int id, int v)
        {
            this.id = id;
            this.v = v;
        }

        public DataTable ReturnDataTable(string SQL, string TableName)
        {
            SqlConnection con = new SqlConnection();
            con = new SqlConnection(ConfigurationManager.ConnectionStrings[connectionStringName].ConnectionString);


            //Dim con As New SqlConnection(objCon.TempConnection())
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            SqlDataAdapter objDa = new SqlDataAdapter(SQL, con);
            DataSet objDs = new DataSet();
            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }
            try
            {
                objDa.Fill(objDs, TableName);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                throw (new Exception(ex.Message));
            }
            finally
            {
                objDa.Dispose();
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
            return (objDs.Tables[0]);
        }

        //public DataTable Return_DataTable(string SP_Name, SqlParameter[] param)
        // {

        //    try
        //    {
        //        SqlConnection con = new SqlConnection();
        //        con = new SqlConnection(ConfigurationManager.ConnectionStrings["connPSP_CHRUCH1"].ConnectionString);
        //        if ((con.State == ConnectionState.Closed))
        //        {
        //            con.Open();
        //        }
        //        SqlCommand comm = new SqlCommand(SP_Name, con);
        //        comm.CommandType = CommandType.StoredProcedure;
        //        if ((param.Length > 0))
        //        {
        //            int i = 0;
        //            while ((i <= param.Length - 1))
        //            {
        //                comm.Parameters.Add(param[i]);
        //                i = i + 1;
        //            }
        //        }
        //        SqlDataAdapter da = new SqlDataAdapter();
        //        DataTable dt_spp = new DataTable();

        //        da.SelectCommand = comm;
        //        da.Fill(dt_spp);

        //        con.Close();
        //        dt_spp.Dispose();
        //        return dt_spp;
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLogException.LogError(ex);
        //        return null;
        //    }
        //}
        public DataTable Return_DataTable(string SP_Name, SqlParameter[] param)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["connPSP_CHRUCH1"].ConnectionString))
                {
                    con.Open();
                    using (SqlCommand comm = new SqlCommand(SP_Name, con))
                    {
                        comm.CommandType = CommandType.StoredProcedure;

                        // Null check for param
                        if (param != null && param.Length > 0)
                        {
                            foreach (var p in param)
                            {
                                comm.Parameters.Add(p);
                            }
                        }

                        using (SqlDataAdapter da = new SqlDataAdapter(comm))
                        {
                            DataTable dt_spp = new DataTable();
                            da.Fill(dt_spp);
                            return dt_spp;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return new DataTable(); // return empty table instead of null
            }
        }


        public DataTable Return_DataTable(string SP_Name)
        {
            SqlConnection con = new SqlConnection();
            con = new SqlConnection(ConfigurationManager.ConnectionStrings[connectionStringName].ConnectionString);
            if ((con.State == ConnectionState.Closed))
            {
                con.Open();
            }
            SqlCommand comm = new SqlCommand(SP_Name, con);
            comm.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter da = new SqlDataAdapter();
            DataTable dt_spp = new DataTable();
            da.SelectCommand = comm;
            da.Fill(dt_spp);
            con.Close();
            dt_spp.Dispose();
            return dt_spp;
        }

        public int InsetUpdateDeleteRecord(string SP_Name, SqlParameter[] param)
        {
            int count = 0;
            try
            {
                SqlConnection con = new SqlConnection();
                con = new SqlConnection(ConfigurationManager.ConnectionStrings[connectionStringName].ConnectionString);
                if ((con.State == ConnectionState.Closed))
                {
                    con.Open();
                }
                SqlCommand comm = new SqlCommand(SP_Name, con);
                comm.CommandType = CommandType.StoredProcedure;
                if ((param.Length > 0))
                {
                    int i = 0;
                    while ((i <= param.Length - 1))
                    {
                        comm.Parameters.Add(param[i]);
                        i = i + 1;
                    }
                }

                count = comm.ExecuteNonQuery();

                return count;
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return count;
            }
        }

        public int InsetUpdateDeleteRecordOutput(string SP_Name, SqlParameter[] param)
        {
            int count = 0;
            try
            {
                SqlConnection con = new SqlConnection();
                con = new SqlConnection(ConfigurationManager.ConnectionStrings[connectionStringName].ConnectionString);
                if ((con.State == ConnectionState.Closed))
                {
                    con.Open();
                }
                SqlCommand comm = new SqlCommand(SP_Name, con);
                comm.CommandType = CommandType.StoredProcedure;
                if ((param.Length > 0))
                {
                    int i = 0;
                    while ((i <= param.Length - 1))
                    {
                        comm.Parameters.Add(param[i]);
                        i = i + 1;
                    }
                }

                count = comm.ExecuteNonQuery();
                string id = count.ToString();
                if (comm.Parameters["@id"].Value.ToString() != 0.ToString())
                {
                    id = comm.Parameters["@id"].Value.ToString();
                }
                return Convert.ToInt32(id);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return count;
            }
        }

        public DataSet Return_DataSet(string SP_Name, SqlParameter[] param)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings[connectionStringName].ConnectionString))
                {
                    con.Open();

                    using (SqlCommand comm = new SqlCommand(SP_Name, con))
                    {
                        comm.CommandType = CommandType.StoredProcedure;

                        if (param != null && param.Length > 0)
                        {
                            comm.Parameters.AddRange(param);
                        }

                        using (SqlDataAdapter da = new SqlDataAdapter(comm))
                        {
                            DataSet ds = new DataSet();
                            da.Fill(ds);
                            return ds;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                return null;
            }
        }

        public DataTable ReturnDataTable(string SQL)
        {
            SqlConnection con = new SqlConnection();
            con = new SqlConnection(ConfigurationManager.ConnectionStrings[connectionStringName].ConnectionString);


            //Dim con As New SqlConnection(objCon.TempConnection())
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            SqlDataAdapter objDa = new SqlDataAdapter(SQL, con);
            DataTable objDs = new DataTable();
            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }
            try
            {
                objDa.Fill(objDs);
            }
            catch (Exception ex)
            {
                ErrorLogException.LogError(ex);
                throw (new Exception(ex.Message));
            }
            finally
            {
                objDa.Dispose();
                if (con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
            return objDs;
        }
        public bool UpdateModulePermissions(List<RoleModulePermission> permissions, int roleId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(ConfigurationManager.ConnectionStrings[connectionStringName].ConnectionString))
                {
                    using (SqlCommand command = new SqlCommand("dbo.UpdateRoleModulePermissions", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        // Add RoleId parameter
                        command.Parameters.AddWithValue("@RoleId", roleId);

                        // Convert permissions list to DataTable
                        DataTable permissionsTable = ToDataTable(permissions);

                        // Add DataTable as a table-valued parameter
                        SqlParameter tableParam = command.Parameters.AddWithValue("@Permissions", permissionsTable);
                        tableParam.SqlDbType = SqlDbType.Structured;
                        tableParam.TypeName = "dbo.RoleModulePermissionType"; // The name of the table type created in SQL Server

                        // Open connection and execute the command
                        connection.Open();
                        int result = command.ExecuteNonQuery();
                        return result > 0; // Indicate success if rows affected
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the exception (consider using a logging framework)
                Console.WriteLine(ex.Message);
                return false; // Indicate failure
            }
        }
        public static DataTable ToDataTable(List<RoleModulePermission> permissions)
        {
            DataTable table = new DataTable();
            table.Columns.Add("RoleId", typeof(int));
            table.Columns.Add("ModuleId", typeof(int));
            table.Columns.Add("View", typeof(bool));
            table.Columns.Add("Add", typeof(bool));
            table.Columns.Add("Edit", typeof(bool));
            table.Columns.Add("Delete", typeof(bool));

            foreach (var permission in permissions)
            {
                table.Rows.Add(permission.RoleId, permission.ModuleId, permission.View, permission.Add, permission.Edit, permission.Delete);
            }

            return table;
        }
    }
}