namespace APICatalogo.DTOs;

public class ProdutoDTOUpdateResponse
{
    public int ProdutoId { get; set; }

    public string? Nome { get; set; }

    public float Estoque { get; set; }

    public DateTime DataCadastro { get; set; }
}
