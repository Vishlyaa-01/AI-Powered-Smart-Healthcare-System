
using MongoDB.Bson.Serialization.Attributes;

namespace SmartHealthcareWeb.Models
{
    public class PrescriptionMedicine
    {
        [BsonElement("medicineName")]
        public string MedicineName { get; set; }

        [BsonElement("dosage")]
        public string Dosage { get; set; }

        [BsonElement("frequency")]
        public string Frequency { get; set; }

        [BsonElement("duration")]
        public string Duration { get; set; }

        [BsonElement("quantity")]
        public int Quantity { get; set; }

        [BsonElement("route")]
        public string Route { get; set; }

        [BsonElement("instructions")]
        public string Instructions { get; set; }

        [BsonElement("beforeAfterFood")]
        public string BeforeAfterFood { get; set; }
    }
}
