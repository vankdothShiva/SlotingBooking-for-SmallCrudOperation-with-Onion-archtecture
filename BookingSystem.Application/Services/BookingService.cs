using AutoMapper;
using BookingSystem.Application.DTOs;
using BookingSystem.Application.Interfaces;
using BookingSystem.Application.Interfaces.Repositories;
using BookingSystem.Domain.Entities;
using BookingSystem.Domain.Results;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace BookingSystem.Application.Services
{
    // Service responsible for bookings business logic
    public class BookingService
    {
        private readonly IBookingRepository _bookingRepository;
        private readonly ISlotRepository _slotRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        // Constructor injection
        public BookingService(IBookingRepository bookingRepository, ISlotRepository slotRepository, IUnitOfWork unitOfWork, IMapper mapper)
        {
            _bookingRepository = bookingRepository;
            _slotRepository = slotRepository;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        // Create a booking with concurrency checks and validation
        public async Task<Result<BookingResponseDto>> CreateBookingAsync(BookingRequestDto dto, CancellationToken cancellationToken = default)
        {
            // Validate slot exists
            var slot = await _slotRepository.GetByIdAsync(dto.BookingSlotId, cancellationToken);
            if (slot == null) return Result<BookingResponseDto>.Failure("SlotNotFound");

            // Cannot book an already booked slot
            if (slot.IsBooked) return Result<BookingResponseDto>.Failure("This slot has already been booked.");

            // Booking date not in past validated by validator, but double-check here
            if (dto.BookingDate.Date < DateTime.UtcNow.Date) return Result<BookingResponseDto>.Failure("BookingDateInPast");

            // Create booking entity
            var booking = _mapper.Map<Booking>(dto);
            booking.Id = Guid.NewGuid();
            booking.Status = "Active";

            // Use transaction to ensure atomicity and prevent double booking
            using (var tx = await (_unitOfWork as BookingSystem.Infrastructure.UnitOfWork)?.Context.Database.BeginTransactionAsync(cancellationToken))
            {
                try
                {
                    // Mark slot as booked
                    slot.IsBooked = true;
                    _slotRepository.Update(slot);

                    // Add booking
                    await _bookingRepository.AddBookingAsync(booking, cancellationToken);

                    // Save changes
                    await _unitOfWork.SaveChangesAsync(cancellationToken);

                    // Commit transaction
                    if (tx != null) await tx.CommitAsync(cancellationToken);
                }
                catch (DbUpdateConcurrencyException)
                {
                    // Concurrency conflict -> slot was updated concurrently
                    if (tx != null) await tx.RollbackAsync(cancellationToken);
                    return Result<BookingResponseDto>.Failure("This slot has already been booked.");
                }
            }

            return Result<BookingResponseDto>.Success(_mapper.Map<BookingResponseDto>(booking));
        }

        // Cancel booking
        public async Task<Result<bool>> CancelBookingAsync(Guid bookingId, CancellationToken cancellationToken = default)
        {
            var booking = await _bookingRepository.GetByIdWithSlotAsync(bookingId, cancellationToken);
            if (booking == null) return Result<bool>.Failure("NotFound");
            if (booking.Status == "Cancelled") return Result<bool>.Failure("AlreadyCancelled");

            using (var tx = await (_unitOfWork as BookingSystem.Infrastructure.UnitOfWork)?.Context.Database.BeginTransactionAsync(cancellationToken))
            {
                try
                {
                    booking.Status = "Cancelled";
                    _bookingRepository.Update(booking);

                    // Make slot available
                    if (booking.BookingSlot != null)
                    {
                        booking.BookingSlot.IsBooked = false;
                        _slotRepository.Update(booking.BookingSlot);
                    }

                    await _unitOfWork.SaveChangesAsync(cancellationToken);
                    if (tx != null) await tx.CommitAsync(cancellationToken);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (tx != null) await tx.RollbackAsync(cancellationToken);
                    return Result<bool>.Failure("ConcurrencyError");
                }
            }

            return Result<bool>.Success(true);
        }
    }
}
