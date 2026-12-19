using System.ComponentModel.DataAnnotations;
using APICatalogo.Validations;

namespace APICatalogo.DTOs;

public class ProdutoDTO
{
    public int ProdutoId { get; set; }

    [Required(ErrorMessage = "Campo obrigatório.")]
    [StringLength(80, MinimumLength = 3)]
    public string? Nome { get; set; }

    [Required(ErrorMessage = "Campo obrigatório.")]
    [StringLength(300)]
    public string? Descricao { get; set; }

    [Required(ErrorMessage = "Campo obrigatório.")]
    [Range(typeof(decimal), "0.01", "99999999.99",
        ParseLimitsInInvariantCulture = true)]
    public decimal Preco { get; set; }

    [Required(ErrorMessage = "Campo obrigatório.")]
    [StringLength(300)]
    [Url(ErrorMessage = "Informe uma URL válida.")]
    public string? ImagemUrl { get; set; }

    [Range(0, float.MaxValue)]
    public float Estoque { get; set; }

    [DataNaoFutura(ErrorMessage = "Informe uma data de cadastro válida, não futura.")]
    public DateTime DataCadastro { get; set; }

    [Range(1, int.MaxValue)]
    public int CategoriaId { get; set; }
}
