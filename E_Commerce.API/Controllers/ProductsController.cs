using E_Commerce.API.Attributes;
using E_Commerce.Application.Common.Models;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Products;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers
{
    public class ProductsController(IProductService service) : APIBaseController
    {
        [HttpGet]
        [Cache(90)]
        public async Task<ActionResult<PaginationResponse<ProductDTO>>> GetAllProducts(
            [FromQuery] ProductQueryParam param,
            CancellationToken ct
        )
        {
            var result = await service.GetAllProductsAsync(param, ct);
            return ToActionResult(result);
        }

        [Authorize]
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDTO>> GetProduct(int id, CancellationToken ct)
        {
            var resutl = await service.GetProductByIdAsync(id, ct);
            return ToActionResult(resutl);
        }

        [HttpGet("brands")]
        public async Task<ActionResult<IEnumerable<ProductBrandDTO>>> GetAllBrands(
            CancellationToken ct
        )
        {
            var result = await service.GetAllBrandsAsync(ct);
            return ToActionResult(result);
        }

        [HttpGet("types")]
        public async Task<ActionResult<IEnumerable<ProductTypeDTO>>> GetAllTypes(
            CancellationToken ct
        )
        {
            var result = await service.GetAllTypesAsync(ct);
            return ToActionResult(result);
        }
    }
}
