
using System;
using System.Collections.Generic;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SmartHealthcareWeb.Models
{
    [BsonIgnoreExtraElements]
    public class Doctor
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("userId")]
        public ObjectId UserId { get; set; }

        [BsonElement("doctorCode")]
        public string DoctorCode { get; set; }

        [BsonElement("fullName")]
        public string FullName { get; set; }

        [BsonElement("profileImage")]
        [BsonIgnoreIfNull]
        public string ProfileImage { get; set; }

        [BsonElement("profilePhotoId")]
        [BsonIgnoreIfNull]
        public ObjectId? ProfilePhotoId { get; set; }


        [BsonElement("gender")]
        [BsonIgnoreIfNull]
        public string Gender { get; set; }

        [BsonElement("dateOfBirth")]
        [BsonIgnoreIfNull]
        public DateTime? DateOfBirth { get; set; }

        [BsonElement("email")]
        [BsonIgnoreIfNull]
        public string Email { get; set; }

        [BsonElement("phoneNumber")]
        [BsonIgnoreIfNull]
        public string PhoneNumber { get; set; }

        [BsonElement("qualification")]
        [BsonIgnoreIfNull]
        public List<string> Qualification { get; set; }

        [BsonElement("specialization")]
        public string Specialization { get; set; }

        // Professional details awaiting administrator review.
        [BsonElement("pendingQualification")]
        [BsonIgnoreIfNull]
        public List<string> PendingQualification { get; set; }

        [BsonElement("pendingSpecialization")]
        [BsonIgnoreIfNull]
        public string PendingSpecialization { get; set; }

        [BsonElement("professionalDetailsReviewStatus")]
        [BsonIgnoreIfNull]
        public string ProfessionalDetailsReviewStatus { get; set; }

        [BsonElement("professionalDetailsSubmittedAt")]
        [BsonIgnoreIfNull]
        public DateTime? ProfessionalDetailsSubmittedAt { get; set; }

        // Administrator who reviewed professional changes.
        [BsonElement("professionalDetailsReviewedBy")]
        [BsonIgnoreIfNull]
        public ObjectId? ProfessionalDetailsReviewedBy { get; set; }

        // Date and time of administrator review.
        [BsonElement("professionalDetailsReviewedAt")]
        [BsonIgnoreIfNull]
        public DateTime? ProfessionalDetailsReviewedAt { get; set; }

        [BsonElement("experienceYears")]
        [BsonIgnoreIfNull]
        public int? ExperienceYears { get; set; }

        [BsonElement("licenseNumber")]
        public string LicenseNumber { get; set; }

        [BsonElement("licenseDocument")]
        [BsonIgnoreIfNull]
        public string LicenseDocument { get; set; }

        [BsonElement("hospitalId")]
        [BsonIgnoreIfNull]
        public ObjectId? HospitalId { get; set; }

        [BsonElement("consultationFee")]
        [BsonIgnoreIfNull]
        public decimal? ConsultationFee { get; set; }

        [BsonElement("availabilitytime")]
        [BsonIgnoreIfNull]
        public List<BsonDocument> AvailabilityTime { get; set; }

        [BsonElement("about")]
        [BsonIgnoreIfNull]
        public string About { get; set; }

        [BsonElement("isVerified")]
        public bool IsVerified { get; set; }

        [BsonElement("isAvailable")]
        public bool IsAvailable { get; set; }

        [BsonElement("createdAt")]
        public DateTime CreatedAt { get; set; }

        [BsonElement("updatedAt")]
        public DateTime UpdatedAt { get; set; }

        // Incremented whenever the doctor profile is updated.
        // Used to prevent outdated profile submissions.
        [BsonElement("profileVersion")]
        public long ProfileVersion { get; set; }

    }
}
