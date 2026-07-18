using AutoMapper;
using BookingSystem.Application.DTOs;
using BookingSystem.Domain.Entities;

namespace BookingSystem.Application.Profiles
{
    // AutoMapper profile to map between Entities and DTOs
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Map Slot entity to response DTO and back
            CreateMap<BookingSlot, SlotResponseDto>().ReverseMap();
            CreateMap<SlotRequestDto, BookingSlot>();

            // Map Booking entity to DTOs
            CreateMap<Booking, BookingResponseDto>().ReverseMap();
            CreateMap<BookingRequestDto, Booking>();
        }
    }
}
