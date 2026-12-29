
using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.SessionState;
using MongoDB.Bson;
using MongoDB.Driver;
using SmartHealthcareWeb.DataAccess;
using SmartHealthcareWeb.Helpers;
using SmartHealthcareWeb.Models;

namespace SmartHealthcareWeb
{
    public class CertificateDownload :
        IHttpHandler, IRequiresSessionState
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

            // Never serve files without a valid logged-in user.
            var doctorAccount =
                AuthorizationHelper.GetAuthorizedUser(
                    context, "Doctor");

            var adminAccount =
                AuthorizationHelper.GetAuthorizedUser(
                    context, "Admin");

            if (doctorAccount == null && adminAccount == null)
            {
                context.Response.StatusCode = 403;
                return;
            }

            ObjectId fileId;

            if (!ObjectId.TryParse(
                context.Request.QueryString["id"],
                out fileId))
            {
                context.Response.StatusCode = 400;
                return;
            }

            try
            {
                var uploadedFiles = MongoDbContext.Database
                    .GetCollection<UploadedFile>("UploadedFiles");

                var file = uploadedFiles
                    .Find(f => f.Id == fileId)
                    .FirstOrDefault();

                if (file == null ||
                    (file.DocumentType != "DegreeCertificate" &&
                     file.DocumentType !=
                         "MedicalRegistrationCertificate"))
                {
                    context.Response.StatusCode = 404;
                    return;
                }

                // A doctor may retrieve only their own file.
                // Admin access is permitted for review.
                if (adminAccount == null &&
                    (doctorAccount == null ||
                     file.OwnerUserId != doctorAccount.Id))
                {
                    context.Response.StatusCode = 403;
                    return;
                }

                // Reject unexpected storage keys.
                if (string.IsNullOrWhiteSpace(file.StorageKey) ||
                    !Regex.IsMatch(
                        file.StorageKey,
                        @"\A[a-fA-F0-9]{32}\.pdf\z") ||
                    file.ContentType != "application/pdf")
                {
                    context.Response.StatusCode = 404;
                    return;
                }

                string fullPath = Path.Combine(
                    StorageFolder, file.StorageKey);

                if (!File.Exists(fullPath))
                {
                    context.Response.StatusCode = 404;
                    return;
                }

                context.Response.Clear();
                context.Response.ContentType =
                    "application/pdf";

                // Force download instead of inline rendering.
                context.Response.AddHeader(
                    "Content-Disposition",
                    "attachment; filename=\"certificate.pdf\"");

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
                    "Certificate download error: " + ex);

                context.Response.Clear();
                context.Response.StatusCode = 503;
                context.Response.ContentType = "text/plain";
                context.Response.Write(
                    "Unable to download certificate.");
            }
        }

        public bool IsReusable
        {
            get { return false; }
        }
    }
}
