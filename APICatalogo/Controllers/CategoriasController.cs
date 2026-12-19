using APICatalogo.DTOs;
using APICatalogo.Models;
using AutoMapper;
using APICatalogo.Filters;
using APICatalogo.Repositories;
using Microsoft.AspNetCore.Mvc;
using APICatalogo.Pagination;
using Newtonsoft.Json;

namespace APICatalogo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ServiceFilter(typeof(ApiLoggingFilter))]
    public class CategoriasController : ControllerBase
    {
        private readonly IUnitOfWork _uof;
        private readonly ILogger<CategoriasController> _logger;
        private readonly IMapper _mapper;

        public CategoriasController(
            IUnitOfWork uof,
            ILogger<CategoriasController> logger,
            IMapper mapper)
        {
            _uof = uof;
            _logger = logger;
            _mapper = mapper;
        }

        [HttpGet("produtos")]
        public ActionResult<IEnumerable<CategoriaProdutosDTO>> GetCategoriaProdutos()
        {
            var categorias = _uof.CategoriaRepository.GetCategoriasProdutos();

            var categoriasDTO = _mapper
                .Map<IEnumerable<CategoriaProdutosDTO>>(categorias);

            return Ok(categoriasDTO);
        }

        [HttpGet]
        public ActionResult<IEnumerable<CategoriaDTO>> Get()
        {
            var categorias = _uof.CategoriaRepository.GetAll();

            var categoriasDTO = _mapper.Map<IEnumerable<CategoriaDTO>>(categorias);

            return Ok(categoriasDTO);
        }

        [HttpGet("pagination")]
        public ActionResult<IEnumerable<CategoriaDTO>> GetCategorias(
            [FromQuery] CategoriasParameters categoriasParams)
        {
            var categorias = _uof.CategoriaRepository
                .GetCategorias(categoriasParams);

            return ObterCategorias(categorias);
        }

        [HttpGet("filter/nome/pagination")]
        public ActionResult<IEnumerable<CategoriaDTO>> GetCategoriasFiltroNome(
            [FromQuery] CategoriasFiltroNome categoriasFiltroParams)
        {
            var categorias = _uof.CategoriaRepository
                .GetCategoriasFiltroNome(categoriasFiltroParams);

            return ObterCategorias(categorias);
        }

        private ActionResult<IEnumerable<CategoriaDTO>> ObterCategorias(
            PagedList<Categoria> categorias)
        {
            var metadata = new
            {
                categorias.TotalCount,
                categorias.PageSize,
                categorias.CurrentPage,
                categorias.TotalPages,
                categorias.HasNext,
                categorias.HasPrevious
            };

            Response.Headers["X-Pagination"] =
                JsonConvert.SerializeObject(metadata);

            var categoriasDTO = _mapper
                .Map<IEnumerable<CategoriaDTO>>(categorias);

            return Ok(categoriasDTO);
        }

        [HttpGet("{id:int:min(1)}", Name = "ObterCategoria")]
        public ActionResult<CategoriaDTO> Get([FromRoute] int id)
        {
            var categoria = _uof.CategoriaRepository.Get(c => c.CategoriaId == id);

            if (categoria is null)
                return NotFound("Categoria não encontrada...");

            return Ok(_mapper.Map<CategoriaDTO>(categoria));
        }

        [HttpPost]
        public ActionResult Post([FromBody] CategoriaDTO categoriaDTO)
        {
            if (categoriaDTO is null)
                return BadRequest();

            var categoria = _mapper.Map<Categoria>(categoriaDTO);

            categoria.CategoriaId = 0;

            var categoriaCriada = _uof.CategoriaRepository.Create(categoria);

            _uof.Commit();

            _logger.LogInformation("Categoria cadastrada");

            var categoriaCriadaDTO = _mapper.Map<CategoriaDTO>(categoriaCriada);

            return new CreatedAtRouteResult("ObterCategoria",
                new { id = categoriaCriadaDTO.CategoriaId },
                categoriaCriadaDTO);
        }

        [HttpPut("{id:int:min(1)}")]
        public ActionResult Put(
            [FromRoute] int id,
            [FromBody] CategoriaDTO categoriaDTO)
        {
            if (categoriaDTO is null || id != categoriaDTO.CategoriaId)
                return BadRequest();

            var categoriaExistente = _uof.CategoriaRepository
                .Get(c => c.CategoriaId == id);

            if (categoriaExistente is null)
                return NotFound();

            var categoria = _mapper.Map<Categoria>(categoriaDTO);

            var categoriaAtualizada = _uof.CategoriaRepository.Update(categoria);

            _uof.Commit();

            return Ok(_mapper.Map<CategoriaDTO>(categoriaAtualizada));
        }

        [HttpDelete("{id:int:min(1)}")]
        public ActionResult<CategoriaDTO> Delete([FromRoute] int id)
        {
            var categoria = _uof.CategoriaRepository.Get(c => c.CategoriaId == id);

            if (categoria is null)
                return NotFound("Categoria não encontrada...");

            var categoriaExcluida = _uof.CategoriaRepository.Delete(categoria);

            _uof.Commit();

            return Ok(_mapper.Map<CategoriaDTO>(categoriaExcluida));
        }
    }
}