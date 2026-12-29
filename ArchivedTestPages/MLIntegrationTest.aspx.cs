
using System;
using System.Web;
using System.Web.UI;
using SmartHealthcareWeb.DataAccess;
using SmartHealthcareWeb.Models;
using SmartHealthcareWeb.Services;
using SmartHealthcareWeb.Helpers;

namespace SmartHealthcareWeb
{
    public partial class MLIntegrationTest : SecurePage
    {

        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(
                HttpCacheability.NoCache);

            Response.Cache.SetNoStore();

            Response.Cache.SetExpires(
                DateTime.UtcNow.AddDays(-1));

            var account = AuthorizationHelper.GetAuthorizedUser(
                Context, "Admin");

            if (account == null)
            {
                AuthorizationHelper.RedirectUnauthorized(Context);
                return;
            }
        }

        protected async void btnTestPrediction_Click(
            object sender, EventArgs e)
        {

            var account = AuthorizationHelper.GetAuthorizedUser(
                Context, "Admin");

            if (account == null)
            {
                AuthorizationHelper.RedirectUnauthorized(Context);
                return;
            }

            try
            {
                // Fixed fictional demonstration data.
                int age = 55;
                int gender = 1;
                double bmi = 31.5;
                double systolicBP = 135;
                double diastolicBP = 85;

                var mlService = new MachineLearningService();

                var result = await mlService.PredictAsync(
                    age,
                    gender,
                    bmi,
                    systolicBP,
                    diastolicBP
                );

                if (result == null)
                {
                    throw new InvalidOperationException(
                        "ML API returned an empty response.");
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

                var repository = new MLAssessmentRepository();

                await repository.SaveAsync(assessment);

                lblResult.Text =
                    "<strong>Prediction saved successfully!</strong>" +
                    "<br/><strong>Assessment Code:</strong> " +
                    HttpUtility.HtmlEncode(
                        assessment.AssessmentCode) +
                    "<br/><strong>Predicted Class:</strong> " +
                    result.PredictedClass +
                    "<br/><strong>Model Score:</strong> " +
                    result.ModelScore.ToString("F4") +
                    "<br/><strong>Model:</strong> " +
                    HttpUtility.HtmlEncode(result.ModelName) +
                    "<br/><strong>Disclaimer:</strong> " +
                    HttpUtility.HtmlEncode(result.Disclaimer);
            }
            catch (Exception)
            {
                lblResult.Text =
                    "ML integration or database operation failed. " +
                    "Check the FastAPI server and MongoDB connection.";
            }
        }
    }
}
