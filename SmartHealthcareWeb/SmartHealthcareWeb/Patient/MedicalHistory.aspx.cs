
using System;
using System.Web;
using MongoDB.Driver;
using SmartHealthcareWeb.DataAccess;
using SmartHealthcareWeb.Helpers;

using PatientModel = SmartHealthcareWeb.Models.Patient;
using MedicalRecordModel =
    SmartHealthcareWeb.Models.MedicalRecord;

namespace SmartHealthcareWeb.Patient
{
    public partial class MedicalHistory : SecurePage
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
                // Check Patient authentication.
                var account =
                    AuthorizationHelper.GetAuthorizedUser(
                        Context, "Patient");

                if (account == null)
                {
                    AuthorizationHelper.RedirectUnauthorized(
                        Context);
                    return;
                }

                // Retrieve the logged-in Patient profile.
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
                    LoadMedicalRecords(patient.Id);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Medical history error: " + ex);

                Response.StatusCode = 503;

                gvMedicalRecords.Visible = false;

                lblMessage.Text =
                    "Unable to load medical history.";

                lblMessage.CssClass =
                    "text-danger d-block mb-3";

                lblMessage.Visible = true;
            }
        }

        private void LoadMedicalRecords(
            MongoDB.Bson.ObjectId patientId)
        {
            var records = MongoDbContext.Database
                .GetCollection<MedicalRecordModel>(
                    "MedicalRecords");

            // Only retrieve records owned by this Patient.
            var medicalHistory = records
                .Find(r => r.PatientId == patientId)
                .SortByDescending(r => r.RecordDate)
                .ToList();

            gvMedicalRecords.DataSource = medicalHistory;
            gvMedicalRecords.DataBind();
        }
    }
}
