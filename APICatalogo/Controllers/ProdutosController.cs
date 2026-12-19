using APICatalogo.Models;
using APICatalogo.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace APICatalogo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProdutosController : ControllerBase
    {
        private readonly IUnitOfWork _uof;
        private readonly ILogger<ProdutosController> _logger;

        public ProdutosController(
            IUnitOfWork uof,
            ILogger<ProdutosController> logger)
        {
            _uof = uof;
            _logger = logger;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Produto>> Get()
        {
            var produtos = _uof.ProdutoRepository.GetAll();

            return Ok(produtos);
        }

        [HttpGet("filtro")]
        public ActionResult<IEnumerable<Produto>> Filtrar(
            [FromQuery] string? nome,
            [FromQuery] int? categoriaId,
            [FromQuery] decimal? precoMaximo)
        {
            if (categoriaId is <= 0 || precoMaximo is < 0)
                return BadRequest("Filtros inválidos.");

            var produtos = _uof.ProdutoRepository.FiltrarProdutos(
                nome,
                categoriaId,
                precoMaximo);

            return Ok(produtos);
        }

        [HttpGet("categoria/{id:int:min(1)}")]
        public ActionResult<IEnumerable<Produto>> GetProdutosPorCategoria(
            [FromRoute] int id)
        {
            var produtos = _uof.ProdutoRepository.GetProdutosPorCategoria(id);

            return Ok(produtos);
        }

        [HttpGet("{id:int:min(1)}", Name = "ObterProduto")]
        public ActionResult<Produto> Get([FromRoute] int id)
        {
            var produto = _uof.ProdutoRepository.Get(p => p.ProdutoId == id);

            if (produto is null)
                return NotFound("Produto não encontrado");

            return Ok(produto);
        }

        [HttpPost]
        public ActionResult Post([FromBody] Produto produto)
        {
            if (produto is null)
                return BadRequest();

            var produtoCriado = _uof.ProdutoRepository.Create(produto);

            _uof.Commit();

            _logger.LogInformation("Produto cadastrado");

            return new CreatedAtRouteResult("ObterProduto",
                new { id = produtoCriado.ProdutoId },
                produtoCriado);
        }

        [HttpPut("{id:int:min(1)}")]
        public ActionResult Put(
            [FromRoute] int id,
            [FromBody] Produto produto)
        {
            if (produto is null || id != produto.ProdutoId)
                return BadRequest();

            var produtoExistente = _uof.ProdutoRepository.Get(p => p.ProdutoId == id);

            if (produtoExistente is null)
                return NotFound("Produto não encontrado");

            var produtoAtualizado = _uof.ProdutoRepository.Update(produto);

            _uof.Commit();

            return Ok(produtoAtualizado);
        }

        [HttpDelete("{id:int:min(1)}")]
        public ActionResult Delete([FromRoute] int id)
        {
            var produto = _uof.ProdutoRepository.Get(p => p.ProdutoId == id);

            if (produto is null)
                return NotFound("Produto não localizado...");

            var produtoExcluido = _uof.ProdutoRepository.Delete(produto);

            _uof.Commit();

            return Ok(produtoExcluido);
        }
    }
}