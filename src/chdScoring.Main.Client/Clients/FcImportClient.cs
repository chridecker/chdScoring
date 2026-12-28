using chd.Api.Base.Client;
using chd.Api.Base.Contracts.Interfaces;
using chdScoring.Contracts.Dtos;
using chdScoring.Contracts.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using static chdScoring.Contracts.Constants.EndpointConstants;

namespace chdScoring.Main.Client.Clients
{
    public class FcImportClient(
        ILogger<BaseApiKeyApiService> logger,
        IHttpClientFactory httpClientFactory,
        IApiKeyProvider apiKeyProvider)
        : BaseApiKeyApiService(logger, httpClientFactory, apiKeyProvider), IFcImportService
    {
        public async Task<bool> ImportFlightCoachDataAsync(ImportFCFileDto dto, string fileName, Stream data,
            CancellationToken cancellationToken)
        {
            MultipartFormDataContent content = new();

            content.Add(JsonContent.Create(dto), "dto");

            StreamContent fileContent = new(data);
            fileContent.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
            content.Add(fileContent, "file", fileName);

            HttpRequestMessage request = new(HttpMethod.Post, Import.POST_BIN)
            {
                Content = content
            };

            HttpResponseMessage response = await GetResponse(request, cancellationToken);

            return response.IsSuccessStatusCode;
        }
    }
}
