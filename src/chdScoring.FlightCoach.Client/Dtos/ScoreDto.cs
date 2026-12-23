using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace chdScoring.FlightCoach.Client.Dtos
{
    public record ScoreDto(
        [property: JsonPropertyName("difficulty")]
        double Difficulty,
        [property: JsonPropertyName("presentation")]
        double? Presentation,
        [property: JsonPropertyName("total")] double Total,
        [property: JsonPropertyName("truncate")]
        bool Truncate
    );
}
