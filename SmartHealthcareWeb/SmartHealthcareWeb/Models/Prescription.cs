
using System;
using System.Collections.Generic;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SmartHealthcareWeb.Models
{
    [BsonIgnoreExtraElements]
    public class Prescription
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("prescriptionCode")]
        public string PrescriptionCode { get; set; }

        [BsonElement("patientId")]
        public ObjectId PatientId { get; set; }

        [BsonElement("doctorId")]
        public ObjectId DoctorId { get; set; }

        [BsonElement("hospitalId")]
        public ObjectId HospitalId { get; set; }

        [BsonElement("appointmentId")]
        public ObjectId AppointmentId { get; set; }

        [BsonElement("medicalRecordId")]
        public ObjectId MedicalRecordId { get; set; }

        [BsonElement("prescriptionDate")]
        public DateTime PrescriptionDate { get; set; }

        [BsonElement("diagnosis")]
        public string Diagnosis { get; set; }

        [BsonElement("medicines")]
        public List<PrescriptionMedicine> Medicines
        { get; set; } =
                new List<PrescriptionMedicine>();

        [BsonElement("pharmacyName")]
        [BsonIgnoreIfNull]
        public string PharmacyName { get; set; }

        [BsonElement("doctorAdvice")]
        [BsonIgnoreIfNull]
        public string DoctorAdvice { get; set; }

        [BsonElement("nextVisitDate")]
        [BsonIgnoreIfNull]
        public DateTime? NextVisitDate { get; set; }

        [BsonElement("status")]
        public string Status { get; set; }

        [BsonElement("createdAt")]
        public DateTime CreatedAt { get; set; }

        [BsonElement("updatedAt")]
        public DateTime UpdatedAt { get; set; }
    }
}
