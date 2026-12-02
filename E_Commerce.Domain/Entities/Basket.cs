namespace E_Commerce.Domain.Entities
{
    public class Basket
    {
        public string Id { get; set; } = default!;
        public IEnumerable<BasketItem> Items { get; set; } = [];
    }
}
