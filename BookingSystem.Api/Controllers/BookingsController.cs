using BookingSystem.Application.DTOs;
using BookingSystem.Application.Services;
using BookingSystem.Domain.Results;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace BookingSystem.Api.Controllers
{
    // Controller for booking endpoints
    [ApiController]
    [Route("api/[controller]")]
    public class BookingsController : ControllerBase
    {
        private readonly BookingService _bookingService;

        public BookingsController(BookingService bookingService)
        {
            _bookingService = bookingService;
        }

        /// <summary>
        /// Create a booking for a slot
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] BookingRequestDto dto, CancellationToken cancellationToken)
        {
            var result = await _bookingService.CreateBookingAsync(dto, cancellationToken);
            if (!result.IsSuccess)
            {
                // If conflict message from service
                if (result.Error == "This slot has already been booked.") return Conflict(new { message = result.Error });
                if (result.Error == "SlotNotFound") return NotFound(new { message = "Slot not found." });
                return BadRequest(new { message = result.Error });
            }

            return CreatedAtAction(nameof(GetById), new { id = result.Value.Id }, result.Value);
        }

        /// <summary>
        /// Get booking by id (not required by original spec but helpful)
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            // For brevity, this sample returns NotFound (service method can be added)
            return NotFound();
        }

        /// <summary>
        /// Cancel a booking
        /// </summary>
        [HttpDelete("{bookingId}")]
        public async Task<IActionResult> Cancel(Guid bookingId, CancellationToken cancellationToken)
        {
            var result = await _bookingService.CancelBookingAsync(bookingId, cancellationToken);
            if (!result.IsSuccess)
            {
                if (result.Error == "NotFound") return NotFound();
                if (result.Error == "AlreadyCancelled") return BadRequest(new { message = "Already cancelled." });
                return BadRequest(new { message = result.Error });
            }

            return NoContent();
        }
    }
}
