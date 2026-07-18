using System;

namespace BookingSystem.Api.Exceptions
{
    // Thrown when a resource is not found
    public class NotFoundException : Exception
    {
        public NotFoundException(string message) : base(message) { }
    }
}
