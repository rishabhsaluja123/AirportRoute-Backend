using AirportRoute.Application.Abstraction.IServices;
using AirportRoute.Domain.Entity;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace AirportRoute.Infrastructure.Services
{
    public class AirportCacheService : IAirportCacheService
    {
        private readonly IMemoryCache _cache;
        private readonly IAirportApiClient _api;
        private readonly ILogger<AirportCacheService> _logger;


        public AirportCacheService(IMemoryCache cache, IAirportApiClient api, ILogger<AirportCacheService> logger)
        {
            _cache = cache;
            _api = api;
            _logger = logger;
        }

        public async Task<AirportsRoot> GetAllAirportsAsync(CancellationToken ct = default)
        {
            var cacheKey = "allAirports";
            _logger.LogInformation("fetching data for key: {CacheKey} from cache.", cacheKey);
            if (_cache.TryGetValue(cacheKey, out AirportsRoot cached))
                return cached;
            try
            {
                _logger.LogInformation("cache miss. fetching data for key: {CacheKey} from database.", cacheKey);
                // Fetch from external API
                var data = await _api.GetOriginsWithConnectionsAsync(ct);

                _cache.Set(cacheKey, data, new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(360)
                });

                return data;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex);
            }
        }
    }
}
