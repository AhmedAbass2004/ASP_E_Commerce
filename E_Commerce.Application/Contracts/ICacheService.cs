namespace E_Commerce.Application.Contracts
{
    public interface ICacheService
    {
        Task<string?> GetCachedDataAsync(string key, CancellationToken ct = default);
        Task StoreCachedDataAsync(
            string key,
            object data,
            TimeSpan? ttl,
            CancellationToken ct = default
        );
    }
}
