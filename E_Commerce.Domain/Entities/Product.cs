using E_Commerce.Domain.Common;
using E_Commerce.Domain.Entities;

namespace E_Commerce.Domain.Enities
{
    public class Product : BaseEntity<int>
    {
        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public string PictureUrl { get; set; } = default!;
        public decimal Price { get; set; } = default!;

        public int BrandId { get; set; }
        public ProductBrand ProductBrand { get; set; } = default!;

        public int TypeId { get; set; }
        public ProductType ProductType { get; set; } = default!;
    }
}
