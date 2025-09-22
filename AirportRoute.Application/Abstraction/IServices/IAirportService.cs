using AirportRoute.Domain.DTO;
using AirportRoute.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AirportRoute.Application.Abstraction.IServices
{
    public interface IAirportService
    {
        Task<List<DestinationDTO>> GetDestinations(string origin);
        Task<AirportsRoot> GetAirports();
    }
}
