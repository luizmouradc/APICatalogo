namespace APICatalogo.Pagination;

public class PagedList<T> : List<T>
{
    public int CurrentPage { get; private set; }
    public int TotalPages { get; private set; }
    public int PageSize { get; private set; }
    public int TotalCount { get; private set; }

    public bool HasPrevious => CurrentPage > 1;
    public bool HasNext => CurrentPage < TotalPages;

    private PagedList(
        List<T> items,
        int count,
        int pageNumber,
        int pageSize)
    {
        TotalCount = count;
        PageSize = pageSize;
        CurrentPage = pageNumber;

        TotalPages = (int)Math.Ceiling(
            count / (double)pageSize);

        AddRange(items);
    }

    public static PagedList<T> ToPagedList(
        IQueryable<T> source,
        int pageNumber,
        int pageSize)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(pageNumber, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(pageSize, 1);

        var count = source.Count();

        long offset = ((long)pageNumber - 1) * pageSize;

        var items = offset >= count
            ? new List<T>()
            : source.Skip((int)offset)
                    .Take(pageSize)
                    .ToList();

        return new PagedList<T>(
            items,
            count,
            pageNumber,
            pageSize);
    }
}