using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace chdScoring.FlightCoach.Client.Dtos
{
    public record RepetitionDto(
        [property: JsonPropertyName("start")] decimal Start,
        [property: JsonPropertyName("stop")] decimal Stop,
        [property: JsonPropertyName("best")] bool Best,
        [property: JsonPropertyName("selected")]
        bool Selected);
}
