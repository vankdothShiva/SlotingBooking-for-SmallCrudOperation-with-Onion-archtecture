using BookingSystem.Application.DTOs;
using BookingSystem.Application.Services;
using BookingSystem.Domain.Results;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading;
using System.Threading.Tasks;

namespace BookingSystem.Api.Controllers
{
    // Controller responsible for slot endpoints
    [ApiController]
    [Route("api/[controller]")]
    public class SlotsController : ControllerBase
    {
        // Service that contains business logic for slots
        private readonly SlotService _slotService;

        // Constructor injection of SlotService
        public SlotsController(SlotService slotService)
        {
            _slotService = slotService;
        }

        /// <summary>
        /// Create a booking slot
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] SlotRequestDto dto, CancellationToken cancellationToken)
        {
            // Delegate to service to create slot
            var result = await _slotService.CreateSlotAsync(dto, cancellationToken);
            if (!result.IsSuccess) return BadRequest(result.Error);
            return CreatedAtAction(nameof(GetById), new { id = result.Value.Id }, result.Value);
        }

        /// <summary>
        /// Get all slots
        /// </summary>
        [HttpGet]
        public async Task<IEnumerable<SlotResponseDto>> GetAll(CancellationToken cancellationToken)
        {
            // Return mapped DTOs
            return await _slotService.GetAllAsync(cancellationToken);
        }

        /// <summary>
        /// Get slot by id
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
        {
            var result = await _slotService.GetByIdAsync(id, cancellationToken);
            if (!result.IsSuccess) return NotFound();
            return Ok(result.Value);
        }

        /// <summary>
        /// Update slot
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] SlotRequestDto dto, CancellationToken cancellationToken)
        {
            var result = await _slotService.UpdateAsync(id, dto, cancellationToken);
            if (!result.IsSuccess) return NotFound();
            return Ok(result.Value);
        }

        /// <summary>
        /// Delete slot
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
        {
            var result = await _slotService.DeleteAsync(id, cancellationToken);
            if (!result.IsSuccess) return NotFound();
            return NoContent();
        }

        /// <summary>
        /// Get available slots
        /// </summary>
        [HttpGet("available")]
        public async Task<IEnumerable<SlotResponseDto>> GetAvailable([FromQuery] DateTime? date, CancellationToken cancellationToken)
        {
            return await _slotService.GetAvailableAsync(date, cancellationToken);
        }
    }
}
