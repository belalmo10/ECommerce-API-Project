namespace E_Commerce.Application.Common
{
    public sealed class PaginatedResult<TEntity>
    {
        public int PageSize { get; }
        public int PageIndex { get; }
        public int Count { get; set; }
        public IReadOnlyList<TEntity> Data { get; }
        public PaginatedResult(int pageSize , int pageIndex , int count , IReadOnlyList<TEntity> data)
        {
            PageSize = pageSize;
            PageIndex = pageIndex;
            Count = count;
            Data = data;
        }

    }
}
