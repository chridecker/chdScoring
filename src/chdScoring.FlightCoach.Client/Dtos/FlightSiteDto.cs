using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace chdScoring.FlightCoach.Client.Dtos
{
    public record FlightSiteDto(
        [property: JsonPropertyName("lat")] decimal Latitude,
        [property: JsonPropertyName("lng")] decimal Longitude,
        [property: JsonPropertyName("alt")] decimal Altitude,
        [property: JsonPropertyName("heading")]
        decimal Heading);
}
