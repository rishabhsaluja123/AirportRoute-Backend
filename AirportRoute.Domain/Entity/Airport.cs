using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AirportRoute.Domain.Entity
{
    public class Airport
    {
        public string Name { get; set; } = "";
        public string Code { get; set; } = "";
        public string Currency { get; set; } = "";
        public string CountryCode { get; set; } = "";
        public bool RestrictedOnDeparture { get; set; }
        public bool RestrictedOnDestination { get; set; }
        public List<Connection> Connections { get; set; } = new();
    }
}
