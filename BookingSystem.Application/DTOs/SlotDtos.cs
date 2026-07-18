using System;

namespace BookingSystem.Application.DTOs
{
    // DTO returned for slot queries
    public class SlotResponseDto
    {
        // Slot identifier
        public Guid Id { get; set; }

        // Date of slot
        public DateTime SlotDate { get; set; }

        // Start time
        public TimeSpan StartTime { get; set; }

        // End time
        public TimeSpan EndTime { get; set; }

        // Is slot currently booked
        public bool IsBooked { get; set; }
    }

    // DTO used to create or update slots
    public class SlotRequestDto
    {
        // Date for the slot
        public DateTime SlotDate { get; set; }

        // Start time
        public TimeSpan StartTime { get; set; }

        // End time
        public TimeSpan EndTime { get; set; }
    }
}
