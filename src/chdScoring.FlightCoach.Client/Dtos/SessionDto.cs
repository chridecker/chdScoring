using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace chdScoring.FlightCoach.Client.Dtos
{
    public record SessionDto(
        [property: JsonPropertyName("session")] string Id,
        [property: JsonPropertyName("user")] UserDto User
    );
}
