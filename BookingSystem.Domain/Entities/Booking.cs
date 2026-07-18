using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookingSystem.Domain.Entities
{
    // Booking entity represents a reservation made by a customer for a slot
    public class Booking
    {
        // Primary key for booking
        [Key]
        public Guid Id { get; set; }

        // Customer's full name
        public string CustomerName { get; set; }

        // Customer email
        public string Email { get; set; }

        // Customer phone number
        public string Phone { get; set; }

        // Foreign key to BookingSlot
        public Guid BookingSlotId { get; set; }

        // Navigation property to BookingSlot
        public BookingSlot BookingSlot { get; set; }

        // When the booking was made
        public DateTime BookingDate { get; set; }

        // Status of booking (e.g., Active, Cancelled)
        public string Status { get; set; }

        // Concurrency token to protect booking updates
        [Timestamp]
        public byte[] RowVersion { get; set; }
    }
}
