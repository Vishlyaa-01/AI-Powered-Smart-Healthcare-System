
using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Web;
using MongoDB.Driver;
using SmartHealthcareWeb.DataAccess;
using SmartHealthcareWeb.Helpers;

using PatientModel = SmartHealthcareWeb.Models.Patient;
using UploadedFileModel = SmartHealthcareWeb.Models.UploadedFile;

namespace SmartHealthcareWeb
{
    public class ProfilePhoto : IHttpHandler
    {
        private static readonly string StorageFolder =
            @"D:\MASTER's\Project On Emerging Trends" +
            @"\SmartHealthcareSystem\SecureUploads";

        public void ProcessRequest(HttpContext context)
        {
            // Prevent caching of private photographs.
            context.Response.Cache.SetCacheability(
                HttpCacheability.NoCache);

            context.Response.Cache.SetNoStore();

            context.Response.Cache.SetExpires(
                DateTime.UtcNow.AddDays(-1));

            // Only authenticated Patient accounts
            // may retrieve their own photographs.
            var account =
                AuthorizationHelper.GetAuthorizedUser(
                    context, "Patient");

            if (account == null)
            {
                context.Response.StatusCode = 403;
                return;
            }

            try
            {
                var patients = MongoDbContext.Database
                    .GetCollection<PatientModel>("Patients");

                var patient = patients
                    .Find(p => p.UserId == account.Id)
                    .FirstOrDefault();

                if (patient == null ||
                    !patient.ProfilePhotoId.HasValue)
                {
                    context.Response.StatusCode = 404;
                    return;
                }

                var uploadedFiles = MongoDbContext.Database
                    .GetCollection<UploadedFileModel>(
                        "UploadedFiles");

                // Confirm that the photograph belongs
                // to the authenticated Patient account.
                var photo = uploadedFiles
                    .Find(f =>
                        f.Id == patient.ProfilePhotoId.Value &&
                        f.OwnerUserId == account.Id &&
                        f.DocumentType == "ProfilePhoto")
                    .FirstOrDefault();

                if (photo == null)
                {
                    context.Response.StatusCode = 404;
                    return;
                }

                // Never use a user-supplied filename.
                // Accept only our generated storage keys.
                if (string.IsNullOrWhiteSpace(
                        photo.StorageKey) ||
                    !Regex.IsMatch(
                        photo.StorageKey,
                        @"\A[a-fA-F0-9]{32}\.jpg\z"))
                {
                    context.Response.StatusCode = 404;
                    return;
                }

                if (photo.ContentType != "image/jpeg")
                {
                    context.Response.StatusCode = 404;
                    return;
                }

                string fullPath = Path.Combine(
                    StorageFolder,
                    photo.StorageKey);

                if (!File.Exists(fullPath))
                {
                    context.Response.StatusCode = 404;
                    return;
                }

                // Return the stored image.
                context.Response.ContentType = "image/jpeg";

                context.Response.AddHeader(
                    "X-Content-Type-Options",
                    "nosniff");

                context.Response.AddHeader(
                    "Content-Disposition",
                    "inline");

                context.Response.TransmitFile(fullPath);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Profile photo retrieval error: " + ex);

                context.Response.Clear();
                context.Response.StatusCode = 503;
                context.Response.ContentType = "text/plain";
            }
        }

        public bool IsReusable
        {
            get
            {
                return false;
            }
        }
    }
}
