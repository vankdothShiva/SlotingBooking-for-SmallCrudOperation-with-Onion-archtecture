using System;

namespace BookingSystem.Api.Exceptions
{
    // Thrown when authorization fails
    public class UnauthorizedException : Exception
    {
        public UnauthorizedException(string message) : base(message) { }
    }
}
