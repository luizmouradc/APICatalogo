using System.ComponentModel.DataAnnotations;

namespace APICatalogo.Pagination;

public class ProdutosFiltroPreco : QueryStringParameters
{
    public decimal? Preco { get; set; }

    private string? _precoCriterio;

    public string? PrecoCriterio
    {
        get => _precoCriterio;

        set => _precoCriterio =
            string.IsNullOrWhiteSpace(value)
                ? null
                : value.Trim().ToLowerInvariant();
    }

    public override IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        foreach (var resultado in base.Validate(validationContext))
            yield return resultado;

        if (Preco is < 0)
        {
            yield return new ValidationResult(
                "O preço não pode ser negativo.",
                new[] { nameof(Preco) });
        }

        if (Preco.HasValue != (PrecoCriterio is not null))
        {
            yield return new ValidationResult(
                "Informe o preço e o critério juntos.",
                new[] { nameof(Preco), nameof(PrecoCriterio) });
        }

        if (PrecoCriterio is not null &&
            PrecoCriterio is not ("maior" or "menor" or "igual"))
        {
            yield return new ValidationResult(
                "O critério deve ser maior, menor ou igual.",
                new[] { nameof(PrecoCriterio) });
        }
    }
}