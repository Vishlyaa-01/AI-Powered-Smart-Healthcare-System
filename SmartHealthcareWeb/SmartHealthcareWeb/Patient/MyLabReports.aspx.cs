
using System;
using System.Web;
using MongoDB.Driver;
using SmartHealthcareWeb.DataAccess;
using SmartHealthcareWeb.Helpers;

using PatientModel = SmartHealthcareWeb.Models.Patient;
using LabReportModel = SmartHealthcareWeb.Models.LabReport;

namespace SmartHealthcareWeb.Patient
{
    public partial class MyLabReports : SecurePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(
                HttpCacheability.NoCache);

            Response.Cache.SetNoStore();

            Response.Cache.SetExpires(
                DateTime.UtcNow.AddDays(-1));

            var account =
                AuthorizationHelper.GetAuthorizedUser(
                    Context, "Patient");

            if (account == null)
            {
                AuthorizationHelper.RedirectUnauthorized(
                    Context);
                return;
            }

            try
            {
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
                    LoadLabReports(patient.Id);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Patient lab reports error: " + ex);

                Response.StatusCode = 503;

                gvLabReports.Visible = false;

                lblMessage.Text =
                    "Unable to load laboratory reports.";

                lblMessage.CssClass =
                    "text-danger d-block mb-3";

                lblMessage.Visible = true;
            }
        }

        private void LoadLabReports(
            MongoDB.Bson.ObjectId patientId)
        {
            var reports = MongoDbContext.Database
                .GetCollection<LabReportModel>("LabReports");

            // Only return completed reports
            // belonging to the logged-in patient.
            var reportList = reports
                .Find(r =>
                    r.PatientId == patientId &&
                    r.ReportStatus == "Completed")
                .SortByDescending(r => r.ResultDate)
                .ToList();

            gvLabReports.DataSource = reportList;
            gvLabReports.DataBind();
        }
    }
}
