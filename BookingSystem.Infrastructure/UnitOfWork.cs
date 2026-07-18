using BookingSystem.Application.Interfaces;
using BookingSystem.Application.Interfaces.Repositories;
using BookingSystem.Infrastructure.Repositories;
using System.Threading;
using System.Threading.Tasks;

namespace BookingSystem.Infrastructure
{
    // Simple UnitOfWork that exposes repositories and manages SaveChanges
    public class UnitOfWork : IUnitOfWork
    {
        // Underlying DbContext
        private readonly BookingDbContext _context;

        // Expose repositories as properties for DI consumers
        public ISlotRepository SlotRepository { get; }
        public IBookingRepository BookingRepository { get; }

        // Constructor wires repositories and context
        public UnitOfWork(BookingDbContext context)
        {
            _context = context;
            SlotRepository = new SlotRepository(context);
            BookingRepository = new BookingRepository(context);
        }

        // Expose context for advanced operations like transactions
        public BookingDbContext Context => _context;

        // Commit changes
        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
