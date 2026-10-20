using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

using Core.Entities;

namespace Core.Interfaces
{
    /// <summary>
    /// Interface chung cho các thao tác cơ bản với cơ sở dữ liệu.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface IDataRepository<T> where T : BaseEntity
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T?> GetByIdAsync(Guid id);

        Task<T?> FindOneAsync(Expression<Func<T, bool>> predicate);
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);

        Task AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(Guid id);
    }
}
