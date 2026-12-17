using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace APICatalogo.Models;

[Table("Categorias")]

public class Categoria
{
    public Categoria()
    {
        Produtos = new Collection<Produto>();
    }

    [Key]
    public int CategoriaId { get; set; }
    
    [Required(ErrorMessage = "Campo obrigatório.")]
    [StringLength(80, MinimumLength = 3)]
    public string? Nome { get; set; }

    [Required(ErrorMessage = "Campo obrigatório.")]
    [StringLength(300)]
    [Url(ErrorMessage = "Informe uma URL válida.")]
    public string? ImagemUrl { get; set; }

    public ICollection<Produto>? Produtos { get; set; }
}
