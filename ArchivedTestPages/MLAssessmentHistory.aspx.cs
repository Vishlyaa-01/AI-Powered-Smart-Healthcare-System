
using System;
using System.Web;
using System.Web.UI;
using System.Threading.Tasks;
using SmartHealthcareWeb.DataAccess;
using SmartHealthcareWeb.Helpers;

namespace SmartHealthcareWeb
{
    public partial class MLAssessmentHistory : SecurePage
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
                    new PageAsyncTask(LoadAssessmentsAsync)
                );
            }
        }

        private async Task LoadAssessmentsAsync()
        {
            // Recheck before retrieving records.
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

                gvAssessments.DataSource = assessments;
                gvAssessments.DataBind();
            }
            catch (Exception)
            {
                lblMessage.Text =
                    "Unable to load assessment history. " +
                    "Please check the MongoDB connection.";
            }
        }
    }
}
