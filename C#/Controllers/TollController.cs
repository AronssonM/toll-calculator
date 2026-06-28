using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using TollFeeCalculator;

namespace TollFeeCalculator.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TollController : ControllerBase
    {
        private readonly TollCalculator _tollCalculator;
        private readonly IEventLogService _eventLogService;

        public TollController(TollCalculator tollCalculator, IEventLogService eventLogService)
        {
            _tollCalculator = tollCalculator;
            _eventLogService = eventLogService;
        }

        [HttpPost("calculate")]
        public IActionResult Calculate([FromBody] TollRequest request)
        {
            if (request == null || request.Vehicle == null || request.Dates == null || request.Dates.Length == 0)
            {
                _eventLogService.Write("Invalid calculate request received.", EventLogEntryType.Warning);
                return BadRequest("Request must include vehicle details and at least one date.");
            }

            int fee = _tollCalculator.GetTollFee(request.Vehicle, request.Dates);
            _eventLogService.Write($"Calculated toll fee {fee} for vehicle type {request.Vehicle.VehicleType}.", EventLogEntryType.Information);

            return Ok(new TollResponse
            {
                TotalFee = fee
            });
        }
    }

    public class TollRequest
    {
        public RequestVehicle Vehicle { get; set; }
        public DateTime[] Dates { get; set; }
    }

    public class RequestVehicle : Vehicle
    {
        public string VehicleType { get; set; }
        public string RegistrationNumber { get; set; }
        public bool IsTollFreeVehicle { get; set; }
    }

    public class TollResponse
    {
        public int TotalFee { get; set; }
    }
}
