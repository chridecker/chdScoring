using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace chdScoring.FlightCoach.Client.Dtos
{
    public record LoginDto(
        [property: JsonPropertyName("email")] string Email,
        [property: JsonPropertyName("password")] string Password);
}
