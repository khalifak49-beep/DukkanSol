namespace Dukkan.Application.Common
{
    // What the client sends: ?pageNumber=2&pageSize=10
    public class PaginationParams
    {
        private const int MaxPageSize = 50;
        private int _pageNumber = 1;
        private int _pageSize = 10;

        public int PageNumber
        {
            get => _pageNumber;
            set => _pageNumber = value < 1 ? 1 : value;
        }

        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = value > MaxPageSize ? MaxPageSize : (value < 1 ? 1 : value);
        }
    }

    // Products can also be filtered: ?search=cup&categoryId=2
    public class ProductQueryParams : PaginationParams
    {
        public string? Search { get; set; }
        public int? CategoryId { get; set; }
    }
}
