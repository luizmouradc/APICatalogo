using APICatalogo.Filters;
using APICatalogo.Models;
using APICatalogo.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace APICatalogo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ServiceFilter(typeof(ApiLoggingFilter))]
    public class CategoriasController : ControllerBase
    {
        private readonly IUnitOfWork _uof;
        private readonly ILogger<CategoriasController> _logger;

        public CategoriasController(
            IUnitOfWork uof,
            ILogger<CategoriasController> logger)
        {
            _uof = uof;
            _logger = logger;
        }

        [HttpGet("produtos")]
        public ActionResult<IEnumerable<Categoria>> GetCategoriaProdutos()
        {
            var categorias = _uof.CategoriaRepository.GetCategoriasProdutos();

            return Ok(categorias);
        }

        [HttpGet]
        public ActionResult<IEnumerable<Categoria>> Get()
        {
            var categorias = _uof.CategoriaRepository.GetAll();

            return Ok(categorias);
        }

        [HttpGet("{id:int:min(1)}", Name = "ObterCategoria")]
        public ActionResult<Categoria> Get([FromRoute] int id)
        {
            var categoria = _uof.CategoriaRepository.Get(c => c.CategoriaId == id);

            if (categoria is null)
                return NotFound("Categoria não encontrada...");

            return Ok(categoria);
        }

        [HttpPost]
        public ActionResult Post([FromBody] Categoria categoria)
        {
            if (categoria is null)
                return BadRequest();

            var categoriaCriada = _uof.CategoriaRepository.Create(categoria);

            _uof.Commit();

            _logger.LogInformation("Categoria cadastrada");

            return new CreatedAtRouteResult("ObterCategoria",
                new { id = categoriaCriada.CategoriaId },
                categoriaCriada);
        }

        [HttpPut("{id:int:min(1)}")]
        public ActionResult Put(
            [FromRoute] int id,
            [FromBody] Categoria categoria)
        {
            if (categoria is null || id != categoria.CategoriaId)
                return BadRequest();

            var categoriaExistente = _uof.CategoriaRepository.Get(c => c.CategoriaId == id);

            if (categoriaExistente is null)
                return NotFound();

            var categoriaAtualizada = _uof.CategoriaRepository.Update(categoria);

            _uof.Commit();

            return Ok(categoriaAtualizada);
        }

        [HttpDelete("{id:int:min(1)}")]
        public ActionResult<Categoria> Delete([FromRoute] int id)
        {
            var categoria = _uof.CategoriaRepository.Get(c => c.CategoriaId == id);

            if (categoria is null)
                return NotFound("Categoria não encontrada...");

            var categoriaExcluida = _uof.CategoriaRepository.Delete(categoria);

            _uof.Commit();

            return Ok(categoriaExcluida);
        }
    }
}