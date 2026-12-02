using System.Text.Json;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;
using StackExchange.Redis;

namespace E_Commerce.Infrastructure.Repositories
{
    internal class BasketRepository : IBasketRepository
    {
        private readonly IDatabase _database;

        public BasketRepository(IConnectionMultiplexer connection) =>
            _database = connection.GetDatabase();

        public async Task<Basket?> GetBasketByIdAsync(string id, CancellationToken ct = default)
        {
            var value = await _database.StringGetAsync(id);
            return value.IsNullOrEmpty ? null : JsonSerializer.Deserialize<Basket>(value!);
        }

        public async Task<Basket?> CreateBasketAsync(
            Basket basket,
            TimeSpan? ttl = null,
            CancellationToken ct = default
        )
        {
            var value = JsonSerializer.Serialize(basket);
            var result = await _database.StringSetAsync(
                basket.Id,
                value,
                ttl ?? TimeSpan.FromDays(7)
            );

            return result ? basket : null;
        }

        public async Task<bool> DeleteBasketAsync(string id, CancellationToken ct = default)
        {
            return await _database.KeyDeleteAsync(id);
        }
    }
}
