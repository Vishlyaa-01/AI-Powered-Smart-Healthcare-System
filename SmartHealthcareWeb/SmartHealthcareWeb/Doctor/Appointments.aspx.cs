
using System;
using System.Web;
using System.Web.UI.WebControls;
using MongoDB.Bson;
using MongoDB.Driver;
using SmartHealthcareWeb.DataAccess;
using SmartHealthcareWeb.Helpers;

using DoctorModel = SmartHealthcareWeb.Models.Doctor;
using AppointmentModel = SmartHealthcareWeb.Models.Appointment;

namespace SmartHealthcareWeb.Doctor
{
    public partial class Appointments : SecurePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Prevent caching of protected appointment data.
            Response.Cache.SetCacheability(
                HttpCacheability.NoCache);

            Response.Cache.SetNoStore();

            Response.Cache.SetExpires(
                DateTime.UtcNow.AddDays(-1));

            try
            {
                // Step 1: Authenticate Doctor and load profile.
                var doctor = GetCurrentDoctor();

                if (doctor == null)
                {
                    AuthorizationHelper.RedirectUnauthorized(
                        Context);
                    return;
                }

                // Step 2: Require Admin verification.
                // This check runs on every request.
                if (!IsDoctorVerified(doctor))
                {
                    gvAppointments.Visible = false;

                    ShowMessage(
                        "Your Doctor account is pending administrator " +
                        "verification. Appointment management is " +
                        "not available yet.",
                        true);

                    return;
                }

                // Step 3: Load only this Doctor's appointments.
                if (!IsPostBack)
                {
                    LoadAppointments(doctor.Id);
                }
            }
            catch (Exception ex)
            {
                HandleError(ex);
            }
        }

        private DoctorModel GetCurrentDoctor()
        {
            // Check authenticated Doctor role.
            var account =
                AuthorizationHelper.GetAuthorizedUser(
                    Context, "Doctor");

            if (account == null)
                return null;

            // Retrieve linked Doctor profile.
            var doctors = MongoDbContext.Database
                .GetCollection<DoctorModel>("Doctors");

            return doctors
                .Find(d => d.UserId == account.Id)
                .FirstOrDefault();
        }

        private bool IsDoctorVerified(DoctorModel doctor)
        {
            // Doctor profile must be verified.
            if (doctor == null || !doctor.IsVerified)
                return false;

            // Linked User account must also be verified.
            var account =
                AuthorizationHelper.GetAuthorizedUser(
                    Context, "Doctor");

            return account != null &&
                   account.IsActive &&
                   account.IsVerified;
        }

        private void LoadAppointments(ObjectId doctorId)
        {
            var appointments = MongoDbContext.Database
                .GetCollection<AppointmentModel>(
                    "Appointments");

            // Restrict appointment records to current Doctor.
            var appointmentList = appointments
                .Find(a => a.DoctorId == doctorId)
                .SortByDescending(a => a.AppointmentDate)
                .ToList();

            gvAppointments.DataSource = appointmentList;
            gvAppointments.DataBind();
        }

        protected void gvAppointments_RowCommand(
            object sender,
            GridViewCommandEventArgs e)
        {
            // Accept only supported appointment actions.
            if (e.CommandName != "ApproveAppointment" &&
                e.CommandName != "RejectAppointment")
            {
                return;
            }

            try
            {
                // Step 1: Revalidate Doctor identity.
                var doctor = GetCurrentDoctor();

                if (doctor == null)
                {
                    AuthorizationHelper.RedirectUnauthorized(
                        Context);
                    return;
                }

                // Step 2: Revalidate verification before
                // performing any database modification.
                if (!IsDoctorVerified(doctor))
                {
                    gvAppointments.Visible = false;

                    ShowMessage(
                        "Administrator verification is required " +
                        "before managing appointments.",
                        true);

                    return;
                }

                // Step 3: Validate appointment identifier.
                ObjectId appointmentId;

                if (!ObjectId.TryParse(
                    Convert.ToString(e.CommandArgument),
                    out appointmentId))
                {
                    ShowMessage(
                        "Invalid appointment.",
                        true);
                    return;
                }

                // Step 4: Determine requested action.
                string newStatus =
                    e.CommandName == "ApproveAppointment"
                        ? "Approved"
                        : "Rejected";

                var appointments = MongoDbContext.Database
                    .GetCollection<AppointmentModel>(
                        "Appointments");

                // Step 5: Enforce ownership and Pending status.
                // The update must match the logged-in Doctor.
                var filter =
                    Builders<AppointmentModel>.Filter.And(

                        Builders<AppointmentModel>.Filter.Eq(
                            a => a.Id,
                            appointmentId),

                        Builders<AppointmentModel>.Filter.Eq(
                            a => a.DoctorId,
                            doctor.Id),

                        Builders<AppointmentModel>.Filter.Eq(
                            a => a.Status,
                            "Pending")
                    );

                var update =
                    Builders<AppointmentModel>.Update
                        .Set(a => a.Status, newStatus)
                        .Set(a => a.UpdatedAt,
                            DateTime.UtcNow);

                // Step 6: Perform conditional MongoDB update.
                var result =
                    appointments.UpdateOne(filter, update);

                if (result.ModifiedCount == 1)
                {
                    ShowMessage(
                        "Appointment " +
                        newStatus.ToLowerInvariant() +
                        " successfully.",
                        false);
                }
                else
                {
                    ShowMessage(
                        "Appointment could not be updated. " +
                        "It may have already been processed.",
                        true);
                }

                // Step 7: Refresh appointments.
                LoadAppointments(doctor.Id);
            }
            catch (Exception ex)
            {
                HandleError(ex);
            }
        }

        private void ShowMessage(
            string message,
            bool isError)
        {
            lblMessage.Text =
                Server.HtmlEncode(message);

            lblMessage.CssClass = isError
                ? "text-danger d-block mb-3"
                : "text-success d-block mb-3";

            lblMessage.Visible = true;
        }

        private void HandleError(Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                "Doctor appointments error: " + ex);

            Response.StatusCode = 503;

            gvAppointments.Visible = false;

            ShowMessage(
                "Unable to process appointments at the moment.",
                true);
        }
    }
}
