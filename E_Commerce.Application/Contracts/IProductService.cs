using E_Commerce.Application.Common;
using E_Commerce.Application.Common.Models;
using E_Commerce.Application.DTOs.Products;

namespace E_Commerce.Application.Contracts
{
    public interface IProductService
    {
        Task<Result<PaginationResponse<ProductDTO>>> GetAllProductsAsync(
            ProductQueryParam param,
            CancellationToken ct = default
        );
        Task<Result<ProductDTO>> GetProductByIdAsync(int id, CancellationToken ct = default);
        Task<Result<IEnumerable<ProductBrandDTO>>> GetAllBrandsAsync(
            CancellationToken ct = default
        );
        Task<Result<IEnumerable<ProductTypeDTO>>> GetAllTypesAsync(CancellationToken ct = default);
    }
}
