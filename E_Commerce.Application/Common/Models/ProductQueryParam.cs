namespace E_Commerce.Application.Common.Models
{
    public class ProductQueryParam
    {
        public int? BrandId { get; set; }
        public int? TypeId { get; set; }
        public string? SearchValue { get; set; }
        public SortingOption SortingOption { get; set; }

        private const int DefaultPageSize = 10;
        private const int MaxPageSize = 20;
        private int _pageSize = DefaultPageSize;

        public int PageIndex { get; set; } = 1;
        public int PageSize
        {
            get => _pageSize;
            set =>
                _pageSize =
                    value > MaxPageSize ? MaxPageSize
                    : _pageSize < 1 ? DefaultPageSize
                    : value;
        }
    }
}
