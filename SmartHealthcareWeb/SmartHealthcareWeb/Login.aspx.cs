
using System;
using System.Web.Security;
using System.Web.UI;
using SmartHealthcareWeb.Helpers;
using SmartHealthcareWeb.Models;
using SmartHealthcareWeb.Services;

namespace SmartHealthcareWeb
{
    public partial class Login : SecurePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            lblMessage.Visible = false;

            if (!Page.IsValid)
            {
                return;
            }

            string identifier = txtIdentifier.Text
                .Trim()
                .ToUpperInvariant();

            string password = txtPassword.Text;

            // Step 1: Check whether this account is blocked
            if (LoginAttemptHelper.IsBlocked(identifier))
            {
                ShowError(
                    "Too many failed login attempts. " +
                    "Please try again after 15 minutes.");

                return;
            }

            try
            {
                // Step 2: Verify email and password
                AuthenticationService authService =
                    new AuthenticationService();

                User user = authService.AuthenticateUser(identifier, password);

                // Step 3: Record failed login attempts
                if (user == null)
                {
                    bool isNowBlocked =
                        LoginAttemptHelper.RegisterFailure(identifier);

                    if (isNowBlocked)
                    {
                        ShowError(
                            "Too many failed login attempts. " +
                            "Please try again after 15 minutes.");
                    }
                    else
                    {
                        ShowError(
                            "Invalid login code or password, " +
                            "or account is not available.");
                    }

                    return;
                }


                // Step 4: Check supported user roles
                if (user.Role != "Patient" &&
                    user.Role != "Doctor" &&
                    user.Role != "HospitalManager" &&
                    user.Role != "Admin")
                {
                    ShowError(
                        "This account's dashboard is not available yet.");

                    return;
                }



                // Step 5: Reset failed attempts after success
                LoginAttemptHelper.ClearAttempts(identifier);

                // Step 6: Create authentication cookie
                FormsAuthentication.SignOut();

                FormsAuthentication.SetAuthCookie(
                    user.Id.ToString(),
                    false);


                // Step 7: Redirect based on user role
                string dashboardUrl;

                if (user.Role == "Doctor")
                {
                    dashboardUrl = "~/Doctor/Dashboard.aspx";
                }
                else if (user.Role == "HospitalManager")
                {
                    dashboardUrl = "~/HospitalManager/Dashboard.aspx";
                }
                else if (user.Role == "Admin")
                {
                    dashboardUrl = "~/Admin/Dashboard.aspx";
                }
                else
                {
                    dashboardUrl = "~/Patient/Dashboard.aspx";
                }

                Response.Redirect(
                    ResolveUrl(dashboardUrl),
                    false);

                Context.ApplicationInstance.CompleteRequest();
                return;

            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Login error: " + ex);

                ShowError("Login is temporarily unavailable.");
            }
        }

        private void ShowError(string message)
        {
            lblMessage.Text = message;

            lblMessage.CssClass =
                "text-danger small d-block mb-3";

            lblMessage.Visible = true;
        }
    }
}
