using BookingSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace BookingSystem.Application.Interfaces.Repositories
{
    // Slot-specific repository for domain queries
    public interface ISlotRepository : IGenericRepository<BookingSlot>
    {
        // Get available slots (not booked) optionally filtered by date
        Task<IEnumerable<BookingSlot>> GetAvailableSlotsAsync(DateTime? date = null, CancellationToken cancellationToken = default);

        // Check existence by id
        Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
