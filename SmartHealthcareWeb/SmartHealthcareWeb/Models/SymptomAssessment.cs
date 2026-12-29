
using System;
using System.Collections.Generic;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SmartHealthcareWeb.Models
{
    [BsonIgnoreExtraElements]
    public class SymptomAssessment
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("patientId")]
        public ObjectId PatientId { get; set; }

        [BsonElement("symptoms")]
        public List<string> Symptoms { get; set; }

        [BsonElement("recommendedSpecialization")]
        public string RecommendedSpecialization { get; set; }

        [BsonElement("recommendationText")]
        public string RecommendationText { get; set; }

        [BsonElement("urgencyLevel")]
        public string UrgencyLevel { get; set; }

        [BsonElement("engineName")]
        public string EngineName { get; set; }

        [BsonElement("createdAt")]
        public DateTime CreatedAt { get; set; }
    }
}
