
using System;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SmartHealthcareWeb.Models
{
    [BsonIgnoreExtraElements]
    public class MLAssessment
    {
        [BsonId]
        public ObjectId Id { get; set; }

        [BsonElement("assessmentCode")]
        public string AssessmentCode { get; set; }

        [BsonElement("age")]
        public int Age { get; set; }

        [BsonElement("gender")]
        public int Gender { get; set; }

        [BsonElement("bmi")]
        public double BMI { get; set; }

        [BsonElement("systolicBP")]
        public double SystolicBP { get; set; }

        [BsonElement("diastolicBP")]
        public double DiastolicBP { get; set; }

        [BsonElement("predictedClass")]
        public int PredictedClass { get; set; }

        [BsonElement("modelScore")]
        public double ModelScore { get; set; }

        [BsonElement("modelName")]
        public string ModelName { get; set; }

        [BsonElement("modelVersion")]
        public string ModelVersion { get; set; }

        [BsonElement("disclaimer")]
        public string Disclaimer { get; set; }

        [BsonElement("isDemo")]
        public bool IsDemo { get; set; }

        [BsonElement("createdAt")]
        public DateTime CreatedAt { get; set; }
    }
}
