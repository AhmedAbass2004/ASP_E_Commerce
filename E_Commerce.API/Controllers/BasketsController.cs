using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Baskets;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers
{
    public class BasketsController(IBasketService service) : APIBaseController
    {
        [HttpGet("{id}")]
        public async Task<ActionResult<BasketDTO>> GetBasketById(
            string id,
            CancellationToken ct = default
        )
        {
            var result = await service.GetBasketByIdAsync(id, ct);
            return ToActionResult(result);
        }

        [HttpPost]
        public async Task<ActionResult<BasketDTO>> CreateOrUpdateBasket(
            BasketDTO basket,
            CancellationToken ct = default
        )
        {
            var result = await service.CreateOrUpdateBasketAsync(basket, ct: ct);
            return ToActionResult(result);
        }

        [HttpDelete]
        public async Task<ActionResult<bool>> DeleteBasket(
            string id,
            CancellationToken ct = default
        )
        {
            var result = await service.DeleteBasketAsync(id, ct);
            return ToActionResult(result);
        }
    }
}
