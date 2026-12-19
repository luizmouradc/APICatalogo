using System.ComponentModel.DataAnnotations;

namespace APICatalogo.DTOs;

public class CategoriaDTO
{
    public int CategoriaId { get; set; }

    [Required(ErrorMessage = "Campo obrigatório.")]
    [StringLength(80, MinimumLength = 3)]
    public string? Nome { get; set; }

    [Required(ErrorMessage = "Campo obrigatório.")]
    [StringLength(300)]
    [Url(ErrorMessage = "Informe uma URL válida.")]
    public string? ImagemUrl { get; set; }
}
