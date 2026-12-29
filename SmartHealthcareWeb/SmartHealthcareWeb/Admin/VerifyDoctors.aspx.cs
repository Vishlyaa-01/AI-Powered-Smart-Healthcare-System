using System.IO;
using System.Text.RegularExpressions;
using System;
using System.Web;
using System.Web.UI.WebControls;
using MongoDB.Bson;
using MongoDB.Driver;
using SmartHealthcareWeb.DataAccess;
using SmartHealthcareWeb.Helpers;
using System.Linq;
using DoctorModel = SmartHealthcareWeb.Models.Doctor;
using UserModel = SmartHealthcareWeb.Models.User;

namespace SmartHealthcareWeb.Admin
{
    public partial class VerifyDoctors : SecurePage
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
                LoadDoctors();
                LoadPendingProfessionalChanges();
                LoadPendingDoctorCertificates();
            }

        }

        private void LoadDoctors()
        {
            try
            {
                var doctors = MongoDbContext.Database
                    .GetCollection<DoctorModel>("Doctors");

                var doctorList = doctors
                    .Find(FilterDefinition<DoctorModel>.Empty)
                    .SortBy(d => d.FullName)
                    .ToList();

                gvDoctors.DataSource = doctorList;
                gvDoctors.DataBind();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Load doctors error: " + ex);

                Response.StatusCode = 503;
                gvDoctors.Visible = false;

                ShowMessage(
                    "Unable to load doctors.", true);
            }
        }

        private void LoadPendingProfessionalChanges()
        {
            try
            {
                var doctors = MongoDbContext.Database
                    .GetCollection<DoctorModel>("Doctors");

                var pendingDoctors = doctors
                    .Find(d =>
                        d.ProfessionalDetailsReviewStatus == "Pending")
                    .SortBy(d => d.FullName)
                    .ToList();

                gvPendingProfessionalChanges.DataSource =
                    pendingDoctors;

                gvPendingProfessionalChanges.DataBind();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Load pending professional changes error: " + ex);

                Response.StatusCode = 503;
                gvPendingProfessionalChanges.Visible = false;

                ShowMessage(
                    "Unable to load pending professional changes.",
                    true);
            }
        }

        protected void gvDoctors_RowCommand(
            object sender,
            GridViewCommandEventArgs e)
        {
            if (e.CommandName != "ApproveDoctor")
                return;

            var admin =
                AuthorizationHelper.GetAuthorizedUser(
                    Context, "Admin");

            if (admin == null)
            {
                AuthorizationHelper.RedirectUnauthorized(
                    Context);
                return;
            }

            try
            {
                ObjectId doctorId;

                if (!ObjectId.TryParse(
                    Convert.ToString(e.CommandArgument),
                    out doctorId))
                {
                    ShowMessage(
                        "Invalid doctor identifier.", true);
                    return;
                }

                var doctors = MongoDbContext.Database
                    .GetCollection<DoctorModel>("Doctors");

                var users = MongoDbContext.Database
                    .GetCollection<UserModel>("Users");

                var doctor = doctors
                    .Find(d => d.Id == doctorId)
                    .FirstOrDefault();

                if (doctor == null)
                {
                    ShowMessage(
                        "Doctor not found.", true);
                    return;
                }

                var doctorAccount = users
                    .Find(u =>
                        u.Id == doctor.UserId &&
                        u.Role == "Doctor" &&
                        u.IsActive)
                    .FirstOrDefault();

                if (doctorAccount == null)
                {
                    ShowMessage(
                        "Linked Doctor account is unavailable.",
                        true);
                    return;
                }

                if (doctor.IsVerified)
                {
                    ShowMessage(
                        "Doctor is already verified.",
                        true);
                    LoadDoctors();
                    return;
                }

                if (string.Equals(
                    doctor.ProfessionalDetailsReviewStatus,
                    "Pending",
                    StringComparison.OrdinalIgnoreCase))
                {
                    ShowMessage(
                        "This doctor has professional details awaiting " +
                        "administrator review. Complete that review " +
                        "before approving the doctor account.",
                        true);

                    LoadDoctors();
                    LoadPendingProfessionalChanges();
                    return;
                }

                var filter =
                    Builders<DoctorModel>.Filter.And(
                        Builders<DoctorModel>.Filter.Eq(
                            d => d.Id, doctorId),

                        Builders<DoctorModel>.Filter.Eq(
                            d => d.IsVerified, false),

                        Builders<DoctorModel>.Filter.Ne(
                            d => d.ProfessionalDetailsReviewStatus,
                            "Pending")
                    );

                var update =
                    Builders<DoctorModel>.Update
                        .Set(d => d.IsVerified, true)
                        .Set(d => d.UpdatedAt, DateTime.UtcNow)
                        .Inc(d => d.ProfileVersion, 1);


                var result = doctors.UpdateOne(filter, update);

                if (result.ModifiedCount == 1)
                {
                    // Synchronize linked User verification.
                    var userFilter =
                        Builders<UserModel>.Filter.And(
                            Builders<UserModel>.Filter.Eq(
                                u => u.Id, doctor.UserId),
                            Builders<UserModel>.Filter.Eq(
                                u => u.Role, "Doctor"),
                            Builders<UserModel>.Filter.Eq(
                                u => u.IsActive, true)
                        );

                    var userUpdate =
                        Builders<UserModel>.Update
                            .Set(u => u.IsVerified, true)
                            .Set(u => u.UpdatedAt,
                                DateTime.UtcNow);

                    var userResult =
                        users.UpdateOne(userFilter, userUpdate);

                    if (userResult.MatchedCount == 1)
                    {
                        ShowMessage(
                            "Doctor verified successfully!",
                            false);
                    }
                    else
                    {
                        ShowMessage(
                            "Doctor profile verified, but account " +
                            "verification needs checking.",
                            true);
                    }
                }
                else
                {
                    ShowMessage(
                        "Doctor is already verified " +
                        "or no longer available.",
                        true);
                }

                LoadDoctors();

            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Doctor verification error: " + ex);

                Response.StatusCode = 503;

                ShowMessage(
                    "Unable to complete doctor verification. " +
                    "Check both Doctors and Users collections.",
                    true);
            }
        }


        protected void gvPendingProfessionalChanges_RowCommand(
            object sender,
            GridViewCommandEventArgs e)
        {
            if (e.CommandName != "ApproveProfessional" &&
                e.CommandName != "RejectProfessional")
            {
                return;
            }

            var admin = AuthorizationHelper.GetAuthorizedUser(
                Context, "Admin");

            if (admin == null)
            {
                AuthorizationHelper.RedirectUnauthorized(Context);
                return;
            }

            string commandArgument =
                Convert.ToString(e.CommandArgument) ?? "";

            string[] parts = commandArgument.Split('|');

            ObjectId doctorId;
            long displayedVersion;

            if (parts.Length != 2 ||
                !ObjectId.TryParse(parts[0], out doctorId) ||
                !long.TryParse(
                    parts[1],
                    System.Globalization.NumberStyles.None,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out displayedVersion) ||
                displayedVersion < 0)
            {
                ShowMessage(
                    "Invalid professional review request.",
                    true);
                return;
            }

            if (e.CommandName == "RejectProfessional")
            {
                try
                {
                    var doctors = MongoDbContext.Database
                        .GetCollection<DoctorModel>("Doctors");

                    var doctor = doctors
                        .Find(d => d.Id == doctorId)
                        .FirstOrDefault();

                    if (doctor == null ||
                        doctor.ProfessionalDetailsReviewStatus != "Pending")
                    {
                        ShowMessage(
                            "This professional change request is no longer pending.",
                            true);

                        LoadPendingProfessionalChanges();
                        return;
                    }

                    if (doctor.ProfileVersion != displayedVersion)
                    {
                        ShowMessage(
                            "This professional request has changed " +
                            "since the page was opened. " +
                            "Refresh and review it again.",
                            true);

                        LoadPendingProfessionalChanges();
                        return;
                    }

                    var filter = Builders<DoctorModel>.Filter.And(
                        Builders<DoctorModel>.Filter.Eq(
                            d => d.Id, doctorId),
                        Builders<DoctorModel>.Filter.Eq(
                            d => d.ProfessionalDetailsReviewStatus,
                            "Pending"),
                        Builders<DoctorModel>.Filter.Eq(
                            d => d.ProfileVersion,
                            displayedVersion)

                    );

                    var now = DateTime.UtcNow;

                    var update = Builders<DoctorModel>.Update
                        .Set(d => d.ProfessionalDetailsReviewStatus,
                            "Rejected")
                        .Set(d => d.ProfessionalDetailsReviewedBy,
                            (ObjectId?)admin.Id)
                        .Set(d => d.ProfessionalDetailsReviewedAt,
                            (DateTime?)now)
                        .Set(d => d.UpdatedAt, now)
                        .Inc(d => d.ProfileVersion, 1)
                        .Unset(d => d.PendingQualification)
                        .Unset(d => d.PendingSpecialization);

                    var result = doctors.UpdateOne(filter, update);

                    if (result.ModifiedCount == 1)
                    {
                        ShowMessage(
                            "Professional changes rejected successfully.",
                            false);
                    }
                    else
                    {
                        ShowMessage(
                            "The request changed before rejection. " +
                            "Refresh and review it again.",
                            true);
                    }

                    LoadDoctors();
                    LoadPendingProfessionalChanges();
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine(
                        "Professional rejection error: " + ex);

                    Response.StatusCode = 503;

                    ShowMessage(
                        "Unable to reject professional changes.",
                        true);
                }

                return;
            }


            try
            {
                var doctors = MongoDbContext.Database
                    .GetCollection<DoctorModel>("Doctors");

                var doctor = doctors
                    .Find(d => d.Id == doctorId)
                    .FirstOrDefault();

                if (doctor == null ||
                    doctor.ProfessionalDetailsReviewStatus != "Pending")
                {
                    ShowMessage(
                        "This professional change request is no longer pending.",
                        true);
                    LoadPendingProfessionalChanges();
                    return;
                }

                if (doctor.PendingQualification == null ||
                    doctor.PendingQualification.Count == 0 ||
                    string.IsNullOrWhiteSpace(
                        doctor.PendingSpecialization))
                {
                    ShowMessage(
                        "Professional change request is incomplete.",
                        true);
                    return;
                }

                // Require approved supporting certificates before
                // approving professional qualifications or specialization.
                var uploadedFiles = MongoDbContext.Database
                    .GetCollection<SmartHealthcareWeb.Models.UploadedFile>(
                        "UploadedFiles");

                bool hasApprovedDegree = uploadedFiles
                    .Find(f =>
                        f.OwnerUserId == doctor.UserId &&
                        f.DocumentType == "DegreeCertificate" &&
                        f.VerificationStatus == "Approved")
                    .Any();

                bool hasApprovedRegistration = uploadedFiles
                    .Find(f =>
                        f.OwnerUserId == doctor.UserId &&
                        f.DocumentType == "MedicalRegistrationCertificate" &&
                        f.VerificationStatus == "Approved")
                    .Any();

                if (!hasApprovedDegree || !hasApprovedRegistration)
                {
                    ShowMessage(
                        "Professional changes cannot be approved until " +
                        "both a Degree Certificate and a Medical Registration " +
                        "Certificate have been approved by an administrator.",
                        true);

                    LoadPendingProfessionalChanges();
                    return;
                }

                var filter = Builders<DoctorModel>.Filter.And(
                    Builders<DoctorModel>.Filter.Eq(
                        d => d.Id, doctorId),
                    Builders<DoctorModel>.Filter.Eq(
                        d => d.ProfessionalDetailsReviewStatus,
                        "Pending"),
                    Builders<DoctorModel>.Filter.Eq(
                        d => d.ProfileVersion,
                        doctor.ProfileVersion)
                );

                var update = Builders<DoctorModel>.Update
                    .Set(d => d.Qualification,
                        doctor.PendingQualification)
                    .Set(d => d.Specialization,
                        doctor.PendingSpecialization)
                    .Set(d => d.ProfessionalDetailsReviewStatus,
                        "Approved")
                    .Set(d => d.ProfessionalDetailsReviewedBy,
                        (ObjectId?)admin.Id)
                    .Set(d => d.ProfessionalDetailsReviewedAt,
                        (DateTime?)DateTime.UtcNow)
                    .Set(d => d.UpdatedAt, DateTime.UtcNow)
                    .Inc(d => d.ProfileVersion, 1)
                    .Unset(d => d.PendingQualification)
                    .Unset(d => d.PendingSpecialization);

                var result = doctors.UpdateOne(filter, update);

                if (result.ModifiedCount == 1)
                {
                    ShowMessage(
                        "Professional changes approved successfully.",
                        false);
                }
                else
                {
                    ShowMessage(
                        "The request changed before approval. " +
                        "Refresh and review it again.",
                        true);
                }

                LoadDoctors();
                LoadPendingProfessionalChanges();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Professional approval error: " + ex);

                Response.StatusCode = 503;

                ShowMessage(
                    "Unable to approve professional changes.",
                    true);
            }
        }

        private void LoadPendingDoctorCertificates()
        {
            try
            {
                var uploadedFiles = MongoDbContext.Database
                    .GetCollection<SmartHealthcareWeb.Models.UploadedFile>(
                        "UploadedFiles");

                var doctors = MongoDbContext.Database
                    .GetCollection<DoctorModel>("Doctors");

                // Retrieve only certificates awaiting verification.
                var pendingCertificates = uploadedFiles
                    .Find(f =>
                        f.VerificationStatus == "Pending" &&
                        (f.DocumentType == "DegreeCertificate" ||
                         f.DocumentType == "MedicalRegistrationCertificate"))
                    .SortByDescending(f => f.UploadedAt)
                    .ToList();

                // Resolve Doctor Code and Name using OwnerUserId.
                var doctorList = doctors
                    .Find(FilterDefinition<DoctorModel>.Empty)
                    .ToList();

                var reviewItems =
                    (from certificate in pendingCertificates
                     join doctor in doctorList
                        on certificate.OwnerUserId equals doctor.UserId
                     select new
                     {
                         Id = certificate.Id,
                         DoctorCode = doctor.DoctorCode,
                         DoctorName = doctor.FullName,
                         DocumentType = certificate.DocumentType,
                         OriginalFileName = certificate.OriginalFileName,
                         UploadedAt = certificate.UploadedAt,
                         VerificationStatus =
                             certificate.VerificationStatus
                     }).ToList();

                gvDoctorCertificateReviews.DataSource = reviewItems;
                gvDoctorCertificateReviews.DataBind();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Load pending doctor certificates error: " + ex);

                Response.StatusCode = 503;
                gvDoctorCertificateReviews.Visible = false;

                ShowMessage(
                    "Unable to load pending doctor certificates.",
                    true);
            }
        }


        protected void gvDoctorCertificateReviews_RowCommand(
            object sender,
            GridViewCommandEventArgs e)
        {
            if (e.CommandName != "ApproveCertificate" &&
                e.CommandName != "RejectCertificate")
            {
                return;
            }

            var admin = AuthorizationHelper.GetAuthorizedUser(
                Context, "Admin");

            if (admin == null)
            {
                AuthorizationHelper.RedirectUnauthorized(Context);
                return;
            }


            string commandArgument =
                Convert.ToString(e.CommandArgument) ?? "";

            string[] parts = commandArgument.Split('|');

            ObjectId certificateId;

            if (parts.Length != 2 ||
                !ObjectId.TryParse(parts[0], out certificateId) ||
                parts[1] != "Pending")
            {
                ShowMessage(
                    "Invalid or outdated certificate review request.",
                    true);
                return;
            }

            try
            {
                var uploadedFiles = MongoDbContext.Database
                    .GetCollection<SmartHealthcareWeb.Models.UploadedFile>(
                        "UploadedFiles");

                var certificate = uploadedFiles
                    .Find(f => f.Id == certificateId)
                    .FirstOrDefault();

                if (certificate == null ||
                    (certificate.DocumentType != "DegreeCertificate" &&
                     certificate.DocumentType !=
                         "MedicalRegistrationCertificate"))
                {
                    ShowMessage("Certificate was not found.", true);
                    return;
                }

                if (certificate.VerificationStatus != "Pending")
                {
                    ShowMessage(
                        "This certificate has already been reviewed.",
                        true);
                    LoadPendingDoctorCertificates();
                    return;
                }

                // Ensure the certificate belongs to a Doctor.
                var doctors = MongoDbContext.Database
                    .GetCollection<DoctorModel>("Doctors");

                var doctor = doctors
                    .Find(d => d.UserId == certificate.OwnerUserId)
                    .FirstOrDefault();

                if (doctor == null)
                {
                    ShowMessage(
                        "The certificate's Doctor account was not found.",
                        true);
                    return;
                }

                bool approve =
                    e.CommandName == "ApproveCertificate";

                if (approve)
                {
                    // Validate the stored certificate filename.
                    if (string.IsNullOrWhiteSpace(certificate.StorageKey) ||
                        !Regex.IsMatch(
                            certificate.StorageKey,
                            @"\A[a-fA-F0-9]{32}\.pdf\z") ||
                        certificate.ContentType != "application/pdf")
                    {
                        ShowMessage(
                            "Certificate storage information is invalid.",
                            true);
                        return;
                    }

                    string storageFolder =
                        @"D:\MASTER's\Project On Emerging Trends" +
                        @"\SmartHealthcareSystem\SecureUploads";

                    string certificatePath = Path.Combine(
                        storageFolder,
                        certificate.StorageKey);

                    if (!File.Exists(certificatePath))
                    {
                        ShowMessage(
                            "The certificate PDF is missing from secure storage.",
                            true);
                        return;
                    }
                }

                string newStatus = approve
                    ? "Approved"
                    : "Rejected";

                var filter =
                    Builders<SmartHealthcareWeb.Models.UploadedFile>
                        .Filter.And(
                            Builders<SmartHealthcareWeb.Models.UploadedFile>
                                .Filter.Eq(
                                    f => f.Id, certificateId),

                            Builders<SmartHealthcareWeb.Models.UploadedFile>
                                .Filter.Eq(
                                    f => f.OwnerUserId,
                                    certificate.OwnerUserId),

                            Builders<SmartHealthcareWeb.Models.UploadedFile>
                                .Filter.Eq(
                                    f => f.DocumentType,
                                    certificate.DocumentType),

                            Builders<SmartHealthcareWeb.Models.UploadedFile>
                                .Filter.Eq(
                                    f => f.VerificationStatus,
                                    "Pending")
                        );

                var update =
                    Builders<SmartHealthcareWeb.Models.UploadedFile>
                        .Update
                            .Set(f => f.VerificationStatus, newStatus)
                            .Set(f => f.VerifiedBy,
                                (ObjectId?)admin.Id)
                            .Set(f => f.VerifiedAt,
                                (DateTime?)DateTime.UtcNow);

                var result = uploadedFiles.UpdateOne(filter, update);

                if (result.ModifiedCount == 1)
                {
                    ShowMessage(
                        approve
                            ? "Certificate approved successfully."
                            : "Certificate rejected successfully.",
                        false);
                }
                else
                {
                    ShowMessage(
                        "This certificate was changed or reviewed " +
                        "by another administrator. Refresh the page.",
                        true);
                }

                LoadPendingDoctorCertificates();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Certificate verification error: " + ex);

                Response.StatusCode = 503;

                ShowMessage(
                    "Unable to complete certificate verification.",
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
