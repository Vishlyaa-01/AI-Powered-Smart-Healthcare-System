
using System;
using System.Globalization;
using System.Web;
using System.Web.UI.WebControls;
using MongoDB.Bson;
using MongoDB.Driver;
using SmartHealthcareWeb.DataAccess;
using SmartHealthcareWeb.Helpers;

using DoctorModel = SmartHealthcareWeb.Models.Doctor;
using AppointmentModel = SmartHealthcareWeb.Models.Appointment;
using MedicalRecordModel = SmartHealthcareWeb.Models.MedicalRecord;

namespace SmartHealthcareWeb.Doctor
{
    public partial class CreateMedicalRecord : SecurePage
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
                // Verify Doctor identity and profile.
                var doctor = GetCurrentDoctor();

                if (doctor == null)
                {
                    AuthorizationHelper.RedirectUnauthorized(
                        Context);
                    return;
                }

                // Block unverified Doctors on every request.
                if (!IsDoctorVerified(doctor))
                {
                    DisableRecordForm();

                    ShowMessage(
                        "Your Doctor account is pending " +
                        "administrator verification. " +
                        "Medical record creation is not " +
                        "available yet.",
                        true);

                    return;
                }

                // Only verified Doctors can load appointments.
                if (!IsPostBack)
                {
                    LoadApprovedAppointments(doctor.Id);
                }
            }
            catch (Exception ex)
            {
                HandleError(ex);
            }
        }

        private DoctorModel GetCurrentDoctor()
        {
            var account =
                AuthorizationHelper.GetAuthorizedUser(
                    Context, "Doctor");

            if (account == null)
                return null;

            var doctors = MongoDbContext.Database
                .GetCollection<DoctorModel>("Doctors");

            return doctors
                .Find(d => d.UserId == account.Id)
                .FirstOrDefault();
        }

        private bool IsDoctorVerified(DoctorModel doctor)
        {
            // Both Doctor profile and User account
            // must have Admin verification.
            if (doctor == null || !doctor.IsVerified)
                return false;

            var account =
                AuthorizationHelper.GetAuthorizedUser(
                    Context, "Doctor");

            return account != null &&
                   account.IsActive &&
                   account.IsVerified;
        }

        private void DisableRecordForm()
        {
            // Do not expose appointment choices.
            ddlAppointment.Items.Clear();

            ddlAppointment.Enabled = false;
            ddlRecordType.Enabled = false;

            txtSymptoms.Enabled = false;
            txtDiagnosis.Enabled = false;
            txtTreatmentNotes.Enabled = false;
            txtFollowUpDate.Enabled = false;

            btnSaveRecord.Enabled = false;
        }

        private void LoadApprovedAppointments(ObjectId doctorId)
        {
            ddlAppointment.Items.Clear();

            ddlAppointment.Items.Add(
                new ListItem(
                    "-- Select Approved Appointment --",
                    ""));

            var appointments = MongoDbContext.Database
                .GetCollection<AppointmentModel>(
                    "Appointments");

            var records = MongoDbContext.Database
                .GetCollection<MedicalRecordModel>(
                    "MedicalRecords");

            var approvedAppointments = appointments
                .Find(a =>
                    a.DoctorId == doctorId &&
                    a.Status == "Approved")
                .SortBy(a => a.AppointmentDate)
                .ToList();

            foreach (var appointment in approvedAppointments)
            {
                bool recordExists = records
                    .Find(r =>
                        r.AppointmentId == appointment.Id)
                    .Any();

                if (recordExists)
                    continue;

                string text =
                    appointment.AppointmentDate
                        .ToString("dd MMM yyyy") +
                    " | " +
                    appointment.StartTime +
                    " | " +
                    appointment.AppointmentCode;

                ddlAppointment.Items.Add(
                    new ListItem(
                        text,
                        appointment.Id.ToString()));
            }

            if (ddlAppointment.Items.Count == 1)
            {
                ShowMessage(
                    "No approved appointments are available " +
                    "for creating medical records.",
                    true);
            }
        }

        protected void btnSaveRecord_Click(
            object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;

            try
            {
                // Revalidate authentication at submission.
                var doctor = GetCurrentDoctor();

                if (doctor == null)
                {
                    AuthorizationHelper.RedirectUnauthorized(
                        Context);
                    return;
                }

                // Critical: Verify again before database writes.
                if (!IsDoctorVerified(doctor))
                {
                    DisableRecordForm();

                    ShowMessage(
                        "Administrator verification is required " +
                        "before creating medical records.",
                        true);

                    return;
                }

                ObjectId appointmentId;

                if (!ObjectId.TryParse(
                    ddlAppointment.SelectedValue,
                    out appointmentId))
                {
                    ShowMessage(
                        "Select an approved appointment.",
                        true);
                    return;
                }

                var appointments = MongoDbContext.Database
                    .GetCollection<AppointmentModel>(
                        "Appointments");

                // The approved appointment must belong
                // to the logged-in Doctor.
                var appointment = appointments
                    .Find(a =>
                        a.Id == appointmentId &&
                        a.DoctorId == doctor.Id &&
                        a.Status == "Approved")
                    .FirstOrDefault();

                if (appointment == null)
                {
                    ShowMessage(
                        "Appointment is not approved or " +
                        "does not belong to your account.",
                        true);
                    return;
                }

                string recordType =
                    ddlRecordType.SelectedValue;

                if (recordType != "Consultation" &&
                    recordType != "Diagnosis" &&
                    recordType != "Follow-up")
                {
                    ShowMessage(
                        "Invalid medical record type.",
                        true);
                    return;
                }

                string symptoms =
                    txtSymptoms.Text.Trim();

                string diagnosis =
                    txtDiagnosis.Text.Trim();

                string treatmentNotes =
                    txtTreatmentNotes.Text.Trim();

                if (symptoms.Length < 3 ||
                    diagnosis.Length < 3 ||
                    treatmentNotes.Length < 3 ||
                    symptoms.Length > 2000 ||
                    diagnosis.Length > 2000 ||
                    treatmentNotes.Length > 5000)
                {
                    ShowMessage(
                        "Enter valid symptoms, diagnosis " +
                        "and treatment notes.",
                        true);
                    return;
                }

                // Validate optional follow-up date.
                DateTime? followUpDate = null;

                if (!string.IsNullOrWhiteSpace(
                    txtFollowUpDate.Text))
                {
                    DateTime parsedDate;

                    if (!DateTime.TryParseExact(
                        txtFollowUpDate.Text,
                        "yyyy-MM-dd",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out parsedDate))
                    {
                        ShowMessage(
                            "Invalid follow-up date.",
                            true);
                        return;
                    }

                    if (parsedDate.Date < DateTime.Today)
                    {
                        ShowMessage(
                            "Follow-up date cannot be in the past.",
                            true);
                        return;
                    }

                    followUpDate = DateTime.SpecifyKind(
                        parsedDate.Date,
                        DateTimeKind.Utc);
                }

                var records = MongoDbContext.Database
                    .GetCollection<MedicalRecordModel>(
                        "MedicalRecords");

                // Existing duplicate check.
                bool alreadyExists = records
                    .Find(r =>
                        r.AppointmentId == appointmentId)
                    .Any();

                if (alreadyExists)
                {
                    ShowMessage(
                        "A medical record already exists " +
                        "for this appointment.",
                        true);
                    return;
                }

                DateTime now = DateTime.UtcNow;

                var record = new MedicalRecordModel
                {
                    Id = ObjectId.GenerateNewId(),

                    RecordCode =
                        "MED-" +
                        Guid.NewGuid().ToString("N")
                            .ToUpperInvariant(),

                    PatientId = appointment.PatientId,
                    DoctorId = doctor.Id,
                    HospitalId = appointment.HospitalId,
                    AppointmentId = appointment.Id,

                    RecordDate = now,
                    RecordType = recordType,

                    Symptoms = symptoms,
                    Diagnosis = diagnosis,
                    TreatmentNotes = treatmentNotes,

                    FollowUpDate = followUpDate,
                    IsConfidential = true,

                    CreatedAt = now,
                    UpdatedAt = now
                };

                records.InsertOne(record);

                ShowMessage(
                    "Medical record saved successfully! " +
                    "Record Code: " + record.RecordCode,
                    false);

                txtSymptoms.Text = "";
                txtDiagnosis.Text = "";
                txtTreatmentNotes.Text = "";
                txtFollowUpDate.Text = "";

                // Refresh appointment dropdown.
                LoadApprovedAppointments(doctor.Id);
            }
            catch (MongoWriteException ex)
            {
                HandleError(ex);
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
                "Medical record error: " + ex);

            Response.StatusCode = 503;

            ShowMessage(
                "Medical record operation is " +
                "temporarily unavailable.",
                true);
        }
    }
}
