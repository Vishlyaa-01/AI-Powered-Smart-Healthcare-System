
using System;
using System.Globalization;
using System.Web.UI;
using SmartHealthcareWeb.Services;
using SmartHealthcareWeb.Helpers;
namespace SmartHealthcareWeb.Patient
{
    public partial class Register : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Prevent future dates in the date picker
            txtDOB.Attributes["max"] =
                DateTime.Today.ToString("yyyy-MM-dd");
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            lblMessage.Visible = false;

            // Check ASP.NET form validators
            if (!Page.IsValid)
            {
                return;
            }

            // Server-side password confirmation
            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                ShowMessage("Passwords do not match.", false);
                return;
            }

            // Validate date of birth
            DateTime dateOfBirth;

            bool validDate = DateTime.TryParseExact(
                txtDOB.Text,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out dateOfBirth
            );

            if (!validDate ||
                dateOfBirth.Date > DateTime.Today ||
                dateOfBirth.Date < new DateTime(1900, 1, 1))
            {
                ShowMessage(
                    "Please enter a valid date of birth.",
                    false
                );
                return;
            }

            // Collect registration information
            string fullName = txtFullName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string gender = ddlGender.SelectedValue;
            string password = txtPassword.Text;

            try
            {
                RegistrationService service =
                    new RegistrationService();

                string result = service.RegisterPatient(
                    fullName,
                    email,
                    phone,
                    dateOfBirth,
                    gender,
                    password
                );


                if (result != null &&
                    result.StartsWith(
                        "SUCCESS:",
                        StringComparison.Ordinal))
                {
                    string patientCode =
                        result.Substring("SUCCESS:".Length);

                    ShowMessage(
                        "Patient account created successfully! " +
                        "Your Unique Patient Code is: " +
                        patientCode +
                        ". Please save this code securely. " +
                        "You will use it to log in to SmartHealthcare.",
                        true
                    );


                    // Clear the form after successful registration
                    txtFullName.Text = "";
                    txtEmail.Text = "";
                    txtPhone.Text = "";
                    txtDOB.Text = "";
                    ddlGender.SelectedIndex = 0;
                    txtPassword.Text = "";
                    txtConfirmPassword.Text = "";
                }
                else
                {
                    ShowMessage(result, false);
                }
            }
            catch (Exception ex)
            {
                // Keep technical details out of the user interface
                System.Diagnostics.Debug.WriteLine(
                    "Registration error: " + ex
                );

                ShowMessage(
                    "Registration is temporarily unavailable. " +
                    "Please contact support.",
                    false
                );
            }
        }

        private void ShowMessage(string message, bool success)
        {
            lblMessage.Text = message;

            lblMessage.CssClass = success
                ? "text-success small fw-semibold"
                : "text-danger small fw-semibold";

            lblMessage.Visible = true;
        }
    }
}
