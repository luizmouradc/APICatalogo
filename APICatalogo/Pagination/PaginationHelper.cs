using Microsoft.EntityFrameworkCore;
using X.PagedList;

namespace APICatalogo.Pagination;

public static class PaginationHelper
{
    public static async Task<IPagedList<T>> ToPagedListAsync<T>(
        IQueryable<T> source, int pageNumber, int pageSize)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(pageNumber, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(pageSize, 1);

        var count = await source.CountAsync();
        long offset = ((long)pageNumber - 1) * pageSize;

        var items = offset >= count
            ? new List<T>()
            : await source.Skip((int)offset).Take(pageSize).ToListAsync();

        return new StaticPagedList<T>(items, pageNumber, pageSize, count);
    }
}
