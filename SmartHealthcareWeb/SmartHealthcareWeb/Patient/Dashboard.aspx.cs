
using System;
using System.Web.Security;
using System.Web.UI;
using MongoDB.Driver;
using SmartHealthcareWeb.DataAccess;
using SmartHealthcareWeb.Helpers;

namespace SmartHealthcareWeb.Patient
{
    public partial class Dashboard : SecurePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Prevent browser caching of patient data
            Response.Cache.SetCacheability(
                System.Web.HttpCacheability.NoCache);

            Response.Cache.SetNoStore();

            Response.Cache.SetExpires(
                DateTime.UtcNow.AddDays(-1));

            try
            {
                // Step 1: Validate login and Patient role
                var account =
                    AuthorizationHelper.GetAuthorizedUser(
                        Context,
                        "Patient");

                if (account == null)
                {
                    AuthorizationHelper.RedirectUnauthorized(
                        Context);

                    return;
                }

                // Step 2: Retrieve linked patient profile
                var patients = MongoDbContext.Database
                    .GetCollection<SmartHealthcareWeb.Models.Patient>(
                        "Patients");

                var patient = patients
                    .Find(p => p.UserId == account.Id)
                    .FirstOrDefault();

                if (patient == null)
                {
                    AuthorizationHelper.RedirectUnauthorized(
                        Context);

                    return;
                }

                // Step 3: Display patient's name safely
                lblWelcome.Text = "Welcome, " +
                    Server.HtmlEncode(patient.FullName) + "!";

                // Step 4: Display the unique patient code safely
                lblPatientCode.Text =
                    Server.HtmlEncode(patient.PatientCode ?? "");

            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Dashboard error: " + ex);

                Response.StatusCode = 503;

                lblWelcome.Text =
                    "Dashboard is temporarily unavailable.";
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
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
