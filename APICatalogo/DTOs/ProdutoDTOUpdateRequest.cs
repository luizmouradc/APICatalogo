using System.ComponentModel.DataAnnotations;

namespace APICatalogo.DTOs;

public class ProdutoDTOUpdateRequest : IValidatableObject
{
    [Range(0, float.MaxValue)]
    public float Estoque { get; set; }

    public DateTime DataCadastro { get; set; }

    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        if (DataCadastro == default || DataCadastro > DateTime.Now)
        {
            yield return new ValidationResult(
                "Informe uma data de cadastro válida, não futura.",
                new[] { nameof(DataCadastro) });
        }
    }
}
