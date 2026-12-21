using APICatalogo.Context;
using APICatalogo.Models;
using APICatalogo.Pagination;
using Microsoft.EntityFrameworkCore;

namespace APICatalogo.Repositories;

public class CategoriaRepository : Repository<Categoria>, ICategoriaRepository
{
    public CategoriaRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<PagedList<Categoria>> GetCategoriasAsync(
        CategoriasParameters categoriasParams)
    {
        var categorias = _context.Categorias
            .AsNoTracking()
            .OrderBy(c => c.CategoriaId);

        return await PagedList<Categoria>.ToPagedListAsync(
            categorias,
            categoriasParams.PageNumber,
            categoriasParams.PageSize);
    }

    public async Task<IEnumerable<Categoria>> GetCategoriasProdutosAsync()
    {
        return await _context.Categorias
            .AsNoTracking()
            .Include(c => c.Produtos)
            .Where(c => c.CategoriaId <= 5)
            .ToListAsync();
    }

    public async Task<PagedList<Categoria>> GetCategoriasFiltroNomeAsync(
    CategoriasFiltroNome categoriasFiltroParams)
    {
        var categorias = _context.Categorias.AsNoTracking();

        var nome = categoriasFiltroParams.Nome?.Trim();

        if (!string.IsNullOrEmpty(nome))
        {
            categorias = categorias.Where(c =>
                c.Nome != null && c.Nome.Contains(nome));
        }

        var categoriasOrdenadas = categorias
            .OrderBy(c => c.Nome)
            .ThenBy(c => c.CategoriaId);

        return await PagedList<Categoria>.ToPagedListAsync(
            categoriasOrdenadas,
            categoriasFiltroParams.PageNumber,
            categoriasFiltroParams.PageSize);
    }
}