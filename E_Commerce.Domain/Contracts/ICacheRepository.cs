namespace E_Commerce.Domain.Contracts
{
    public interface ICacheRepository
    {
        Task<string?> GetCachedDataAsync(string key, CancellationToken ct = default);
        Task StoreCachedDataAsync(
            string key,
            string data,
            TimeSpan? ttl,
            CancellationToken ct = default
        );
    }
}
