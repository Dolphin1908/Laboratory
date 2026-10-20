using System;
using System.Text;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

using Microsoft.Data.Sqlite;
using Dapper;

using Core.Entities;
using Core.Interfaces;

namespace Shared.Infrastructure.Data
{
    public class SqliteRepository<T> : IDataRepository<T> where T : BaseEntity
    {
        private readonly string _connectionString;
        private readonly string _tableName;

        public SqliteRepository(string connectionString)
        {
            _connectionString = connectionString;

            var typeName = typeof(T).Name;
            _tableName = typeName.EndsWith("Model") ? typeName.Replace("Model", "s") : typeName + "s";
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            using var connection = new SqliteConnection(_connectionString);

            return await connection.QueryAsync<T>($"SELECT * FROM {_tableName} WHERE IsDeleted = 0");
        }

        public async Task<T?> GetByIdAsync(Guid id)
        {
            throw new NotImplementedException();
        }

        public async Task<T?> FindOneAsync(Expression<Func<T, bool>> predicate)
        {
            throw new NotImplementedException("Lambda queries với Dapper cần cài đặt thêm thư viện.");
        }

        public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
        {
            throw new NotImplementedException();
        }

        public async Task AddAsync(T entity)
        {
            throw new NotImplementedException();
        }

        public async Task UpdateAsync(T entity)
        {
            throw new NotImplementedException();
        }

        public async Task DeleteAsync(Guid id)
        {
            throw new NotImplementedException();
        }
    }
}
