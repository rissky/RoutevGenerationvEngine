namespace RouteGenerationEngine
{
    using System.Collections.Generic;
    using System.Text.Json.Serialization;

    namespace NorthRidingLogistics
    {
        public class SolutionOutput
        {
            [JsonPropertyName("team_name")]
            public string TeamName { get; set; } = "Team Name";

            [JsonPropertyName("language")]
            public string Language { get; set; } = "C#";

            [JsonPropertyName("routes")]
            public List<Route> Routes { get; set; } = new List<Route>();
        }
    }

}
