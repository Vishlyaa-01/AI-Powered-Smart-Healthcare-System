
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Web;
using System.Web.UI.WebControls;
using MongoDB.Bson;
using MongoDB.Driver;
using SmartHealthcareWeb.DataAccess;
using SmartHealthcareWeb.Helpers;

using DoctorModel = SmartHealthcareWeb.Models.Doctor;
using MedicalRecordModel = SmartHealthcareWeb.Models.MedicalRecord;
using PrescriptionModel = SmartHealthcareWeb.Models.Prescription;
using MedicineModel = SmartHealthcareWeb.Models.PrescriptionMedicine;

namespace SmartHealthcareWeb.Doctor
{
    public partial class CreatePrescription : SecurePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Prevent browser caching of medical information.
            Response.Cache.SetCacheability(
                HttpCacheability.NoCache);

            Response.Cache.SetNoStore();

            Response.Cache.SetExpires(
                DateTime.UtcNow.AddDays(-1));

            try
            {
                // Step 1: Validate Doctor identity.
                var doctor = GetCurrentDoctor();

                if (doctor == null)
                {
                    AuthorizationHelper.RedirectUnauthorized(
                        Context);
                    return;
                }

                // Step 2: Require administrator verification.
                // This runs on every request, including postbacks.
                if (!IsDoctorVerified(doctor))
                {
                    DisablePrescriptionForm();

                    ShowMessage(
                        "Your Doctor account is pending " +
                        "administrator verification. " +
                        "Prescription creation is not " +
                        "available yet.",
                        true);

                    return;
                }

                // Step 3: Load records only for verified Doctors.
                if (!IsPostBack)
                {
                    LoadMedicalRecords(doctor.Id);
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
            // Doctor profile must be verified.
            if (doctor == null || !doctor.IsVerified)
                return false;

            // Linked User account must also be
            // active and verified.
            var account =
                AuthorizationHelper.GetAuthorizedUser(
                    Context, "Doctor");

            return account != null &&
                   account.IsActive &&
                   account.IsVerified;
        }

        private void DisablePrescriptionForm()
        {
            // Clear medical records from the dropdown.
            ddlMedicalRecord.Items.Clear();

            ddlMedicalRecord.Enabled = false;

            // Disable prescription input controls.
            txtDiagnosis.Enabled = false;
            txtMedicineName.Enabled = false;
            txtDosage.Enabled = false;
            txtFrequency.Enabled = false;
            txtDuration.Enabled = false;
            txtQuantity.Enabled = false;
            txtInstructions.Enabled = false;
            txtDoctorAdvice.Enabled = false;
            txtNextVisitDate.Enabled = false;

            ddlRoute.Enabled = false;
            ddlFoodTiming.Enabled = false;

            // Disable the save operation in the UI.
            btnSavePrescription.Enabled = false;
        }

        private void LoadMedicalRecords(ObjectId doctorId)
        {
            ddlMedicalRecord.Items.Clear();

            ddlMedicalRecord.Items.Add(
                new ListItem(
                    "-- Select Medical Record --", ""));

            var records = MongoDbContext.Database
                .GetCollection<MedicalRecordModel>(
                    "MedicalRecords");

            var prescriptions = MongoDbContext.Database
                .GetCollection<PrescriptionModel>(
                    "Prescriptions");

            var recordList = records
                .Find(r => r.DoctorId == doctorId)
                .SortByDescending(r => r.RecordDate)
                .ToList();

            foreach (var record in recordList)
            {
                // MVP: One prescription per medical record.
                bool exists = prescriptions
                    .Find(p =>
                        p.MedicalRecordId == record.Id)
                    .Any();

                if (exists)
                    continue;

                string displayText =
                    record.RecordCode + " | " +
                    record.RecordDate.ToString(
                        "dd MMM yyyy");

                ddlMedicalRecord.Items.Add(
                    new ListItem(
                        displayText,
                        record.Id.ToString()));
            }

            if (ddlMedicalRecord.Items.Count == 1)
            {
                ShowMessage(
                    "No medical records are currently " +
                    "available for new prescriptions.",
                    true);
            }
        }

        protected void btnSavePrescription_Click(
            object sender, EventArgs e)
        {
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

                // Step 2: Recheck verification before
                // any prescription database operation.
                if (!IsDoctorVerified(doctor))
                {
                    DisablePrescriptionForm();

                    ShowMessage(
                        "Administrator verification is " +
                        "required before creating prescriptions.",
                        true);

                    return;
                }

                // Step 3: Check form validation.
                if (!Page.IsValid)
                    return;

                ObjectId recordId;

                if (!ObjectId.TryParse(
                    ddlMedicalRecord.SelectedValue,
                    out recordId))
                {
                    ShowMessage(
                        "Select a medical record.", true);
                    return;
                }

                var records = MongoDbContext.Database
                    .GetCollection<MedicalRecordModel>(
                        "MedicalRecords");

                // Step 4: Confirm medical record ownership.
                var record = records
                    .Find(r =>
                        r.Id == recordId &&
                        r.DoctorId == doctor.Id)
                    .FirstOrDefault();

                if (record == null)
                {
                    ShowMessage(
                        "Medical record is not available " +
                        "for this Doctor.",
                        true);
                    return;
                }

                var prescriptions = MongoDbContext.Database
                    .GetCollection<PrescriptionModel>(
                        "Prescriptions");

                // Step 5: Prevent ordinary duplicates.
                // MVP: One prescription per medical record.
                if (prescriptions
                    .Find(p =>
                        p.MedicalRecordId == record.Id)
                    .Any())
                {
                    ShowMessage(
                        "A prescription already exists " +
                        "for this medical record.",
                        true);
                    return;
                }

                // Step 6: Validate prescription details.
                string diagnosis =
                    txtDiagnosis.Text.Trim();

                string medicineName =
                    txtMedicineName.Text.Trim();

                string dosage =
                    txtDosage.Text.Trim();

                string frequency =
                    txtFrequency.Text.Trim();

                string duration =
                    txtDuration.Text.Trim();

                string instructions =
                    txtInstructions.Text.Trim();

                string doctorAdvice =
                    txtDoctorAdvice.Text.Trim();

                if (diagnosis.Length < 3 ||
                    diagnosis.Length > 2000 ||
                    medicineName.Length < 2 ||
                    medicineName.Length > 200 ||
                    dosage.Length < 1 ||
                    dosage.Length > 100 ||
                    frequency.Length < 1 ||
                    frequency.Length > 100 ||
                    duration.Length < 1 ||
                    duration.Length > 100 ||
                    instructions.Length > 1000 ||
                    doctorAdvice.Length > 2000)
                {
                    ShowMessage(
                        "Check the prescription details " +
                        "and complete all required fields.",
                        true);
                    return;
                }

                int quantity;

                if (!int.TryParse(
                    txtQuantity.Text,
                    out quantity) ||
                    quantity < 1 ||
                    quantity > 1000)
                {
                    ShowMessage(
                        "Quantity must be between 1 and 1000.",
                        true);
                    return;
                }

                string route =
                    ddlRoute.SelectedValue;

                string foodTiming =
                    ddlFoodTiming.SelectedValue;

                if (route != "Oral" &&
                    route != "Topical" &&
                    route != "Injection" &&
                    route != "Other")
                {
                    ShowMessage(
                        "Invalid medicine route.", true);
                    return;
                }

                if (foodTiming != "Not Specified" &&
                    foodTiming != "Before Food" &&
                    foodTiming != "After Food" &&
                    foodTiming != "With Food")
                {
                    ShowMessage(
                        "Invalid food timing.", true);
                    return;
                }

                // Step 7: Validate optional next visit date.
                DateTime? nextVisitDate = null;

                if (!string.IsNullOrWhiteSpace(
                    txtNextVisitDate.Text))
                {
                    DateTime parsedDate;

                    if (!DateTime.TryParseExact(
                        txtNextVisitDate.Text,
                        "yyyy-MM-dd",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out parsedDate))
                    {
                        ShowMessage(
                            "Select a valid next visit date.",
                            true);
                        return;
                    }

                    if (parsedDate.Date < DateTime.Today)
                    {
                        ShowMessage(
                            "Next visit date cannot be in the past.",
                            true);
                        return;
                    }

                    nextVisitDate = DateTime.SpecifyKind(
                        parsedDate.Date,
                        DateTimeKind.Utc);
                }

                // Step 8: Prepare medicine information.
                var medicine = new MedicineModel
                {
                    MedicineName = medicineName,
                    Dosage = dosage,
                    Frequency = frequency,
                    Duration = duration,
                    Quantity = quantity,
                    Route = route,
                    BeforeAfterFood = foodTiming,
                    Instructions = instructions
                };

                DateTime now = DateTime.UtcNow;

                // Step 9: Prepare prescription document.
                var prescription = new PrescriptionModel
                {
                    Id = ObjectId.GenerateNewId(),

                    PrescriptionCode =
                        "RX-" +
                        Guid.NewGuid().ToString("N")
                            .ToUpperInvariant(),

                    PatientId = record.PatientId,
                    DoctorId = doctor.Id,
                    HospitalId = record.HospitalId,
                    AppointmentId = record.AppointmentId,
                    MedicalRecordId = record.Id,

                    PrescriptionDate = now,
                    Diagnosis = diagnosis,

                    Medicines = new List<MedicineModel>
                    {
                        medicine
                    },

                    DoctorAdvice = doctorAdvice,
                    NextVisitDate = nextVisitDate,
                    Status = "Active",

                    CreatedAt = now,
                    UpdatedAt = now
                };

                // Step 10: Save prescription to MongoDB.
                prescriptions.InsertOne(prescription);

                string savedCode =
                    prescription.PrescriptionCode;

                // Step 11: Clear fields after successful save.
                txtDiagnosis.Text = "";
                txtMedicineName.Text = "";
                txtDosage.Text = "";
                txtFrequency.Text = "";
                txtDuration.Text = "";
                txtQuantity.Text = "";
                txtInstructions.Text = "";
                txtDoctorAdvice.Text = "";
                txtNextVisitDate.Text = "";

                // Refresh available records.
                LoadMedicalRecords(doctor.Id);

                ShowMessage(
                    "Prescription saved successfully! " +
                    "Code: " + savedCode,
                    false);
            }
            catch (Exception ex)
            {
                HandleError(ex);
            }
        }

        private void ShowMessage(
            string message, bool isError)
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
                "Prescription error: " + ex);

            Response.StatusCode = 503;

            ShowMessage(
                "Prescription operation is " +
                "temporarily unavailable.",
                true);
        }
    }
}
