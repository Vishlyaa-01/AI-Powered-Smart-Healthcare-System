
using System;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using SmartHealthcareWeb.Helpers;

namespace SmartHealthcareWeb
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            bool isLoggedIn =
                Context.User != null &&
                Context.User.Identity.IsAuthenticated;

            lnkLogin.Visible = !isLoggedIn;
            lnkRegister.Visible = !isLoggedIn;

            lnkDashboard.Visible = false;
            btnNavLogout.Visible = isLoggedIn;

            if (isLoggedIn)
            {
                try
                {
                    // Check Patient role.
                    var patientAccount =
                        AuthorizationHelper.GetAuthorizedUser(
                            Context, "Patient");

                    if (patientAccount != null)
                    {
                        lnkDashboard.NavigateUrl =
                            "~/Patient/Dashboard.aspx";

                        lnkDashboard.Visible = true;
                    }
                    else
                    {
                        // Check Doctor role.
                        var doctorAccount =
                            AuthorizationHelper.GetAuthorizedUser(
                                Context, "Doctor");

                        if (doctorAccount != null)
                        {
                            lnkDashboard.NavigateUrl =
                                "~/Doctor/Dashboard.aspx";

                            lnkDashboard.Visible = true;
                        }
                        else
                        {
                            // Check Hospital Manager role.
                            var managerAccount =
                                AuthorizationHelper.GetAuthorizedUser(
                                    Context, "HospitalManager");

                            if (managerAccount != null)
                            {
                                lnkDashboard.NavigateUrl =
                                    "~/HospitalManager/Dashboard.aspx";

                                lnkDashboard.Visible = true;
                            }
                            else
                            {
                                var adminAccount =
                                    AuthorizationHelper.GetAuthorizedUser(
                                        Context, "Admin");

                                if (adminAccount != null)
                                {
                                    lnkDashboard.NavigateUrl =
                                        "~/Admin/Dashboard.aspx";

                                    lnkDashboard.Visible = true;
                                }
                            }

                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine(
                        "Navbar authorization error: " + ex);
                }
            }
        }

        protected void btnNavLogout_Click(object sender, EventArgs e)
        {
            FormsAuthentication.SignOut();

            Session.Clear();
            Session.Abandon();

            Response.Redirect(
                ResolveUrl("~/Login.aspx"),
                false);

            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
