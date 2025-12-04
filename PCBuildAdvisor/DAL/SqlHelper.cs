using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace PCBuildAdvisor.DAL
{
    public class SqlHelper
    {
        // 1. Connection String (Matches your Web.config)
        private string _connString = ConfigurationManager.ConnectionStrings["PCBuildAdvisorDB"]?.ConnectionString;

        // 2. ExecuteNonQuery (For INSERT, UPDATE, DELETE)
        public int ExecuteNonQuery(string query, SqlParameter[] p, bool isProcedure = true)
        {
            using (SqlConnection conn = new SqlConnection(_connString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.CommandType = isProcedure ? CommandType.StoredProcedure : CommandType.Text;
                    if (p != null) cmd.Parameters.AddRange(p);
                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        // 3. ExecuteDataTable (For SELECT lists)
        public DataTable ExecuteDataTable(string query, SqlParameter[] p, bool isProcedure = true)
        {
            using (SqlConnection conn = new SqlConnection(_connString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.CommandType = isProcedure ? CommandType.StoredProcedure : CommandType.Text;
                    if (p != null) cmd.Parameters.AddRange(p);
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        // 4. ExecuteScalar (For getting a single value, like a new ID)
        public object ExecuteScalar(string query, SqlParameter[] p, bool isProcedure = true)
        {
            using (SqlConnection conn = new SqlConnection(_connString))
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.CommandType = isProcedure ? CommandType.StoredProcedure : CommandType.Text;
                    if (p != null) cmd.Parameters.AddRange(p);
                    conn.Open();
                    return cmd.ExecuteScalar();
                }
            }
        }
    }
}