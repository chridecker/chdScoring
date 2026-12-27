using chdScoring.BusinessLogic.Services;
using chdScoring.Contracts.Constants;
using chdScoring.Contracts.Dtos;
using chdScoring.Contracts.Interfaces;
using chdScoring.DataAccess.Contracts.Domain;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Org.BouncyCastle.Asn1.X509;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Threading.Channels;
using chdScoring.Contracts.Settings;
using Microsoft.Extensions.Options;
using static chdScoring.Contracts.Constants.EndpointConstants;

namespace chdScoring.Main.WebServer.Services
{
    public class ImportExecuteService(
        ILogger<ImportExecuteService> logger,
        ChannelWriter<ImportBinFileDto> channelWriter,
        IDatabaseConfiguration databaseConfiguration,
        IServiceProvider serviceProvider,
        IOptionsMonitor<AppSettings> appSettings)
        : BackgroundService
    {
        private string _importFolder;

        public override Task StartAsync(CancellationToken cancellationToken)
        {
            EnsureFoldersExist();
            return base.StartAsync(cancellationToken);
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await HandleImportFolder(stoppingToken);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex.Message);
                }
                await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
            }
        }


        private async Task HandleImportFolder(CancellationToken cancellationToken)
        {
            await using AsyncServiceScope scope = serviceProvider.CreateAsyncScope();
            IPilotService? pilotService = scope.ServiceProvider.GetService<IPilotService>();
            string binFolder = Path.Combine(_importFolder, FolderConstants.Bin);
            List<string> files = Directory.GetFiles(binFolder, "*.bin")
                .ToList();
            foreach (FileInfo file in files.Select(s => new FileInfo(s)))
            {
                (int pilot, int round) = GetPilotAndRoundFromFileName(file);
                RoundDataDto data = await pilotService.GetRoundData(pilot, round, cancellationToken);
                string program = data.Round.Program_Name;
                string organisation = data.Round.Program_Organisation;
                string rules = data.Round.Program_Rules;
                FileStream fs = File.Open(file.FullName, FileMode.Open, FileAccess.Read, FileShare.Read);
                MemoryStream ms = new();
                await fs.CopyToAsync(ms, cancellationToken);
                ImportBinFileDto dto = new()
                {
                    FileName = file.Name,
                    PilotId = pilot,
                    RoundId = round,
                    Program = program,
                    Organisation = organisation,
                    Rules = rules,
                    Data = ms.ToArray()
                };
                await fs.DisposeAsync();
                await channelWriter.WriteAsync(dto, cancellationToken);
                file.MoveTo(Path.Combine(_importFolder, FolderConstants.Bin, databaseConfiguration.CurrentConnection,
                    file.Name));
            }
        }

        private (int pilot, int round) GetPilotAndRoundFromFileName(FileInfo file)
        {
            int pilot = 0;
            int round = 0;

            string fileName = file.Name.Replace(file.Extension, "");
            if (fileName.Split("_").Length == 2)
            {
                round = int.TryParse(fileName.Split("_")[0], out int r) ? r : 0;
                pilot = int.TryParse(fileName.Split("_")[1], out int p) ? p : 0;
            }

            return (pilot, round);
        }

        private void EnsureFoldersExist()
        {
            _importFolder = Path.Combine(appSettings.CurrentValue.ImportDirectory);
            string binFolder = Path.Combine(_importFolder, FolderConstants.Bin);

            EnsureFoldersCreated(_importFolder);
            EnsureFoldersCreated(binFolder);

            foreach (DBConnectionSetting db in databaseConfiguration.GetConnections())
            {
                string imported = Path.Combine(binFolder, db.Name);
                EnsureFoldersCreated(imported);
            }
        }

        private void EnsureFoldersCreated(string folder)
        {
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }
        }
    }
}
