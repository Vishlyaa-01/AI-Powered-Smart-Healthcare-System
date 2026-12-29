
using System;
using System.Web;
using SmartHealthcareWeb.Helpers;

namespace SmartHealthcareWeb.Admin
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

            var account =
                AuthorizationHelper.GetAuthorizedUser(
                    Context, "Admin");

            if (account == null)
            {
                AuthorizationHelper.RedirectUnauthorized(
                    Context);
                return;
            }

            Response.Redirect(
                ResolveUrl("~/Admin/VerifyLaboratories.aspx"),
                false);

            Context.ApplicationInstance.CompleteRequest();
        }

        protected void btnSaveReport_Click(
            object sender, EventArgs e)
        {
            // Retired: Admins cannot create lab reports.
            Response.Redirect(
                ResolveUrl("~/Admin/VerifyLaboratories.aspx"),
                false);

            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
