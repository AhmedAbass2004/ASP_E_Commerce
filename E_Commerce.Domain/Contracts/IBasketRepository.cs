using E_Commerce.Domain.Entities;

namespace E_Commerce.Domain.Contracts
{
    public interface IBasketRepository
    {
        Task<Basket?> GetBasketByIdAsync(string id, CancellationToken ct = default);
        Task<Basket?> CreateBasketAsync(
            Basket basket,
            TimeSpan? ttl = null,
            CancellationToken ct = default
        );
        Task<bool> DeleteBasketAsync(string id, CancellationToken ct = default);
    }
}
