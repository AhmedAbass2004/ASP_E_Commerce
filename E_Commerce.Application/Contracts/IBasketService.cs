using E_Commerce.Application.Common;
using E_Commerce.Application.DTOs.Baskets;

namespace E_Commerce.Application.Contracts
{
    public interface IBasketService
    {
        Task<Result<BasketDTO>> GetBasketByIdAsync(string id, CancellationToken ct = default);
        Task<Result<BasketDTO>> CreateOrUpdateBasketAsync(
            BasketDTO basket,
            TimeSpan? ttl = null,
            CancellationToken ct = default
        );
        Task<Result<bool>> DeleteBasketAsync(string id, CancellationToken ct = default);
    }
}
