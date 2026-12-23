
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace chdScoring.FlightCoach.Client.Dtos
{
    public record VersionDto(
        [property: JsonPropertyName("api")] Version Api,
        [property: JsonPropertyName("analysis")]
        Version Analysis);
}
