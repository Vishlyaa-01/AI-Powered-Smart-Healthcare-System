using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System;
using System.Web;
using System.Web.UI.WebControls;
using MongoDB.Bson;
using MongoDB.Driver;
using SmartHealthcareWeb.DataAccess;
using SmartHealthcareWeb.Helpers;

using LaboratoryModel = SmartHealthcareWeb.Models.Laboratory;

namespace SmartHealthcareWeb.Admin
{
    public partial class VerifyLaboratories : SecurePage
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
                LoadLaboratories();
                LoadPaymentLaboratories();
            }

        }

        private void LoadLaboratories()
        {
            try
            {
                var laboratories = MongoDbContext.Database
                    .GetCollection<LaboratoryModel>(
                        "Laboratories");

                var labList = laboratories
                    .Find(
                        FilterDefinition<LaboratoryModel>.Empty)
                    .SortBy(l => l.LabName)
                    .ToList();

                gvLaboratories.DataSource = labList;
                gvLaboratories.DataBind();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Load laboratories error: " + ex);

                gvLaboratories.Visible = false;
                Response.StatusCode = 503;

                ShowMessage(
                    "Unable to load laboratories.",
                    true);
            }
        }

        protected void gvLaboratories_RowCommand(
            object sender,
            GridViewCommandEventArgs e)
        {
            if (e.CommandName != "ApproveLaboratory")
                return;

            // Recheck Admin authorization before update.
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
                ObjectId laboratoryId;

                if (!ObjectId.TryParse(
                    Convert.ToString(e.CommandArgument),
                    out laboratoryId))
                {
                    ShowMessage(
                        "Invalid laboratory identifier.",
                        true);
                    return;
                }

                var laboratories = MongoDbContext.Database
                    .GetCollection<LaboratoryModel>(
                        "Laboratories");

                // Update only an active, unverified laboratory.
                var filter =
                    Builders<LaboratoryModel>.Filter.And(
                        Builders<LaboratoryModel>.Filter.Eq(
                            l => l.Id, laboratoryId),
                        Builders<LaboratoryModel>.Filter.Eq(
                            l => l.IsActive, true),
                        Builders<LaboratoryModel>.Filter.Eq(
                            l => l.IsVerified, false)
                    );

                var update =
                    Builders<LaboratoryModel>.Update
                        .Set(l => l.IsVerified, true)
                        .Set(l => l.UpdatedAt,
                            DateTime.UtcNow);

                var result = laboratories.UpdateOne(
                    filter, update);

                if (result.ModifiedCount == 1)
                {
                    ShowMessage(
                        "Laboratory verified successfully!",
                        false);
                }
                else
                {
                    ShowMessage(
                        "Laboratory could not be approved. " +
                        "It may already be verified or inactive.",
                        true);
                }

                LoadLaboratories();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Laboratory verification error: " + ex);

                Response.StatusCode = 503;

                ShowMessage(
                    "Unable to complete laboratory verification.",
                    true);
            }
        }


        protected void btnSaveLabPayment_Click(
            object sender, EventArgs e)
        {
            var account = AuthorizationHelper.GetAuthorizedUser(
                Context, "Admin");

            if (account == null)
            {
                AuthorizationHelper.RedirectUnauthorized(Context);
                return;
            }

            lblLabPaymentMessage.Visible = false;

            ObjectId laboratoryId;

            if (!ObjectId.TryParse(
                ddlPaymentLaboratory.SelectedValue,
                out laboratoryId))
            {
                ShowLabPaymentMessage(
                    "Please select a valid laboratory.", false);
                return;
            }

            var selectedMethods = cblLabPaymentMethods.Items
                .Cast<ListItem>()
                .Where(item => item.Selected)
                .Select(item => item.Value)
                .ToList();

            var allowedMethods = new HashSet<string>
    {
        "Cash", "UPI", "Card", "Net Banking"
    };

            if (selectedMethods.Count == 0 ||
                selectedMethods.Distinct().Count() != selectedMethods.Count ||
                selectedMethods.Any(m => !allowedMethods.Contains(m)))
            {
                ShowLabPaymentMessage(
                    "Select at least one valid payment method.", false);
                return;
            }

            string upiId = txtLabUpiId.Text.Trim();
            string instructions = txtLabPaymentInstructions.Text.Trim();

            if (upiId.Length > 100 ||
                (upiId.Length > 0 &&
                 !Regex.IsMatch(
                     upiId,
                     @"\A[A-Za-z0-9._-]{2,}@[A-Za-z0-9.-]{2,}\z")))
            {
                ShowLabPaymentMessage(
                    "Enter a valid UPI ID or leave it blank.", false);
                return;
            }

            if (instructions.Length > 500)
            {
                ShowLabPaymentMessage(
                    "Payment instructions cannot exceed 500 characters.",
                    false);
                return;
            }

            if (!selectedMethods.Contains("UPI") &&
                !string.IsNullOrEmpty(upiId))
            {
                ShowLabPaymentMessage(
                    "Select UPI before providing a UPI ID.",
                    false);
                return;
            }

            try
            {
                var laboratories = MongoDbContext.Database
                    .GetCollection<LaboratoryModel>("Laboratories");

                // Update only the selected, active,
                // administrator-verified laboratory.
                var filter = Builders<LaboratoryModel>.Filter.And(
                    Builders<LaboratoryModel>.Filter.Eq(
                        l => l.Id, laboratoryId),
                    Builders<LaboratoryModel>.Filter.Eq(
                        l => l.IsActive, true),
                    Builders<LaboratoryModel>.Filter.Eq(
                        l => l.IsVerified, true)
                );

                var update = Builders<LaboratoryModel>.Update
                    .Set(l => l.AcceptedPaymentMethods, selectedMethods)
                    .Set(l => l.UpiId,
                        string.IsNullOrWhiteSpace(upiId) ? null : upiId)
                    .Set(l => l.PaymentInstructions,
                        string.IsNullOrWhiteSpace(instructions)
                            ? null : instructions)
                    .Set(l => l.UpdatedAt, DateTime.UtcNow);

                var result = laboratories.UpdateOne(filter, update);

                if (result.MatchedCount == 0)
                {
                    ShowLabPaymentMessage(
                        "The selected laboratory is not active " +
                        "and verified, or could not be found.",
                        false);
                    return;
                }

                ShowLabPaymentMessage(
                    "Laboratory payment information updated successfully.",
                    true);

                LoadLaboratories();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Laboratory payment update error: " + ex);

                ShowLabPaymentMessage(
                    "Unable to confirm the payment update. " +
                    "Refresh the page before trying again.",
                    false);
            }
        }

        private void ShowLabPaymentMessage(
            string message, bool success)
        {
            lblLabPaymentMessage.Text =
                Server.HtmlEncode(message);

            lblLabPaymentMessage.CssClass =
                success
                    ? "text-success d-block mb-3"
                    : "text-danger d-block mb-3";

            lblLabPaymentMessage.Visible = true;
        }


        private void LoadPaymentLaboratories()
        {
            try
            {
                var laboratories = MongoDbContext.Database
                    .GetCollection<LaboratoryModel>("Laboratories");

                // Only active, verified laboratories can
                // have payment information configured.
                var labList = laboratories
                    .Find(l => l.IsVerified && l.IsActive)
                    .SortBy(l => l.LabName)
                    .ToList();

                ddlPaymentLaboratory.Items.Clear();

                ddlPaymentLaboratory.Items.Add(
                    new ListItem("-- Select Laboratory --", ""));

                foreach (var lab in labList)
                {
                    ddlPaymentLaboratory.Items.Add(
                        new ListItem(
                            lab.LabCode + " - " + lab.LabName,
                            lab.Id.ToString()));
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Load laboratory payment dropdown error: " + ex);

                ddlPaymentLaboratory.Items.Clear();
                ddlPaymentLaboratory.Items.Add(
                    new ListItem("-- Unable to load laboratories --", ""));

                ShowMessage(
                    "Unable to load laboratories for payment management.",
                    true);
            }
        }

        private void ShowMessage(
            string message, bool isError)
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
