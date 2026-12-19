using APICatalogo.Context;
using APICatalogo.Models;
using APICatalogo.Pagination;
using Microsoft.EntityFrameworkCore;

namespace APICatalogo.Repositories;

public class ProdutoRepository : Repository<Produto>, IProdutoRepository
{
    public ProdutoRepository(AppDbContext context) : base(context)
    {
    }

    public PagedList<Produto> GetProdutos(
        ProdutosParameters produtosParams)
    {
        var produtos = _context.Produtos
            .AsNoTracking()
            .OrderBy(p => p.Nome)
            .ThenBy(p => p.ProdutoId);

        return PagedList<Produto>.ToPagedList(
            produtos,
            produtosParams.PageNumber,
            produtosParams.PageSize);
    }

    public PagedList<Produto> GetProdutosFiltroPreco(
        ProdutosFiltroPreco produtosFiltroParams)
    {
        var produtos = _context.Produtos.AsNoTracking();

        if (produtosFiltroParams.Preco is decimal preco)
        {
            produtos = produtosFiltroParams.PrecoCriterio switch
            {
                "maior" => produtos.Where(p => p.Preco > preco),

                "menor" => produtos.Where(p => p.Preco < preco),

                "igual" => produtos.Where(p => p.Preco == preco),

                _ => produtos
            };
        }

        var produtosOrdenados = produtos
            .OrderBy(p => p.Preco)
            .ThenBy(p => p.ProdutoId);

        return PagedList<Produto>.ToPagedList(
            produtosOrdenados,
            produtosFiltroParams.PageNumber,
            produtosFiltroParams.PageSize);
    }

    public IEnumerable<Produto> GetProdutosPorCategoria(int id)
    {
        return _context.Produtos
            .AsNoTracking()
            .Where(p => p.CategoriaId == id)
            .ToList();
    }

    public IEnumerable<Produto> FiltrarProdutos(
        string? nome,
        int? categoriaId,
        decimal? precoMaximo)
    {
        var query = _context.Produtos.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(nome))
            query = query.Where(p => p.Nome!.Contains(nome));

        if (categoriaId.HasValue)
            query = query.Where(p => p.CategoriaId == categoriaId.Value);

        if (precoMaximo.HasValue)
            query = query.Where(p => p.Preco <= precoMaximo.Value);

        return query.ToList();
    }
}