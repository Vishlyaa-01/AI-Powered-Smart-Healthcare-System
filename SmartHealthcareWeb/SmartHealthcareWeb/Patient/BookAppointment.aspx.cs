
using System;
using System.Globalization;
using System.Web;
using System.Web.UI.WebControls;
using MongoDB.Bson;
using MongoDB.Driver;
using SmartHealthcareWeb.DataAccess;
using SmartHealthcareWeb.Helpers;

using PatientModel = SmartHealthcareWeb.Models.Patient;
using DoctorModel = SmartHealthcareWeb.Models.Doctor;
using AppointmentModel = SmartHealthcareWeb.Models.Appointment;

namespace SmartHealthcareWeb.Patient
{
    public partial class BookAppointment : SecurePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(
                HttpCacheability.NoCache);

            Response.Cache.SetNoStore();

            try
            {
                var account =
                    AuthorizationHelper.GetAuthorizedUser(
                        Context, "Patient");

                if (account == null)
                {
                    AuthorizationHelper.RedirectUnauthorized(
                        Context);
                    return;
                }

                if (!IsPostBack)
                {
                    LoadHospitals();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Booking page error: " + ex);

                Response.StatusCode = 503;

                ShowMessage(
                    "Booking page is temporarily unavailable.",
                    true);
            }
        }

        private void LoadHospitals()
        {
            ddlHospital.Items.Clear();
            ddlDoctor.Items.Clear();

            ddlHospital.Items.Add(
                new ListItem("-- Select Hospital --", ""));

            ddlDoctor.Items.Add(
                new ListItem("-- Select Doctor --", ""));

            var hospitals = MongoDbContext.Database
                .GetCollection<BsonDocument>("Hospitals");

            var hospitalList = hospitals
                .Find(Builders<BsonDocument>.Filter.Empty)
                .Sort(Builders<BsonDocument>.Sort
                    .Ascending("hospitalName"))
                .ToList();

            foreach (var hospital in hospitalList)
            {
                ddlHospital.Items.Add(
                    new ListItem(
                        hospital["hospitalName"].AsString,
                        hospital["_id"].AsObjectId.ToString()));
            }
        }

        protected void ddlHospital_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            ddlDoctor.Items.Clear();

            ddlDoctor.Items.Add(
                new ListItem("-- Select Doctor --", ""));

            ObjectId hospitalId;

            if (!ObjectId.TryParse(
                ddlHospital.SelectedValue,
                out hospitalId))
            {
                return;
            }

            try
            {
                var doctors = MongoDbContext.Database
                    .GetCollection<DoctorModel>("Doctors");

                var doctorList = doctors
                    .Find(d => d.HospitalId == hospitalId)
                    .ToList();

                foreach (var doctor in doctorList)
                {
                    ddlDoctor.Items.Add(
                        new ListItem(
                            doctor.FullName + " - " +
                            doctor.Specialization,
                            doctor.Id.ToString()));
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Doctor loading error: " + ex);

                ShowMessage(
                    "Unable to load doctors.",
                    true);
            }
        }

        protected void btnBook_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;

            try
            {
                // Recheck authorization on the POST request.
                var account =
                    AuthorizationHelper.GetAuthorizedUser(
                        Context, "Patient");

                if (account == null)
                {
                    AuthorizationHelper.RedirectUnauthorized(
                        Context);
                    return;
                }

                var patients = MongoDbContext.Database
                    .GetCollection<PatientModel>("Patients");

                var patient = patients
                    .Find(p => p.UserId == account.Id)
                    .FirstOrDefault();

                if (patient == null)
                {
                    ShowMessage(
                        "Patient profile not found.", true);
                    return;
                }

                ObjectId hospitalId;
                ObjectId doctorId;

                if (!ObjectId.TryParse(
                    ddlHospital.SelectedValue,
                    out hospitalId) ||
                    !ObjectId.TryParse(
                    ddlDoctor.SelectedValue,
                    out doctorId))
                {
                    ShowMessage(
                        "Select a hospital and doctor.", true);
                    return;
                }

                // Verify the hospital exists.
                var hospitals = MongoDbContext.Database
                    .GetCollection<BsonDocument>("Hospitals");

                var hospital = hospitals
                    .Find(Builders<BsonDocument>.Filter.Eq(
                        "_id", hospitalId))
                    .FirstOrDefault();

                if (hospital == null)
                {
                    ShowMessage(
                        "Selected hospital was not found.", true);
                    return;
                }

                // Verify the doctor belongs to that hospital.
                var doctors = MongoDbContext.Database
                    .GetCollection<DoctorModel>("Doctors");

                var doctor = doctors
                    .Find(d => d.Id == doctorId)
                    .FirstOrDefault();

                if (doctor == null ||
                    doctor.HospitalId != hospitalId)
                {
                    ShowMessage(
                        "Selected doctor does not belong " +
                        "to the selected hospital.", true);
                    return;
                }

                // Only allow verified, available providers
                // outside our fictional Debug demonstration.
#if !DEBUG
                bool hospitalVerified =
                    hospital.GetValue(
                        "isVerified", false).AsBoolean;

                if (!hospitalVerified ||
                    !doctor.IsVerified ||
                    !doctor.IsAvailable)
                {
                    ShowMessage(
                        "This provider is not currently " +
                        "available for booking.", true);
                    return;
                }
#endif

                // Validate appointment date.
                DateTime selectedDate;

                if (!DateTime.TryParseExact(
                    txtAppointmentDate.Text,
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out selectedDate))
                {
                    ShowMessage(
                        "Select a valid appointment date.", true);
                    return;
                }

                if (selectedDate.Date < DateTime.Today)
                {
                    ShowMessage(
                        "Past appointment dates are not allowed.",
                        true);
                    return;
                }

                // Validate time range.
                TimeSpan start;
                TimeSpan end;

                if (!TimeSpan.TryParseExact(
                    txtStartTime.Text,
                    @"hh\:mm",
                    CultureInfo.InvariantCulture,
                    out start) ||
                    !TimeSpan.TryParseExact(
                    txtEndTime.Text,
                    @"hh\:mm",
                    CultureInfo.InvariantCulture,
                    out end))
                {
                    ShowMessage(
                        "Select valid start and end times.",
                        true);
                    return;
                }

                if (end <= start ||
                    end - start > TimeSpan.FromHours(2))
                {
                    ShowMessage(
                        "End time must be after start time. " +
                        "Maximum duration is 2 hours.", true);
                    return;
                }

                DateTime appointmentLocal =
                    selectedDate.Date.Add(start);

                if (appointmentLocal <= DateTime.Now)
                {
                    ShowMessage(
                        "Appointment must be in the future.",
                        true);
                    return;
                }

                string type = ddlAppointmentType.SelectedValue;

                // Online visits require a meeting-link module.
                if (type != "Offline")
                {
                    ShowMessage(
                        "Only offline appointments are " +
                        "available in this version.", true);
                    return;
                }

                string reason = txtReason.Text.Trim();

                if (reason.Length < 3 ||
                    reason.Length > 500)
                {
                    ShowMessage(
                        "Reason for visit must contain " +
                        "3 to 500 characters.", true);
                    return;
                }

                // Store the chosen calendar date consistently
                // as UTC midnight. Times are hospital-local HH:mm.
                DateTime appointmentDate =
                    DateTime.SpecifyKind(
                        selectedDate.Date,
                        DateTimeKind.Utc);

                string startTime =
                    start.ToString(@"hh\:mm");

                string endTime =
                    end.ToString(@"hh\:mm");

                var appointments = MongoDbContext.Database
                    .GetCollection<AppointmentModel>(
                        "Appointments");

                // Detect overlapping Pending/Approved bookings.
                var conflictFilter =
                    Builders<AppointmentModel>.Filter.And(
                        Builders<AppointmentModel>.Filter.Eq(
                            a => a.DoctorId, doctorId),

                        Builders<AppointmentModel>.Filter.Eq(
                            a => a.AppointmentDate,
                            appointmentDate),

                        Builders<AppointmentModel>.Filter.In(
                            a => a.Status,
                            new[] { "Pending", "Approved" }),

                        Builders<AppointmentModel>.Filter.Lt(
                            a => a.StartTime, endTime),

                        Builders<AppointmentModel>.Filter.Gt(
                            a => a.EndTime, startTime)
                    );

                bool hasConflict =
                    appointments.Find(conflictFilter).Any();

                if (hasConflict)
                {
                    ShowMessage(
                        "This doctor already has an appointment " +
                        "during the selected time.", true);
                    return;
                }

                DateTime now = DateTime.UtcNow;

                var appointment = new AppointmentModel
                {
                    Id = ObjectId.GenerateNewId(),

                    AppointmentCode =
                        "APT-" +
                        Guid.NewGuid().ToString("N")
                            .ToUpperInvariant(),

                    PatientId = patient.Id,
                    DoctorId = doctorId,
                    HospitalId = hospitalId,

                    AppointmentDate = appointmentDate,
                    StartTime = startTime,
                    EndTime = endTime,

                    AppointmentType = type,
                    ReasonForVisit = reason,

                    Status = "Pending",
                    ConsultationFee = 0,
                    PaymentStatus = "Pending",
                    ReminderSent = false,

                    CreatedAt = now,
                    UpdatedAt = now
                };

                appointments.InsertOne(appointment);

                ShowMessage(
                    "Appointment booked successfully! " +
                    "Code: " + appointment.AppointmentCode +
                    ". Status: Pending.",
                    false);

                btnBook.Enabled = false;
            }
            catch (MongoWriteException ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Appointment write error: " + ex);

                ShowMessage(
                    "Could not save appointment. " +
                    "Please check the booking details.",
                    true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Appointment error: " + ex);

                ShowMessage(
                    "Booking is temporarily unavailable.",
                    true);
            }
        }

        private void ShowMessage(
            string message, bool isError)
        {
            lblMessage.Text = Server.HtmlEncode(message);

            lblMessage.CssClass = isError
                ? "text-danger d-block mb-3"
                : "text-success d-block mb-3";

            lblMessage.Visible = true;
        }
    }
}
