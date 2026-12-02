using E_Commerce.Domain.Common;

namespace E_Commerce.Domain.Entities
{
    public class ProductBrand : BaseEntity<int>
    {
        public string Name { get; set; } = default!;
    }
}
