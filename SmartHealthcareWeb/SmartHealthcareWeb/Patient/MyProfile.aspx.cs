using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using MongoDB.Bson;
using System;
using System.Web;
using MongoDB.Driver;
using SmartHealthcareWeb.DataAccess;
using SmartHealthcareWeb.Helpers;
using System.Collections.Generic;
using SmartHealthcareWeb.Models;
using PatientModel = SmartHealthcareWeb.Models.Patient;
using SmartHealthcareWeb.Services;

namespace SmartHealthcareWeb.Patient
{
    public partial class MyProfile : SecurePage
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
                    Context, "Patient");

            if (account == null)
            {
                AuthorizationHelper.RedirectUnauthorized(
                    Context);
                return;
            }

            try
            {
                if (!IsPostBack)
                {
                    LoadPatientProfile(account.Id);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Patient profile error: " + ex);

                Response.StatusCode = 503;
                pnlProfile.Visible = false;

                lblMessage.Text =
                    "Unable to load your profile.";

                lblMessage.Visible = true;
            }
        }


        protected void btnSaveProfile_Click(
            object sender, EventArgs e)
        {
            var account =
                AuthorizationHelper.GetAuthorizedUser(
                    Context, "Patient");

            if (account == null)
            {
                AuthorizationHelper.RedirectUnauthorized(
                    Context);
                return;
            }

            pnlEditProfile.Visible = true;
            btnEditProfile.Visible = false;

            if (!Page.IsValid)
            {
                ShowProfileError(
                    "Please correct the invalid fields.");
                return;
            }

            string fullName = txtFullName.Text.Trim();
            string phone = txtPhone.Text.Trim();

            // Validate full name.
            if (fullName.Length < 2 ||
                fullName.Length > 100)
            {
                ShowProfileError(
                    "Full name must contain 2 to 100 characters.");
                return;
            }

            // Validate date of birth.
            DateTime dateOfBirth;

            if (!DateTime.TryParseExact(
                txtDOB.Text.Trim(),
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out dateOfBirth) ||
                dateOfBirth.Date > DateTime.Today ||
                dateOfBirth.Date < new DateTime(1900, 1, 1))
            {
                ShowProfileError(
                    "Please enter a valid date of birth.");
                return;
            }

            // Validate gender.
            string[] validGenders =
            {
        "Male", "Female", "Other",
        "Prefer not to say"
    };

            if (!validGenders.Contains(
                ddlGender.SelectedValue))
            {
                ShowProfileError(
                    "Please select a valid gender.");
                return;
            }

            // Validate blood group.
            string[] validBloodGroups =
            {
        "", "A+", "A-", "B+", "B-",
        "AB+", "AB-", "O+", "O-"
    };

            if (!validBloodGroups.Contains(
                ddlBloodGroup.SelectedValue))
            {
                ShowProfileError(
                    "Please select a valid blood group.");
                return;
            }

            // Validate optional height.
            double height;

            if (!string.IsNullOrWhiteSpace(txtHeight.Text) &&
                (!double.TryParse(
                    txtHeight.Text,
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out height) ||
                 double.IsNaN(height) ||
                 double.IsInfinity(height) ||
                 height < 30 ||
                 height > 250))
            {
                ShowProfileError(
                    "Height must be between 30 and 250 cm.");
                return;
            }

            // Validate optional weight.
            double weight;

            if (!string.IsNullOrWhiteSpace(txtWeight.Text) &&
                (!double.TryParse(
                    txtWeight.Text,
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out weight) ||
                 double.IsNaN(weight) ||
                 double.IsInfinity(weight) ||
                 weight < 1 ||
                 weight > 500))
            {
                ShowProfileError(
                    "Weight must be between 1 and 500 kg.");
                return;
            }

            // Validate phone number.
            if (!Regex.IsMatch(
                phone, @"^\+?[0-9]{10,15}$"))
            {
                ShowProfileError(
                    "Please enter a valid phone number.");
                return;
            }

            // Validate address fields.
            if (txtStreet.Text.Trim().Length > 300 ||
                txtCity.Text.Trim().Length > 100 ||
                txtState.Text.Trim().Length > 100 ||
                txtPostalCode.Text.Trim().Length > 10)
            {
                ShowProfileError(
                    "Please enter valid address details.");
                return;
            }

            // Validate emergency contact.
            string emergencyPhone =
                txtEmergencyPhone.Text.Trim();

            if (txtEmergencyName.Text.Trim().Length > 100 ||
                txtEmergencyRelationship.Text.Trim().Length > 50 ||
                (emergencyPhone.Length > 0 &&
                 !Regex.IsMatch(
                     emergencyPhone, @"^\+?[0-9]{10,15}$")))
            {
                ShowProfileError(
                    "Please enter valid emergency contact details.");
                return;
            }

            // Limit self-reported medical information.
            string[] medicalFields =
            {
        txtAllergies.Text,
        txtChronicDiseases.Text,
        txtMedications.Text,
        txtMedicalHistory.Text,
        txtSurgicalHistory.Text,
        txtFamilyHistory.Text
    };

            if (medicalFields.Any(
                field => field != null && field.Length > 2000))
            {
                ShowProfileError(
                    "Each medical information field must be " +
                    "2000 characters or fewer.");
                return;
            }

            // All server-side validation passed.
            // Save only the authenticated patient's profile.
            SavePatientChanges(account.Id);
        }

        private void ShowProfileError(string message)
        {
            lblMessage.Text =
                Server.HtmlEncode(message);

            lblMessage.CssClass =
                "text-danger d-block mb-3";

            lblMessage.Visible = true;
        }


        private void LoadPatientProfile(
            MongoDB.Bson.ObjectId userId)
        {
            var patients = MongoDbContext.Database
                .GetCollection<PatientModel>("Patients");

            var patient = patients
                .Find(p => p.UserId == userId)
                .FirstOrDefault();

            if (patient == null)
            {
                pnlProfile.Visible = false;

                lblMessage.Text =
                    "Patient profile was not found.";

                lblMessage.Visible = true;
                return;
            }

            lblPatientCode.Text =
                SafeText(patient.PatientCode);

            lblFullName.Text =
                SafeText(patient.FullName);

            lblDOB.Text = patient.DateOfBirth.HasValue
                ? patient.DateOfBirth.Value.ToString(
                    "dd MMM yyyy")
                : "Not provided";

            lblGender.Text =
                SafeText(patient.Gender);

            lblBloodGroup.Text =
                SafeText(patient.BloodGroup);

            lblHeight.Text = patient.Height.HasValue
                ? patient.Height.Value.ToString("0.##") + " cm"
                : "Not provided";

            lblWeight.Text = patient.Weight.HasValue
                ? patient.Weight.Value.ToString("0.##") + " kg"
                : "Not provided";

            lblEmail.Text =
                SafeText(patient.Email);

            lblPhone.Text =
                SafeText(patient.PhoneNumber);

            // Display residential address
            lblStreet.Text = SafeText(
                GetBsonString(patient.Address, "street"));

            lblCity.Text = SafeText(
                GetBsonString(patient.Address, "city"));

            lblState.Text = SafeText(
                GetBsonString(patient.Address, "state"));

            lblPostalCode.Text = SafeText(
                GetBsonString(patient.Address, "postalCode"));

            // Display the patient's existing profile photo.
            if (patient.ProfilePhotoId.HasValue)
            {
                imgProfilePhoto.ImageUrl =
                    ResolveUrl("~/ProfilePhoto.ashx") +
                    "?v=" + patient.ProfilePhotoId.Value.ToString();

                imgProfilePhoto.Visible = true;
            }
            else
            {
                imgProfilePhoto.Visible = false;
            }
            pnlProfile.Visible = true;
        }


        protected void btnEditProfile_Click(
            object sender, EventArgs e)
        {
            var account =
                AuthorizationHelper.GetAuthorizedUser(
                    Context, "Patient");

            if (account == null)
            {
                AuthorizationHelper.RedirectUnauthorized(
                    Context);
                return;
            }

            try
            {
                var patients = MongoDbContext.Database
                    .GetCollection<PatientModel>("Patients");

                var patient = patients
                    .Find(p => p.UserId == account.Id)
                    .FirstOrDefault();

                if (patient == null)
                {
                    pnlEditProfile.Visible = false;
                    return;
                }

                // Load existing values into editable controls.
                ddlBloodGroup.ClearSelection();

                if (!string.IsNullOrEmpty(patient.BloodGroup) &&
                    ddlBloodGroup.Items.FindByValue(
                        patient.BloodGroup) != null)
                {
                    ddlBloodGroup.SelectedValue =
                        patient.BloodGroup;
                }

                txtHeight.Text = patient.Height.HasValue
                    ? patient.Height.Value.ToString(
                        System.Globalization.CultureInfo.InvariantCulture)
                    : "";

                txtWeight.Text = patient.Weight.HasValue
                    ? patient.Weight.Value.ToString(
                        System.Globalization.CultureInfo.InvariantCulture)
                    : "";

                txtPhone.Text = patient.PhoneNumber ?? "";

                // Personal information
                txtFullName.Text =
                    patient.FullName ?? "";

                txtDOB.Text = patient.DateOfBirth.HasValue
                    ? patient.DateOfBirth.Value.ToString(
                        "yyyy-MM-dd")
                    : "";

                ddlGender.ClearSelection();

                if (!string.IsNullOrEmpty(patient.Gender) &&
                    ddlGender.Items.FindByValue(
                        patient.Gender) != null)
                {
                    ddlGender.SelectedValue =
                        patient.Gender;
                }

                // Residential address
                txtStreet.Text = GetBsonString(
                    patient.Address, "street");

                txtCity.Text = GetBsonString(
                    patient.Address, "city");

                txtState.Text = GetBsonString(
                    patient.Address, "state");

                txtPostalCode.Text = GetBsonString(
                    patient.Address, "postalCode");

                // Emergency contact
                txtEmergencyName.Text = GetBsonString(
                    patient.EmergencyContact, "name");

                txtEmergencyRelationship.Text = GetBsonString(
                    patient.EmergencyContact, "relationship");

                txtEmergencyPhone.Text = GetBsonString(
                    patient.EmergencyContact, "phoneNumber");

                // Self-reported medical information
                txtAllergies.Text = JoinItems(
                    patient.Allergies);

                txtChronicDiseases.Text = JoinItems(
                    patient.ChronicDiseases);

                txtMedications.Text = JoinItems(
                    patient.CurrentMedications);

                txtMedicalHistory.Text = JoinItems(
                    patient.PastMedicalHistory);

                txtSurgicalHistory.Text = JoinItems(
                    patient.PastSurgicalHistory);

                txtFamilyHistory.Text = JoinItems(
                    patient.FamilyMedicalHistory);

                pnlEditProfile.Visible = true;
                btnEditProfile.Visible = false;

                lblMessage.Visible = false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Edit profile error: " + ex);

                pnlEditProfile.Visible = false;

                lblMessage.Text =
                    "Unable to open profile editing.";

                lblMessage.CssClass =
                    "text-danger d-block mb-3";

                lblMessage.Visible = true;
            }
        }


        protected void btnCancelEdit_Click(
            object sender, EventArgs e)
        {
            pnlEditProfile.Visible = false;
            btnEditProfile.Visible = true;
            lblMessage.Visible = false;
        }


        private string GetBsonString(
            BsonDocument document,
            string fieldName)
        {
            if (document == null ||
                !document.Contains(fieldName))
            {
                return "";
            }

            BsonValue value = document[fieldName];

            if (value == null ||
                value.IsBsonNull ||
                !value.IsString)
            {
                return "";
            }

            return value.AsString;
        }

        private string JoinItems(
            System.Collections.Generic.List<string> items)
        {
            if (items == null || items.Count == 0)
            {
                return "";
            }

            return string.Join(", ", items);
        }

        private void SavePatientChanges(ObjectId userId)
        {
            var patients = MongoDbContext.Database
                .GetCollection<PatientModel>("Patients");

            var users = MongoDbContext.Database
                .GetCollection<User>("Users");

            // Always identify the patient through
            // the authenticated UserId.
            var patient = patients
                .Find(p => p.UserId == userId)
                .FirstOrDefault();

            var account = users
                .Find(u =>
                    u.Id == userId &&
                    u.Role == "Patient" &&
                    u.IsActive)
                .FirstOrDefault();

            if (patient == null || account == null)
            {
                ShowProfileError(
                    "Your patient account was not found.");
                return;
            }

            string fullName = txtFullName.Text.Trim();

            DateTime dateOfBirth = DateTime.ParseExact(
                txtDOB.Text.Trim(),
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture);

            DateTime now = DateTime.UtcNow;

            double parsedHeight;
            double? height = string.IsNullOrWhiteSpace(
                txtHeight.Text)
                ? (double?)null
                : double.TryParse(
                    txtHeight.Text,
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out parsedHeight)
                    ? parsedHeight
                    : (double?)null;

            double parsedWeight;
            double? weight = string.IsNullOrWhiteSpace(
                txtWeight.Text)
                ? (double?)null
                : double.TryParse(
                    txtWeight.Text,
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out parsedWeight)
                    ? parsedWeight
                    : (double?)null;

            var update = Builders<PatientModel>.Update
                .Set(p => p.FullName, fullName)
                .Set(p => p.DateOfBirth,
                    DateTime.SpecifyKind(
                        dateOfBirth.Date,
                        DateTimeKind.Utc))
                .Set(p => p.Gender,
                    ddlGender.SelectedValue)
                .Set(p => p.BloodGroup,
                    ddlBloodGroup.SelectedValue)
                .Set(p => p.Height, height)
                .Set(p => p.Weight, weight)
                .Set(p => p.PhoneNumber,
                    txtPhone.Text.Trim())

                // Preserve other address subfields.
                .Set("address.street",
                    txtStreet.Text.Trim())
                .Set("address.city",
                    txtCity.Text.Trim())
                .Set("address.state",
                    txtState.Text.Trim())
                .Set("address.postalCode",
                    txtPostalCode.Text.Trim())

                // Preserve other emergency-contact subfields.
                .Set("emergencyContact.name",
                    txtEmergencyName.Text.Trim())
                .Set("emergencyContact.relationship",
                    txtEmergencyRelationship.Text.Trim())
                .Set("emergencyContact.phoneNumber",
                    txtEmergencyPhone.Text.Trim())

                // Self-reported medical information.
                .Set(p => p.Allergies,
                    ParseItems(txtAllergies.Text))
                .Set(p => p.ChronicDiseases,
                    ParseItems(txtChronicDiseases.Text))
                .Set(p => p.CurrentMedications,
                    ParseItems(txtMedications.Text))
                .Set(p => p.PastMedicalHistory,
                    ParseItems(txtMedicalHistory.Text))
                .Set(p => p.PastSurgicalHistory,
                    ParseItems(txtSurgicalHistory.Text))
                .Set(p => p.FamilyMedicalHistory,
                    ParseItems(txtFamilyHistory.Text))
                .Set(p => p.UpdatedAt, now);

            // Local standalone MongoDB does not support
            // multi-document transactions.
            // Use best-effort compensation if the second
            // update fails. This is not fully atomic.

            bool userNameChanged = false;

            try
            {
                var userUpdate = users.UpdateOne(
                    u => u.Id == userId &&
                         u.Role == "Patient" &&
                         u.IsActive &&
                         u.FullName == account.FullName,
                    Builders<User>.Update
                        .Set(u => u.FullName, fullName)
                        .Set(u => u.UpdatedAt, now));

                if (userUpdate.MatchedCount != 1)
                {
                    ShowProfileError(
                        "Your account changed. Reload and try again.");
                    return;
                }

                userNameChanged =
                    account.FullName != fullName;

                var patientUpdate = patients.UpdateOne(
                    p => p.Id == patient.Id &&
                         p.UserId == userId,
                    update);

                if (patientUpdate.MatchedCount != 1)
                {
                    throw new InvalidOperationException(
                        "Patient profile update did not match.");
                }

                pnlEditProfile.Visible = false;
                btnEditProfile.Visible = true;

                LoadPatientProfile(userId);

                lblMessage.Text =
                    "Your profile was updated successfully.";

                lblMessage.CssClass =
                    "text-success d-block mb-3";

                lblMessage.Visible = true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Save profile error: " + ex);

                // Best-effort restoration of the old name.
                if (userNameChanged)
                {
                    try
                    {
                        users.UpdateOne(
                            u => u.Id == userId &&
                                 u.FullName == fullName,
                            Builders<User>.Update
                                .Set(u => u.FullName,
                                    account.FullName)
                                .Set(u => u.UpdatedAt,
                                    DateTime.UtcNow));
                    }
                    catch (Exception rollbackEx)
                    {
                        System.Diagnostics.Debug.WriteLine(
                            "Profile name rollback failed: " +
                            rollbackEx);
                    }
                }

                ShowProfileError(
                    "Unable to save your profile. " +
                    "Please contact support if the problem continues.");
            }
        }

        private List<string> ParseItems(string value)
        {
            var items = new List<string>();

            if (string.IsNullOrWhiteSpace(value))
                return items;

            foreach (string part in value.Split(','))
            {
                string item = part.Trim();

                if (item.Length > 0 &&
                    !items.Contains(item))
                {
                    items.Add(item);
                }
            }

            return items;
        }


        protected void btnUploadPhoto_Click(
            object sender, EventArgs e)
        {
            var account =
                AuthorizationHelper.GetAuthorizedUser(
                    Context, "Patient");

            if (account == null)
            {
                AuthorizationHelper.RedirectUnauthorized(
                    Context);
                return;
            }

            if (!fuProfilePhoto.HasFile)
            {
                ShowProfileError(
                    "Please select a photograph.");
                return;
            }

            var storageService =
                new SecureFileStorageService();

            var patients = MongoDbContext.Database
                .GetCollection<PatientModel>("Patients");

            var uploadedFiles = MongoDbContext.Database
                .GetCollection<UploadedFile>("UploadedFiles");

            string storageKey = null;
            ObjectId newFileId = ObjectId.GenerateNewId();

            bool metadataInserted = false;
            bool patientUpdateAttempted = false;
            bool uploadCompleted = false;

            try
            {
                // Identify the authenticated patient.
                var patient = patients
                    .Find(p => p.UserId == account.Id)
                    .FirstOrDefault();

                if (patient == null)
                {
                    ShowProfileError(
                        "Patient profile was not found.");
                    return;
                }

                // Validate, re-encode and store the image.
                var storedImage =
                    storageService.SaveProfileImage(
                        fuProfilePhoto.PostedFile);

                storageKey = storedImage.StorageKey;

                // Prepare MongoDB file metadata.
                var fileRecord = new UploadedFile
                {
                    Id = newFileId,
                    OwnerUserId = account.Id,
                    DocumentType = "ProfilePhoto",
                    StorageKey = storedImage.StorageKey,
                    OriginalFileName =
                        System.IO.Path.GetFileName(
                            fuProfilePhoto.FileName),
                    ContentType = storedImage.ContentType,
                    FileSize = storedImage.FileSize,
                    UploadedAt = DateTime.UtcNow,
                    VerificationStatus = "NotRequired"
                };

                // Save metadata first.
                uploadedFiles.InsertOne(fileRecord);
                metadataInserted = true;

                // Link the new photograph to the patient.
                // Prevent overwriting a concurrent photo change.
                var filter =
                    Builders<PatientModel>.Filter.Where(
                        p => p.Id == patient.Id &&
                             p.UserId == account.Id &&
                             p.ProfilePhotoId ==
                                 patient.ProfilePhotoId);

                var update = Builders<PatientModel>.Update
                    .Set(p => p.ProfilePhotoId, newFileId)
                    .Set(p => p.UpdatedAt, DateTime.UtcNow);

                patientUpdateAttempted = true;

                var result = patients.UpdateOne(
                    filter, update);

                if (result.MatchedCount != 1)
                {
                    throw new InvalidOperationException(
                        "The patient profile changed during upload.");
                }

                uploadCompleted = true;

                // Refresh the currently displayed photograph.
                imgProfilePhoto.ImageUrl =
                    ResolveUrl("~/ProfilePhoto.ashx") +
                    "?v=" + newFileId.ToString();

                imgProfilePhoto.Visible = true;

                lblMessage.Text =
                    "Profile photograph uploaded successfully.";

                lblMessage.CssClass =
                    "text-success d-block mb-3";

                lblMessage.Visible = true;
            }
            catch (ArgumentException ex)
            {
                ShowProfileError(ex.Message);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Profile photograph upload error: " + ex);

                ShowProfileError(
                    "Unable to upload the photograph. " +
                    "Please try again or contact support.");
            }
            finally
            {
                // Only clean up automatically if the patient
                // update was never attempted. Once attempted,
                // a database timeout may leave its outcome
                // uncertain, so retain the file for reconciliation.
                if (!uploadCompleted &&
                    !patientUpdateAttempted)
                {
                    try
                    {
                        if (metadataInserted)
                        {
                            uploadedFiles.DeleteOne(
                                f => f.Id == newFileId);
                        }

                        if (storageKey != null)
                        {
                            storageService.DeleteStoredImage(
                                storageKey);
                        }
                    }
                    catch (Exception cleanupEx)
                    {
                        System.Diagnostics.Debug.WriteLine(
                            "Photo cleanup error: " + cleanupEx);
                    }
                }
            }
        }

        private void PreviewUnusedPhotographs(
            ObjectId userId)
        {
            var storageService =
                new SecureFileStorageService();

            var unusedPhotos =
                storageService.GetUnusedProfilePhotos(userId);

            System.Diagnostics.Debug.WriteLine(
                "Unused profile photographs: " +
                unusedPhotos.Count);

            foreach (var photo in unusedPhotos)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Unused Photo ID: " + photo.Id);
            }
        }

        private string SafeText(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return "Not provided";
            }

            return Server.HtmlEncode(value);
        }
    }
}
