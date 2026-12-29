using MongoDB.Driver;
using SmartHealthcareWeb.DataAccess;
using SmartHealthcareWeb.Helpers;
using SmartHealthcareWeb.Models;
using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using DoctorModel = SmartHealthcareWeb.Models.Doctor;
using MongoDB.Bson;
using SmartHealthcareWeb.Services;
namespace SmartHealthcareWeb.Doctor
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
                    Context, "Doctor");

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
                    LoadDoctorProfile(account.Id);
                    LoadDoctorCertificates(account.Id);

                    string uploadType = Request.QueryString["upload"];

                    if (uploadType == "degree")
                    {
                        lblMessage.Text =
                            "Degree certificate uploaded successfully. " +
                            "Administrator verification is pending.";
                    }
                    else if (uploadType == "registration")
                    {
                        lblMessage.Text =
                            "Medical registration certificate uploaded " +
                            "successfully. Administrator verification is pending.";
                    }

                    if (uploadType == "degree" ||
                        uploadType == "registration")
                    {
                        lblMessage.CssClass =
                            "text-success d-block mb-3";

                        lblMessage.Visible = true;
                    }
                }


            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Doctor profile error: " + ex);

                Response.StatusCode = 503;
                pnlProfile.Visible = false;

                lblMessage.Text =
                    "Unable to load your doctor profile.";

                lblMessage.Visible = true;
            }
        }

        private void LoadDoctorProfile(
            MongoDB.Bson.ObjectId userId)
        {
            var doctors = MongoDbContext.Database
                .GetCollection<DoctorModel>("Doctors");

            var doctor = doctors
                .Find(d => d.UserId == userId)
                .FirstOrDefault();

            if (doctor == null)
            {
                pnlProfile.Visible = false;

                lblMessage.Text =
                    "Doctor profile was not found.";

                lblMessage.Visible = true;
                return;
            }

            // Display the authenticated Doctor's photograph.
            if (doctor.ProfilePhotoId.HasValue)
            {
                imgDoctorPhoto.ImageUrl =
                    ResolveUrl("~/DoctorPhoto.ashx?v=" +
                        doctor.ProfilePhotoId.Value.ToString());

                imgDoctorPhoto.Visible = true;
            }
            else
            {
                imgDoctorPhoto.Visible = false;
                imgDoctorPhoto.ImageUrl = "";
            }

            lblDoctorCode.Text =
                SafeText(doctor.DoctorCode);

            lblFullName.Text =
                SafeText(doctor.FullName);

            // Check name consistency between Doctors and Users.
            var usersCollection = MongoDbContext.Database
                .GetCollection<SmartHealthcareWeb.Models.User>("Users");

            var linkedUser = usersCollection
                .Find(u => u.Id == doctor.UserId)
                .FirstOrDefault();

            if (linkedUser == null)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Doctor profile consistency warning: " +
                    "Linked User account was not found.");

                lblMessage.Text =
                    "The linked login account could not be found. " +
                    "Please contact the administrator.";

                lblMessage.CssClass =
                    "text-warning d-block mb-3";

                lblMessage.Visible = true;
            }
            else if (!string.Equals(
                doctor.FullName,
                linkedUser.FullName,
                StringComparison.Ordinal))
            {
                System.Diagnostics.Debug.WriteLine(
                    "Doctor profile consistency warning: " +
                    "Full name mismatch between Doctors and Users.");

                lblMessage.Text =
                    "Your profile name and login account name " +
                    "are not synchronized. " +
                    "Please contact the administrator.";

                lblMessage.CssClass =
                    "text-warning d-block mb-3";

                lblMessage.Visible = true;
            }

            bool isVerified =
                doctor.IsVerified;

            lblVerificationStatus.Text =
                isVerified
                    ? "Verified"
                    : "Pending Administrator Verification";

            lblVerificationStatus.CssClass =
                isVerified
                    ? "text-success fw-semibold"
                    : "text-warning fw-semibold";

            lblGender.Text =
                SafeText(doctor.Gender);

            lblDOB.Text = doctor.DateOfBirth.HasValue
                ? doctor.DateOfBirth.Value.ToString(
                    "dd MMM yyyy",
                    CultureInfo.InvariantCulture)
                : "Not provided";

            lblEmail.Text =
                SafeText(doctor.Email);

            lblPhone.Text =
                SafeText(doctor.PhoneNumber);

            lblQualification.Text =
                doctor.Qualification != null &&
                doctor.Qualification.Count > 0
                    ? SafeText(string.Join(
                        ", ", doctor.Qualification))
                    : "Not provided";

            lblSpecialization.Text =
                SafeText(doctor.Specialization);

            lblExperience.Text =
                doctor.ExperienceYears.HasValue
                    ? doctor.ExperienceYears.Value +
                      " years"
                    : "Not provided";

            lblLicenseNumber.Text =
                SafeText(doctor.LicenseNumber);

            lblConsultationFee.Text =
                doctor.ConsultationFee.HasValue
                    ? "₹" +
                      doctor.ConsultationFee.Value.ToString(
                          "0.00",
                          CultureInfo.InvariantCulture)
                    : "Not provided";

            lblAbout.Text =
                SafeText(doctor.About);

            pnlProfile.Visible = true;
        }


        protected void btnEditProfile_Click(
            object sender, EventArgs e)
        {
            var account =
                AuthorizationHelper.GetAuthorizedUser(
                    Context, "Doctor");

            if (account == null)
            {
                AuthorizationHelper.RedirectUnauthorized(
                    Context);
                return;
            }

            try
            {
                var doctors = MongoDbContext.Database
                    .GetCollection<DoctorModel>("Doctors");

                var doctor = doctors
                    .Find(d => d.UserId == account.Id)
                    .FirstOrDefault();

                if (doctor == null)
                {
                    pnlEditProfile.Visible = false;

                    lblMessage.Text =
                        "Doctor profile was not found.";

                    lblMessage.Visible = true;
                    return;
                }

                // Personal information
                txtFullName.Text = doctor.FullName ?? "";

                txtDOB.Text = doctor.DateOfBirth.HasValue
                    ? doctor.DateOfBirth.Value.ToString(
                        "yyyy-MM-dd",
                        System.Globalization.CultureInfo.InvariantCulture)
                    : "";

                ddlGender.ClearSelection();

                if (!string.IsNullOrWhiteSpace(doctor.Gender) &&
                    ddlGender.Items.FindByValue(
                        doctor.Gender) != null)
                {
                    ddlGender.SelectedValue = doctor.Gender;
                }

                txtPhone.Text = doctor.PhoneNumber ?? "";

                // Professional information
                txtExperience.Text =
                    doctor.ExperienceYears.HasValue
                        ? doctor.ExperienceYears.Value.ToString(
                            System.Globalization.CultureInfo.InvariantCulture)
                        : "";

                txtConsultationFee.Text =
                    doctor.ConsultationFee.HasValue
                        ? doctor.ConsultationFee.Value.ToString(
                            "0.##",
                            System.Globalization.CultureInfo.InvariantCulture)
                        : "";

                txtAbout.Text = doctor.About ?? "";

                // Record the profile version when editing begins.
                hfProfileVersion.Value =
                    doctor.ProfileVersion.ToString(
                        CultureInfo.InvariantCulture);

                // Load pending professional changes, if available.
                // Otherwise load the doctor's current details.
                var qualificationsToDisplay =
                    doctor.PendingQualification ??
                    doctor.Qualification;

                txtQualification.Text =
                    qualificationsToDisplay != null
                        ? string.Join(", ", qualificationsToDisplay)
                        : "";

                txtSpecialization.Text =
                    doctor.PendingSpecialization ??
                    doctor.Specialization ??
                    "";

                pnlEditProfile.Visible = true;
                btnEditProfile.Visible = false;
                lblMessage.Visible = false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Load doctor edit profile error: " + ex);

                pnlEditProfile.Visible = false;
                btnEditProfile.Visible = true;

                lblMessage.Text =
                    "Unable to load editable doctor details.";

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


        protected void btnSaveProfile_Click(
            object sender, EventArgs e)
        {
            var account =
                AuthorizationHelper.GetAuthorizedUser(
                    Context, "Doctor");

            if (account == null)
            {
                AuthorizationHelper.RedirectUnauthorized(
                    Context);
                return;
            }

            pnlEditProfile.Visible = true;
            btnEditProfile.Visible = false;
            lblMessage.Visible = false;

            if (!Page.IsValid)
            {
                ShowProfileError(
                    "Please correct the invalid fields.");
                return;
            }

            string fullName = txtFullName.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string about = txtAbout.Text.Trim();

            if (fullName.Length < 2 ||
                fullName.Length > 100)
            {
                ShowProfileError(
                    "Full name must contain 2 to 100 characters.");
                return;
            }

            // Date of birth is optional.
            if (!string.IsNullOrWhiteSpace(txtDOB.Text))
            {
                DateTime validatedDateOfBirth;

                if (!DateTime.TryParseExact(
                    txtDOB.Text.Trim(),
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out validatedDateOfBirth) ||
                    validatedDateOfBirth.Date > DateTime.Today ||
                    validatedDateOfBirth.Date < new DateTime(1900, 1, 1))
                {
                    ShowProfileError(
                        "Please enter a valid date of birth.");
                    return;
                }
            }

            string[] validGenders =
            {
                "Male",
                "Female",
                "Other",
                "Prefer not to say"
            };

            if (!validGenders.Contains(
                ddlGender.SelectedValue))
            {
                ShowProfileError(
                    "Please select a valid gender.");
                return;
            }

            if (!Regex.IsMatch(
                phone, @"^\+?[0-9]{10,15}$"))
            {
                ShowProfileError(
                    "Please enter a valid phone number.");
                return;
            }

            int experience;

            if (!int.TryParse(
                txtExperience.Text.Trim(),
                out experience) ||
                experience < 0 ||
                experience > 70)
            {
                ShowProfileError(
                    "Experience must be between 0 and 70 years.");
                return;
            }

            // Consultation fee is optional.
            if (!string.IsNullOrWhiteSpace(
                txtConsultationFee.Text))
            {
                decimal fee;

                if (!decimal.TryParse(
                    txtConsultationFee.Text.Trim(),
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out fee) ||
                    fee < 0 ||
                    fee > 100000)
                {
                    ShowProfileError(
                        "Consultation fee must be between " +
                        "0 and 100000.");
                    return;
                }
            }

            if (about.Length > 2000)
            {
                ShowProfileError(
                    "Professional biography cannot exceed " +
                    "2000 characters.");
                return;
            }

            // Validate professional qualifications.
            string qualificationInput =
                txtQualification.Text.Trim();

            string specialization =
                txtSpecialization.Text.Trim();

            if (string.IsNullOrWhiteSpace(qualificationInput))
            {
                ShowProfileError(
                    "Please enter at least one qualification.");
                return;
            }

            if (qualificationInput.Length > 500)
            {
                ShowProfileError(
                    "Qualifications cannot exceed 500 characters.");
                return;
            }

            var qualifications = qualificationInput
                .Split(new[] { ',' },
                    StringSplitOptions.RemoveEmptyEntries)
                .Select(q => q.Trim())
                .Where(q => q.Length > 0)
                .ToList();

            if (qualifications.Count == 0 ||
                qualifications.Count > 10 ||
                qualifications.Any(q => q.Length > 100))
            {
                ShowProfileError(
                    "Enter 1 to 10 qualifications, each " +
                    "containing no more than 100 characters.");
                return;
            }

            if (qualifications.Distinct(
                    StringComparer.OrdinalIgnoreCase).Count()
                != qualifications.Count)
            {
                ShowProfileError(
                    "Duplicate qualifications are not allowed.");
                return;
            }

            if (specialization.Length < 2 ||
                specialization.Length > 100)
            {
                ShowProfileError(
                    "Specialization must contain " +
                    "2 to 100 characters.");
                return;
            }


            // Validation passed. Prepare optional values.

            // Validate the version captured when edit mode opened.
            long submittedVersion;

            if (!long.TryParse(
                hfProfileVersion.Value,
                NumberStyles.None,
                CultureInfo.InvariantCulture,
                out submittedVersion) ||
                submittedVersion < 0)
            {
                ShowProfileError(
                    "Your editing session is invalid. " +
                    "Please refresh the page and try again.");
                return;
            }


            // Check whether professional details have changed.
            // No database modifications occur in this block.

            var doctorsCollection = MongoDbContext.Database
                .GetCollection<DoctorModel>("Doctors");

            var existingDoctor = doctorsCollection
                .Find(d => d.UserId == account.Id)
                .FirstOrDefault();

            if (existingDoctor == null)
            {
                ShowProfileError(
                    "Doctor profile was not found.");
                return;
            }

            // Reject an outdated editing session.
            if (existingDoctor.ProfileVersion != submittedVersion)
            {
                ShowProfileError(
                    "Your doctor profile has changed since " +
                    "you opened the edit form. " +
                    "Please refresh and try again.");
                return;
            }
            var existingQualifications =
                existingDoctor.Qualification ??
                new System.Collections.Generic.List<string>();

            bool qualificationChanged =
                !existingQualifications.SequenceEqual(
                    qualifications,
                    StringComparer.OrdinalIgnoreCase);

            bool specializationChanged =
                !string.Equals(
                    existingDoctor.Specialization,
                    specialization,
                    StringComparison.OrdinalIgnoreCase);

            bool professionalDetailsChanged =
                qualificationChanged ||
                specializationChanged;

            // If professional details are already pending,
            // compare the submitted values with the pending
            // request rather than only the approved values.
            bool hasPendingProfessionalRequest =
                string.Equals(
                    existingDoctor.ProfessionalDetailsReviewStatus,
                    "Pending",
                    StringComparison.OrdinalIgnoreCase);

            if (hasPendingProfessionalRequest)
            {
                var pendingQualifications =
                    existingDoctor.PendingQualification ??
                    existingQualifications;

                string pendingSpecialization =
                    existingDoctor.PendingSpecialization ??
                    existingDoctor.Specialization;

                bool pendingQualificationChanged =
                    !pendingQualifications.SequenceEqual(
                        qualifications,
                        StringComparer.OrdinalIgnoreCase);

                bool pendingSpecializationChanged =
                    !string.Equals(
                        pendingSpecialization,
                        specialization,
                        StringComparison.OrdinalIgnoreCase);

                // Saving unchanged pending details is not
                // treated as a new professional submission.
                professionalDetailsChanged =
                    pendingQualificationChanged ||
                    pendingSpecializationChanged;
            }

            // Pending requests cannot be overwritten.
            if (professionalDetailsChanged &&
                string.Equals(
                    existingDoctor.ProfessionalDetailsReviewStatus,
                    "Pending",
                    StringComparison.OrdinalIgnoreCase))
            {
                ShowProfileError(
                    "Your professional details are already " +
                    "awaiting administrator verification.");
                return;
            }

            DateTime? updatedDateOfBirth = null;

            if (!string.IsNullOrWhiteSpace(txtDOB.Text))
            {
                updatedDateOfBirth = DateTime.ParseExact(
                    txtDOB.Text.Trim(),
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture);
            }


            decimal? consultationFee = null;

            if (!string.IsNullOrWhiteSpace(
                txtConsultationFee.Text))
            {
                consultationFee = decimal.Parse(
                    txtConsultationFee.Text.Trim(),
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture);
            }

            try
            {

                var update = Builders<DoctorModel>.Update
                    .Set(d => d.FullName, fullName)
                    .Set(d => d.DateOfBirth, updatedDateOfBirth)
                    .Set(d => d.Gender, ddlGender.SelectedValue)
                    .Set(d => d.PhoneNumber, phone)
                    .Set(d => d.ExperienceYears, (int?)experience)
                    .Set(d => d.ConsultationFee, consultationFee)
                    .Set(d => d.About, about)
                    .Set(d => d.UpdatedAt, DateTime.UtcNow)
                    .Inc(d => d.ProfileVersion, 1);

                // Match the authenticated doctor AND the professional
                // details that existed when this request was checked.
                var filter = Builders<DoctorModel>.Filter.And(

                    // Restrict updates to the authenticated doctor.
                    Builders<DoctorModel>.Filter.Eq(
                        d => d.UserId,
                        account.Id),

                    Builders<DoctorModel>.Filter.Or(
                        Builders<DoctorModel>.Filter.Eq(
                            d => d.ProfileVersion,
                            submittedVersion),

                        submittedVersion == 0
                            ? Builders<DoctorModel>.Filter.Exists(
                                "profileVersion", false)
                            : Builders<DoctorModel>.Filter.Eq(
                                d => d.ProfileVersion,
                                submittedVersion)
                    ),


                    Builders<DoctorModel>.Filter.Eq(
                        d => d.UpdatedAt,
                        existingDoctor.UpdatedAt),

                    Builders<DoctorModel>.Filter.Eq(
                        d => d.Qualification,
                        existingDoctor.Qualification),

                    Builders<DoctorModel>.Filter.Eq(
                        d => d.Specialization,
                        existingDoctor.Specialization),

                    Builders<DoctorModel>.Filter.Eq(
                        d => d.ProfessionalDetailsReviewStatus,
                        existingDoctor.ProfessionalDetailsReviewStatus),

                    Builders<DoctorModel>.Filter.Eq(
                        d => d.IsVerified,
                        existingDoctor.IsVerified)
                );

                // Both verified and unverified doctors must submit
                // professional changes for administrator review.
                // Do not automatically replace the currently stored
                // Qualification or Specialization values.

                bool requiresProfessionalReview =
                    professionalDetailsChanged;

                if (requiresProfessionalReview)
                {
                    // Keep existing approved professional details unchanged.
                    update = Builders<DoctorModel>.Update.Combine(
                        update,
                        Builders<DoctorModel>.Update
                            .Set(d => d.PendingQualification, qualifications)
                            .Set(d => d.PendingSpecialization, specialization)
                            .Set(d => d.ProfessionalDetailsReviewStatus, "Pending")
                            .Set(d => d.ProfessionalDetailsSubmittedAt,
                                 (DateTime?)DateTime.UtcNow)
                    );

                    // Prevent simultaneous submissions from replacing
                    // an existing pending request.
                    filter = filter &
                        Builders<DoctorModel>.Filter.Ne(
                            d => d.ProfessionalDetailsReviewStatus,
                            "Pending");
                }

                var result = doctorsCollection.UpdateOne(filter, update);

                if (result.MatchedCount == 0)
                {
                    // Determine why the update could not be completed.
                    var currentDoctor = doctorsCollection
                        .Find(d => d.UserId == account.Id)
                        .FirstOrDefault();

                    if (currentDoctor == null)
                    {
                        ShowProfileError(
                            "Doctor profile was not found.");
                    }
                    else if (professionalDetailsChanged &&
                             string.Equals(
                                 currentDoctor.ProfessionalDetailsReviewStatus,
                                 "Pending",
                                 StringComparison.OrdinalIgnoreCase))
                    {
                        ShowProfileError(
                            "Your professional details are already " +
                            "awaiting administrator review. " +
                            "You cannot submit another request yet.");
                    }
                    else
                    {
                        ShowProfileError(
                            "Your profile could not be updated. " +
                            "Please refresh the page and try again.");
                    }

                    return;
                }

                // Synchronize the Doctor's name with the login account.
                // This runs only after the Doctor profile update succeeds.
                try
                {
                    var usersCollection = MongoDbContext.Database
                        .GetCollection<SmartHealthcareWeb.Models.User>("Users");

                    var userUpdate = Builders<SmartHealthcareWeb.Models.User>
                        .Update.Set(u => u.FullName, fullName);

                    var userResult = usersCollection.UpdateOne(
                        u => u.Id == account.Id,
                        userUpdate);

                    if (userResult.MatchedCount == 0)
                    {
                        ShowProfileError(
                            "Doctor profile was saved, but the login account " +
                            "could not be found for name synchronization.");
                        return;
                    }
                }
                catch (Exception syncEx)
                {
                    System.Diagnostics.Debug.WriteLine(
                        "Doctor name synchronization error: " + syncEx);

                    ShowProfileError(
                        "Doctor profile was saved, but account name " +
                        "synchronization could not be confirmed. " +
                        "Please refresh before making further changes.");
                    return;
                }

                pnlEditProfile.Visible = false;
                btnEditProfile.Visible = true;


                LoadDoctorProfile(account.Id);

                // Preserve any consistency warning generated
                // while reloading the Doctor profile.
                bool hasConsistencyWarning =
                    lblMessage.Visible &&
                    lblMessage.CssClass != null &&
                    lblMessage.CssClass.Contains("text-warning");

                if (!hasConsistencyWarning)
                {
                    lblMessage.Text = professionalDetailsChanged
                        ? "Your profile information was saved and your " +
                          "professional changes were submitted for " +
                          "administrator review."
                        : "Doctor profile updated successfully.";

                    lblMessage.CssClass =
                        "text-success d-block mb-3";

                    lblMessage.Visible = true;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Save doctor profile error: " + ex);

                Response.StatusCode = 503;

                ShowProfileError(
                    "Unable to save doctor profile changes.");
            }

        }

        private void ShowProfileError(string message)
        {
            lblMessage.Text =
                Server.HtmlEncode(message);

            lblMessage.CssClass =
                "text-danger d-block mb-3";

            lblMessage.Visible = true;
        }


        protected void btnUploadDegree_Click(
            object sender, EventArgs e)
        {
            var account =
                AuthorizationHelper.GetAuthorizedUser(
                    Context, "Doctor");

            if (account == null)
            {
                AuthorizationHelper.RedirectUnauthorized(Context);
                return;
            }

            if (!fuDegreeCertificate.HasFile)
            {
                ShowProfileError(
                    "Please select a degree certificate.");
                return;
            }

            bool metadataInsertAttempted = false;
            string storageKey = null;
            try
            {
                var doctors = MongoDbContext.Database
                    .GetCollection<DoctorModel>("Doctors");

                var doctor = doctors
                    .Find(d => d.UserId == account.Id)
                    .FirstOrDefault();

                if (doctor == null)
                {
                    ShowProfileError("Doctor profile was not found.");
                    return;
                }

                // Store the certificate outside the web root.
                var storage = new SecureFileStorageService();

                var stored = storage.SaveCertificate(
                    fuDegreeCertificate.PostedFile);


                var uploadedFiles = MongoDbContext.Database
                    .GetCollection<UploadedFile>("UploadedFiles");

                var document = new UploadedFile
                {
                    Id = ObjectId.GenerateNewId(),
                    OwnerUserId = account.Id,
                    DocumentType = "DegreeCertificate",
                    StorageKey = stored.StorageKey,
                    OriginalFileName =
                        System.IO.Path.GetFileName(
                            fuDegreeCertificate.FileName),
                    ContentType = stored.ContentType,
                    FileSize = stored.FileSize,
                    UploadedAt = DateTime.UtcNow,
                    VerificationStatus = "Pending",
                    VerifiedBy = null,
                    VerifiedAt = null
                };

                // Once insertion is attempted, retain the stored file
                // if MongoDB reports an uncertain outcome.
                metadataInsertAttempted = true;
                uploadedFiles.InsertOne(document);

                // Redirect after successful upload so browser refresh
                // cannot repeat the previous POST request.
                Response.Redirect(
                    ResolveUrl("~/Doctor/MyProfile.aspx?upload=degree"),
                    false);

                Context.ApplicationInstance.CompleteRequest();
                return;

            }
            catch (ArgumentException ex)
            {
                ShowProfileError(ex.Message);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Degree certificate upload error: " + ex);

                // Delete only when metadata insertion was
                // definitely not attempted.
                if (!metadataInsertAttempted &&
                    !string.IsNullOrEmpty(storageKey))
                {
                    try
                    {
                        new SecureFileStorageService()
                            .DeleteStoredCertificate(storageKey);
                    }
                    catch (Exception cleanupEx)
                    {
                        System.Diagnostics.Debug.WriteLine(
                            "Certificate cleanup error: " + cleanupEx);
                    }
                }

                ShowProfileError(
                    "Unable to upload the degree certificate.");
            }
        }

        protected void btnUploadMedicalRegistration_Click(
            object sender, EventArgs e)
        {
            var account =
                AuthorizationHelper.GetAuthorizedUser(
                    Context, "Doctor");

            if (account == null)
            {
                AuthorizationHelper.RedirectUnauthorized(Context);
                return;
            }

            if (!fuMedicalRegistration.HasFile)
            {
                ShowProfileError(
                    "Please select a medical registration certificate.");
                return;
            }

            string storageKey = null;
            bool metadataInsertAttempted = false;

            try
            {
                var doctors = MongoDbContext.Database
                    .GetCollection<DoctorModel>("Doctors");

                var doctor = doctors
                    .Find(d => d.UserId == account.Id)
                    .FirstOrDefault();

                if (doctor == null)
                {
                    ShowProfileError(
                        "Doctor profile was not found.");
                    return;
                }

                var storage = new SecureFileStorageService();

                var stored = storage.SaveCertificate(
                    fuMedicalRegistration.PostedFile);

                storageKey = stored.StorageKey;

                var uploadedFiles = MongoDbContext.Database
                    .GetCollection<UploadedFile>("UploadedFiles");

                var document = new UploadedFile
                {
                    Id = ObjectId.GenerateNewId(),
                    OwnerUserId = account.Id,
                    DocumentType = "MedicalRegistrationCertificate",
                    StorageKey = stored.StorageKey,
                    OriginalFileName =
                        System.IO.Path.GetFileName(
                            fuMedicalRegistration.FileName),
                    ContentType = stored.ContentType,
                    FileSize = stored.FileSize,
                    UploadedAt = DateTime.UtcNow,
                    VerificationStatus = "Pending",
                    VerifiedBy = null,
                    VerifiedAt = null
                };

                metadataInsertAttempted = true;
                uploadedFiles.InsertOne(document);

                Response.Redirect(
                    ResolveUrl("~/Doctor/MyProfile.aspx?upload=registration"),
                    false);

                Context.ApplicationInstance.CompleteRequest();
                return;

            }
            catch (ArgumentException ex)
            {
                ShowProfileError(ex.Message);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Medical registration certificate upload error: " + ex);

                if (!metadataInsertAttempted &&
                    !string.IsNullOrEmpty(storageKey))
                {
                    try
                    {
                        new SecureFileStorageService()
                            .DeleteStoredCertificate(storageKey);
                    }
                    catch (Exception cleanupEx)
                    {
                        System.Diagnostics.Debug.WriteLine(
                            "Certificate cleanup error: " + cleanupEx);
                    }
                }

                ShowProfileError(
                    "Unable to upload the medical registration certificate.");
            }
        }

        private void LoadDoctorCertificates(
            ObjectId ownerUserId)
        {
            try
            {
                var uploadedFiles = MongoDbContext.Database
                    .GetCollection<UploadedFile>("UploadedFiles");

                var certificates = uploadedFiles
                    .Find(f =>
                        f.OwnerUserId == ownerUserId &&
                        (f.DocumentType == "DegreeCertificate" ||
                         f.DocumentType ==
                            "MedicalRegistrationCertificate"))
                    .SortByDescending(f => f.UploadedAt)
                    .ToList();

                gvDoctorCertificates.DataSource = certificates;
                gvDoctorCertificates.DataBind();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Load doctor certificates error: " + ex);

                ShowProfileError(
                    "Unable to load uploaded certificates.");
            }
        }


        protected void btnUploadDoctorPhoto_Click(
            object sender, EventArgs e)
        {
            var account = AuthorizationHelper.GetAuthorizedUser(
                Context, "Doctor");

            if (account == null)
            {
                AuthorizationHelper.RedirectUnauthorized(Context);
                return;
            }

            if (!fuDoctorPhoto.HasFile)
            {
                ShowProfileError("Please select a photograph.");
                return;
            }

            string storageKey = null;

            try
            {
                var doctors = MongoDbContext.Database
                    .GetCollection<DoctorModel>("Doctors");

                var doctor = doctors
                    .Find(d => d.UserId == account.Id)
                    .FirstOrDefault();

                if (doctor == null)
                {
                    ShowProfileError("Doctor profile was not found.");
                    return;
                }

                var storage = new SecureFileStorageService();

                var stored = storage.SaveProfileImage(
                    fuDoctorPhoto.PostedFile);

                storageKey = stored.StorageKey;

                var uploadedFiles = MongoDbContext.Database
                    .GetCollection<UploadedFile>("UploadedFiles");

                var photo = new UploadedFile
                {
                    Id = ObjectId.GenerateNewId(),
                    OwnerUserId = account.Id,
                    DocumentType = "ProfilePhoto",
                    StorageKey = stored.StorageKey,
                    OriginalFileName =
                        System.IO.Path.GetFileName(fuDoctorPhoto.FileName),
                    ContentType = stored.ContentType,
                    FileSize = stored.FileSize,
                    UploadedAt = DateTime.UtcNow,
                    VerificationStatus = "NotRequired"
                };

                // Insert metadata before linking it to the Doctor.
                uploadedFiles.InsertOne(photo);

                // Compare-and-swap prevents replacing a photo
                // that another request has already changed.
                var filter = Builders<DoctorModel>.Filter.And(
                    Builders<DoctorModel>.Filter.Eq(
                        d => d.UserId, account.Id),
                    Builders<DoctorModel>.Filter.Eq(
                        d => d.ProfilePhotoId, doctor.ProfilePhotoId)
                );

                var update = Builders<DoctorModel>.Update
                    .Set(d => d.ProfilePhotoId, (ObjectId?)photo.Id)
                    .Set(d => d.UpdatedAt, DateTime.UtcNow)
                    .Inc(d => d.ProfileVersion, 1);


                var result = doctors.UpdateOne(filter, update);

                if (result.MatchedCount == 0)
                {
                    ShowProfileError(
                        "Your profile photograph changed during upload. " +
                        "Refresh the page and try again.");
                    return;
                }

                Response.Redirect(
                    ResolveUrl("~/Doctor/MyProfile.aspx?photo=updated"),
                    false);

                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            catch (ArgumentException ex)
            {
                ShowProfileError(ex.Message);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Doctor photograph upload error: " + ex);

                // A database write might already have succeeded.
                // Retain stored files and metadata until their
                // references can be checked safely.

                Response.StatusCode = 503;

                ShowProfileError(
                    "Unable to confirm the photograph upload. " +
                    "Please refresh your profile before trying again.");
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
