using Microsoft.AspNetCore.Mvc;
using AirportRoute.Domain.DTO;
using AirportRoute.Application.Abstraction.IServices;
namespace AirportRoute.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AirportController : ControllerBase
    {
        private readonly ILogger<AirportController> _logger;
        private readonly IAirportService _airportService;

        public AirportController(ILogger<AirportController> logger, IAirportService airportService)
        {
            _logger = logger;
            _airportService = airportService;
        }
        /// <summary>
        /// This Method will get all the airport Code
        /// </summary>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        [HttpGet("GetAirports")]
        public async Task<IActionResult> GetAirports()
        {
            try
            {
                var result = await _airportService.GetAirports();

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.InnerException?.Message);
                throw new Exception(ex.Message, ex);
            }
        }
        /// <summary>
        /// This Method will Get destination according to origin selected
        /// </summary>
        /// <param name="origin"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        [HttpGet("GetDestinations")]
        public async Task<IActionResult> GetDestinations([FromQuery] string origin)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(origin) || origin.Length is < 3 or > 4)
                    return BadRequest("Provide a valid airport code (3–4 chars).");

                var result = await _airportService.GetDestinations(origin.ToUpperInvariant());

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.InnerException?.Message);
                throw new Exception(ex.Message, ex);
            }
        }
    }
}
