using System;
using System.Web.UI;
using PCBuildAdvisor.DAL;
using PCBuildAdvisor.Models;

namespace PCBuildAdvisor.Web_Pages
{
    public partial class Login : Page
    {
        // 1. Initialize the Data Access Layer
        UserDAL userDAL = new UserDAL();

        protected void Page_Load(object sender, EventArgs e)
        {
            // If user is already logged in, kick them to the Build page
            if (Session["UserID"] != null)
            {
                Response.Redirect("Build.aspx");
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string pass = txtPassword.Text.Trim();

            // 2. Call the Login Method from UserDAL
            User user = userDAL.LoginUser(email, pass);

            if (user != null)
            {
                // 3. SUCCESS: Save User Info to Session Memory
                Session["UserID"] = user.UserID;
                Session["UserEmail"] = user.Email;
                Session["IsAdmin"] = user.IsAdmin;

                // 4. Redirect based on Role
                if (user.IsAdmin)
                {
                    Response.Redirect("~/Admin/Dashboard.aspx");
                }
                else
                {
                    Response.Redirect("Build.aspx");
                }
            }
            else
            {
                // 5. FAILURE: Show Alert
                string script = "alert('Invalid Email or Password');";
                ScriptManager.RegisterStartupScript(this, GetType(), "LoginFail", script, true);
            }
        }
    }
}   