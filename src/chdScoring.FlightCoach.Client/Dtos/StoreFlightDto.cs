using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace chdScoring.FlightCoach.Client.Dtos
{
    public record StoreFlightDto(
        [property: JsonPropertyName("packages")] string[] Packages,
        [property: JsonPropertyName("pilot")] string Pilot,
        [property: JsonPropertyName("partner_flight_id")] string PartnerFlightId,
        [property: JsonPropertyName("comment")] string Comment,
        [property: JsonPropertyName("job")] string Job,
        [property: JsonPropertyName("privacy")] string Privacy,
        [property: JsonPropertyName("include_original")] bool IncludeOriginal
    );
}
