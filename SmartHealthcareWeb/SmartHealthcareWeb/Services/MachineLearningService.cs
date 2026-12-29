
using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace SmartHealthcareWeb.Services
{
    public class MachineLearningService
    {
        private static readonly HttpClient Client =
            new HttpClient
            {
                BaseAddress = new Uri("http://127.0.0.1:8000/"),
                Timeout = TimeSpan.FromSeconds(15)
            };

        public async Task<MLPredictionResponse> PredictAsync(
            int age,
            int gender,
            double bmi,
            double systolicBP,
            double diastolicBP)
        {
            var request = new
            {
                age = age,
                gender = gender,
                bmi = bmi,
                systolic_bp = systolicBP,
                diastolic_bp = diastolicBP
            };

            string json = JsonConvert.SerializeObject(request);

            using (var content = new StringContent(
                json,
                Encoding.UTF8,
                "application/json"))
            {
                using (HttpResponseMessage response =
                    await Client.PostAsync("predict", content))
                {
                    response.EnsureSuccessStatusCode();

                    string result = await response.Content
                        .ReadAsStringAsync();

                    return JsonConvert.DeserializeObject<
                        MLPredictionResponse>(result);
                }
            }
        }
    }

    public class MLPredictionResponse
    {
        [JsonProperty("model_name")]
        public string ModelName { get; set; }

        [JsonProperty("model_version")]
        public string ModelVersion { get; set; }

        [JsonProperty("predicted_class")]
        public int PredictedClass { get; set; }

        [JsonProperty("model_score")]
        public double ModelScore { get; set; }

        [JsonProperty("classification_target")]
        public string ClassificationTarget { get; set; }

        [JsonProperty("disclaimer")]
        public string Disclaimer { get; set; }
    }
}
