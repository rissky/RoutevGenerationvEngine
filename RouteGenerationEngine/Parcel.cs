namespace RouteGenerationEngine
{
    using System.Text.Json.Serialization;

    namespace NorthRidingLogistics
    {
        public class Parcel
        {
            [JsonPropertyName("id")]
            public string Id { get; set; } = "";

            [JsonPropertyName("x")]
            public double X { get; set; }

            [JsonPropertyName("y")]
            public double Y { get; set; }

            [JsonPropertyName("weight_kg")]
            public double WeightKg { get; set; }

            [JsonPropertyName("service_time_min")]
            public double ServiceTimeMin { get; set; }
        }
    }

}
