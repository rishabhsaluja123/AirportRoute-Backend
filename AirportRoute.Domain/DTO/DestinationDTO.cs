
namespace AirportRoute.Domain.DTO
{
    public class DestinationDTO
    {
        public string Origin { get; set; } = "";
        public string DestinationCode { get; set; } = "";
        public string DestinationName { get; set; } = "";
        public string Currency { get; set; } = "";
        public bool RestrictedOnDeparture { get; set; }
        public bool RestrictedOnDestination { get; set; }
    }
}
