using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace chdScoring.FlightCoach.Client.Dtos
{
    public record ManoeuvreResultDto(
        [property: JsonPropertyName("index")] int Index,
        [property: JsonPropertyName("k")] double K,
        [property: JsonPropertyName("name")] string Name,
        [property: JsonPropertyName("short_name")]
        string ShortName,
        [property: JsonPropertyName("package")]
        string Package,
        [property: JsonPropertyName("fa_version")]
        string FAVersion,
        [property: JsonPropertyName("score")] ScoreDto? Score,
        [property: JsonPropertyName("scores")] List<ScoreDto>? Scores,
        [property: JsonPropertyName("elements")]
        List<ElementDto>? Elements
    );
}
