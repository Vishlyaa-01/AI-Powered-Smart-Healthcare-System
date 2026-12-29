
using System;
using System.Web;
using MongoDB.Driver;
using SmartHealthcareWeb.DataAccess;
using SmartHealthcareWeb.Helpers;

using DoctorModel = SmartHealthcareWeb.Models.Doctor;

namespace SmartHealthcareWeb.Doctor
{
    public partial class Dashboard : SecurePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(
                HttpCacheability.NoCache);

            Response.Cache.SetNoStore();

            Response.Cache.SetExpires(
                DateTime.UtcNow.AddDays(-1));

            pnlVerificationPending.Visible = false;
            pnlVerificationApproved.Visible = false;

            try
            {
                var account =
                    AuthorizationHelper.GetAuthorizedUser(
                        Context, "Doctor");

                if (account == null)
                {
                    AuthorizationHelper.RedirectUnauthorized(
                        Context);
                    return;
                }

                var doctors = MongoDbContext.Database
                    .GetCollection<DoctorModel>("Doctors");

                var doctor = doctors
                    .Find(d => d.UserId == account.Id)
                    .FirstOrDefault();

                if (doctor == null)
                {
                    AuthorizationHelper.RedirectUnauthorized(
                        Context);
                    return;
                }

                lblWelcome.Text =
                    "Welcome, " +
                    Server.HtmlEncode(account.FullName) + "!";

                // Display the authenticated doctor's unique code
                lblDoctorCode.Text =
                    Server.HtmlEncode(doctor.DoctorCode ?? "");

                // Both account and Doctor profile
                // must be verified.
                bool isVerified =
                    account.IsVerified &&
                    doctor.IsVerified;

                pnlVerificationPending.Visible =
                    !isVerified;

                pnlVerificationApproved.Visible =
                    isVerified;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Doctor Dashboard error: " + ex);

                Response.StatusCode = 503;

                pnlVerificationPending.Visible = false;
                pnlVerificationApproved.Visible = false;

                lblWelcome.Text =
                    "Dashboard is temporarily unavailable.";
            }
        }
    }
}
