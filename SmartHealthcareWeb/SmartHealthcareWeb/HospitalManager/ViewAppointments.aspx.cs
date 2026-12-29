
using System;
using System.Web;
using MongoDB.Driver;
using SmartHealthcareWeb.DataAccess;
using SmartHealthcareWeb.Helpers;

using HospitalModel = SmartHealthcareWeb.Models.Hospital;
using AppointmentModel = SmartHealthcareWeb.Models.Appointment;

namespace SmartHealthcareWeb.HospitalManager
{
    public partial class ViewAppointments : SecurePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Prevent browser caching of protected data.
            Response.Cache.SetCacheability(
                HttpCacheability.NoCache);

            Response.Cache.SetNoStore();

            Response.Cache.SetExpires(
                DateTime.UtcNow.AddDays(-1));

            // Hide appointment details by default.
            gvAppointments.Visible = false;

            try
            {
                // Step 1: Authenticate Hospital Manager.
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
                        "No hospital is associated " +
                        "with your account.");

                    return;
                }

                // Step 3: Require verification of BOTH
                // the manager account and hospital profile.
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
                        "Hospital appointments are not " +
                        "available yet.");

                    return;
                }

                // Step 4: Load appointments only when verified.
                if (!IsPostBack)
                {
                    LoadAppointments(hospital);
                }

                gvAppointments.Visible = true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Hospital appointments error: " + ex);

                Response.StatusCode = 503;

                gvAppointments.Visible = false;

                ShowMessage(
                    "Unable to load hospital appointments.");
            }
        }

        private void LoadAppointments(HospitalModel hospital)
        {
            // Display the logged-in manager's hospital name.
            lblHospitalName.Text =
                Server.HtmlEncode(hospital.HospitalName);

            var appointments = MongoDbContext.Database
                .GetCollection<AppointmentModel>(
                    "Appointments");

            // Only appointments belonging to this hospital.
            var appointmentList = appointments
                .Find(a => a.HospitalId == hospital.Id)
                .SortByDescending(a => a.AppointmentDate)
                .ToList();

            gvAppointments.DataSource = appointmentList;
            gvAppointments.DataBind();
        }

        private void ShowMessage(string message)
        {
            gvAppointments.Visible = false;

            lblMessage.Text =
                Server.HtmlEncode(message);

            lblMessage.CssClass =
                "text-warning d-block mb-3";

            lblMessage.Visible = true;
        }
    }
}
