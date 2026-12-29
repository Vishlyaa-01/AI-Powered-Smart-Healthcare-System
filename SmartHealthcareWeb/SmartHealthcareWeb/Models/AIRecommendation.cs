
using System;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SmartHealthcareWeb.Models
{
    [BsonIgnoreExtraElements]
    public class AIRecommendation
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("patientId")]
        public ObjectId PatientId { get; set; }

        [BsonElement("recommendationCode")]
        public string RecommendationCode { get; set; }

        [BsonElement("recommendationType")]
        public string RecommendationType { get; set; }

        [BsonElement("recommendationText")]
        public string RecommendationText { get; set; }

        [BsonElement("sourceType")]
        public string SourceType { get; set; }

        [BsonElement("sourceId")]
        [BsonIgnoreIfNull]
        public ObjectId? SourceId { get; set; }

        [BsonElement("modelName")]
        public string ModelName { get; set; }

        [BsonElement("status")]
        public string Status { get; set; }

        [BsonElement("createdAt")]
        public DateTime CreatedAt { get; set; }

        [BsonElement("updatedAt")]
        public DateTime UpdatedAt { get; set; }
    }
}
