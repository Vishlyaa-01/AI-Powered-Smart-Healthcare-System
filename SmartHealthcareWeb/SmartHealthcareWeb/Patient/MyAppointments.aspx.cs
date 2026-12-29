
using System;
using System.Web;
using MongoDB.Driver;
using SmartHealthcareWeb.DataAccess;
using SmartHealthcareWeb.Helpers;

using PatientModel = SmartHealthcareWeb.Models.Patient;
using AppointmentModel =
    SmartHealthcareWeb.Models.Appointment;

namespace SmartHealthcareWeb.Patient
{
    public partial class MyAppointments : SecurePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(
                HttpCacheability.NoCache);

            Response.Cache.SetNoStore();

            Response.Cache.SetExpires(
                DateTime.UtcNow.AddDays(-1));

            try
            {
                // Only allow authenticated Patients.
                var account =
                    AuthorizationHelper.GetAuthorizedUser(
                        Context, "Patient");

                if (account == null)
                {
                    AuthorizationHelper.RedirectUnauthorized(
                        Context);
                    return;
                }

                // Find Patient profile using the login account.
                var patients = MongoDbContext.Database
                    .GetCollection<PatientModel>("Patients");

                var patient = patients
                    .Find(p => p.UserId == account.Id)
                    .FirstOrDefault();

                if (patient == null)
                {
                    AuthorizationHelper.RedirectUnauthorized(
                        Context);
                    return;
                }

                if (!IsPostBack)
                {
                    LoadAppointments(patient.Id);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Patient appointment history error: " + ex);

                Response.StatusCode = 503;

                gvMyAppointments.Visible = false;

                lblMessage.Text =
                    "Unable to load your appointments.";

                lblMessage.CssClass =
                    "text-danger d-block mb-3";

                lblMessage.Visible = true;
            }
        }

        private void LoadAppointments(
            MongoDB.Bson.ObjectId patientId)
        {
            var appointments = MongoDbContext.Database
                .GetCollection<AppointmentModel>(
                    "Appointments");

            // Retrieve only this Patient's appointments.
            var appointmentList = appointments
                .Find(a => a.PatientId == patientId)
                .SortByDescending(a => a.AppointmentDate)
                .ToList();

            gvMyAppointments.DataSource = appointmentList;
            gvMyAppointments.DataBind();
        }
    }
}
