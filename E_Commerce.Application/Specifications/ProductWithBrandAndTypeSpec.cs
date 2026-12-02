using E_Commerce.Application.Common;
using E_Commerce.Application.Common.Models;
using E_Commerce.Domain.Enities;

namespace E_Commerce.Application.Specifications
{
    internal class ProductWithBrandAndTypeSpec : BaseSpecifications<Product, int>
    {
        public ProductWithBrandAndTypeSpec()
        {
            AddInclude(p => p.ProductBrand);
            AddInclude(p => p.ProductType);
        }

        public ProductWithBrandAndTypeSpec(int id)
            : this() => SetCriteria(p => p.Id == id);

        public ProductWithBrandAndTypeSpec(ProductQueryParam param)
            : this()
        {
            SetCriteria(p =>
                (param.BrandId == null || p.BrandId == param.BrandId)
                && (param.TypeId == null || p.TypeId == param.TypeId)
                && (
                    string.IsNullOrWhiteSpace(param.SearchValue)
                    || p.Name.Contains(param.SearchValue)
                )
            );

            switch (param.SortingOption)
            {
                case SortingOption.NameAsc:
                    AddOrderBy(p => p.Name);
                    break;
                case SortingOption.NameDesc:
                    AddOrderByDescending(p => p.Name);
                    break;
                case SortingOption.PriceAsc:
                    AddOrderBy(p => p.Price);
                    break;
                case SortingOption.PriceDesc:
                    AddOrderByDescending(p => p.Price);
                    break;
                default:
                    break;
            }

            ApplyPaging(param.PageIndex, param.PageSize);
        }
    }
}
