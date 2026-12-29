
using System;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SmartHealthcareWeb.Models
{
    [BsonIgnoreExtraElements]
    public class UploadedFile
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("ownerUserId")]
        public ObjectId OwnerUserId { get; set; }

        [BsonElement("documentType")]
        public string DocumentType { get; set; }

        [BsonElement("storageKey")]
        public string StorageKey { get; set; }

        [BsonElement("originalFileName")]
        public string OriginalFileName { get; set; }

        [BsonElement("contentType")]
        public string ContentType { get; set; }

        [BsonElement("fileSize")]
        public long FileSize { get; set; }

        [BsonElement("uploadedAt")]
        public DateTime UploadedAt { get; set; }

        [BsonElement("verificationStatus")]
        public string VerificationStatus { get; set; }

        [BsonElement("verifiedBy")]
        [BsonIgnoreIfNull]
        public ObjectId? VerifiedBy { get; set; }

        [BsonElement("verifiedAt")]
        [BsonIgnoreIfNull]
        public DateTime? VerifiedAt { get; set; }
    }
}
