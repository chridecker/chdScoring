using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json.Serialization;

namespace chdScoring.FlightCoach.Client.Dtos
{
    public record ManoeuvreStatusDto(
        [property: JsonPropertyName("index")] int Index,
        [property: JsonPropertyName("name")] string Name,
        [property: JsonPropertyName("short_name")]
        string ShortName,
        [property: JsonPropertyName("start")] decimal? Start,
        [property: JsonPropertyName("stop")] decimal? Stop,
        [property: JsonPropertyName("status")] string Status,
        [property: JsonPropertyName("stage")] string? Stage,
        [property: JsonPropertyName("error")] string? Error
    );
}
