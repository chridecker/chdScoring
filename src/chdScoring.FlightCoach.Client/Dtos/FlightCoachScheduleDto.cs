using System;
using System.Collections.Generic;
using System.Text;

namespace chdScoring.FlightCoach.Client.Dtos
{
    using System.Text.Json.Serialization;

    public sealed record FlightCoachScheduleDto(
        [property: JsonPropertyName("id")] string Id,
        [property: JsonPropertyName("name")] string Name,
        [property: JsonPropertyName("rules")] string Rules,
        [property: JsonPropertyName("organisation")]
        string Organisation,
        [property: JsonPropertyName("type")] string? Type,
        [property: JsonPropertyName("valid_from")]
        DateTimeOffset ValidFrom,
        [property: JsonPropertyName("valid_until")]
        DateTimeOffset? ValidUntil,
        [property: JsonPropertyName("sealed")] bool Sealed);
}
