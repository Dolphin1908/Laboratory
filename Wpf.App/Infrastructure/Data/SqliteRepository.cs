using Core.Interfaces;
using Dapper;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Text;

namespace Wpf.App.Infrastructure.Data
{
    public class SqliteRepository<T> : IDataRepository<T> where T : class
    {
        private readonly string _connectionString;

        public SqliteRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        private SqliteConnection CreateConnection() => new SqliteConnection(_connectionString);

        public async Task<IEnumerable<T>> GetAllAsync(string tableName)
        {
            using var connection = CreateConnection();

            return await connection.QueryAsync<T>($"SELECT * FROM {tableName}");
        }

        public async Task<T?> GetByIdAsync(string tableName, string idColumn, object value)
        {
            using var connection = CreateConnection();

            var sql = $"SELECT * FROM {tableName} WHERE {idColumn} = @Value";

            return await connection.QuerySingleOrDefaultAsync<T>(sql, new { Value = value });
        }

        public Task<bool> InsertAsync(T entity)
        {
            throw new NotImplementedException();
        }

        public Task<bool> UpdateAsync(T entity)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}
