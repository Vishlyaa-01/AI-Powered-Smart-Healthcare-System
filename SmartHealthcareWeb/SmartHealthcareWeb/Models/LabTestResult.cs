
using MongoDB.Bson.Serialization.Attributes;

namespace SmartHealthcareWeb.Models
{
    [BsonIgnoreExtraElements]
    public class LabTestResult
    {
        [BsonElement("parameterName")]
        public string ParameterName { get; set; }

        [BsonElement("resultValue")]
        public string ResultValue { get; set; }

        [BsonElement("unit")]
        public string Unit { get; set; }

        [BsonElement("normalRange")]
        public string NormalRange { get; set; }

        [BsonElement("resultStatus")]
        public string ResultStatus { get; set; }
    }
}
