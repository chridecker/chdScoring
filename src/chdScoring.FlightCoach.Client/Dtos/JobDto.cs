using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace chdScoring.FlightCoach.Client.Dtos
{
    public record JobDto(
        [property: JsonPropertyName("job")] string Id,
        [property: JsonPropertyName("poll_after_seconds")]
        double PollInterval);
}
