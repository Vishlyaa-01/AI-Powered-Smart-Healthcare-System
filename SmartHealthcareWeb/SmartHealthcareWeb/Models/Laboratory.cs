
using System;
using System.Collections.Generic;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SmartHealthcareWeb.Models
{
    [BsonIgnoreExtraElements]
    public class Laboratory
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("labCode")]
        public string LabCode { get; set; }

        [BsonElement("userId")]
        [BsonIgnoreIfNull]
        public ObjectId? UserId { get; set; }

        [BsonElement("labName")]
        public string LabName { get; set; }

        [BsonElement("labType")]
        public string LabType { get; set; }

        [BsonElement("registrationNumber")]
        public string RegistrationNumber { get; set; }

        [BsonElement("email")]
        public string Email { get; set; }

        [BsonElement("phoneNumber")]
        public string PhoneNumber { get; set; }

        [BsonElement("address")]
        [BsonIgnoreIfNull]
        public BsonDocument Address { get; set; }

        [BsonElement("services")]
        [BsonIgnoreIfNull]
        public List<string> Services { get; set; }

        [BsonElement("testCategories")]
        [BsonIgnoreIfNull]
        public List<string> TestCategories { get; set; }

        [BsonElement("operatingHours")]
        [BsonIgnoreIfNull]
        public BsonDocument OperatingHours { get; set; }

        [BsonElement("homeCollectionAvailable")]
        public bool HomeCollectionAvailable { get; set; }

        [BsonElement("homeCollectionCharges")]
        [BsonIgnoreIfNull]
        public double? HomeCollectionCharges { get; set; }

        [BsonElement("reportDeliveryTime")]
        public string ReportDeliveryTime { get; set; }

        [BsonElement("certifications")]
        [BsonIgnoreIfNull]
        public List<string> Certifications { get; set; }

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

        [BsonElement("isActive")]
        public bool IsActive { get; set; }

        [BsonElement("createdAt")]
        public DateTime CreatedAt { get; set; }

        [BsonElement("updatedAt")]
        public DateTime UpdatedAt { get; set; }
    }
}
