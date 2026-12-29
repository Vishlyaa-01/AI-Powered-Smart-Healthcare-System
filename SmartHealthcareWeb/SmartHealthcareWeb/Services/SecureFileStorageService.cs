
using MongoDB.Driver;
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Web;

namespace SmartHealthcareWeb.Services
{
    public class SecureFileStorageService
    {
        private const int MaxImageBytes = 2 * 1024 * 1024;
        private const int MaxDimension = 4000;
        private const long MaxPixels = 16000000;

        private static readonly string StorageFolder =
            @"D:\MASTER's\Project On Emerging Trends" +
            @"\SmartHealthcareSystem\SecureUploads";

        public class StoredImage
        {
            public string StorageKey { get; set; }
            public string ContentType { get; set; }
            public long FileSize { get; set; }
        }

        public StoredImage SaveProfileImage(
            HttpPostedFile uploadedFile)
        {
            if (uploadedFile == null ||
                uploadedFile.ContentLength <= 0 ||
                uploadedFile.ContentLength > MaxImageBytes)
            {
                throw new ArgumentException(
                    "Please select an image up to 2 MB.");
            }

            string extension = Path.GetExtension(
                uploadedFile.FileName).ToLowerInvariant();

            if (extension != ".jpg" &&
                extension != ".jpeg" &&
                extension != ".png")
            {
                throw new ArgumentException(
                    "Only JPG and PNG photographs are allowed.");
            }

            byte[] originalBytes;

            using (var input = new MemoryStream())
            {
                byte[] buffer = new byte[8192];
                int read;

                while ((read = uploadedFile.InputStream.Read(
                    buffer, 0, buffer.Length)) > 0)
                {
                    if (input.Length + read > MaxImageBytes)
                    {
                        throw new ArgumentException(
                            "Image exceeds the 2 MB limit.");
                    }

                    input.Write(buffer, 0, read);
                }

                originalBytes = input.ToArray();
            }

            if (originalBytes.Length == 0)
            {
                throw new ArgumentException(
                    "The selected image is empty.");
            }

            byte[] safeBytes;
            string contentType;
            string safeExtension;

            using (var input =
                new MemoryStream(originalBytes))
            using (var image = Image.FromStream(
                input, false, true))
            {
                bool isJpeg =
                    image.RawFormat.Guid ==
                    ImageFormat.Jpeg.Guid;

                bool isPng =
                    image.RawFormat.Guid ==
                    ImageFormat.Png.Guid;

                if (!isJpeg && !isPng)
                {
                    throw new ArgumentException(
                        "Unsupported image format.");
                }

                if (image.Width < 50 ||
                    image.Height < 50 ||
                    image.Width > MaxDimension ||
                    image.Height > MaxDimension ||
                    (long)image.Width * image.Height > MaxPixels)
                {
                    throw new ArgumentException(
                        "Invalid image dimensions.");
                }

                // Draw only image pixels into a fresh bitmap,
                // without copying original image metadata.
                using (var cleanBitmap = new Bitmap(
                    image.Width,
                    image.Height,
                    PixelFormat.Format24bppRgb))
                {
                    using (var graphics =
                        Graphics.FromImage(cleanBitmap))
                    {
                        graphics.Clear(Color.White);
                        graphics.DrawImage(
                            image,
                            0,
                            0,
                            image.Width,
                            image.Height);
                    }

                    using (var output = new MemoryStream())
                    {
                        // Normalize all profile photos to JPEG.
                        cleanBitmap.Save(
                            output,
                            ImageFormat.Jpeg);

                        safeBytes = output.ToArray();
                    }
                }
            }

            contentType = "image/jpeg";
            safeExtension = ".jpg";

            Directory.CreateDirectory(StorageFolder);

            string storageKey =
                Guid.NewGuid().ToString("N") +
                safeExtension;

            string fullPath = Path.Combine(
                StorageFolder,
                storageKey);

            using (var file = new FileStream(
                fullPath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None))
            {
                file.Write(
                    safeBytes,
                    0,
                    safeBytes.Length);
            }

            return new StoredImage
            {
                StorageKey = storageKey,
                ContentType = contentType,
                FileSize = safeBytes.Length
            };
        }

        private const int MaxCertificateBytes =
            5 * 1024 * 1024;

        public class StoredCertificate
        {
            public string StorageKey { get; set; }
            public string ContentType { get; set; }
            public long FileSize { get; set; }
        }

        public StoredCertificate SaveCertificate(
            HttpPostedFile uploadedFile)
        {
            if (uploadedFile == null ||
                uploadedFile.ContentLength <= 0 ||
                uploadedFile.ContentLength > MaxCertificateBytes)
            {
                throw new ArgumentException(
                    "Please select a PDF certificate up to 5 MB.");
            }

            string extension = Path.GetExtension(
                uploadedFile.FileName).ToLowerInvariant();

            if (extension != ".pdf")
            {
                throw new ArgumentException(
                    "Only PDF certificates are allowed.");
            }

            byte[] fileBytes;

            using (var output = new MemoryStream())
            {
                byte[] buffer = new byte[8192];
                int read;

                while ((read = uploadedFile.InputStream.Read(
                    buffer, 0, buffer.Length)) > 0)
                {
                    if (output.Length + read > MaxCertificateBytes)
                    {
                        throw new ArgumentException(
                            "Certificate exceeds the 5 MB limit.");
                    }

                    output.Write(buffer, 0, read);
                }

                fileBytes = output.ToArray();
            }

            // Check the PDF file signature.
            if (fileBytes.Length < 5 ||
                fileBytes[0] != 0x25 ||
                fileBytes[1] != 0x50 ||
                fileBytes[2] != 0x44 ||
                fileBytes[3] != 0x46 ||
                fileBytes[4] != 0x2D)
            {
                throw new ArgumentException(
                    "The selected file is not a valid PDF.");
            }

            Directory.CreateDirectory(StorageFolder);

            string storageKey =
                Guid.NewGuid().ToString("N") + ".pdf";

            string fullPath = Path.Combine(
                StorageFolder,
                storageKey);

            using (var file = new FileStream(
                fullPath,
                FileMode.CreateNew,
                FileAccess.Write,
                FileShare.None))
            {
                file.Write(fileBytes, 0, fileBytes.Length);
            }

            return new StoredCertificate
            {
                StorageKey = storageKey,
                ContentType = "application/pdf",
                FileSize = fileBytes.Length
            };
        }

        public void DeleteStoredCertificate(string storageKey)
        {
            // Only accept certificate keys generated by our service.
            if (string.IsNullOrWhiteSpace(storageKey) ||
                !System.Text.RegularExpressions.Regex.IsMatch(
                    storageKey,
                    @"\A[a-fA-F0-9]{32}\.pdf\z"))
            {
                throw new ArgumentException(
                    "Invalid certificate storage key.");
            }

            string fullPath = Path.Combine(
                StorageFolder,
                storageKey);

            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }

        public void DeleteStoredImage(string storageKey)
        {
            // Only permit filenames generated by our service.
            if (string.IsNullOrWhiteSpace(storageKey) ||
                !System.Text.RegularExpressions.Regex.IsMatch(
                    storageKey,
                    @"\A[a-fA-F0-9]{32}\.jpg\z"))
            {
                throw new ArgumentException(
                    "Invalid image storage key.");
            }

            string fullPath = Path.Combine(
                StorageFolder,
                storageKey);

            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }

        
        public System.Collections.Generic.List<
            SmartHealthcareWeb.Models.UploadedFile>
            GetUnusedProfilePhotos(
                MongoDB.Bson.ObjectId ownerUserId)
        {
            var database =
                SmartHealthcareWeb.DataAccess.MongoDbContext.Database;

            var patients = database.GetCollection<
                SmartHealthcareWeb.Models.Patient>("Patients");

            var uploadedFiles = database.GetCollection<
                SmartHealthcareWeb.Models.UploadedFile>(
                    "UploadedFiles");

            var unusedPhotos =
                new System.Collections.Generic.List<
                    SmartHealthcareWeb.Models.UploadedFile>();

            // Get all profile photographs owned by this user.
            var photos = uploadedFiles
                .Find(f =>
                    f.OwnerUserId == ownerUserId &&
                    f.DocumentType == "ProfilePhoto")
                .ToList();

            foreach (var photo in photos)
            {
                // Check references across all patients.
                bool isReferenced = patients
                    .Find(p => p.ProfilePhotoId == photo.Id)
                    .Any();

                if (!isReferenced)
                {
                    unusedPhotos.Add(photo);
                }
            }

            return unusedPhotos;
        }

    }
}
