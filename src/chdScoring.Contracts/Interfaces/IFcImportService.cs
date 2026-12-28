using chdScoring.Contracts.Dtos;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace chdScoring.Contracts.Interfaces
{
    public interface IFcImportService
    {
        Task<bool> ImportFlightCoachDataAsync(ImportFCFileDto dto, string fileName, Stream fileContent,
            CancellationToken cancellationToken);
    }
}