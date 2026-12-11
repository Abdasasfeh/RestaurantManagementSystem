
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace RestaurantManagement.Core.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        // Get all records
        Task<IReadOnlyList<T>> GetAllAsync(
            CancellationToken cancellationToken = default);

        // Get record by ID
        Task<T?> GetByIdAsync(
            int id,
            CancellationToken cancellationToken = default);

        // Find records using a condition
        Task<IReadOnlyList<T>> FindAsync(
            Expression<Func<T, bool>> predicate,
            CancellationToken cancellationToken = default);

        // Get paginated, filtered and sorted records
        Task<(IReadOnlyList<T> Items, int TotalCount)> GetPagedAsync(
            int pageNumber,
            int pageSize,
            Expression<Func<T, bool>>? predicate = null,
            Func<IQueryable<T>, IOrderedQueryable<T>>? orderBy = null,
            CancellationToken cancellationToken = default);

        // Add new record
        Task AddAsync(
            T entity,
            CancellationToken cancellationToken = default);

        // Update existing record
        void Update(T entity);

        // Delete record
        void Delete(T entity);
    }
}
