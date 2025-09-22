using AirportRoute.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AirportRoute.Application.Abstraction.IServices
{
    public interface IAirportApiClient
    {
        Task<AirportsRoot> GetOriginsWithConnectionsAsync(CancellationToken ct = default);
    }
}
