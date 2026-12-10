namespace RouteGenerationEngine
{
    using System.Collections.Generic;
    using System.Text.Json.Serialization;

    namespace NorthRidingLogistics
    {
        public class Route
        {
            [JsonPropertyName("van_id")]
            public string VanId { get; set; } = "";

            [JsonPropertyName("parcel_ids")]
            public List<string> ParcelIds { get; set; } = new List<string>();
        }
    }

}
