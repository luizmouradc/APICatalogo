namespace APICatalogo.DTOs;

public class CategoriaProdutosDTO : CategoriaDTO
{
    public ICollection<ProdutoDTO> Produtos { get; set; }
        = new List<ProdutoDTO>();
}
