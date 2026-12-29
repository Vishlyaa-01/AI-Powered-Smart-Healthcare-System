
using System;
using System.Collections.Generic;
using System.Linq;

namespace SmartHealthcareWeb.Services
{
    public class SymptomRecommendationResult
    {
        public string RecommendedSpecialization { get; set; }
        public string RecommendationText { get; set; }
        public string UrgencyLevel { get; set; }
    }

    public class SymptomRecommendationService
    {
        public SymptomRecommendationResult Evaluate(
            IEnumerable<string> selectedSymptoms)
        {
            if (selectedSymptoms == null)
                throw new ArgumentException(
                    "Please select at least one symptom.");

            var symptoms = new HashSet<string>(
                selectedSymptoms
                    .Where(s => !string.IsNullOrWhiteSpace(s))
                    .Select(s => s.Trim().ToLowerInvariant())
            );

            if (symptoms.Count == 0)
                throw new ArgumentException(
                    "Please select at least one symptom.");

            // Emergency warning signs take precedence.
            if (symptoms.Contains("chest pain") ||
                symptoms.Contains("severe breathing difficulty") ||
                symptoms.Contains("loss of consciousness"))
            {
                return new SymptomRecommendationResult
                {
                    RecommendedSpecialization =
                        "Emergency Medicine",
                    UrgencyLevel = "Emergency",
                    RecommendationText =
                        "These symptoms may require immediate " +
                        "medical attention. Seek emergency care " +
                        "now rather than waiting for an appointment."
                };
            }

            if (symptoms.Contains("skin rash") ||
                symptoms.Contains("itching"))
            {
                return new SymptomRecommendationResult
                {
                    RecommendedSpecialization = "Dermatology",
                    UrgencyLevel = "Routine",
                    RecommendationText =
                        "A dermatologist may help assess " +
                        "persistent skin-related symptoms."
                };
            }

            if (symptoms.Contains("joint pain") ||
                symptoms.Contains("back pain"))
            {
                return new SymptomRecommendationResult
                {
                    RecommendedSpecialization = "Orthopedics",
                    UrgencyLevel = "Routine",
                    RecommendationText =
                        "An orthopedic specialist may help " +
                        "evaluate joint or musculoskeletal symptoms."
                };
            }

            if (symptoms.Contains("ear pain") ||
                symptoms.Contains("sore throat"))
            {
                return new SymptomRecommendationResult
                {
                    RecommendedSpecialization = "ENT",
                    UrgencyLevel = "Routine",
                    RecommendationText =
                        "An ENT specialist may help evaluate " +
                        "ear, nose or throat-related symptoms."
                };
            }

            return new SymptomRecommendationResult
            {
                RecommendedSpecialization = "General Medicine",
                UrgencyLevel = "Routine",
                RecommendationText =
                    "Consider consulting a general physician " +
                    "for an initial evaluation of your symptoms."
            };
        }
    }
}
