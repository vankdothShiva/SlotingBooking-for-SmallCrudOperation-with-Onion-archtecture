using System;

namespace BookingSystem.Api.Exceptions
{
    // Thrown when a conflict occurs (e.g., double booking)
    public class ConflictException : Exception
    {
        public ConflictException(string message) : base(message) { }
    }
}
