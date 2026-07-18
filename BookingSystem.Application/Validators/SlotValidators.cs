using BookingSystem.Application.DTOs;
using FluentValidation;
using System;

namespace BookingSystem.Application.Validators
{
    // FluentValidation validators for slot requests
    public class SlotRequestDtoValidator : AbstractValidator<SlotRequestDto>
    {
        public SlotRequestDtoValidator()
        {
            // SlotDate required
            RuleFor(x => x.SlotDate).NotEmpty().WithMessage("SlotDate is required.");

            // StartTime must be less than EndTime
            RuleFor(x => x).Must(x => x.StartTime < x.EndTime).WithMessage("StartTime must be before EndTime.");
        }
    }
}
