
using System;
using System.Collections.Generic;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SmartHealthcareWeb.Models
{
    [BsonIgnoreExtraElements]
    public class Hospital
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("managerUserId")]
        [BsonIgnoreIfNull]
        public ObjectId? ManagerUserId { get; set; }

        [BsonElement("hospitalCode")]
        public string HospitalCode { get; set; }

        [BsonElement("hospitalName")]
        public string HospitalName { get; set; }

        [BsonElement("hospitalType")]
        public string HospitalType { get; set; }

        [BsonElement("registrationNumber")]
        public string RegistrationNumber { get; set; }

        [BsonElement("email")]
        [BsonIgnoreIfNull]
        public string Email { get; set; }

        [BsonElement("phoneNumber")]
        [BsonIgnoreIfNull]
        public string PhoneNumber { get; set; }

        [BsonElement("website")]
        [BsonIgnoreIfNull]
        public string Website { get; set; }

        [BsonElement("logo")]
        [BsonIgnoreIfNull]
        public string Logo { get; set; }

        [BsonElement("address")]
        [BsonIgnoreIfNull]
        public BsonDocument Address { get; set; }

        [BsonElement("establishedYear")]
        [BsonIgnoreIfNull]
        public int? EstablishedYear { get; set; }

        [BsonElement("totalBeds")]
        [BsonIgnoreIfNull]
        public int? TotalBeds { get; set; }

        [BsonElement("availableBeds")]
        [BsonIgnoreIfNull]
        public int? AvailableBeds { get; set; }

        [BsonElement("departments")]
        [BsonIgnoreIfNull]
        public List<string> Departments { get; set; }

        [BsonElement("facilities")]
        [BsonIgnoreIfNull]
        public List<string> Facilities { get; set; }

        [BsonElement("specializations")]
        [BsonIgnoreIfNull]
        public List<string> Specializations { get; set; }

        [BsonElement("operatingHours")]
        [BsonIgnoreIfNull]
        public BsonDocument OperatingHours { get; set; }

        [BsonElement("emergencyServices")]
        [BsonIgnoreIfNull]
        public bool? EmergencyServices { get; set; }

        [BsonElement("ambulanceAvailable")]
        [BsonIgnoreIfNull]
        public bool? AmbulanceAvailable { get; set; }

        [BsonElement("description")]
        [BsonIgnoreIfNull]
        public string Description { get; set; }

        [BsonElement("adminContactPerson")]
        [BsonIgnoreIfNull]
        public string AdminContactPerson { get; set; }

        [BsonElement("acceptedPaymentMethods")]
        [BsonIgnoreIfNull]
        public List<string> AcceptedPaymentMethods { get; set; }

        [BsonElement("upiId")]
        [BsonIgnoreIfNull]
        public string UpiId { get; set; }

        [BsonElement("paymentInstructions")]
        [BsonIgnoreIfNull]
        public string PaymentInstructions { get; set; }
        [BsonElement("isVerified")]
        public bool IsVerified { get; set; }

        [BsonElement("createdAt")]
        public DateTime CreatedAt { get; set; }

        [BsonElement("updatedAt")]
        public DateTime UpdatedAt { get; set; }
    }
}
