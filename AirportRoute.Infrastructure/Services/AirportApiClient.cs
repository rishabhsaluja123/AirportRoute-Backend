using AirportRoute.Application.Abstraction.IServices;
using AirportRoute.Domain.Entity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net.Http.Json;

namespace AirportRoute.Infrastructure.Services
{
    public class AirportApiClient : IAirportApiClient
    {
        private readonly HttpClient _http;
        private readonly IConfiguration _opts;
        private readonly ILogger<AirportApiClient> _logger;

        public AirportApiClient(HttpClient http, IConfiguration configuration , ILogger<AirportApiClient> logger)
        {
            _http = http;
            _opts = configuration;
            _logger = logger;
        }

        public async Task<AirportsRoot> GetOriginsWithConnectionsAsync(CancellationToken ct = default)
        {
            try
            {
                AirportsRoot airportsRoot = new();
                using var req = new HttpRequestMessage(HttpMethod.Get, _opts["AirportApi:BaseUrl"]);
                req.Headers.TryAddWithoutValidation(
                 "Tenant-Identifier",
                 _opts["AirportApi:TenantIdentifier"]
             );

                _logger.LogInformation("External API has  been called");

                using var resp = await _http.SendAsync(req, ct);
                resp.EnsureSuccessStatusCode();
                _logger.LogInformation("API has return data successfully");
                airportsRoot = await resp.Content.ReadFromJsonAsync<AirportsRoot>();
                return airportsRoot;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.InnerException?.Message);
                throw new Exception(ex.Message, ex);
            }
        }

    }
}
