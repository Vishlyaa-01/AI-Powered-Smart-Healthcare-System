using MongoDB.Driver;
using SmartHealthcareWeb.DataAccess;
using System;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using SmartHealthcareWeb.Helpers;
using SmartHealthcareWeb.Services;

namespace SmartHealthcareWeb.Patient
{
    public partial class SymptomAssessment : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            var account = AuthorizationHelper.GetAuthorizedUser(
                Context, "Patient");

            if (account == null)
            {
                AuthorizationHelper.RedirectUnauthorized(Context);
                return;
            }
        }


        protected void btnGetRecommendation_Click(
            object sender, EventArgs e)
        {
            var account = AuthorizationHelper.GetAuthorizedUser(
                Context, "Patient");

            if (account == null)
            {
                AuthorizationHelper.RedirectUnauthorized(Context);
                return;
            }
            lblAssessmentMessage.Visible = false;
            pnlRecommendation.Visible = false;

            pnlRecommendation.CssClass =
                "assessment-result mb-4 animate-slide-up";

            pnlRecommendedDoctors.Visible = false;
            gvRecommendedDoctors.DataSource = null;
            gvRecommendedDoctors.DataBind();
            lblDoctorRecommendationMessage.Text = "";

            var selectedSymptoms = cblSymptoms.Items
                .Cast<ListItem>()
                .Where(item => item.Selected)
                .Select(item => item.Value)
                .ToList();

            if (selectedSymptoms.Count == 0)
            {
                lblAssessmentMessage.Text =
                    "Please select at least one symptom.";

                lblAssessmentMessage.Visible = true;
                return;
            }

            try
            {
                // Find the patient linked to the logged-in account.
                var patients = MongoDbContext.Database
                    .GetCollection<SmartHealthcareWeb.Models.Patient>(
                        "Patients");

                var patient = patients
                    .Find(p => p.UserId == account.Id)
                    .FirstOrDefault();

                if (patient == null)
                {
                    lblAssessmentMessage.Text =
                        "Patient profile was not found.";

                    lblAssessmentMessage.Visible = true;
                    return;
                }

                // Generate a recommendation.
                var service = new SymptomRecommendationService();

                var result = service.Evaluate(selectedSymptoms);

                // Prepare assessment document.
                var assessment =
                    new SmartHealthcareWeb.Models.SymptomAssessment
                    {
                        PatientId = patient.Id,
                        Symptoms = selectedSymptoms,
                        RecommendedSpecialization =
                            result.RecommendedSpecialization,
                        RecommendationText =
                            result.RecommendationText,
                        UrgencyLevel = result.UrgencyLevel,
                        EngineName = "RuleBasedSpecialtyRecommendation-v1"
                    };

                // Save assessment in MongoDB.
                var repository = new SymptomAssessmentRepository();
                repository.Save(assessment);

                // Display recommendation only after saving.
                lblRecommendedSpecialization.Text =
                    Server.HtmlEncode(
                        result.RecommendedSpecialization);

                lblUrgencyLevel.Text =
                    Server.HtmlEncode(result.UrgencyLevel);

                lblRecommendationText.Text =
                    Server.HtmlEncode(result.RecommendationText);

                pnlRecommendation.Visible = true;

                // Do not suggest routine appointments for emergencies.
                if (string.Equals(
                    result.UrgencyLevel,
                    "Emergency",
                    StringComparison.OrdinalIgnoreCase))
                {
                    pnlRecommendation.CssClass =
                        "assessment-result assessment-result-emergency " +
                        "mb-4 animate-slide-up";

                    pnlRecommendedDoctors.Visible = false;
                }
                else
                {
                    // Retrieve doctors matching the recommended specialty.
                    var doctorService =
                        new DoctorRecommendationService();

                    var matchingDoctors =
                        doctorService.GetMatchingDoctors(
                            result.RecommendedSpecialization, 5);

                    gvRecommendedDoctors.DataSource = matchingDoctors;
                    gvRecommendedDoctors.DataBind();

                    lblDoctorRecommendationMessage.Text =
                        matchingDoctors.Count > 0
                            ? "Available doctors matching your " +
                              "recommended specialization:"
                            : "No verified and available doctors " +
                              "currently match this specialization.";

                    pnlRecommendedDoctors.Visible = true;
                }

            }
            catch (ArgumentException ex)
            {
                lblAssessmentMessage.Text =
                    Server.HtmlEncode(ex.Message);

                lblAssessmentMessage.Visible = true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Symptom assessment error: " + ex);

                lblAssessmentMessage.Text =
                    "Unable to complete the assessment. " +
                    "Please try again.";

                lblAssessmentMessage.Visible = true;
            }
        }
    }
}
