using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace chdScoring.FlightCoach.Client.Dtos
{
    public record SplitDto(
        [property: JsonPropertyName("direction")]
        string? Direction,
        [property: JsonPropertyName("takeoff_end")]
        decimal? TakeoffEnd,
        [property: JsonPropertyName("landing_start")]
        decimal? LandingStart,
        [property: JsonPropertyName("manoeuvres")]
        List<ManoeuvreStatusDto>? Manoeuvres,
        [property: JsonPropertyName("repetitions")]
        List<RepetitionDto>? Repetitions
    );
}
