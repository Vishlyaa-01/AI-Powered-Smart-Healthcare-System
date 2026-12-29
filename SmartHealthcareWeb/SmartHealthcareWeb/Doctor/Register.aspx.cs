
using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using MongoDB.Bson;
using MongoDB.Driver;
using SmartHealthcareWeb.DataAccess;
using SmartHealthcareWeb.Services;

using HospitalModel = SmartHealthcareWeb.Models.Hospital;

namespace SmartHealthcareWeb.Doctor
{
    public partial class Register : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(
                HttpCacheability.NoCache);

            Response.Cache.SetNoStore();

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
                    .GetCollection<HospitalModel>("Hospitals");

                var hospitalList = hospitals
                    .Find(h => h.IsVerified == true)
                    .SortBy(h => h.HospitalName)
                    .ToList();

                ddlHospital.Items.Clear();

                ddlHospital.Items.Add(
                    new ListItem(
                        "-- Select Hospital --", ""));

                foreach (var hospital in hospitalList)
                {
                    ddlHospital.Items.Add(
                        new ListItem(
                            hospital.HospitalName + " (" +
                            hospital.HospitalCode + ")",
                            hospital.Id.ToString()));
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Load hospitals error: " + ex);

                ShowMessage(
                    "Unable to load hospitals. Please try again.",
                    false);

                btnRegister.Enabled = false;
            }
        }

        protected void btnRegister_Click(
            object sender, EventArgs e)
        {
            lblMessage.Visible = false;

            if (!Page.IsValid)
                return;

            // Confirm passwords on the server.
            if (txtPassword.Text !=
                txtConfirmPassword.Text)
            {
                ShowMessage(
                    "Passwords do not match.", false);
                return;
            }

            int experienceYears;

            if (!int.TryParse(
                txtExperience.Text.Trim(),
                out experienceYears) ||
                experienceYears < 0 ||
                experienceYears > 70)
            {
                ShowMessage(
                    "Please enter valid years of experience " +
                    "between 0 and 70.",
                    false);
                return;
            }

            ObjectId hospitalId;

            if (!ObjectId.TryParse(
                ddlHospital.SelectedValue,
                out hospitalId))
            {
                ShowMessage(
                    "Please select a hospital.", false);
                return;
            }

            try
            {
                var service = new RegistrationService();

                string result = service.RegisterDoctor(
                    txtFullName.Text,
                    txtEmail.Text,
                    txtPhone.Text,
                    ddlGender.SelectedValue,
                    txtQualification.Text,
                    txtSpecialization.Text,
                    txtLicenseNumber.Text,
                    experienceYears,
                    hospitalId,
                    txtPassword.Text
                );


                if (result != null &&
                    result.StartsWith(
                        "SUCCESS:",
                        StringComparison.Ordinal))
                {
                    string doctorCode =
                        result.Substring("SUCCESS:".Length);

                    ShowMessage(
                        "Doctor registration submitted successfully! " +
                        "Your Unique Doctor Code is: " +
                        doctorCode +
                        ". Please save this code securely. " +
                        "You will use it with your password to sign in. " +
                        "Your account is pending administrator verification.",
                        true);


                    // Clear registration fields.
                    txtFullName.Text = "";
                    txtEmail.Text = "";
                    txtPhone.Text = "";

                    ddlGender.SelectedIndex = 0;

                    txtQualification.Text = "";
                    txtSpecialization.Text = "";
                    txtLicenseNumber.Text = "";
                    txtExperience.Text = "";

                    ddlHospital.SelectedIndex = 0;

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
                System.Diagnostics.Debug.WriteLine(
                    "Doctor registration page error: " + ex);

                ShowMessage(
                    "Doctor registration is temporarily unavailable.",
                    false);
            }
        }

        private void ShowMessage(
            string message, bool success)
        {
            lblMessage.Text =
                Server.HtmlEncode(message);

            lblMessage.CssClass = success
                ? "text-success fw-semibold d-block mb-3"
                : "text-danger fw-semibold d-block mb-3";

            lblMessage.Visible = true;
        }
    }
}
