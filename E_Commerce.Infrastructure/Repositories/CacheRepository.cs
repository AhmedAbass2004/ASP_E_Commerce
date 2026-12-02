using E_Commerce.Domain.Contracts;
using StackExchange.Redis;

namespace E_Commerce.Infrastructure.Repositories
{
    internal class CacheRepository : ICacheRepository
    {
        private readonly IDatabase _database;

        public CacheRepository(IConnectionMultiplexer connection) =>
            _database = connection.GetDatabase();

        public async Task<string?> GetCachedDataAsync(string key, CancellationToken ct = default) =>
            await _database.StringGetAsync(key);

        public async Task StoreCachedDataAsync(
            string key,
            string data,
            TimeSpan? ttl,
            CancellationToken ct = default
        ) => await _database.StringSetAsync(key, data, ttl ?? TimeSpan.FromSeconds(60));
    }
}
