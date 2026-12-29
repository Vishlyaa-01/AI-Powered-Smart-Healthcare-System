
using System;
using System.Web;
using SmartHealthcareWeb.Helpers;
using SmartHealthcareWeb.Services;

namespace SmartHealthcareWeb.Patient
{
    public partial class RecommendationTest : SecurePage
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
        }

        protected void btnGenerate_Click(
            object sender, EventArgs e)
        {
            // Recheck authorization before reading records.
            var account =
                AuthorizationHelper.GetAuthorizedUser(
                    Context, "Patient");

            if (account == null)
            {
                AuthorizationHelper.RedirectUnauthorized(
                    Context);
                return;
            }

            lstRecommendations.Items.Clear();
            lblMessage.Text = "";

            try
            {
                var service =
                    new RecommendationGenerationService();

                var recommendations =
                    service.GenerateForCurrentPatient(
                        Context);

                if (recommendations.Count == 0)
                {
                    lblMessage.Text =
                        "No follow-up guidance is available " +
                        "from your existing medical records.";

                    return;
                }

                foreach (var recommendation in recommendations)
                {
                    // ListItem.Text is rendered as HTML.

                    lstRecommendations.Items.Add(
                        new System.Web.UI.WebControls.ListItem(
                            recommendation.RecommendationText));

                }

                lblMessage.Text =
                    recommendations.Count +
                    " follow-up recommendation(s) generated.";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Recommendation test error: " + ex);

                lblMessage.Text =
                    "Unable to generate recommendations " +
                    "at this time.";
            }
        }
    }
}
