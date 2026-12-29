
using System;
using System.Web;
using System.Web.UI.WebControls;
using MongoDB.Bson;
using MongoDB.Driver;
using SmartHealthcareWeb.DataAccess;
using SmartHealthcareWeb.Helpers;

using HospitalModel = SmartHealthcareWeb.Models.Hospital;
using UserModel = SmartHealthcareWeb.Models.User;

namespace SmartHealthcareWeb.Admin
{
    public partial class VerifyHospitals : SecurePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(
                HttpCacheability.NoCache);

            Response.Cache.SetNoStore();

            Response.Cache.SetExpires(
                DateTime.UtcNow.AddDays(-1));

            // Verify Admin role.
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
                LoadHospitals();
            }
        }

        private void LoadHospitals()
        {
            try
            {
                var hospitals = MongoDbContext.Database
                    .GetCollection<HospitalModel>(
                        "Hospitals");

                var hospitalList = hospitals
                    .Find(
                        FilterDefinition<HospitalModel>.Empty)
                    .SortBy(h => h.HospitalName)
                    .ToList();

                gvHospitals.DataSource = hospitalList;
                gvHospitals.DataBind();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Load hospitals error: " + ex);

                Response.StatusCode = 503;

                gvHospitals.Visible = false;

                ShowMessage(
                    "Unable to load hospitals.",
                    true);
            }
        }

        protected void gvHospitals_RowCommand(
            object sender,
            GridViewCommandEventArgs e)
        {
            if (e.CommandName != "ApproveHospital")
                return;

            // Recheck Admin authorization on every action.
            var adminAccount =
                AuthorizationHelper.GetAuthorizedUser(
                    Context, "Admin");

            if (adminAccount == null)
            {
                AuthorizationHelper.RedirectUnauthorized(
                    Context);
                return;
            }

            try
            {
                // Step 1: Validate hospital identifier.
                ObjectId hospitalId;

                if (!ObjectId.TryParse(
                    Convert.ToString(e.CommandArgument),
                    out hospitalId))
                {
                    ShowMessage(
                        "Invalid hospital identifier.",
                        true);
                    return;
                }

                var hospitals = MongoDbContext.Database
                    .GetCollection<HospitalModel>(
                        "Hospitals");

                var users = MongoDbContext.Database
                    .GetCollection<UserModel>(
                        "Users");

                // Step 2: Retrieve selected hospital.
                var hospital = hospitals
                    .Find(h => h.Id == hospitalId)
                    .FirstOrDefault();

                if (hospital == null)
                {
                    ShowMessage(
                        "Hospital was not found.",
                        true);
                    return;
                }


                // Step 3: Verify linked Hospital Manager.
                // Older hospital records may have no
                // managerUserId, so handle that separately.
                if (hospital.ManagerUserId.HasValue)
                {
                    ObjectId managerUserId =
                        hospital.ManagerUserId.Value;

                    // Find the associated HospitalManager.
                    var manager = users
                        .Find(u =>
                            u.Id == managerUserId &&
                            u.Role == "HospitalManager")
                        .FirstOrDefault();

                    if (manager == null)
                    {
                        ShowMessage(
                            "Hospital Manager account was " +
                            "not found. Hospital approval " +
                            "was cancelled.",
                            true);
                        return;
                    }

                    if (!manager.IsActive)
                    {
                        ShowMessage(
                            "The linked Hospital Manager " +
                            "account is inactive. Hospital " +
                            "approval was cancelled.",
                            true);
                        return;
                    }

                    // Confirm that the manager has not
                    // been linked to multiple hospitals.
                    // This public registration workflow
                    // expects one hospital per manager.
                    var linkedHospitals = hospitals
                        .Find(h =>
                            h.ManagerUserId == managerUserId)
                        .Limit(2)
                        .ToList();

                    if (linkedHospitals.Count != 1 ||
                        linkedHospitals[0].Id != hospitalId)
                    {
                        ShowMessage(
                            "The Hospital Manager is linked " +
                            "to multiple or inconsistent " +
                            "hospital profiles. Approval " +
                            "requires administrator review.",
                            true);
                        return;
                    }

                    // Step 4: Verify linked User first.
                    // If hospital approval subsequently
                    // fails, the hospital remains pending,
                    // so management pages remain blocked.
                    if (!manager.IsVerified)
                    {
                        var managerFilter =
                            Builders<UserModel>.Filter.And(
                                Builders<UserModel>.Filter.Eq(
                                    u => u.Id,
                                    managerUserId),

                                Builders<UserModel>.Filter.Eq(
                                    u => u.Role,
                                    "HospitalManager"),

                                Builders<UserModel>.Filter.Eq(
                                    u => u.IsActive,
                                    true),

                                Builders<UserModel>.Filter.Eq(
                                    u => u.IsVerified,
                                    false)
                            );

                        var managerUpdate =
                            Builders<UserModel>.Update
                                .Set(
                                    u => u.IsVerified,
                                    true)
                                .Set(
                                    u => u.UpdatedAt,
                                    DateTime.UtcNow);

                        var managerResult =
                            users.UpdateOne(
                                managerFilter,
                                managerUpdate);

                        if (managerResult.ModifiedCount != 1)
                        {
                            // Handle a possible concurrent
                            // approval by checking state again.
                            var currentManager = users
                                .Find(u =>
                                    u.Id == managerUserId)
                                .FirstOrDefault();

                            if (currentManager == null ||
                                !currentManager.IsActive ||
                                !currentManager.IsVerified ||
                                currentManager.Role !=
                                    "HospitalManager")
                            {
                                ShowMessage(
                                    "Unable to verify the " +
                                    "linked Hospital Manager.",
                                    true);
                                return;
                            }
                        }
                    }
                }


                // Step 5: Approve the hospital if necessary.
                // Linked manager verification was handled above.

                if (!hospital.IsVerified)
                {
                    var hospitalFilter =
                        Builders<HospitalModel>.Filter.And(
                            Builders<HospitalModel>.Filter.Eq(
                                h => h.Id, hospitalId),
                            Builders<HospitalModel>.Filter.Eq(
                                h => h.IsVerified, false)
                        );

                    var hospitalUpdate =
                        Builders<HospitalModel>.Update
                            .Set(h => h.IsVerified, true)
                            .Set(h => h.UpdatedAt, DateTime.UtcNow);

                    var result = hospitals.UpdateOne(
                        hospitalFilter,
                        hospitalUpdate);

                    // Confirm the current state, including concurrent updates.
                    var currentHospital = hospitals
                        .Find(h => h.Id == hospitalId)
                        .FirstOrDefault();

                    if (currentHospital == null ||
                        !currentHospital.IsVerified)
                    {
                        ShowMessage(
                            "Hospital verification could not be completed.",
                            true);
                        return;
                    }
                }

                ShowMessage(
                    hospital.ManagerUserId.HasValue
                        ? "Hospital and linked Hospital Manager " +
                          "verification completed successfully!"
                        : "Hospital verified. No manager account is linked.",
                    false);



                // Step 6: Refresh Admin GridView.
                LoadHospitals();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Hospital verification error: " + ex);

                Response.StatusCode = 503;

                ShowMessage(
                    "Unable to complete hospital verification. " +
                    "Check the linked account and hospital " +
                    "status before retrying.",
                    true);
            }
        }

        private void ShowMessage(
            string message,
            bool isError)
        {
            lblMessage.Text =
                Server.HtmlEncode(message);

            lblMessage.CssClass = isError
                ? "text-danger d-block mb-3"
                : "text-success d-block mb-3";

            lblMessage.Visible = true;
        }
    }
}
