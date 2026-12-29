
using System;
using System.Web;
using MongoDB.Driver;
using SmartHealthcareWeb.DataAccess;
using SmartHealthcareWeb.Helpers;
using SmartHealthcareWeb.Models;

namespace SmartHealthcareWeb.Admin
{
    public partial class ViewUsers : SecurePage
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
                LoadUsers();
            }
        }

        private void LoadUsers()
        {
            try
            {
                var users = MongoDbContext.Database
                    .GetCollection<User>("Users");

                var userList = users
                    .Find(FilterDefinition<User>.Empty)
                    .SortByDescending(u => u.CreatedAt)
                    .Project(u => new
                    {
                        u.FullName,
                        u.Email,
                        u.Role,
                        u.IsActive,
                        u.IsVerified,
                        u.CreatedAt
                    })
                    .ToList();

                gvUsers.DataSource = userList;
                gvUsers.DataBind();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Admin users error: " + ex);

                Response.StatusCode = 503;

                gvUsers.Visible = false;

                lblMessage.Text =
                    "Unable to load registered users.";

                lblMessage.CssClass =
                    "text-danger d-block mb-3";

                lblMessage.Visible = true;
            }
        }
    }
}
