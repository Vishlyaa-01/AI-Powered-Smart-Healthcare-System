
using System;
using System.Web;
using MongoDB.Driver;
using SmartHealthcareWeb.DataAccess;
using SmartHealthcareWeb.Helpers;

using HospitalModel = SmartHealthcareWeb.Models.Hospital;
using DoctorModel = SmartHealthcareWeb.Models.Doctor;

namespace SmartHealthcareWeb.HospitalManager
{
    public partial class ViewDoctors : SecurePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Prevent caching of protected data.
            Response.Cache.SetCacheability(
                HttpCacheability.NoCache);

            Response.Cache.SetNoStore();

            Response.Cache.SetExpires(
                DateTime.UtcNow.AddDays(-1));

            // Do not display doctor details by default.
            gvDoctors.Visible = false;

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

                // Step 2: Retrieve the manager's hospital.
                var hospitals = MongoDbContext.Database
                    .GetCollection<HospitalModel>(
                        "Hospitals");

                var hospital = hospitals
                    .Find(h => h.ManagerUserId == account.Id)
                    .FirstOrDefault();

                if (hospital == null)
                {
                    ShowMessage(
                        "No hospital is linked to this account.");
                    return;
                }

                // Step 3: Check BOTH verification flags.
                bool isFullyVerified =
                    account.IsActive &&
                    account.IsVerified &&
                    hospital.IsVerified;

                if (!isFullyVerified)
                {
                    lblHospitalName.Text = "";

                    ShowMessage(
                        "Your hospital registration is pending " +
                        "administrator verification. " +
                        "Hospital doctors are not available yet.");
                    return;
                }

                // Step 4: Load doctors only when verified.
                if (!IsPostBack)
                {
                    LoadDoctors(hospital);
                }

                gvDoctors.Visible = true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Hospital doctors error: " + ex);

                Response.StatusCode = 503;

                gvDoctors.Visible = false;

                ShowMessage(
                    "Unable to load hospital doctors.");
            }
        }

        private void LoadDoctors(HospitalModel hospital)
        {
            lblHospitalName.Text =
                Server.HtmlEncode(hospital.HospitalName);

            var doctors = MongoDbContext.Database
                .GetCollection<DoctorModel>(
                    "Doctors");

            // Display only doctors linked to this hospital.
            var doctorList = doctors
                .Find(d => d.HospitalId == hospital.Id)
                .SortBy(d => d.FullName)
                .ToList();

            gvDoctors.DataSource = doctorList;
            gvDoctors.DataBind();
        }

        private void ShowMessage(string message)
        {
            gvDoctors.Visible = false;

            lblMessage.Text =
                Server.HtmlEncode(message);

            lblMessage.CssClass =
                "text-warning d-block mb-3";

            lblMessage.Visible = true;
        }
    }
}
