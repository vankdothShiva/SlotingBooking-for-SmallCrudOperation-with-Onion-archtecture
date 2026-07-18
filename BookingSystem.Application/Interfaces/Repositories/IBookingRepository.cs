using BookingSystem.Domain.Entities;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace BookingSystem.Application.Interfaces.Repositories
{
    // Booking-specific repository contract
    public interface IBookingRepository : IGenericRepository<Booking>
    {
        // Create and return booking
        Task AddBookingAsync(Booking booking, CancellationToken cancellationToken = default);

        // Get booking with slot included
        Task<Booking> GetByIdWithSlotAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
