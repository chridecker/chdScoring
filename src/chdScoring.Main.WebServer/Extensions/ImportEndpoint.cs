using System.Text.Json;
using chdScoring.Contracts.Dtos;
using chdScoring.Contracts.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using static chdScoring.Contracts.Constants.EndpointConstants;

namespace chdScoring.Main.WebServer.Extensions
{
    public static class ImportEndpoint
    {
        public static IEndpointRouteBuilder MapImport(this IEndpointRouteBuilder app, int maxMb = 500)
        {
            RouteGroupBuilder import = app.MapGroup(Import.ROUTE).WithTags(Import.ROUTE);
            import.MapPost(Import.POST_BIN,
                    async ([FromForm(Name = "dto")] string dtoJson,
                        IFormFile file, IOptions<JsonOptions> jsonOptions, IFcImportService svc,
                        CancellationToken ct) =>
                    {
                        ImportFCFileDto? dto =
                            JsonSerializer.Deserialize<ImportFCFileDto>(dtoJson,
                                jsonOptions.Value.JsonSerializerOptions);
                        await svc.ImportFlightCoachDataAsync(dto, file.FileName, file.OpenReadStream(), ct);
                    }).DisableAntiforgery()
                .WithMetadata(new RequestSizeLimitAttribute(maxMb * 1024 * 1024));
            return app;
        }
    }
}
