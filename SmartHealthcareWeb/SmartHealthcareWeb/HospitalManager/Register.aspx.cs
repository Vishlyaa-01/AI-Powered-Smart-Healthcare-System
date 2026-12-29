
using System;
using System.Web;
using System.Web.UI;
using SmartHealthcareWeb.Services;

namespace SmartHealthcareWeb.HospitalManager
{
    public partial class Register : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(
                HttpCacheability.NoCache);

            Response.Cache.SetNoStore();

            Response.Cache.SetExpires(
                DateTime.UtcNow.AddDays(-1));
        }

        protected void btnRegister_Click(
            object sender, EventArgs e)
        {
            lblMessage.Visible = false;

            // Step 1: Validate password confirmation.
            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                ShowMessage(
                    "Passwords do not match.", true);
                return;
            }

            // Step 2: Validate required fields.
            if (string.IsNullOrWhiteSpace(
                    txtRepresentativeName.Text) ||
                string.IsNullOrWhiteSpace(
                    txtRepresentativeEmail.Text) ||
                string.IsNullOrWhiteSpace(
                    txtRepresentativePhone.Text) ||
                string.IsNullOrWhiteSpace(
                    txtHospitalName.Text) ||
                string.IsNullOrWhiteSpace(
                    ddlHospitalType.SelectedValue) ||
                string.IsNullOrWhiteSpace(
                    txtRegistrationNumber.Text) ||
                string.IsNullOrWhiteSpace(
                    txtHospitalEmail.Text) ||
                string.IsNullOrWhiteSpace(
                    txtHospitalPhone.Text) ||
                string.IsNullOrWhiteSpace(
                    txtAddressLine.Text) ||
                string.IsNullOrWhiteSpace(
                    txtCity.Text) ||
                string.IsNullOrWhiteSpace(
                    txtState.Text) ||
                string.IsNullOrWhiteSpace(
                    txtPostalCode.Text) ||
                string.IsNullOrWhiteSpace(
                    txtPassword.Text))
            {
                ShowMessage(
                    "Please complete all required fields.",
                    true);
                return;
            }

            try
            {
                // Step 3: Call existing registration service.
                var registrationService =
                    new RegistrationService();

                string result =
                    registrationService.RegisterHospital(
                        txtRepresentativeName.Text,
                        txtRepresentativeEmail.Text,
                        txtRepresentativePhone.Text,
                        txtHospitalName.Text,
                        ddlHospitalType.SelectedValue,
                        txtRegistrationNumber.Text,
                        txtHospitalEmail.Text,
                        txtHospitalPhone.Text,
                        txtAddressLine.Text,
                        txtCity.Text,
                        txtState.Text,
                        txtPostalCode.Text,
                        txtPassword.Text
                    );

                // Step 4: Display registration result.

                if (result != null &&
                    result.StartsWith(
                        "SUCCESS:",
                        StringComparison.Ordinal))
                {
                    string hospitalCode =
                        result.Substring("SUCCESS:".Length);

                    ShowMessage(
                        "Hospital registration submitted successfully! " +
                        "Your Unique Hospital Code is: " +
                        hospitalCode +
                        ". Please save this code securely. " +
                        "You will use it with your password to sign in. " +
                        "Your account is pending administrator verification.",
                        false);

                    ClearForm();
                }
                else
                {
                    ShowMessage(result, true);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Hospital registration page error: " + ex);

                ShowMessage(
                    "Hospital registration is temporarily " +
                    "unavailable. Please contact support.",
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

        private void ClearForm()
        {
            txtRepresentativeName.Text = "";
            txtRepresentativeEmail.Text = "";
            txtRepresentativePhone.Text = "";

            txtHospitalName.Text = "";
            ddlHospitalType.SelectedIndex = 0;
            txtRegistrationNumber.Text = "";
            txtHospitalEmail.Text = "";
            txtHospitalPhone.Text = "";

            txtAddressLine.Text = "";
            txtCity.Text = "";
            txtState.Text = "";
            txtPostalCode.Text = "";

            txtPassword.Text = "";
            txtConfirmPassword.Text = "";
        }
    }
}
