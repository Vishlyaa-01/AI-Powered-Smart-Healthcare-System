
using System;
using System.Web;
using System.Web.Security;
using MongoDB.Bson;
using MongoDB.Driver;
using SmartHealthcareWeb.DataAccess;
using UserModel = SmartHealthcareWeb.Models.User;

namespace SmartHealthcareWeb.Helpers
{
    public static class AuthorizationHelper
    {
        public static UserModel GetAuthorizedUser(
            HttpContext context,
            string requiredRole)
        {
            if (context == null ||
                context.User == null ||
                context.User.Identity == null ||
                !context.User.Identity.IsAuthenticated)
            {
                return null;
            }

            ObjectId userId;

            if (!ObjectId.TryParse(
                context.User.Identity.Name,
                out userId))
            {
                return null;
            }

            var users = MongoDbContext.Database
                .GetCollection<UserModel>("Users");

            var account = users
                .Find(u => u.Id == userId)
                .FirstOrDefault();

            if (account == null ||
                !account.IsActive ||
                !string.Equals(
                    account.Role,
                    requiredRole,
                    StringComparison.Ordinal))
            {
                return null;
            }

            return account;
        }

        public static void RedirectUnauthorized(
            HttpContext context)
        {
            FormsAuthentication.SignOut();

            context.Session?.Clear();
            context.Session?.Abandon();

            context.Response.Redirect(
                VirtualPathUtility.ToAbsolute(
                    "~/Login.aspx"),
                false);

            context.ApplicationInstance.CompleteRequest();
        }
    }
}
