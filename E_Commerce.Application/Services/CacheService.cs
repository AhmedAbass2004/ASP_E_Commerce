using System.Text.Json;
using E_Commerce.Application.Contracts;
using E_Commerce.Domain.Contracts;

namespace E_Commerce.Application.Services
{
    internal class CacheService(ICacheRepository repo) : ICacheService
    {
        public async Task<string?> GetCachedDataAsync(string key, CancellationToken ct = default) =>
            await repo.GetCachedDataAsync(key, ct);

        public async Task StoreCachedDataAsync(
            string key,
            object data,
            TimeSpan? ttl,
            CancellationToken ct = default
        )
        {
            var option = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            };
            var jsonValue = JsonSerializer.Serialize(data, option);
            await repo.StoreCachedDataAsync(key, jsonValue, ttl, ct);
        }
    }
}
