using chdScoring.Contracts.Constants;
using chdScoring.Contracts.Dtos;
using chdScoring.Contracts.Interfaces;
using chdScoring.Contracts.Settings;
using Microsoft.Extensions.Options;
using System.Threading.Channels;

namespace chdScoring.Main.WebServer.Services
{
    public class FcImportService(
        IOptionsMonitor<AppSettings> appSettings,
        IDatabaseConfiguration databaseConfiguration,
        ChannelWriter<ImportBinFileDto> channelWriter)
        : IFcImportService
    {
        public async Task<bool> ImportFlightCoachDataAsync(ImportFCFileDto importDto, string fileName,
            Stream fileContent,
            CancellationToken cancellationToken)
        {
            using MemoryStream ms = new();
            await fileContent.CopyToAsync(ms, cancellationToken);

            string importFolder = Path.Combine(appSettings.CurrentValue.ImportDirectory);
            string filePath = Path.Combine(importFolder, FolderConstants.Bin, databaseConfiguration.CurrentConnection,
                $"{importDto.RoundId}_{importDto.PilotId}.bin");
            await using FileStream fs =
                new(filePath,
                    FileMode.Create, FileAccess.Write);
            await ms.CopyToAsync(fs, cancellationToken);

            ms.Position = 0;

            ImportBinFileDto dto = new()
            {
                FileName = fileName,
                PilotId = importDto.PilotId,
                RoundId = importDto.RoundId,
                Program = importDto.Schedule,
                Organisation = importDto.Organisation,
                Rules = importDto.Rules,
                Data = ms.ToArray()
            };
            await channelWriter.WriteAsync(dto, cancellationToken);

            return true;
        }
    }
}
