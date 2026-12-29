
using System;
using System.Collections.Generic;
using MongoDB.Bson;
using MongoDB.Driver;
using SmartHealthcareWeb.Models;

namespace SmartHealthcareWeb.DataAccess
{
    public class SymptomAssessmentRepository
    {
        private readonly IMongoCollection<SymptomAssessment>
            _collection;

        public SymptomAssessmentRepository()
        {
            _collection = MongoDbContext.Database
                .GetCollection<SymptomAssessment>(
                    "SymptomAssessments");
        }

        public void Save(SymptomAssessment assessment)
        {
            if (assessment == null)
                throw new ArgumentNullException(
                    nameof(assessment));

            if (assessment.PatientId == ObjectId.Empty ||
                assessment.Symptoms == null ||
                assessment.Symptoms.Count == 0 ||
                string.IsNullOrWhiteSpace(
                    assessment.RecommendedSpecialization) ||
                string.IsNullOrWhiteSpace(
                    assessment.UrgencyLevel))
            {
                throw new ArgumentException(
                    "Valid patient and recommendation " +
                    "information are required.");
            }

            if (assessment.Id == ObjectId.Empty)
                assessment.Id = ObjectId.GenerateNewId();

            assessment.CreatedAt = DateTime.UtcNow;

            _collection.InsertOne(assessment);
        }

        public List<SymptomAssessment> GetForPatient(
            ObjectId patientId)
        {
            if (patientId == ObjectId.Empty)
                throw new ArgumentException(
                    "A valid patient ID is required.",
                    nameof(patientId));

            return _collection
                .Find(a => a.PatientId == patientId)
                .SortByDescending(a => a.CreatedAt)
                .Limit(20)
                .ToList();
        }
    }
}
