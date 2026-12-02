using AutoMapper;
using E_Commerce.Application.Common;
using E_Commerce.Application.Common.Models;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Products;
using E_Commerce.Application.Specifications;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Enities;
using E_Commerce.Domain.Entities;

namespace E_Commerce.Application.Services
{
    internal class ProductService(IUnitOfWork unitOfWork, IMapper mapper) : IProductService
    {
        public async Task<Result<PaginationResponse<ProductDTO>>> GetAllProductsAsync(
            ProductQueryParam param,
            CancellationToken ct = default
        )
        {
            var spec = new ProductWithBrandAndTypeSpec(param);

            var products = await unitOfWork.GetRepository<Product, int>().GetAllAsync(spec, ct);
            var productDtos = mapper.Map<List<ProductDTO>>(products);

            var count = await unitOfWork.GetRepository<Product, int>().CountAsync(spec, ct);
            return new PaginationResponse<ProductDTO>(
                param.PageIndex,
                param.PageSize,
                count,
                productDtos
            );
        }

        public async Task<Result<ProductDTO>> GetProductByIdAsync(
            int id,
            CancellationToken ct = default
        )
        {
            var spec = new ProductWithBrandAndTypeSpec(id);
            var product = await unitOfWork.GetRepository<Product, int>().GetByIdAsync(spec, ct);
            if (product is null)
                return Error.NotFound("Product.NotFound", "Product cannot be found");

            return mapper.Map<ProductDTO>(product);
        }

        public async Task<Result<IEnumerable<ProductBrandDTO>>> GetAllBrandsAsync(
            CancellationToken ct = default
        )
        {
            var brands = await unitOfWork.GetRepository<ProductBrand, int>().GetAllAsync(ct);
            var brandDtos = mapper.Map<List<ProductBrandDTO>>(brands);
            return brandDtos;
        }

        public async Task<Result<IEnumerable<ProductTypeDTO>>> GetAllTypesAsync(
            CancellationToken ct = default
        )
        {
            var types = await unitOfWork.GetRepository<ProductType, int>().GetAllAsync(ct);
            var typeDtos = mapper.Map<List<ProductTypeDTO>>(types);
            return typeDtos;
        }
    }
}
