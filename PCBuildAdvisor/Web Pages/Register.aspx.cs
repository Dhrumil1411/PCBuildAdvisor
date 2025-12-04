using System;
using System.Web.UI;
using PCBuildAdvisor.DAL;
using PCBuildAdvisor.Models;

namespace PCBuildAdvisor.Web_Pages
{
    public partial class Register : Page
    {
        UserDAL userDAL = new UserDAL();

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            string email = txtRegEmail.Text.Trim();
            string pass = txtRegPassword.Text.Trim();
            string confirmPass = txtConfirmPassword.Text.Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(pass))
            {
                ShowAlert("Please fill in all fields.");
                return;
            }

            if (pass != confirmPass)
            {
                ShowAlert("Passwords do not match!");
                return;
            }

            User newUser = new User();
            newUser.Email = email;
            newUser.Password = pass;
            newUser.IsAdmin = false; // Default is User

            try
            {
                bool isSuccess = userDAL.RegisterUser(newUser);

                if (isSuccess)
                {
                    string script = "alert('Account created successfully! Redirecting to Login...'); window.location='Login.aspx';";
                    ScriptManager.RegisterStartupScript(this, GetType(), "SuccessScript", script, true);
                }
                else
                {
                    ShowAlert("Registration failed. Email might already exist.");
                }
            }
            catch (Exception ex)
            {
                ShowAlert("Database Error: " + ex.Message.Replace("'", ""));
            }
        }

        private void ShowAlert(string message)
        {
            string script = "alert('" + message + "');";
            ScriptManager.RegisterStartupScript(this, GetType(), "AlertScript", script, true);
        }
    }
}