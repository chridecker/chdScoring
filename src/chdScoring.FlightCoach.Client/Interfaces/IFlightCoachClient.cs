using chdScoring.FlightCoach.Client.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace chdScoring.FlightCoach.Client.Interfaces
{
    public interface IFlightCoachClient
    {
        Task<bool> HealthAsync(CancellationToken cancellationToken = default);
        Task<VersionDto> VersionAsync(CancellationToken cancellationToken = default);

        Task<List<FlightCoachScheduleDto>> GetSchedulesAsync(string organisation = "f3a", string rules = "f3a",
            CancellationToken cancellationToken = default);

        Task<JobDto> StartJob(FlightSiteDto flightSite, FlightCoachScheduleDto schedule, Stream file, string fileName,
            CancellationToken cancellationToken = default);

        Task<JobStatusDto> Job(string jobId, CancellationToken cancellationToken = default);
        Task<ManoeuvreResultDto> Manoeuvre(string jobId, int index, CancellationToken cancellationToken = default);

        Task CancelJob(string jobId, CancellationToken cancellationToken = default);

        Task<List<ManoeuvreResultDto>> Manoeuvres(string jobId, JobStatusDto status,
            CancellationToken cancellationToken);
        Task<FlightStoredDto> SaveFlight(StoreFlightDto flight, CancellationToken cancellationToken = default);
        Task<SessionDto> LoginAsync(LoginDto login, CancellationToken cancellationToken = default);
        Task Logout(CancellationToken cancellationToken = default);
        Task<UserDto> UserAsync(CancellationToken cancellationToken = default);
    }
}