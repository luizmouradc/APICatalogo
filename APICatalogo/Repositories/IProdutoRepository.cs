using APICatalogo.Models;

namespace APICatalogo.Repositories;

public interface IProdutoRepository : IRepository<Produto>
{
    IEnumerable<Produto> GetProdutosPorCategoria(int id);

    IEnumerable<Produto> FiltrarProdutos(
        string? nome,
        int? categoriaId,
        decimal? precoMaximo);
}