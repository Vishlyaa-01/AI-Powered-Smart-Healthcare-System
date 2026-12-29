
using System;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SmartHealthcareWeb.Models
{
    [BsonIgnoreExtraElements]
    public class Appointment
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("appointmentCode")]
        public string AppointmentCode { get; set; }

        [BsonElement("patientId")]
        public ObjectId PatientId { get; set; }

        [BsonElement("doctorId")]
        public ObjectId DoctorId { get; set; }

        [BsonElement("hospitalId")]
        public ObjectId HospitalId { get; set; }

        [BsonElement("appointmentDate")]
        public DateTime AppointmentDate { get; set; }

        [BsonElement("startTime")]
        public string StartTime { get; set; }

        [BsonElement("endTime")]
        public string EndTime { get; set; }

        [BsonElement("appointmentType")]
        public string AppointmentType { get; set; }

        [BsonElement("reasonForVisit")]
        public string ReasonForVisit { get; set; }

        [BsonElement("status")]
        public string Status { get; set; }

        [BsonElement("consultationFee")]
        public double ConsultationFee { get; set; }

        [BsonElement("paymentStatus")]
        public string PaymentStatus { get; set; }

        [BsonElement("paymentMethod")]
        [BsonIgnoreIfNull]
        public string PaymentMethod { get; set; }

        [BsonElement("transactionId")]
        [BsonIgnoreIfNull]
        public string TransactionId { get; set; }

        [BsonElement("meetingLink")]
        [BsonIgnoreIfNull]
        public string MeetingLink { get; set; }

        [BsonElement("cancellationReason")]
        [BsonIgnoreIfNull]
        public string CancellationReason { get; set; }

        [BsonElement("cancelledBy")]
        [BsonIgnoreIfNull]
        public ObjectId? CancelledBy { get; set; }

        [BsonElement("reminderSent")]
        public bool ReminderSent { get; set; }

        [BsonElement("createdAt")]
        public DateTime CreatedAt { get; set; }

        [BsonElement("updatedAt")]
        public DateTime UpdatedAt { get; set; }
    }
}
