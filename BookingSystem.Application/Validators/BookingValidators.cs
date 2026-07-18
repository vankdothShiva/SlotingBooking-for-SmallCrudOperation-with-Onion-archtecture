using BookingSystem.Application.DTOs;
using FluentValidation;
using System;

namespace BookingSystem.Application.Validators
{
    // Validator for booking requests
    public class BookingRequestDtoValidator : AbstractValidator<BookingRequestDto>
    {
        public BookingRequestDtoValidator()
        {
            // Customer name required
            RuleFor(x => x.CustomerName).NotEmpty().WithMessage("CustomerName is required.");

            // Email required and must be email format
            RuleFor(x => x.Email).NotEmpty().EmailAddress().WithMessage("Valid Email is required.");

            // Phone required and length check (minimal example)
            RuleFor(x => x.Phone).NotEmpty().Length(7, 20).WithMessage("Phone must be between 7 and 20 characters.");

            // BookingDate cannot be in the past
            RuleFor(x => x.BookingDate).Must(d => d.Date >= DateTime.UtcNow.Date).WithMessage("BookingDate cannot be in the past.");
        }
    }
}
