using AirportRoute.Domain.Entity;

namespace AirportRoute.Application.Abstraction.IServices
{
    public interface IAirportCacheService
    {
        Task<AirportsRoot> GetAllAirportsAsync(CancellationToken ct = default);
    }
}
