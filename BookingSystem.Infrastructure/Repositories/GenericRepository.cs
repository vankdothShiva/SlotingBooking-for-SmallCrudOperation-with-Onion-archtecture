using BookingSystem.Application.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace BookingSystem.Infrastructure.Repositories
{
    // Generic repository implementation using EF Core DbContext
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        // Backing DbContext
        protected readonly BookingDbContext _context;

        // DbSet for entity type
        protected readonly DbSet<T> _dbSet;

        // Constructor with injected DbContext
        public GenericRepository(BookingDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        // Add entity async
        public async Task AddAsync(T entity, CancellationToken cancellationToken = default)
        {
            await _dbSet.AddAsync(entity, cancellationToken);
        }

        // Delete entity
        public void Delete(T entity)
        {
            _dbSet.Remove(entity);
        }

        // Get all
        public async Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _dbSet.ToListAsync(cancellationToken);
        }

        // Get by id
        public async Task<T> GetByIdAsync(object id, CancellationToken cancellationToken = default)
        {
            return await _dbSet.FindAsync(new object[] { id }, cancellationToken);
        }

        // Update entity
        public void Update(T entity)
        {
            _dbSet.Update(entity);
        }
    }
}
