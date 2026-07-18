using System;

namespace BookingSystem.Domain.Results
{
    // Generic result wrapper following the Result pattern to encapsulate success/failure
    public class Result<T>
    {
        // Indicates success
        public bool IsSuccess { get; set; }

        // Error message when failure
        public string Error { get; set; }

        // Value when success
        public T Value { get; set; }

        // Static helper to create success result
        public static Result<T> Success(T value) => new Result<T> { IsSuccess = true, Value = value };

        // Static helper to create failure result
        public static Result<T> Failure(string error) => new Result<T> { IsSuccess = false, Error = error };
    }
}
