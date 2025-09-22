using System.Text.Json.Serialization;

namespace AirportRoute.Domain.Entity
{
    public class AirportsRoot
    {
        [JsonPropertyName("airports")]
        public List<Airport> Airports { get; set; } = new();
    }
}
