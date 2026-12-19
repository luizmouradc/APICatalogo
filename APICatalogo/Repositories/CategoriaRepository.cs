using APICatalogo.Context;
using APICatalogo.Models;
using Microsoft.EntityFrameworkCore;

namespace APICatalogo.Repositories;

public class CategoriaRepository : Repository<Categoria>, ICategoriaRepository
{
    public CategoriaRepository(AppDbContext context) : base(context)
    {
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