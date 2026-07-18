using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace BookingSystem.Application.Interfaces.Repositories
{
    // Generic repository interface for basic CRUD operations
    public interface IGenericRepository<T> where T : class
    {
        // Get all entities with optional filter
        Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default);

        // Get by id
        Task<T> GetByIdAsync(object id, CancellationToken cancellationToken = default);

        // Add entity
        Task AddAsync(T entity, CancellationToken cancellationToken = default);

        // Update entity
        void Update(T entity);

        // Delete entity
        void Delete(T entity);
    }
}
