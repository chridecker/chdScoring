using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace chdScoring.FlightCoach.Client.Dtos
{
    public record ProgressDto(
        [property: JsonPropertyName("total")] int? Total,
        [property: JsonPropertyName("done")] int? Done,
        [property: JsonPropertyName("stage_count")]
        int? StageCount,
        [property: JsonPropertyName("stage_index")]
        int? StageIndex,
        [property: JsonPropertyName("stage")] string Stage);
}
