using System.ComponentModel.DataAnnotations;

namespace APICatalogo.Pagination;

public class ProdutosParameters
{
    private const int MaxPageSize = 50;

    [Range(1, int.MaxValue)]
    public int PageNumber { get; set; } = 1;

    private int _pageSize = 10;

    [Range(1, int.MaxValue)]
    public int PageSize
    {
        get => _pageSize; 
        set => _pageSize = value > MaxPageSize ? MaxPageSize : value;
    }
}
