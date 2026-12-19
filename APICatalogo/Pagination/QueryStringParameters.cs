using System.ComponentModel.DataAnnotations;

namespace APICatalogo.Pagination;

public abstract class QueryStringParameters : IValidatableObject
{
    private const int MaxPageSize = 50;

    public int PageNumber { get; set; } = 1;

    private int _pageSize = 10;

    public int PageSize
    {
        get => _pageSize;

        set => _pageSize = Math.Min(value, MaxPageSize);
    }

    public virtual IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        if (PageNumber < 1)
        {
            yield return new ValidationResult(
                "O número da página deve ser maior que zero.",
                new[] { nameof(PageNumber) });
        }

        if (PageSize < 1)
        {
            yield return new ValidationResult(
                "O tamanho da página deve ser maior que zero.",
                new[] { nameof(PageSize) });
        }
    }
}