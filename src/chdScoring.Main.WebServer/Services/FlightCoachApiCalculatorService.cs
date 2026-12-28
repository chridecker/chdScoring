using chdScoring.Contracts.Dtos;
using chdScoring.Contracts.Interfaces;
using chdScoring.FlightCoach.Client.Constants;
using chdScoring.FlightCoach.Client.Dtos;
using chdScoring.FlightCoach.Client.Interfaces;
using System.Collections.Concurrent;
using System.Runtime.Intrinsics.Arm;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Channels;
using chd.UI.Base.Contracts.Interfaces.Data;
using chdScoring.Contracts.Settings;
using chdScoring.DataAccess.Contracts.Domain;
using chdScoring.DataAccess.Contracts.Repositories.Base;
using Microsoft.Extensions.Options;

namespace chdScoring.Main.WebServer.Services
{
    public class FlightCoachApiCalculatorService(
        ILogger<FlightCoachApiCalculatorService> logger,
        IOptionsMonitor<AppSettings> appSettings,
        IServiceProvider serviceProvider,
        IPrintService printService,
        ChannelReader<ImportBinFileDto> channelReader) : BackgroundService, IFlightCoachApiCalculatorService
    {
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                while (await channelReader.WaitToReadAsync(stoppingToken))
                {
                    if (channelReader.TryPeek(out ImportBinFileDto? import))
                    {
                        await using AsyncServiceScope scope = serviceProvider.CreateAsyncScope();
                        IFlightCoachClient? svc = scope.ServiceProvider.GetService<IFlightCoachClient>();
                        IBaseEntityRepository<Job>? jobRepo =
                            scope.ServiceProvider.GetService<IBaseEntityRepository<Job>>();
                        if (await svc.HealthAsync(stoppingToken))
                        {
                            try
                            {
                                await CreateFcApiJobAsync(jobRepo, svc, import, stoppingToken);
                                channelReader.TryRead(out _);
                            }
                            catch (Exception ex)
                            {
                                logger.LogError(ex.Message);
                            }
                        }
                        else
                        {
                            logger?.LogError("FlightCoachClient health check failed.");
                        }
                    }
                }

                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }


        private async Task CreateFcApiJobAsync(IBaseEntityRepository<Job> jobRepo, IFlightCoachClient svc,
            ImportBinFileDto dto,
            CancellationToken cancellationToken)
        {
            VersionDto version = await svc.VersionAsync(cancellationToken);
            List<FlightCoachScheduleDto> schedules =
                await svc.GetSchedulesAsync(dto.Organisation, dto.Rules, cancellationToken);
            if (schedules.Any(a => a.Name.Equals(dto.Program, StringComparison.OrdinalIgnoreCase)))
            {
                FlightCoachScheduleDto schedule =
                    schedules.First(a => a.Name.Equals(dto.Program, StringComparison.OrdinalIgnoreCase));
                JobDto job = await svc.StartJob(FlightSiteConstants.Fuegen, schedule, new MemoryStream(dto.Data),
                    dto.FileName,
                    cancellationToken);
                Job entity = new()
                {
                    JobId = job.Id,
                    PilotId = dto.PilotId,
                    RoundId = dto.RoundId,
                    Created = DateTime.Now,
                    Data = JsonSerializer.Serialize(job),
                    Version = JsonSerializer.Serialize(version)
                };

                await jobRepo.SaveAsync(entity, cancellationToken);

                await Task.Delay(TimeSpan.FromSeconds(job.PollInterval));
                JobStatusDto? status = await svc.Job(job.Id, cancellationToken);
                if (status is null)
                {
                    return;
                }

                entity.Data = JsonSerializer.Serialize(status);
                await jobRepo.SaveAsync(entity, cancellationToken);
                while (status.PollInterval.HasValue)
                {
                    await Task.Delay(TimeSpan.FromSeconds(status.PollInterval.Value));
                    status = await svc.Job(job.Id, cancellationToken);
                    entity.Data = JsonSerializer.Serialize(status);
                    await jobRepo.SaveAsync(entity, cancellationToken);
                }


                if (status.Phase.Equals(JobPhaseConstants.Complete, StringComparison.OrdinalIgnoreCase))
                {
                    entity.Finished = DateTime.Now;
                    await jobRepo.SaveAsync(entity, cancellationToken);

                    List<ManoeuvreResultDto> result = await svc.Manoeuvres(job.Id, status, cancellationToken);
                    ImportRoundScoreDto saveDto = CreateDtoFromFile(dto, result);
                    await ExecuteImport(saveDto, cancellationToken);
                    string fcId = await UploadFlight(svc, result, job.Id, dto, cancellationToken);
                    if (!string.IsNullOrWhiteSpace(fcId))
                    {
                        entity.FcId = fcId;
                        await jobRepo.SaveAsync(entity, cancellationToken);
                    }
                }
                else if (status.Phase.Equals(JobPhaseConstants.Cancelled, StringComparison.OrdinalIgnoreCase))
                {
                    entity.Cancelled = DateTime.Now;
                    await jobRepo.SaveAsync(entity, cancellationToken);
                }
            }
        }


        private ImportRoundScoreDto CreateDtoFromFile(ImportBinFileDto import,
            List<ManoeuvreResultDto> manoeuvreResultDtos)
        {
            ImportRoundScoreDto dto = new()
            {
                Judge = 1,
                Round = import.RoundId,
                Pilot = import.PilotId
            };
            foreach (ManoeuvreResultDto score in manoeuvreResultDtos.OrderBy(o => o.Index))
            {
                dto.Scores.Add(new ScoreImportDto
                {
                    Figure = score.Index,
                    Value = (decimal?)score.Score?.Total ?? 0m
                });
            }

            return dto;
        }

        private async Task<string> UploadFlight(IFlightCoachClient svc, List<ManoeuvreResultDto> result, string jobId,
            ImportBinFileDto dto, CancellationToken cancellationToken)
        {
            try
            {
                await using AsyncServiceScope scope = serviceProvider.CreateAsyncScope();
                IBaseEntityRepository<Teilnehmer>? pilotRepo =
                    scope.ServiceProvider.GetService<IBaseEntityRepository<Teilnehmer>>();
                IBaseEntityRepository<Stammdaten>? stammdatenRepo =
                    scope.ServiceProvider.GetService<IBaseEntityRepository<Stammdaten>>();
                Teilnehmer pilot = await pilotRepo.FirstOrDefaultAsync(x => x.Id == dto.PilotId, cancellationToken);
                if (string.IsNullOrWhiteSpace(pilot.Email))
                {
                    return string.Empty;
                }

                Stammdaten stammdaten = await stammdatenRepo.FirstOrDefaultAsync(_ => true, cancellationToken);

                StoreFlightDto flightDto = new(result.Select(s => s.Package).ToArray(), pilot.Email,
                    $"cs_{dto.PilotId}_{dto.RoundId}",
                    $"uploaded by chdScoring - {stammdaten.Turnier}", jobId, "view_analysis", true);

                SessionDto session =
                    await svc.LoginAsync(new LoginDto("chdscoring@gmail.com", "Ch_3510riDE"), cancellationToken);


                FlightStoredDto upload = await svc.SaveFlight(flightDto, cancellationToken);

                await svc.Logout(cancellationToken);
                return upload.Id;
            }
            catch (Exception ex)
            {
                logger.LogError(ex.Message);
                return string.Empty;
            }
        }

        private async Task ExecuteImport(ImportRoundScoreDto importDto, CancellationToken cancellationToken)
        {
            try
            {
                using AsyncServiceScope scope = serviceProvider.CreateAsyncScope();
                IDataImportService? dataImportService = scope.ServiceProvider.GetService<IDataImportService>();
                await dataImportService.ImportAsync(importDto, cancellationToken);

                string url = //appSettings.CurrentValue.RoundScorePrintUrl;
                    $"http://localhost/print_durchgang.php?teilnehmer={importDto.Pilot}&round={importDto.Round}";
                await printService.PrintToPdfAsync(new CreatePdfDto
                {
                    Url = url,
                    Name = $"R_{importDto.Round}_P_{importDto.Pilot}.pdf",
                    Landscape = true
                }, cancellationToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex.Message);
            }
        }
    }
}
