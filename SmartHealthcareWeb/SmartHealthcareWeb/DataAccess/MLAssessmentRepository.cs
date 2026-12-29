
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MongoDB.Driver;
using SmartHealthcareWeb.Models;

namespace SmartHealthcareWeb.DataAccess
{
    public class MLAssessmentRepository
    {
        private readonly IMongoCollection<MLAssessment>
            _collection;

        public MLAssessmentRepository()
        {
            _collection = MongoDbContext.Database
                .GetCollection<MLAssessment>("MLAssessments");
        }

        public async Task SaveAsync(MLAssessment assessment)
        {
            if (assessment == null)
            {
                throw new ArgumentNullException(
                    nameof(assessment));
            }

            if (!assessment.IsDemo)
            {
                throw new InvalidOperationException(
                    "Only fictional demonstration assessments " +
                    "can be stored.");
            }

            await _collection.InsertOneAsync(assessment);
        }

        public async Task<List<MLAssessment>> GetRecentAsync(
            int limit = 20)
        {
            if (limit < 1 || limit > 100)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(limit));
            }

            return await _collection
                .Find(x => x.IsDemo)
                .SortByDescending(x => x.CreatedAt)
                .Limit(limit)
                .ToListAsync();
        }
    }
}
