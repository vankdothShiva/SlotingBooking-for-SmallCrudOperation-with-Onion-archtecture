using BookingSystem.Application.Interfaces.Repositories;
using BookingSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace BookingSystem.Infrastructure.Repositories
{
    // Slot repository with domain-specific queries
    public class SlotRepository : GenericRepository<BookingSlot>, ISlotRepository
    {
        // Inject DbContext and pass to base
        public SlotRepository(BookingDbContext context) : base(context)
        {
        }

        // Get available slots optionally filtered by date
        public async Task<IEnumerable<BookingSlot>> GetAvailableSlotsAsync(DateTime? date = null, CancellationToken cancellationToken = default)
        {
            var query = _dbSet.AsQueryable();
            if (date.HasValue)
            {
                query = query.Where(s => s.SlotDate.Date == date.Value.Date);
            }
            query = query.Where(s => !s.IsBooked).OrderBy(s => s.SlotDate).ThenBy(s => s.StartTime);
            return await query.ToListAsync(cancellationToken);
        }

        // Check existence
        public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _dbSet.AnyAsync(s => s.Id == id, cancellationToken);
        }
    }
}
