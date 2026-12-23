using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace chdScoring.FlightCoach.Client.Dtos
{
    public record ElementDto(
        [property: JsonPropertyName("name")] string Name,
        [property: JsonPropertyName("start")] decimal Start,
        [property: JsonPropertyName("stop")] decimal Stop
    );
}
