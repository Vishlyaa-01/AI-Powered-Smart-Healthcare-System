
using System;
using System.Collections.Generic;
using MongoDB.Bson;
using MongoDB.Driver;
using SmartHealthcareWeb.Models;

namespace SmartHealthcareWeb.DataAccess
{
    public class AIRecommendationRepository
    {
        private readonly IMongoCollection<AIRecommendation>
            _collection;

        public AIRecommendationRepository()
        {
            _collection = MongoDbContext.Database
                .GetCollection<AIRecommendation>(
                    "AIRecommendations");
        }

        public void SaveOrUpdate(
            AIRecommendation recommendation)
        {
            if (recommendation == null)
                throw new ArgumentNullException(
                    nameof(recommendation));

            if (recommendation.PatientId == ObjectId.Empty ||
                !recommendation.SourceId.HasValue ||
                recommendation.SourceId.Value == ObjectId.Empty ||
                string.IsNullOrWhiteSpace(
                    recommendation.RecommendationType) ||
                string.IsNullOrWhiteSpace(
                    recommendation.SourceType))
            {
                throw new ArgumentException(
                    "Recommendation source and patient " +
                    "information are required.");
            }

            if (recommendation.SourceType != "MedicalRecord" ||
                recommendation.RecommendationType != "MedicalFollowUp")
            {
                throw new InvalidOperationException(
                    "This version only supports " +
                    "medical-record follow-up guidance.");
            }

            // Prevent overwriting another patient's record.
            var filter = Builders<AIRecommendation>.Filter.And(
                Builders<AIRecommendation>.Filter.Eq(
                    x => x.PatientId,
                    recommendation.PatientId),
                Builders<AIRecommendation>.Filter.Eq(
                    x => x.SourceType,
                    recommendation.SourceType),
                Builders<AIRecommendation>.Filter.Eq(
                    x => x.SourceId,
                    recommendation.SourceId),
                Builders<AIRecommendation>.Filter.Eq(
                    x => x.RecommendationType,
                    recommendation.RecommendationType)
            );

            DateTime now = DateTime.UtcNow;

            // Update existing recommendation content.
            // SetOnInsert preserves creation metadata.
            var update = Builders<AIRecommendation>.Update
                .Set(x => x.RecommendationText,
                    recommendation.RecommendationText)
                .Set(x => x.ModelName,
                    recommendation.ModelName)
                .Set(x => x.UpdatedAt, now)
                .SetOnInsert(x => x.RecommendationCode,
                    recommendation.RecommendationCode)
                .SetOnInsert(x => x.PatientId,
                    recommendation.PatientId)
                .SetOnInsert(x => x.SourceType,
                    recommendation.SourceType)
                .SetOnInsert(x => x.SourceId,
                    recommendation.SourceId)
                .SetOnInsert(x => x.RecommendationType,
                    recommendation.RecommendationType)
                .SetOnInsert(x => x.Status, "Generated")
                .SetOnInsert(x => x.CreatedAt, now);

            _collection.UpdateOne(
                filter,
                update,
                new UpdateOptions { IsUpsert = true });
        }

        public List<AIRecommendation> GetForPatient(
            ObjectId patientId)
        {
            if (patientId == ObjectId.Empty)
            {
                throw new ArgumentException(
                    "A valid patient ID is required.",
                    nameof(patientId));
            }

            return _collection
                .Find(x => x.PatientId == patientId)
                .SortByDescending(x => x.CreatedAt)
                .ToList();
        }
    }
}
