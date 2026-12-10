namespace RouteGenerationEngine
{
    using System.Text.Json.Serialization;

    namespace NorthRidingLogistics
    {
        public class Van
        {
            [JsonPropertyName("id")]
            public string Id { get; set; } = "";

            [JsonPropertyName("max_weight_kg")]
            public double MaxWeightKg { get; set; }

            [JsonPropertyName("fixed_cost")]
            public double FixedCost { get; set; }

            [JsonPropertyName("cost_per_km")]
            public double CostPerKm { get; set; }
        }
    }

}
