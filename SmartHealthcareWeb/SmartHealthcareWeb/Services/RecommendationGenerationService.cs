using System.Web;
using SmartHealthcareWeb.Helpers;
using System;
using System.Collections.Generic;
using MongoDB.Bson;
using MongoDB.Driver;
using SmartHealthcareWeb.DataAccess;
using SmartHealthcareWeb.Models;

namespace SmartHealthcareWeb.Services
{
    public class RecommendationGenerationService
    {
        private readonly IMongoCollection<MedicalRecord>
            _medicalRecords;

        public RecommendationGenerationService()
        {
            _medicalRecords = MongoDbContext.Database
                .GetCollection<MedicalRecord>("MedicalRecords");
        }

        public List<AIRecommendation>
            GenerateForCurrentPatient(HttpContext context)
        {
            if (context == null)
            {
                throw new ArgumentNullException(
                    nameof(context));
            }

            // Verify the authenticated Patient account.
            var account =
                AuthorizationHelper.GetAuthorizedUser(
                    context, "Patient");

            if (account == null)
            {
                throw new UnauthorizedAccessException(
                    "Patient authentication is required.");
            }

            // Resolve the Patient profile from UserId.
            var patients = MongoDbContext.Database
                .GetCollection<SmartHealthcareWeb.Models.Patient>("Patients");

            var patient = patients
                .Find(p => p.UserId == account.Id)
                .FirstOrDefault();

            if (patient == null)
            {
                throw new UnauthorizedAccessException(
                    "Patient profile was not found.");
            }

            // Generate guidance only for this patient.
            return GenerateFromMedicalHistory(patient.Id);
        }

        // Generate follow-up guidance from existing
        // medical records for one authorized patient.

        private List<AIRecommendation> GenerateFromMedicalHistory(
            ObjectId patientId)

        {
            if (patientId == ObjectId.Empty)
            {
                throw new ArgumentException(
                    "A valid patient ID is required.",
                    nameof(patientId));
            }

            var records = _medicalRecords
                .Find(r =>
                    r.PatientId == patientId &&
                    r.FollowUpDate != null)
                .SortByDescending(r => r.RecordDate)
                .ToList();

            var recommendations = new List<AIRecommendation>();

            DateTime today = DateTime.UtcNow.Date;

            foreach (var record in records)
            {
                if (record.FollowUpDate == null)
                    continue;

                DateTime followUpDate =
                    record.FollowUpDate.Value.Date;

                string message;

                if (followUpDate < today)
                {
                    message =
                        "Your medical record includes a follow-up " +
                        "date of " +
                        followUpDate.ToString("dd MMM yyyy") +
                        ", which has passed. Please check whether " +
                        "you have already completed this follow-up.";
                }
                else if (followUpDate == today)
                {
                    message =
                        "Your medical record includes a follow-up " +
                        "scheduled for today. Please review " +
                        "your doctor's instructions.";
                }
                else
                {
                    message =
                        "Your medical record includes an upcoming " +
                        "follow-up date of " +
                        followUpDate.ToString("dd MMM yyyy") +
                        ". Please review your doctor's instructions " +
                        "and confirm your appointment if needed.";
                }

                recommendations.Add(new AIRecommendation
                {
                    PatientId = patientId,

                    RecommendationCode =
                        "REC-" +
                        Guid.NewGuid().ToString("N")
                            .ToUpperInvariant(),

                    RecommendationType =
                        "MedicalFollowUp",

                    RecommendationText = message,

                    SourceType = "MedicalRecord",
                    SourceId = record.Id,

                    ModelName =
                        "SmartHealthcare Rule Engine v1",

                    Status = "Generated",

                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                });
            }

            return recommendations;
        }
    }
}
