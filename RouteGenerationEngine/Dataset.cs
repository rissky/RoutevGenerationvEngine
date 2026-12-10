namespace RouteGenerationEngine
{
    using System.Collections.Generic;
    using System.Text.Json.Serialization;

    namespace NorthRidingLogistics
    {
        public class Dataset
        {
            [JsonPropertyName("depot")]
            public Depot Depot { get; set; } = new Depot();

            [JsonPropertyName("vans")]
            public List<Van> Vans { get; set; } = new List<Van>();

            [JsonPropertyName("parcels")]
            public List<Parcel> Parcels { get; set; } = new List<Parcel>();
        }
    }

}
