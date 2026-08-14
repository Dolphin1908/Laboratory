using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Interfaces
{
    /// <summary>
    /// Interface chung cho các thao tác cơ bản với cơ sở dữ liệu.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface IDataRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync(string tableName);

        Task<T?> GetByIdAsync(string tableName, string idColumn, object value);

        Task<bool> InsertAsync(T entity);

        Task<bool> UpdateAsync(T entity);

        Task<bool> DeleteAsync(int id);
    }
}
