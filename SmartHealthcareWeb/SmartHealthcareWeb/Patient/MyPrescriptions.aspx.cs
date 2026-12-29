
using System;
using System.Web;
using MongoDB.Driver;
using SmartHealthcareWeb.DataAccess;
using SmartHealthcareWeb.Helpers;

using PatientModel = SmartHealthcareWeb.Models.Patient;
using PrescriptionModel =
    SmartHealthcareWeb.Models.Prescription;

namespace SmartHealthcareWeb.Patient
{
    public partial class MyPrescriptions : SecurePage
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
                // Verify Patient authentication.
                var account =
                    AuthorizationHelper.GetAuthorizedUser(
                        Context, "Patient");

                if (account == null)
                {
                    AuthorizationHelper.RedirectUnauthorized(
                        Context);
                    return;
                }

                // Find Patient profile.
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
                    LoadPrescriptions(patient.Id);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Patient prescriptions error: " + ex);

                Response.StatusCode = 503;

                gvPrescriptions.Visible = false;

                lblMessage.Text =
                    "Unable to load prescriptions.";

                lblMessage.CssClass =
                    "text-danger d-block mb-3";

                lblMessage.Visible = true;
            }
        }

        private void LoadPrescriptions(
            MongoDB.Bson.ObjectId patientId)
        {
            var prescriptions = MongoDbContext.Database
                .GetCollection<PrescriptionModel>(
                    "Prescriptions");

            // Retrieve only the logged-in Patient's prescriptions.
            var prescriptionList = prescriptions
                .Find(p => p.PatientId == patientId)
                .SortByDescending(p => p.PrescriptionDate)
                .ToList();

            gvPrescriptions.DataSource = prescriptionList;
            gvPrescriptions.DataBind();
        }
    }
}
