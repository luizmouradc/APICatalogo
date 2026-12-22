using APICatalogo.DTOs;
using APICatalogo.Models;
using AutoMapper;
using APICatalogo.Filters;
using APICatalogo.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using APICatalogo.Pagination;
using X.PagedList;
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
        public async Task<ActionResult<IEnumerable<CategoriaProdutosDTO>>> GetCategoriaProdutos()
        {
            var categorias = await _uof.CategoriaRepository.GetCategoriasProdutosAsync();

            var categoriasDTO = _mapper
                .Map<IEnumerable<CategoriaProdutosDTO>>(categorias);

            return Ok(categoriasDTO);
        }

        [EnableCors("PoliticaCORS1")]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoriaDTO>>> Get()
        {
            var categorias = await _uof.CategoriaRepository.GetAllAsync();

            var categoriasDTO = _mapper.Map<IEnumerable<CategoriaDTO>>(categorias);

            return Ok(categoriasDTO);
        }

        [HttpGet("pagination")]
        public async Task<ActionResult<IEnumerable<CategoriaDTO>>> GetCategorias(
            [FromQuery] CategoriasParameters categoriasParams)
        {
            var categorias = await _uof.CategoriaRepository
                .GetCategoriasAsync(categoriasParams);

            return ObterCategorias(categorias);
        }

        [HttpGet("filter/nome/pagination")]
        public async Task<ActionResult<IEnumerable<CategoriaDTO>>> GetCategoriasFiltroNome(
            [FromQuery] CategoriasFiltroNome categoriasFiltroParams)
        {
            var categorias = await _uof.CategoriaRepository
                .GetCategoriasFiltroNomeAsync(categoriasFiltroParams);

            return ObterCategorias(categorias);
        }

        private ActionResult<IEnumerable<CategoriaDTO>> ObterCategorias(
            IPagedList<Categoria> categorias)
        {
            var metadata = new
            {
                TotalCount = categorias.TotalItemCount,
                categorias.PageSize,
                CurrentPage = categorias.PageNumber,
                TotalPages = categorias.PageCount,
                HasNext = categorias.HasNextPage,
                HasPrevious = categorias.HasPreviousPage
            };

            Response.Headers["X-Pagination"] =
                JsonConvert.SerializeObject(metadata);

            var categoriasDTO = _mapper
                .Map<IEnumerable<CategoriaDTO>>(categorias);

            return Ok(categoriasDTO);
        }

        [EnableCors("PoliticaCORS1")]
        [HttpGet("{id:int:min(1)}", Name = "ObterCategoria")]
        public async Task<ActionResult<CategoriaDTO>> Get([FromRoute] int id)
        {
            var categoria = await _uof.CategoriaRepository.GetAsync(c => c.CategoriaId == id);

            if (categoria is null)
                return NotFound("Categoria não encontrada...");

            return Ok(_mapper.Map<CategoriaDTO>(categoria));
        }

        [HttpPost]
        public async Task<ActionResult> Post([FromBody] CategoriaDTO categoriaDTO)
        {
            if (categoriaDTO is null)
                return BadRequest();

            var categoria = _mapper.Map<Categoria>(categoriaDTO);

            categoria.CategoriaId = 0;

            var categoriaCriada = _uof.CategoriaRepository.Create(categoria);

            await _uof.CommitAsync();

            _logger.LogInformation("Categoria cadastrada");

            var categoriaCriadaDTO = _mapper.Map<CategoriaDTO>(categoriaCriada);

            return new CreatedAtRouteResult("ObterCategoria",
                new { id = categoriaCriadaDTO.CategoriaId },
                categoriaCriadaDTO);
        }

        [HttpPut("{id:int:min(1)}")]
        public async Task<ActionResult> Put(
            [FromRoute] int id,
            [FromBody] CategoriaDTO categoriaDTO)
        {
            if (categoriaDTO is null || id != categoriaDTO.CategoriaId)
                return BadRequest();

            var categoriaExistente = await _uof.CategoriaRepository
                .GetAsync(c => c.CategoriaId == id);

            if (categoriaExistente is null)
                return NotFound();

            var categoria = _mapper.Map<Categoria>(categoriaDTO);

            var categoriaAtualizada = _uof.CategoriaRepository.Update(categoria);

            await _uof.CommitAsync();

            return Ok(_mapper.Map<CategoriaDTO>(categoriaAtualizada));
        }

        [EnableCors("PoliticaCORS2")]
        [HttpDelete("{id:int:min(1)}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<ActionResult<CategoriaDTO>> Delete([FromRoute] int id)
        {
            var categoria = await _uof.CategoriaRepository.GetAsync(c => c.CategoriaId == id);

            if (categoria is null)
                return NotFound("Categoria não encontrada...");

            var categoriaExcluida = _uof.CategoriaRepository.Delete(categoria);

            await _uof.CommitAsync();

            return Ok(_mapper.Map<CategoriaDTO>(categoriaExcluida));
        }
    }
}
