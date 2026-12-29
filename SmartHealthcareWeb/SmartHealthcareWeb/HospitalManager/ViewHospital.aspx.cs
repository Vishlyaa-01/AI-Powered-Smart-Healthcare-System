using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.UI.WebControls;
using System;
using System.Web;
using MongoDB.Driver;
using SmartHealthcareWeb.DataAccess;
using SmartHealthcareWeb.Helpers;
using SmartHealthcareWeb.Models;

namespace SmartHealthcareWeb.HospitalManager
{
    public partial class ViewHospital : SecurePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Prevent browser caching of hospital data.
            Response.Cache.SetCacheability(
                HttpCacheability.NoCache);

            Response.Cache.SetNoStore();

            Response.Cache.SetExpires(
                DateTime.UtcNow.AddDays(-1));

            // Hide hospital information by default.
            pnlHospital.Visible = false;

            try
            {
                // Step 1: Authenticate Hospital Manager.
                var account =
                    AuthorizationHelper.GetAuthorizedUser(
                        Context, "HospitalManager");

                if (account == null)
                {
                    AuthorizationHelper.RedirectUnauthorized(
                        Context);
                    return;
                }

                // Step 2: Retrieve only the hospital
                // associated with this manager.
                var hospitals = MongoDbContext.Database
                    .GetCollection<Hospital>("Hospitals");

                var hospital = hospitals
                    .Find(h => h.ManagerUserId == account.Id)
                    .FirstOrDefault();

                if (hospital == null)
                {
                    ShowError(
                        "No hospital is associated " +
                        "with this account.");
                    return;
                }

                // Step 3: Check both verification flags.
                bool isFullyVerified =
                    account.IsActive &&
                    account.IsVerified &&
                    hospital.IsVerified;

                if (!isFullyVerified)
                {
                    ShowError(
                        "Your hospital registration is pending " +
                        "administrator verification. " +
                        "Hospital management features are " +
                        "not available yet.");
                    return;
                }

                // Step 4: Display details only when verified.
                if (!IsPostBack)
                {
                    LoadHospitalDetails(hospital);
                }

                pnlHospital.Visible = true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Hospital profile error: " + ex);

                Response.StatusCode = 503;

                pnlHospital.Visible = false;

                ShowError(
                    "Unable to load hospital information.");
            }
        }

        private void LoadHospitalDetails(Hospital hospital)
        {
            lblHospitalName.Text =
                Server.HtmlEncode(hospital.HospitalName);

            lblCode.Text =
                Server.HtmlEncode(hospital.HospitalCode);

            lblType.Text =
                Server.HtmlEncode(hospital.HospitalType);

            lblRegistration.Text =
                Server.HtmlEncode(
                    hospital.RegistrationNumber);

            lblEmail.Text =
                Server.HtmlEncode(
                    hospital.Email ?? "N/A");

            lblPhone.Text =
                Server.HtmlEncode(
                    hospital.PhoneNumber ?? "N/A");

            lblDescription.Text =
                Server.HtmlEncode(
                    hospital.Description ?? "N/A");

            lblEmergency.Text =
                hospital.EmergencyServices == true
                    ? "Yes"
                    : "No";

            lblAmbulance.Text =
                hospital.AmbulanceAvailable == true
                    ? "Yes"
                    : "No";

            lblVerified.Text = "Verified";

            lblPaymentMethods.Text =
                hospital.AcceptedPaymentMethods != null &&
                hospital.AcceptedPaymentMethods.Count > 0
                    ? Server.HtmlEncode(
                        string.Join(", ",
                            hospital.AcceptedPaymentMethods))
                    : "Not provided";

            lblUpiId.Text =
                Server.HtmlEncode(
                    string.IsNullOrWhiteSpace(hospital.UpiId)
                        ? "Not provided"
                        : hospital.UpiId);

            lblPaymentInstructions.Text =
                Server.HtmlEncode(
                    string.IsNullOrWhiteSpace(
                        hospital.PaymentInstructions)
                        ? "Not provided"
                        : hospital.PaymentInstructions);

            // Load saved payment methods into checkboxes.
            foreach (System.Web.UI.WebControls.ListItem item
                     in cblPaymentMethods.Items)
            {
                item.Selected =
                    hospital.AcceptedPaymentMethods != null &&
                    hospital.AcceptedPaymentMethods.Contains(item.Value);
            }

            // Load saved UPI ID.
            txtUpiId.Text = hospital.UpiId ?? "";

            // Load saved payment instructions.
            txtPaymentInstructions.Text =
                hospital.PaymentInstructions ?? "";

        }
        protected void btnSavePaymentInfo_Click(
            object sender, EventArgs e)
        {
            var account = AuthorizationHelper.GetAuthorizedUser(
                Context, "HospitalManager");

            if (account == null)
            {
                AuthorizationHelper.RedirectUnauthorized(Context);
                return;
            }

            lblPaymentUpdateMessage.Visible = false;

            var selectedMethods = cblPaymentMethods.Items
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
                ShowPaymentMessage(
                    "Select at least one valid payment method.", false);
                return;
            }

            string upiId = txtUpiId.Text.Trim();
            string instructions = txtPaymentInstructions.Text.Trim();

            if (upiId.Length > 100 ||
                (upiId.Length > 0 &&
                 !Regex.IsMatch(upiId,
                     @"\A[A-Za-z0-9._-]{2,}@[A-Za-z0-9.-]{2,}\z")))
            {
                ShowPaymentMessage(
                    "Enter a valid UPI ID or leave it blank.", false);
                return;
            }

            if (instructions.Length > 500)
            {
                ShowPaymentMessage(
                    "Payment instructions cannot exceed 500 characters.",
                    false);
                return;
            }

            if (!selectedMethods.Contains("UPI") &&
                !string.IsNullOrEmpty(upiId))
            {
                ShowPaymentMessage(
                    "Select UPI as an accepted method before " +
                    "providing a UPI ID.", false);
                return;
            }

            try
            {
                var hospitals = MongoDbContext.Database
                    .GetCollection<Hospital>("Hospitals");

                // Every update is restricted to this manager's
                // own verified hospital.
                var filter = Builders<Hospital>.Filter.And(
                    Builders<Hospital>.Filter.Eq(
                        h => h.ManagerUserId, (MongoDB.Bson.ObjectId?)account.Id),
                    Builders<Hospital>.Filter.Eq(
                        h => h.IsVerified, true)
                );

                // Recheck account status at submission time.
                if (!account.IsActive || !account.IsVerified)
                {
                    ShowPaymentMessage(
                        "Your account is not approved for hospital updates.",
                        false);
                    return;
                }

                var update = Builders<Hospital>.Update
                    .Set(h => h.AcceptedPaymentMethods, selectedMethods)
                    .Set(h => h.UpiId,
                        string.IsNullOrWhiteSpace(upiId) ? null : upiId)
                    .Set(h => h.PaymentInstructions,
                        string.IsNullOrWhiteSpace(instructions)
                            ? null : instructions)
                    .Set(h => h.UpdatedAt, DateTime.UtcNow);

                var result = hospitals.UpdateOne(filter, update);

                if (result.MatchedCount == 0)
                {
                    ShowPaymentMessage(
                        "No verified hospital is linked to your account.",
                        false);
                    return;
                }

                ShowPaymentMessage(
                    "Payment information updated successfully.", true);

                var hospital = hospitals
                    .Find(filter)
                    .FirstOrDefault();

                if (hospital != null)
                    LoadHospitalDetails(hospital);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Hospital payment update error: " + ex);

                ShowPaymentMessage(
                    "Unable to confirm the payment information update. " +
                    "Refresh the page before trying again.", false);
            }
        }

        private void ShowPaymentMessage(string message, bool success)
        {
            lblPaymentUpdateMessage.Text =
                Server.HtmlEncode(message);

            lblPaymentUpdateMessage.CssClass =
                success
                    ? "text-success d-block mb-3"
                    : "text-danger d-block mb-3";

            lblPaymentUpdateMessage.Visible = true;
        }


        private void ShowError(string message)
        {
            pnlHospital.Visible = false;

            lblMessage.Text =
                Server.HtmlEncode(message);

            lblMessage.CssClass =
                "text-warning d-block mb-3";

            lblMessage.Visible = true;
        }
    }
}
