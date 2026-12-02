namespace E_Commerce.Application.DTOs.Baskets
{
    public class BasketDTO
    {
        public string Id { get; set; } = default!;
        public IEnumerable<BasketItemDTO> Items { get; set; } = [];
    }
}
