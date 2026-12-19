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

    public PagedList<Categoria> GetCategorias(
        CategoriasParameters categoriasParams)
    {
        var categorias = _context.Categorias
            .AsNoTracking()
            .OrderBy(c => c.CategoriaId);

        return PagedList<Categoria>.ToPagedList(
            categorias,
            categoriasParams.PageNumber,
            categoriasParams.PageSize);
    }

    public IEnumerable<Categoria> GetCategoriasProdutos()
    {
        return _context.Categorias
            .AsNoTracking()
            .Include(c => c.Produtos)
            .Where(c => c.CategoriaId <= 5)
            .ToList();
    }
}