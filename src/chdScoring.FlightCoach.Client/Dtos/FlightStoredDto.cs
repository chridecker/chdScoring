using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace chdScoring.FlightCoach.Client.Dtos
{
    public record FlightStoredDto(
        [property: JsonPropertyName("flight_id")] string Id
    );
}
