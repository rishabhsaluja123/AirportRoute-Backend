using AirportRoute.Application.Abstraction.IServices;
using AirportRoute.Domain.DTO;
using AirportRoute.Domain.Entity;
using Microsoft.Extensions.Logging;
using System.Threading;

namespace AirportRoute.Infrastructure.Services
{
    public class AirportService : IAirportService
    {
        private readonly IAirportCacheService _cache;
        private readonly ILogger<AirportService> _logger;

        public AirportService(IAirportCacheService cache, ILogger<AirportService> logger)
        {
            _cache = cache;
            _logger = logger;
        }
        public async Task<List<DestinationDTO>> GetDestinations(string origin)
        {
            try
            {
                AirportsRoot airportsRoot = await _cache.GetAllAirportsAsync();
                if (airportsRoot != null && airportsRoot.Airports.Count > 0)
                {
                    Airport? airport = airportsRoot.Airports.Where(X => X.Code == origin && X.RestrictedOnDestination == false).FirstOrDefault();
                    if (airport != null)
                    {
                        List<DestinationDTO> connections = airport.Connections.Select(X => new DestinationDTO
                        {
                            Origin = origin,
                            DestinationCode = X.CountryCode,
                            DestinationName = X.Name,
                            Currency = X.Currency,
                            RestrictedOnDeparture = X.RestrictedOnDeparture,
                            RestrictedOnDestination = X.RestrictedOnDestination,
                        }).ToList();
                        return connections;
                    }
                    else
                    {
                        _logger.LogInformation($"No connecting Airport found with {origin}", origin);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.InnerException?.Message);
            }
            return new List<DestinationDTO>();
        }
        
        public async Task<AirportsRoot> GetAirports()
        {
            try
            {
                AirportsRoot airportsRoot = await _cache.GetAllAirportsAsync();
                return airportsRoot;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.InnerException?.Message);
            }
            return new AirportsRoot();
        }


    }
}
