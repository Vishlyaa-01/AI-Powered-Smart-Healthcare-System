
using System;
using System.Threading.Tasks;
using System.Web;
using SmartHealthcareWeb.DataAccess;
using SmartHealthcareWeb.Helpers;
using SmartHealthcareWeb.Models;
using SmartHealthcareWeb.Services;

namespace SmartHealthcareWeb.Admin
{
    public partial class MLDemo : SecurePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(
                HttpCacheability.NoCache);

            Response.Cache.SetNoStore();

            Response.Cache.SetExpires(
                DateTime.UtcNow.AddDays(-1));

            // Admin authorization.
            var account =
                AuthorizationHelper.GetAuthorizedUser(
                    Context, "Admin");

            if (account == null)
            {
                AuthorizationHelper.RedirectUnauthorized(
                    Context);
                return;
            }

            if (!IsPostBack)
            {
                RegisterAsyncTask(
                    new System.Web.UI.PageAsyncTask(
                        LoadHistoryAsync));
            }
        }

        private async Task LoadHistoryAsync()
        {
            // Recheck authorization before reading records.
            var account =
                AuthorizationHelper.GetAuthorizedUser(
                    Context, "Admin");

            if (account == null)
            {
                AuthorizationHelper.RedirectUnauthorized(
                    Context);
                return;
            }

            try
            {
                var repository =
                    new MLAssessmentRepository();

                var assessments =
                    await repository.GetRecentAsync(20);

                gvHistory.DataSource = assessments;
                gvHistory.DataBind();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);

                lblModelMessage.Text =
                    "Unable to load demonstration history.";
            }
        }

        protected async void btnPredict_Click(
            object sender, EventArgs e)
        {
            // Recheck authorization before executing.
            var account =
                AuthorizationHelper.GetAuthorizedUser(
                    Context, "Admin");

            if (account == null)
            {
                AuthorizationHelper.RedirectUnauthorized(
                    Context);
                return;
            }

            btnPredict.Enabled = false;

            try
            {
                // Predefined fictional measurements.
                int age = 55;
                int gender = 1;
                double bmi = 31.5;
                double systolicBP = 135;
                double diastolicBP = 85;

                var mlService =
                    new MachineLearningService();

                var result = await mlService.PredictAsync(
                    age,
                    gender,
                    bmi,
                    systolicBP,
                    diastolicBP);

                if (result == null)
                {
                    throw new InvalidOperationException(
                        "Empty prediction response.");
                }

                var assessment = new MLAssessment
                {
                    AssessmentCode = "DEMO-" +
                        Guid.NewGuid().ToString("N"),

                    Age = age,
                    Gender = gender,
                    BMI = bmi,
                    SystolicBP = systolicBP,
                    DiastolicBP = diastolicBP,

                    PredictedClass = result.PredictedClass,
                    ModelScore = result.ModelScore,
                    ModelName = result.ModelName,
                    ModelVersion = result.ModelVersion,
                    Disclaimer = result.Disclaimer,

                    IsDemo = true,
                    CreatedAt = DateTime.UtcNow
                };

                var repository =
                    new MLAssessmentRepository();

                await repository.SaveAsync(assessment);


                // Display the ML output.
                lblPredictedClass.Text =
                    result.PredictedClass.ToString();

                lblModelScore.Text =
                    result.ModelScore.ToString("F4");

                lblModelMessage.Text =
                    "Demonstration saved successfully. " +
                    HttpUtility.HtmlEncode(
                        result.Disclaimer);

                // Refresh history after saving.
                var assessments =
                    await repository.GetRecentAsync(20);

                gvHistory.DataSource = assessments;
                gvHistory.DataBind();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);

                lblModelMessage.Text =
                    "The demonstration could not be completed. " +
                    "Check the Python API and MongoDB connection.";
            }
            finally
            {
                btnPredict.Enabled = true;
            }
        }
    }
}
