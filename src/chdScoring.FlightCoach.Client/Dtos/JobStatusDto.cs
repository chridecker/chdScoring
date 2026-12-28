using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace chdScoring.FlightCoach.Client.Dtos
{
    public record JobStatusDto(
        [property: JsonPropertyName("phase")] string? Phase,
        [property: JsonPropertyName("mode")] string Mode,
        [property: JsonPropertyName("error")] string? Error,
        [property: JsonPropertyName("progress")]
        ProgressDto? Progress,
        [property: JsonPropertyName("schedule")]
        FlightCoachScheduleDto? Schedule,
        [property: JsonPropertyName("poll_after_seconds")]
        double? PollInterval,
        [property: JsonPropertyName("split")] SplitDto? Split,
        [property: JsonPropertyName("manoeuvres")]
        List<ManoeuvreStatusDto>? Manoeuvres
    )
    {
        public override string ToString()
        {
            return
                $"Job status: {Phase}, Progress: {(Progress is null ? "" : $"{Progress?.Stage} {(Progress.Total.HasValue ? $"{Progress?.Done}/{Progress?.Total}" : "")}")}";
        }
    }
}
