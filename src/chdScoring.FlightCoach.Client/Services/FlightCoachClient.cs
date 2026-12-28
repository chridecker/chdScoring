using chd.Api.Base.Client;
using chd.Api.Base.Contracts.Interfaces;
using chdScoring.FlightCoach.Client.Constants;
using chdScoring.FlightCoach.Client.Dtos;
using chdScoring.FlightCoach.Client.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Reflection.Metadata;
using System.Text;
using System.Text.Json;
using static System.Net.Mime.MediaTypeNames;

namespace chdScoring.FlightCoach.Client.Services
{
    public class FlightCoachClient(
        ILogger<FlightCoachClient> logger,
        IHttpClientFactory httpClientFactory,
        [FromKeyedServices(FlightCoachConstants.FCApiKeyHeaderName)] IFlightCoachTokenProvider tokenProvider)
        : BaseJwtTokenApiService(logger, httpClientFactory, tokenProvider), IFlightCoachClient
    {
        public async Task<bool> HealthAsync(CancellationToken cancellationToken = default)
        {
            HealthDto result = await Get<HealthDto>("health", cancellationToken);
            return result.Status.Equals("ok", StringComparison.OrdinalIgnoreCase);
        }

        public Task<VersionDto> VersionAsync(CancellationToken cancellationToken = default)
        {
            return Get<VersionDto>("v1/version", cancellationToken);
        }

        public Task<List<FlightCoachScheduleDto>> GetSchedulesAsync(string organisation = "f3a", string rules = "f3a",
            CancellationToken cancellationToken = default)
        {
            return Get<List<FlightCoachScheduleDto>>($"v1/schedules?organisation={organisation}&rules={rules}",
                cancellationToken);
        }

        public async Task<SessionDto> LoginAsync(LoginDto login, CancellationToken cancellationToken = default)
        {
            JsonContent content = JsonContent.Create(login);
            HttpRequestMessage request = new(HttpMethod.Post, "v1/session")
            {
                Content = content
            };

            HttpResponseMessage response = await GetResponse(request, cancellationToken);
            var session = await response.Content.ReadFromJsonAsync<SessionDto>(cancellationToken);
            if (session is not null && response.StatusCode == System.Net.HttpStatusCode.Created)
            {
                tokenProvider.SetUserSessionToken(session.Id);
            }
            return session;
        }

        public async Task Logout(CancellationToken cancellationToken = default)
        {
            HttpRequestMessage request = new(HttpMethod.Delete, "v1/session")
            {
            };
            if (tokenProvider.UserSessionToken is not null)
            {
                request.Headers.Add("X-User-Session", tokenProvider.UserSessionToken);
            }

            await GetResponse(request, cancellationToken);
            tokenProvider.SetUserSessionToken(null);
        }

        public async Task<UserDto> UserAsync(CancellationToken cancellationToken = default)
        {
            HttpRequestMessage request = new(HttpMethod.Get, "v1/user")
            {
            };

            if (!string.IsNullOrWhiteSpace(tokenProvider.UserSessionToken))
            {
                request.Headers.Add("X-User-Session", tokenProvider.UserSessionToken);
            }
            else if (!string.IsNullOrWhiteSpace(tokenProvider.UserToken))
            {
                request.Headers.Add("X-User-Token", tokenProvider.UserToken);
            }

            HttpResponseMessage response = await GetResponse(request, cancellationToken);
            return await response.Content.ReadFromJsonAsync<UserDto>(cancellationToken);
        }


        public async Task<FlightStoredDto> SaveFlight(StoreFlightDto flight, CancellationToken cancellationToken = default)
        {
            JsonContent content = JsonContent.Create(flight);
            HttpRequestMessage request = new(HttpMethod.Post, "v1/flights")
            {
                Content = content
            };
            if (!string.IsNullOrWhiteSpace(tokenProvider.UserSessionToken))
            {
                request.Headers.Add("X-User-Session", tokenProvider.UserSessionToken);
            }
            else if (!string.IsNullOrWhiteSpace(tokenProvider.UserToken))
            {
                request.Headers.Add("X-User-Token", tokenProvider.UserToken);
            }

            HttpResponseMessage response = await GetResponse(request, cancellationToken);
            return await response.Content.ReadFromJsonAsync<FlightStoredDto>(cancellationToken);
        }

        public async Task<JobDto> StartJob(FlightSiteDto flightSite, FlightCoachScheduleDto schedule, Stream file, string fileName,
            CancellationToken cancellationToken = default)
        {
            MultipartFormDataContent content = new();

            content.Add(new StringContent("bin"), "format");
            content.Add(new StringContent(schedule.Id), "schedule_id");
            string origin = JsonSerializer.Serialize(flightSite);
            content.Add(new StringContent(origin), "origin");

            StreamContent fileContent = new(file);
            fileContent.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
            content.Add(fileContent, "file", fileName);

            HttpRequestMessage request = new(HttpMethod.Post, "v1/jobs")
            {
                Content = content
            };

            HttpResponseMessage response = await GetResponse(request, cancellationToken);

            return await response.Content.ReadFromJsonAsync<JobDto>(cancellationToken);
        }

        public async Task<JobStatusDto> Job(string jobId, CancellationToken cancellationToken = default)
        {
            HttpRequestMessage request = new(HttpMethod.Get, $"v1/jobs/{jobId}");
            HttpResponseMessage response = await GetResponse(request, cancellationToken);
            return await response.Content.ReadFromJsonAsync<JobStatusDto>(cancellationToken);
        }

        public async Task<ManoeuvreResultDto> Manoeuvre(string jobId, int index,
            CancellationToken cancellationToken = default)
        {
            HttpRequestMessage request = new(HttpMethod.Get, $"v1/jobs/{jobId}/manoeuvres/{index}");
            HttpResponseMessage response = await GetResponse(request, cancellationToken);

            //string text = await response.Content.ReadAsStringAsync(cancellationToken);
            //return JsonSerializer.Deserialize<ManoeuvreResultDto>(text);

            return await response.Content.ReadFromJsonAsync<ManoeuvreResultDto>(cancellationToken);
        }

        public async Task<List<ManoeuvreResultDto>> Manoeuvres(string jobId, JobStatusDto status,
            CancellationToken cancellationToken)
        {
            List<ManoeuvreResultDto> results = new();
            foreach (ManoeuvreStatusDto manoeuvre in status.Manoeuvres)
            {
                ManoeuvreResultDto? result = await Manoeuvre(jobId, manoeuvre.Index, cancellationToken);
                if (result != null)
                {
                    results.Add(result);
                }
            }

            return results;
        }

        public async Task CancelJob(string jobId, CancellationToken cancellationToken = default)
        {
            HttpRequestMessage request = new(HttpMethod.Delete, $"v1/jobs/{jobId}");
            HttpResponseMessage response = await GetResponse(request, cancellationToken);
            response.EnsureSuccessStatusCode();
        }
    }
}
