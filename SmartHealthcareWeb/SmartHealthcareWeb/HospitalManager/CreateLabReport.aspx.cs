
using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI.WebControls;
using MongoDB.Bson;
using MongoDB.Driver;
using SmartHealthcareWeb.DataAccess;
using SmartHealthcareWeb.Helpers;

using HospitalModel = SmartHealthcareWeb.Models.Hospital;
using AppointmentModel = SmartHealthcareWeb.Models.Appointment;
using LaboratoryModel = SmartHealthcareWeb.Models.Laboratory;
using PatientModel = SmartHealthcareWeb.Models.Patient;
using LabReportModel = SmartHealthcareWeb.Models.LabReport;
using LabTestResultModel = SmartHealthcareWeb.Models.LabTestResult;

namespace SmartHealthcareWeb.HospitalManager
{
    public partial class CreateLabReport : SecurePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(
                HttpCacheability.NoCache);

            Response.Cache.SetNoStore();

            Response.Cache.SetExpires(
                DateTime.UtcNow.AddDays(-1));

            // Disabled by default until authorization succeeds.
            btnSaveReport.Enabled = false;

            var account =
                AuthorizationHelper.GetAuthorizedUser(
                    Context, "HospitalManager");

            if (account == null)
            {
                AuthorizationHelper.RedirectUnauthorized(
                    Context);
                return;
            }

            try
            {
                var hospital = GetVerifiedHospital(account.Id);


                if (hospital == null ||
                    !account.IsActive ||
                    !account.IsVerified)

                {
                    DisableForm();

                    ShowMessage(
                        "Your hospital and manager account must " +
                        "be verified before creating reports.",
                        true);

                    return;
                }

                // Permit submissions only for verified managers.
                btnSaveReport.Enabled = true;

                if (!IsPostBack)
                {
                    LoadAppointments(hospital.Id);
                    LoadLaboratories();
                }
            }
            catch (Exception ex)
            {
                HandleError(ex);
            }
        }

        private HospitalModel GetVerifiedHospital(ObjectId userId)
        {
            var hospitals = MongoDbContext.Database
                .GetCollection<HospitalModel>("Hospitals");

            return hospitals
                .Find(h =>
                    h.ManagerUserId == userId &&
                    h.IsVerified)
                .FirstOrDefault();
        }

        private void LoadAppointments(ObjectId hospitalId)
        {
            var appointments = MongoDbContext.Database
                .GetCollection<AppointmentModel>("Appointments");

            var appointmentList = appointments
                .Find(a =>
                    a.HospitalId == hospitalId &&
                    a.Status == "Approved")
                .SortByDescending(a => a.AppointmentDate)
                .ToList();

            ddlAppointment.Items.Clear();

            ddlAppointment.Items.Add(
                new ListItem(
                    "-- Select Approved Appointment --",
                    ""));

            foreach (var appointment in appointmentList)
            {
                string displayText =
                    appointment.AppointmentCode + " | " +
                    appointment.AppointmentDate
                        .ToString("dd MMM yyyy");

                ddlAppointment.Items.Add(
                    new ListItem(
                        displayText,
                        appointment.Id.ToString()));
            }
        }

        private void LoadLaboratories()
        {
            var laboratories = MongoDbContext.Database
                .GetCollection<LaboratoryModel>("Laboratories");

            var labList = laboratories
                .Find(l => l.IsActive && l.IsVerified)
                .SortBy(l => l.LabName)
                .ToList();

            ddlLaboratory.Items.Clear();

            ddlLaboratory.Items.Add(
                new ListItem(
                    "-- Select Laboratory --",
                    ""));

            foreach (var lab in labList)
            {
                ddlLaboratory.Items.Add(
                    new ListItem(
                        lab.LabName,
                        lab.Id.ToString()));
            }
        }

        protected void btnSaveReport_Click(
            object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;

            try
            {
                // 1. Revalidate manager authorization.
                var account =
                    AuthorizationHelper.GetAuthorizedUser(
                        Context, "HospitalManager");

                if (account == null)
                {
                    AuthorizationHelper.RedirectUnauthorized(
                        Context);
                    return;
                }


                if (!account.IsActive || !account.IsVerified)

                {
                    DisableForm();

                    ShowMessage(
                        "Hospital Manager verification is required.",
                        true);

                    return;
                }

                // 2. Resolve the manager's verified hospital.
                var hospital =
                    GetVerifiedHospital(account.Id);

                if (hospital == null)
                {
                    DisableForm();

                    ShowMessage(
                        "Your verified hospital was not found.",
                        true);

                    return;
                }

                // 3. Validate selected appointment.
                ObjectId appointmentId;

                if (!ObjectId.TryParse(
                    ddlAppointment.SelectedValue,
                    out appointmentId))
                {
                    ShowMessage(
                        "Please select an approved appointment.",
                        true);

                    return;
                }

                var appointments = MongoDbContext.Database
                    .GetCollection<AppointmentModel>(
                        "Appointments");

                var appointment = appointments
                    .Find(a =>
                        a.Id == appointmentId &&
                        a.HospitalId == hospital.Id &&
                        a.Status == "Approved")
                    .FirstOrDefault();

                if (appointment == null)
                {
                    ShowMessage(
                        "The selected appointment is not " +
                        "approved or does not belong to " +
                        "your hospital.",
                        true);

                    return;
                }

                // 4. Confirm the patient still exists.
                var patients = MongoDbContext.Database
                    .GetCollection<PatientModel>("Patients");

                var patient = patients
                    .Find(p => p.Id == appointment.PatientId)
                    .FirstOrDefault();

                if (patient == null)
                {
                    ShowMessage(
                        "The appointment's patient was not found.",
                        true);

                    return;
                }

                // 5. Validate selected laboratory.
                ObjectId laboratoryId;

                if (!ObjectId.TryParse(
                    ddlLaboratory.SelectedValue,
                    out laboratoryId))
                {
                    ShowMessage(
                        "Please select a laboratory.",
                        true);

                    return;
                }

                var laboratories = MongoDbContext.Database
                    .GetCollection<LaboratoryModel>(
                        "Laboratories");

                var laboratory = laboratories
                    .Find(l =>
                        l.Id == laboratoryId &&
                        l.IsActive &&
                        l.IsVerified)
                    .FirstOrDefault();

                if (laboratory == null)
                {
                    ShowMessage(
                        "The selected laboratory is not " +
                        "active or verified.",
                        true);

                    return;
                }

                // 6. Validate form inputs.
                string testName =
                    txtTestName.Text.Trim();

                string parameterName =
                    txtParameter.Text.Trim();

                string resultValue =
                    txtResult.Text.Trim();

                string unit =
                    txtUnit.Text.Trim();

                string normalRange =
                    txtNormalRange.Text.Trim();

                string remarks =
                    txtRemarks.Text.Trim();


                if (testName.Length < 3 ||
                    testName.Length > 200 ||
                    parameterName.Length < 2 ||
                    parameterName.Length > 200 ||
                    string.IsNullOrWhiteSpace(resultValue) ||
                    resultValue.Length > 100 ||
                    string.IsNullOrWhiteSpace(unit) ||
                    unit.Length > 50 ||
                    string.IsNullOrWhiteSpace(normalRange) ||
                    normalRange.Length > 200 ||
                    remarks.Length > 1000)
                {
                    ShowMessage(
                        "Please complete Test Name, Parameter Name, " +
                        "Result Value, Unit and Reference Range.",
                        true);

                    return;
                }


                string category =
                    ddlCategory.SelectedValue;

                if (category != "Blood" &&
                    category != "Urine" &&
                    category != "Other")
                {
                    ShowMessage(
                        "Invalid test category.",
                        true);

                    return;
                }

                string resultStatus =
                    ddlResultStatus.SelectedValue;

                if (resultStatus != "Normal" &&
                    resultStatus != "High" &&
                    resultStatus != "Low" &&
                    resultStatus != "Critical")
                {
                    ShowMessage(
                        "Invalid result status.",
                        true);

                    return;
                }

                // 7. Prepare the structured test result.
                var testResult = new LabTestResultModel
                {
                    ParameterName = parameterName,
                    ResultValue = resultValue,
                    Unit = unit,
                    NormalRange = normalRange,
                    ResultStatus = resultStatus
                };

                DateTime now = DateTime.UtcNow;

                // 8. Create a fictional laboratory report.
                var report = new LabReportModel
                {
                    Id = ObjectId.GenerateNewId(),

                    ReportCode =
                        "LABR-" +
                        Guid.NewGuid()
                            .ToString("N")
                            .ToUpperInvariant(),

                    PatientId = patient.Id,
                    DoctorId = appointment.DoctorId,
                    HospitalId = hospital.Id,
                    AppointmentId = appointment.Id,
                    LabId = laboratory.Id,

                    TestName = testName,
                    TestCategory = category,

                    TestDescription =
                        "Fictional demonstration report. " +
                        "Not a clinical laboratory result.",

                    TestDate = now,
                    ResultDate = now,

                    TestResults =
                        new List<LabTestResultModel>
                        {
                            testResult
                        },

                    DoctorRemarks = remarks,

                    ReportStatus = "Completed",
                    PaymentStatus = "Pending",
                    TestCost = 0,

                    CreatedAt = now,
                    UpdatedAt = now
                };

                // 9. Save the report to MongoDB.
                var reports = MongoDbContext.Database
                    .GetCollection<LabReportModel>(
                        "LabReports");

                reports.InsertOne(report);

                string savedCode = report.ReportCode;

                // 10. Reset the form after successful saving.
                txtTestName.Text = "";
                txtParameter.Text = "";
                txtResult.Text = "";
                txtUnit.Text = "";
                txtNormalRange.Text = "";
                txtRemarks.Text = "";

                ddlAppointment.SelectedIndex = 0;
                ddlLaboratory.SelectedIndex = 0;
                ddlCategory.SelectedIndex = 0;
                ddlResultStatus.SelectedIndex = 0;

                ShowMessage(
                    "Fictional laboratory report saved! " +
                    "Report Code: " + savedCode,
                    false);
            }
            catch (Exception ex)
            {
                HandleError(ex);
            }
        }

        private void DisableForm()
        {
            btnSaveReport.Enabled = false;

            ddlAppointment.Items.Clear();
            ddlLaboratory.Items.Clear();

            ddlAppointment.Enabled = false;
            ddlLaboratory.Enabled = false;

            txtTestName.Enabled = false;
            ddlCategory.Enabled = false;
            txtParameter.Enabled = false;
            txtResult.Enabled = false;
            txtUnit.Enabled = false;
            txtNormalRange.Enabled = false;
            ddlResultStatus.Enabled = false;
            txtRemarks.Enabled = false;
        }

        private void ShowMessage(string message, bool isError)
        {
            lblMessage.Text = Server.HtmlEncode(message);

            lblMessage.CssClass = isError
                ? "text-danger d-block mb-3"
                : "text-success d-block mb-3";

            lblMessage.Visible = true;
        }

        private void HandleError(Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                "Hospital Manager lab report error: " + ex);

            DisableForm();

            Response.StatusCode = 503;

            ShowMessage(
                "Laboratory report operation is " +
                "temporarily unavailable.",
                true);
        }
    }
}
