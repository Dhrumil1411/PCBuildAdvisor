using System;
using System.Data;
using System.Data.SqlClient;
using PCBuildAdvisor.Models;

namespace PCBuildAdvisor.DAL
{
    public class UserDAL
    {
        private SqlHelper _db = new SqlHelper();

        // 1. Register User
        public bool RegisterUser(User user)
        {
            SqlParameter[] p = new SqlParameter[]
            {
                // Must match User_SP.sql parameters exactly
                new SqlParameter("@User_Email", user.Email),
                new SqlParameter("@User_Password", user.Password),
                new SqlParameter("@User_IsAdmin", user.IsAdmin)
            };

            // Must match User_SP.sql Procedure Name
            int newId = Convert.ToInt32(_db.ExecuteScalar("sp_User_Insert", p));
            return newId > 0;
        }

        public User LoginUser(string email, string password)
        {
            string query = "SELECT * FROM [User] WHERE User_Email = @Email AND User_Password = @Password";

            SqlParameter[] p = new SqlParameter[]
            {
                new SqlParameter("@Email", email),
                new SqlParameter("@Password", password)
            };

            DataTable dt = _db.ExecuteDataTable(query, p, false);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                return new User
                {
                    UserID = Convert.ToInt32(row["User_ID"]),
                    Email = row["User_Email"].ToString(),
                    IsAdmin = Convert.ToBoolean(row["User_IsAdmin"])
                };
            }
            return null;
        }
    }
}