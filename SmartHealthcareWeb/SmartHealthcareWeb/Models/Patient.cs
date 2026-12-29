
using System;
using System.Collections.Generic;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SmartHealthcareWeb.Models
{
    [BsonIgnoreExtraElements]
    public class Patient
    {
        [BsonId]
        public ObjectId Id { get; set; }

        // Reference to Users collection
        [BsonElement("userId")]
        public ObjectId UserId { get; set; }

        [BsonElement("patientCode")]
        public string PatientCode { get; set; }

        // Reference to a securely stored profile photograph.
        [BsonElement("profilePhotoId")]
        [BsonIgnoreIfNull]
        public ObjectId? ProfilePhotoId { get; set; }

        [BsonElement("fullName")]
        public string FullName { get; set; }

        // Personal information
        [BsonElement("age")]
        [BsonIgnoreIfNull]
        public int? Age { get; set; }

        [BsonElement("bloodGroup")]
        [BsonIgnoreIfNull]
        public string BloodGroup { get; set; }

        [BsonElement("gender")]
        [BsonIgnoreIfNull]
        public string Gender { get; set; }

        [BsonElement("dateOfBirth")]
        [BsonIgnoreIfNull]
        public DateTime? DateOfBirth { get; set; }

        [BsonElement("height")]
        [BsonIgnoreIfNull]
        public double? Height { get; set; }

        [BsonElement("weight")]
        [BsonIgnoreIfNull]
        public double? Weight { get; set; }

        // Contact information
        [BsonElement("phoneNumber")]
        [BsonIgnoreIfNull]
        public string PhoneNumber { get; set; }

        [BsonElement("email")]
        [BsonIgnoreIfNull]
        public string Email { get; set; }

        [BsonElement("address")]
        [BsonIgnoreIfNull]
        public BsonDocument Address { get; set; }

        [BsonElement("emergencyContact")]
        [BsonIgnoreIfNull]
        public BsonDocument EmergencyContact { get; set; }

        // Medical information
        [BsonElement("allergies")]
        [BsonIgnoreIfNull]
        public List<string> Allergies { get; set; }

        [BsonElement("chronicDiseases")]
        [BsonIgnoreIfNull]
        public List<string> ChronicDiseases { get; set; }

        [BsonElement("currentMedications")]
        [BsonIgnoreIfNull]
        public List<string> CurrentMedications { get; set; }

        [BsonElement("pastMedicalHistory")]
        [BsonIgnoreIfNull]
        public List<string> PastMedicalHistory { get; set; }

        [BsonElement("pastSurgicalHistory")]
        [BsonIgnoreIfNull]
        public List<string> PastSurgicalHistory { get; set; }

        [BsonElement("familyMedicalHistory")]
        [BsonIgnoreIfNull]
        public List<string> FamilyMedicalHistory { get; set; }

        [BsonElement("insuranceDetails")]
        [BsonIgnoreIfNull]
        public BsonDocument InsuranceDetails { get; set; }

        [BsonElement("preferredHospitalId")]
        [BsonIgnoreIfNull]
        public ObjectId? PreferredHospitalId { get; set; }

        // Timestamps
        [BsonElement("createdAt")]
        public DateTime CreatedAt { get; set; }

        [BsonElement("updatedAt")]
        public DateTime UpdatedAt { get; set; }
    }
}
