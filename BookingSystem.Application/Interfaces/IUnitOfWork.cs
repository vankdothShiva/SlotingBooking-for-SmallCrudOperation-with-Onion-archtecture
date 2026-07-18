using System.Threading;
using System.Threading.Tasks;

namespace BookingSystem.Application.Interfaces
{
    // Unit of Work encapsulates repositories and transactional commit
    public interface IUnitOfWork
    {
        // Commit changes to database
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
