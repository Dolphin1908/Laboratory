using Core.Attributes;
using Core.Entities;
using Core.Interfaces;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;

namespace Shared.Infrastructure.Data
{
    public class MongoRepository<T> : IDataRepository<T> where T : BaseEntity
    {
        private readonly IMongoCollection<T> _collection;

        public MongoRepository(IMongoClient mongoClient)
        {
            var attribute = typeof(T).GetCustomAttribute<MongoStorageAttribute>();
            
            string dbName = attribute != null ? attribute.DatabaseName : "Laboratory";
            string collectionName = attribute != null ? attribute.CollectionName : typeof(T).Name + "s";

            var database = mongoClient.GetDatabase(dbName);
            _collection = database.GetCollection<T>(collectionName);
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _collection.Find(e => !e.IsDeleted).ToListAsync();
        }

        public async Task<T?> GetByIdAsync(Guid id)
        {
            return await _collection.Find(e => e.Id == id && !e.IsDeleted).FirstOrDefaultAsync();
        }

        public async Task<T?> FindOneAsync(Expression<Func<T, bool>> predicate)
        {
            return await _collection.Find(predicate).FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
        {
            return await _collection.Find(predicate).ToListAsync();
        }

        public async Task AddAsync(T entity)
        {
            await _collection.InsertOneAsync(entity);
        }

        public async Task UpdateAsync(T entity)
        {
            entity.UpdatedAt = DateTime.UtcNow;
            await _collection.ReplaceOneAsync(e => e.Id == entity.Id, entity);
        }

        public async Task DeleteAsync(Guid id)
        {
            var update = Builders<T>.Update
                .Set(e => e.IsDeleted, true)
                .Set(e => e.UpdatedAt, DateTime.UtcNow);

            await _collection.UpdateOneAsync(e => e.Id == id, update);
        }
    }
}
