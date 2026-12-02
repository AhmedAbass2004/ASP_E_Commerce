namespace E_Commerce.Application.Common.Models
{
    public class PaginationResponse<T>(int pageIndex, int pageSize, int count, IEnumerable<T> data)
    {
        public int PageIndex { get; } = pageIndex;
        public int PageSize { get; } = pageSize;
        public int Count { get; } = count;
        public IEnumerable<T> Data { get; } = data;
    }
}
