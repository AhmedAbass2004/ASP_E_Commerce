using AutoMapper;
using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Baskets;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities;

namespace E_Commerce.Application.Services
{
    internal class BasketService : IBasketService
    {
        private readonly IBasketRepository _basketRepo;
        private readonly IMapper _mapper;

        public BasketService(IBasketRepository basketRepo, IMapper mapper)
        {
            _basketRepo = basketRepo;
            _mapper = mapper;
        }

        public async Task<Result<BasketDTO>> GetBasketByIdAsync(
            string id,
            CancellationToken ct = default
        )
        {
            var basketResult = await _basketRepo.GetBasketByIdAsync(id, ct);
            return basketResult is null
                ? Error.NotFound("Basket.NotFound", "Basket is not found")
                : _mapper.Map<BasketDTO>(basketResult);
        }

        public async Task<Result<BasketDTO>> CreateOrUpdateBasketAsync(
            BasketDTO basket,
            TimeSpan? ttl = null,
            CancellationToken ct = default
        )
        {
            var mappedBasket = _mapper.Map<Basket>(basket);
            var basketResult = await _basketRepo.CreateBasketAsync(mappedBasket, ttl, ct);

            return basketResult is null
                ? Error.Failure("Basket.Failure", "Basket cannot be created or updated")
                : basket;
        }

        public async Task<Result<bool>> DeleteBasketAsync(string id, CancellationToken ct = default)
        {
            var result = await _basketRepo.DeleteBasketAsync(id, ct);
            return result ? true : Error.Failure("Basket.Failure", "Cannot delete Basket");
        }
    }
}
