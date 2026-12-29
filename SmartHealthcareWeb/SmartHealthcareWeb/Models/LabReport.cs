
using System;
using System.Collections.Generic;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SmartHealthcareWeb.Models
{
    [BsonIgnoreExtraElements]
    public class LabReport
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("reportCode")]
        public string ReportCode { get; set; }

        [BsonElement("patientId")]
        public ObjectId PatientId { get; set; }

        [BsonElement("doctorId")]
        [BsonIgnoreIfNull]
        public ObjectId? DoctorId { get; set; }

        [BsonElement("hospitalId")]
        [BsonIgnoreIfNull]
        public ObjectId? HospitalId { get; set; }

        [BsonElement("labId")]
        public ObjectId LabId { get; set; }

        [BsonElement("appointmentId")]
        [BsonIgnoreIfNull]
        public ObjectId? AppointmentId { get; set; }

        [BsonElement("medicalRecordId")]
        [BsonIgnoreIfNull]
        public ObjectId? MedicalRecordId { get; set; }

        [BsonElement("testName")]
        public string TestName { get; set; }

        [BsonElement("testCategory")]
        public string TestCategory { get; set; }

        [BsonElement("testDescription")]
        [BsonIgnoreIfNull]
        public string TestDescription { get; set; }

        [BsonElement("testBookingDate")]
        [BsonIgnoreIfNull]
        public DateTime? TestBookingDate { get; set; }

        [BsonElement("sampleCollectionDate")]
        [BsonIgnoreIfNull]
        public DateTime? SampleCollectionDate { get; set; }

        [BsonElement("sampleType")]
        [BsonIgnoreIfNull]
        public string SampleType { get; set; }

        [BsonElement("sampleId")]
        [BsonIgnoreIfNull]
        public string SampleId { get; set; }

        [BsonElement("testDate")]
        [BsonIgnoreIfNull]
        public DateTime? TestDate { get; set; }

        [BsonElement("resultDate")]
        [BsonIgnoreIfNull]
        public DateTime? ResultDate { get; set; }

        [BsonElement("testResults")]
        public List<LabTestResult> TestResults
        { get; set; } =
                new List<LabTestResult>();

        [BsonElement("doctorRemarks")]
        [BsonIgnoreIfNull]
        public string DoctorRemarks { get; set; }

        [BsonElement("technicianName")]
        [BsonIgnoreIfNull]
        public string TechnicianName { get; set; }

        [BsonElement("verifiedBy")]
        [BsonIgnoreIfNull]
        public string VerifiedBy { get; set; }

        [BsonElement("reportFile")]
        [BsonIgnoreIfNull]
        public string ReportFile { get; set; }

        [BsonElement("imageAttachments")]
        [BsonIgnoreIfNull]
        public List<string> ImageAttachments { get; set; }

        [BsonElement("reportStatus")]
        public string ReportStatus { get; set; }

        [BsonElement("paymentStatus")]
        public string PaymentStatus { get; set; }

        [BsonElement("testCost")]
        public double TestCost { get; set; }

        [BsonElement("createdAt")]
        public DateTime CreatedAt { get; set; }

        [BsonElement("updatedAt")]
        public DateTime UpdatedAt { get; set; }
    }
}
