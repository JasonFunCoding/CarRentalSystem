using Microsoft.AspNetCore.Mvc;
using CarRentalApi.DTOs;
using CarRentalApi.Services;
using CarRentalApi.Exceptions;

namespace CarRentalApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RentalsController : ControllerBase
    {
        private readonly IRentalService _service;
        private readonly ILogger<RentalsController> _logger;

        public RentalsController(IRentalService service, ILogger<RentalsController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpPost("pickup")]
        public async Task<IActionResult> RegisterPickup([FromBody] PickupRequestDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var bookingNumber =await _service.RegisterPickupAsync(dto);
                _logger.LogInformation("Pickup registered with booking number: {bookingNumber}", bookingNumber);
                return CreatedAtAction(null, new { bookingNumber });
            }
            catch (ArgumentException ex)
            {
                _logger.LogError(ex, "An exception occurred while registering pickup");
                return BadRequest(new { error = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError(ex, "An exception occurred while registering pickup");
                return Conflict(new { error = ex.Message });
            }
            catch (DatabaseException ex)
            {
                _logger.LogError(ex, "An exception occurred while registering pickup");
                return StatusCode(500, $"Internal Error occur when creating rental");
            }
        }

        [HttpPost("return")]
        public async Task<IActionResult> RegisterReturn([FromBody] ReturnRequestDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var price = await _service.RegisterReturnAsync(dto);
                _logger.LogInformation("Return registered with booking number: {bookingNumber} and price: {price}", dto.BookingNumber, price);
                return Ok(new { bookingNumber = dto.BookingNumber, price });
            }
            catch (ArgumentException ex)
            {
                _logger.LogError(ex, "An exception occurred while registering return");
                return BadRequest(new { error = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogError(ex, "An exception occurred while registering return");
                return NotFound(new { error = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogError(ex, "An exception occurred while registering return");
                return BadRequest(new { error = ex.Message });
            }
            catch (DatabaseException ex)
            {
                _logger.LogError(ex, "An exception occurred while registering return");
                return StatusCode(500, $"Internal Error occur when updating rental");
            }
        }
    }
}