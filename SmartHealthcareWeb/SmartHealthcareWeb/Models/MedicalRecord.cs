
using System;
using System.Collections.Generic;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SmartHealthcareWeb.Models
{
    [BsonIgnoreExtraElements]
    public class MedicalRecord
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("recordCode")]
        public string RecordCode { get; set; }

        [BsonElement("patientId")]
        public ObjectId PatientId { get; set; }

        [BsonElement("doctorId")]
        public ObjectId DoctorId { get; set; }

        [BsonElement("hospitalId")]
        public ObjectId HospitalId { get; set; }

        [BsonElement("appointmentId")]
        public ObjectId AppointmentId { get; set; }

        [BsonElement("recordDate")]
        public DateTime RecordDate { get; set; }

        [BsonElement("recordType")]
        public string RecordType { get; set; }

        [BsonElement("symptoms")]
        public string Symptoms { get; set; }

        [BsonElement("diagnosis")]
        public string Diagnosis { get; set; }

        [BsonElement("treatmentNotes")]
        public string TreatmentNotes { get; set; }

        [BsonElement("followUpDate")]
        [BsonIgnoreIfNull]
        public DateTime? FollowUpDate { get; set; }

        [BsonElement("attachments")]
        [BsonIgnoreIfNull]
        public List<string> Attachments { get; set; }

        [BsonElement("isConfidential")]
        public bool IsConfidential { get; set; }

        [BsonElement("createdAt")]
        public DateTime CreatedAt { get; set; }

        [BsonElement("updatedAt")]
        public DateTime UpdatedAt { get; set; }
    }
}
