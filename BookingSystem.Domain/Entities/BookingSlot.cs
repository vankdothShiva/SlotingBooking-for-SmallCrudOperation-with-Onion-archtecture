using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookingSystem.Domain.Entities
{
    // BookingSlot entity represents a timeslot that can be booked
    public class BookingSlot
    {
        // Primary key for the slot
        [Key]
        public Guid Id { get; set; }

        // Date of the slot
        public DateTime SlotDate { get; set; }

        // Start time of the slot (time portion used)
        public TimeSpan StartTime { get; set; }

        // End time of the slot (time portion used)
        public TimeSpan EndTime { get; set; }

        // Whether the slot is booked
        public bool IsBooked { get; set; }

        // When the slot was created
        public DateTime CreatedDate { get; set; }

        // Concurrency token for optimistic concurrency control
        [Timestamp]
        public byte[] RowVersion { get; set; }
    }
}
