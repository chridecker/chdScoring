using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Threading.Channels;
using chdScoring.CLI;
using chdScoring.FlightCoach.Client.Constants;
using chdScoring.FlightCoach.Client.Dtos;
using chdScoring.FlightCoach.Client.Extensions;
using chdScoring.FlightCoach.Client.Interfaces;
using Microsoft.Extensions.DependencyInjection;


CancellationTokenSource cts = new();

ServiceCollection services = new();

services.AddFlightCoachClient<TokenProvider>(_ => new Uri("https://flightcoach.org/api_dev/"));

ServiceProvider sp = services.BuildServiceProvider();

var fc = sp.CreateAsyncScope().ServiceProvider.GetService<IFlightCoachClient>();


if (await fc.HealthAsync(cts.Token))
{
    VersionDto version = await fc.VersionAsync(cts.Token);
    List<FlightCoachScheduleDto> schedules = await fc.GetSchedulesAsync(cancellationToken: cts.Token);
    if (schedules.Any(a => a.Name.Equals("p27", StringComparison.OrdinalIgnoreCase)))
    {
        FileInfo file = new("c:\\CHD\\2.bin");
        FlightCoachScheduleDto schedule = schedules.First(a => a.Name.Equals("p27", StringComparison.OrdinalIgnoreCase));
        JobDto job = await fc.StartJob(FlightSiteConstants.Fuegen, schedule, File.OpenRead(file.FullName), file.Name,
            cts.Token);
        HandleJob(job.Id, job.PollInterval, fc);
    }
}

Console.ReadLine();


static void HandleJob(string jobId, double pollInterval, IFlightCoachClient fc)
{
    Task.Run(async () =>
    {
        Console.WriteLine($"Handling job {jobId}" + Environment.NewLine);
        CancellationTokenSource ct = new();
        await Task.Delay(TimeSpan.FromSeconds(pollInterval));
        JobStatusDto? status = await fc.Job(jobId, ct.Token);
        if (status is null)
        {
            return;
        }

        while (status.PollInterval.HasValue)
        {
            await Task.Delay(TimeSpan.FromSeconds(status.PollInterval.Value));
            status = await fc.Job(jobId, ct.Token);
            Console.WriteLine($"{status}");
            foreach (ManoeuvreStatusDto s in status.Manoeuvres ?? [])
            {
                Console.WriteLine($"ManoeuvreStatus {s.Index}: {s.Name}, {s.Status}, {s.Stage}, {s.Error}");
            }

            Console.WriteLine(Environment.NewLine);
        }

        if (status.Phase.Equals(JobPhaseConstants.Complete, StringComparison.OrdinalIgnoreCase))
        {
            foreach (ManoeuvreStatusDto s in status.Manoeuvres ?? [])
            {
                Console.WriteLine($"ManoeuvreStatus {s.Index}: {s.Name}, {s.Status}, {s.Stage}, {s.Error}");
            }


            List<ManoeuvreResultDto> result = await fc.Manoeuvres(jobId, status, ct.Token);
            var total = result.Sum(s => s.K * s.Score.Total);

            var session = await fc.LoginAsync(new LoginDto("chdscoring@gmail.com", "Ch_3510riDE"), ct.Token);
            var user = await fc.UserAsync(ct.Token);


            var flightDto = new StoreFlightDto(result.Select(s => s.Package).ToArray(),"chdscoring@gmail.com","cs_1","CHD",jobId, "view_analysis", true);

            var r = await fc.SaveFlight(flightDto, ct.Token);

            await fc.Logout(ct.Token);

        }
        else if (status.Phase.Equals(JobPhaseConstants.Cancelled, StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine($"Job {jobId} was cancelled. {status.Error}");
        }
    });
}