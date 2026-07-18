using BookingSystem.Application.Interfaces.Repositories;
using BookingSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace BookingSystem.Infrastructure.Repositories
{
    // Booking repository implementation
    public class BookingRepository : GenericRepository<Booking>, IBookingRepository
    {
        // Inject DbContext and pass to base
        public BookingRepository(BookingDbContext context) : base(context)
        {
        }

        // Add booking (separate method to allow additional logic if needed)
        public async Task AddBookingAsync(Booking booking, CancellationToken cancellationToken = default)
        {
            await _dbSet.AddAsync(booking, cancellationToken);
        }

        // Get booking with related slot
        public async Task<Booking> GetByIdWithSlotAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _dbSet.Include(b => b.BookingSlot).FirstOrDefaultAsync(b => b.Id == id, cancellationToken);
        }
    }
}
