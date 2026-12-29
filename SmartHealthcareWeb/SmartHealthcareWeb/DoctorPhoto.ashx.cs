
using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.SessionState;
using MongoDB.Driver;
using SmartHealthcareWeb.DataAccess;
using SmartHealthcareWeb.Helpers;
using SmartHealthcareWeb.Models;

using DoctorModel = SmartHealthcareWeb.Models.Doctor;

namespace SmartHealthcareWeb
{
    public class DoctorPhoto : IHttpHandler, IRequiresSessionState
    {
        private static readonly string StorageFolder =
            @"D:\MASTER's\Project On Emerging Trends" +
            @"\SmartHealthcareSystem\SecureUploads";

        public void ProcessRequest(HttpContext context)
        {
            context.Response.Cache.SetCacheability(
                HttpCacheability.NoCache);

            context.Response.Cache.SetNoStore();

            context.Response.AddHeader(
                "X-Content-Type-Options", "nosniff");

            // Only an authenticated Doctor can access
            // their own profile photograph.
            var account =
                AuthorizationHelper.GetAuthorizedUser(
                    context, "Doctor");

            if (account == null)
            {
                context.Response.StatusCode = 403;
                return;
            }

            try
            {
                var doctors = MongoDbContext.Database
                    .GetCollection<DoctorModel>("Doctors");

                var doctor = doctors
                    .Find(d => d.UserId == account.Id)
                    .FirstOrDefault();

                if (doctor == null ||
                    !doctor.ProfilePhotoId.HasValue)
                {
                    context.Response.StatusCode = 404;
                    return;
                }

                var uploadedFiles = MongoDbContext.Database
                    .GetCollection<UploadedFile>("UploadedFiles");

                var photo = uploadedFiles
                    .Find(f =>
                        f.Id == doctor.ProfilePhotoId.Value &&
                        f.OwnerUserId == account.Id &&
                        f.DocumentType == "ProfilePhoto")
                    .FirstOrDefault();

                if (photo == null ||
                    photo.ContentType != "image/jpeg" ||
                    string.IsNullOrWhiteSpace(photo.StorageKey) ||
                    !Regex.IsMatch(
                        photo.StorageKey,
                        @"\A[a-fA-F0-9]{32}\.jpg\z"))
                {
                    context.Response.StatusCode = 404;
                    return;
                }

                string fullPath = Path.Combine(
                    StorageFolder, photo.StorageKey);

                if (!File.Exists(fullPath))
                {
                    context.Response.StatusCode = 404;
                    return;
                }

                context.Response.Clear();

                context.Response.ContentType = "image/jpeg";

                context.Response.AddHeader(
                    "X-Content-Type-Options", "nosniff");

                context.Response.Cache.SetCacheability(
                    HttpCacheability.NoCache);

                context.Response.Cache.SetNoStore();

                context.Response.TransmitFile(fullPath);

                context.ApplicationInstance.CompleteRequest();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Doctor photograph retrieval error: " + ex);

                context.Response.Clear();
                context.Response.StatusCode = 503;
                context.Response.ContentType = "text/plain";

                context.Response.Write(
                    "Unable to retrieve doctor photograph.");
            }
        }

        public bool IsReusable
        {
            get { return false; }
        }
    }
}
