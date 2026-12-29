
using System;
using System.Web;
using MongoDB.Bson;
using MongoDB.Driver;
using SmartHealthcareWeb.DataAccess;
using SmartHealthcareWeb.Helpers;
using SmartHealthcareWeb.Models;

namespace SmartHealthcareWeb.HospitalManager
{
    public partial class Dashboard : SecurePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Prevent caching of protected data.
            Response.Cache.SetCacheability(
                HttpCacheability.NoCache);

            Response.Cache.SetNoStore();

            Response.Cache.SetExpires(
                DateTime.UtcNow.AddDays(-1));

            try
            {
                // Step 1: Verify HospitalManager role.
                var account =
                    AuthorizationHelper.GetAuthorizedUser(
                        Context, "HospitalManager");

                if (account == null)
                {
                    AuthorizationHelper.RedirectUnauthorized(
                        Context);
                    return;
                }

                // Step 2: Load associated hospital.
                if (!IsPostBack)
                {
                    LoadHospitalDetails(account);
                }
            }
            catch (Exception ex)
            {
                HandleError(ex);
            }
        }

        private void LoadHospitalDetails(User account)
        {
            // Retrieve hospital linked to the manager.
            var hospitals = MongoDbContext.Database
                .GetCollection<Hospital>("Hospitals");

            var hospital = hospitals
                .Find(h => h.ManagerUserId == account.Id)
                .FirstOrDefault();

            // Display manager name.
            lblManagerName.Text =
                Server.HtmlEncode(account.FullName);

            if (hospital == null)
            {
                lblHospitalName.Text =
                    "No hospital is associated with this account.";

                lblHospitalCode.Text = "";

                lblVerificationStatus.Text =
                    "Hospital Profile Not Found";

                lblVerificationStatus.CssClass =
                    "text-danger fw-bold";

                return;
            }

            // Display hospital information.
            lblHospitalName.Text =
                Server.HtmlEncode(
                    hospital.HospitalName);

            lblHospitalCode.Text =
                Server.HtmlEncode(
                    hospital.HospitalCode);

            // Step 3: Verify BOTH records.
            bool isFullyVerified =
                account.IsActive &&
                account.IsVerified &&
                hospital.IsVerified;

            // Step 4: Display verification status.
            if (isFullyVerified)
            {
                lblVerificationStatus.Text =
                    "Verified";

                lblVerificationStatus.CssClass =
                    "text-success fw-bold";
            }
            else
            {
                lblVerificationStatus.Text =
                    "Pending Administrator Verification";

                lblVerificationStatus.CssClass =
                    "text-warning fw-bold";
            }
        }

        private void HandleError(Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                "Hospital dashboard error: " + ex);

            Response.StatusCode = 503;

            lblHospitalName.Text =
                "Unable to load hospital details.";

            lblVerificationStatus.Text =
                "Verification status unavailable.";

            lblVerificationStatus.CssClass =
                "text-danger";
        }
    }
}
