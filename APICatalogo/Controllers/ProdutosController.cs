using APICatalogo.Context;
using APICatalogo.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace APICatalogo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProdutosController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ILogger<ProdutosController> _logger;

        public ProdutosController(AppDbContext context, ILogger<ProdutosController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Produto>>> Get()
        {
            var produtos = await _context.Produtos.AsNoTracking().ToListAsync();
            return Ok(produtos);
        }

        [HttpGet("filtro")]
        public async Task<ActionResult<IEnumerable<Produto>>> Filtrar(
            [FromQuery] string? nome, [FromQuery] int? categoriaId,
            [FromQuery] decimal? precoMaximo)
        {
            if (categoriaId is <= 0 || precoMaximo is < 0)
                return BadRequest("Filtros inválidos.");
            var query = _context.Produtos.AsNoTracking();
            if (!string.IsNullOrWhiteSpace(nome)) query = query.Where(p => p.Nome!.Contains(nome));
            if (categoriaId.HasValue) query = query.Where(p => p.CategoriaId == categoriaId.Value);
            if (precoMaximo.HasValue) query = query.Where(p => p.Preco <= precoMaximo.Value);
            return await query.ToListAsync();
        }

        [HttpGet("{id:int:min(1)}", Name="ObterProduto")]
        public async Task<ActionResult<Produto>> Get([FromRoute] int id)
        {
            var produto = await _context.Produtos.AsNoTracking().FirstOrDefaultAsync(p => p.ProdutoId == id);
            if (produto is null)
            {
                return NotFound("Produto não encontrado");
            }
            return produto;
        }

        [HttpPost]
        public async Task<ActionResult> Post([FromBody] Produto produto)
        {
            if(produto is null)
            {
                return BadRequest();
            }

            _context.Produtos.Add(produto);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Produto cadastrado");
            return new CreatedAtRouteResult("ObterProduto", new { id = produto.ProdutoId }, produto);
        }

        [HttpPut("{id:int:min(1)}")]
        public async Task<ActionResult> Put([FromRoute] int id, [FromBody] Produto produto)
        {
            if(id != produto.ProdutoId)
            {
                return BadRequest();
            }

            if (!await _context.Produtos.AnyAsync(p => p.ProdutoId == id))
                return NotFound();

            _context.Entry(produto).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            await _context.SaveChangesAsync();

            return Ok(produto);
        }

        [HttpDelete("{id:int:min(1)}")]
        public async Task<ActionResult> Delete([FromRoute] int id)
        {
            var produto = await _context.Produtos.FirstOrDefaultAsync(p => p.ProdutoId == id);

            if(produto is null)
            {
                return NotFound("Produto não localizado...");
            }
            _context.Produtos.Remove(produto);
            await _context.SaveChangesAsync();

            return Ok(produto);
        }
    }
}
