namespace E_Commerce.Domain.Common
{
    public class BaseEntity<TKey>
    {
        public TKey Id { get; set; } = default!;
    }
}
