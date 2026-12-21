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

    public async Task<PagedList<Produto>> GetProdutosAsync(
        ProdutosParameters produtosParams)
    {
        var produtos = _context.Produtos
            .AsNoTracking()
            .OrderBy(p => p.Nome)
            .ThenBy(p => p.ProdutoId);

        return await PagedList<Produto>.ToPagedListAsync(
            produtos,
            produtosParams.PageNumber,
            produtosParams.PageSize);
    }

    public async Task<PagedList<Produto>> GetProdutosFiltroPrecoAsync(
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

        return await PagedList<Produto>.ToPagedListAsync(
            produtosOrdenados,
            produtosFiltroParams.PageNumber,
            produtosFiltroParams.PageSize);
    }

    public async Task<IEnumerable<Produto>> GetProdutosPorCategoriaAsync(int id)
    {
        return await _context.Produtos
            .AsNoTracking()
            .Where(p => p.CategoriaId == id)
            .ToListAsync();
    }

    public async Task<IEnumerable<Produto>> FiltrarProdutosAsync(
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

        return await query.ToListAsync();
    }
}