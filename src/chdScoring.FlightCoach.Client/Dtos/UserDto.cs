using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace chdScoring.FlightCoach.Client.Dtos
{
    public record UserDto(
        
        [property: JsonPropertyName("id")] string Id,
        [property: JsonPropertyName("first_name")] string FirstName,
        [property: JsonPropertyName("last_name")] string LastName,
        [property: JsonPropertyName("country")] string Country,
        [property: JsonPropertyName("is_cd")] bool IsContestDirecotor);
}
