using System;

namespace BookingSystem.Application.DTOs
{
    // Booking request DTO when creating booking
    public class BookingRequestDto
    {
        // Customer name
        public string CustomerName { get; set; }

        // Email
        public string Email { get; set; }

        // Phone
        public string Phone { get; set; }

        // Slot id to book
        public Guid BookingSlotId { get; set; }

        // When booking is for (server will validate not in the past)
        public DateTime BookingDate { get; set; }
    }

    // Booking response DTO
    public class BookingResponseDto
    {
        // Booking identifier
        public Guid Id { get; set; }

        // Customer name
        public string CustomerName { get; set; }

        // Email
        public string Email { get; set; }

        // Phone
        public string Phone { get; set; }

        // Slot id
        public Guid BookingSlotId { get; set; }

        // Booking date
        public DateTime BookingDate { get; set; }

        // Status
        public string Status { get; set; }
    }
}
