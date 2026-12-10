namespace RouteGenerationEngine
{
    using System.Text.Json.Serialization;

    namespace NorthRidingLogistics
    {
        // --- Data Models (Match the JSON schema) ---

        public class Depot
        {
            [JsonPropertyName("x")]
            public double X { get; set; }

            [JsonPropertyName("y")]
            public double Y { get; set; }

            [JsonPropertyName("speed_km_per_min")]
            public double SpeedKmPerMin { get; set; }

            [JsonPropertyName("max_shift_min")]
            public double MaxShiftMin { get; set; }

            [JsonPropertyName("overtime_penalty_per_min")]
            public double OvertimePenaltyPerMin { get; set; }
        }
    }

}
