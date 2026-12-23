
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
    /// <summary>
    /// Gerencia as categorias e suas relações com os produtos.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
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

        /// <summary>
        /// Obtém todas as categorias com seus respectivos produtos.
        /// </summary>
        /// <remarks>
        /// Retorna as categorias juntamente com os produtos
        /// associados a cada uma delas.
        /// </remarks>
        /// <returns>Lista de categorias com seus produtos.</returns>
        /// <response code="200">Consulta realizada com sucesso.</response>
        [HttpGet("produtos")]
        [ProducesResponseType(typeof(IEnumerable<CategoriaProdutosDTO>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<CategoriaProdutosDTO>>> GetCategoriaProdutos()
        {
            var categorias = await _uof.CategoriaRepository.GetCategoriasProdutosAsync();

            var categoriasDTO = _mapper
                .Map<IEnumerable<CategoriaProdutosDTO>>(categorias);

            return Ok(categoriasDTO);
        }

        /// <summary>
        /// Obtém todas as categorias cadastradas.
        /// </summary>
        /// <returns>Lista de categorias.</returns>
        /// <response code="200">Consulta realizada com sucesso.</response>
        [EnableCors("PoliticaCORS1")]
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<CategoriaDTO>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<CategoriaDTO>>> Get()
        {
            var categorias = await _uof.CategoriaRepository.GetAllAsync();

            var categoriasDTO = _mapper.Map<IEnumerable<CategoriaDTO>>(categorias);

            return Ok(categoriasDTO);
        }

        /// <summary>
        /// Obtém as categorias de forma paginada.
        /// </summary>
        /// <remarks>
        /// Permite consultar as categorias em páginas.
        /// As informações de paginação são retornadas
        /// no cabeçalho X-Pagination da resposta.
        /// </remarks>
        /// <param name="categoriasParams">Parâmetros de paginação.</param>
        /// <returns>Lista paginada de categorias.</returns>
        /// <response code="200">Consulta realizada com sucesso.</response>
        /// <response code="400">Parâmetros inválidos.</response>
        [HttpGet("pagination")]
        [ProducesResponseType(typeof(IEnumerable<CategoriaDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<CategoriaDTO>>> GetCategorias(
            [FromQuery] CategoriasParameters categoriasParams)
        {
            var categorias = await _uof.CategoriaRepository
                .GetCategoriasAsync(categoriasParams);

            return ObterCategorias(categorias);
        }

        /// <summary>
        /// Obtém categorias filtradas pelo nome e paginadas.
        /// </summary>
        /// <remarks>
        /// Permite pesquisar categorias pelo nome e retornar
        /// os resultados de forma paginada.
        /// Os metadados são retornados no cabeçalho X-Pagination.
        /// </remarks>
        /// <param name="categoriasFiltroParams">
        /// Parâmetros de filtragem por nome e paginação.
        /// </param>
        /// <returns>Lista paginada de categorias filtradas.</returns>
        /// <response code="200">Consulta realizada com sucesso.</response>
        /// <response code="400">Parâmetros inválidos.</response>
        [HttpGet("filter/nome/pagination")]
        [ProducesResponseType(typeof(IEnumerable<CategoriaDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<CategoriaDTO>>> GetCategoriasFiltroNome(
            [FromQuery] CategoriasFiltroNome categoriasFiltroParams)
        {
            var categorias = await _uof.CategoriaRepository
                .GetCategoriasFiltroNomeAsync(categoriasFiltroParams);

            return ObterCategorias(categorias);
        }

        /// <summary>
        /// Formata o resultado paginado das categorias.
        /// </summary>
        /// <param name="categorias">Lista paginada de categorias.</param>
        /// <returns>Categorias convertidas em DTOs.</returns>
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

        /// <summary>
        /// Obtém uma categoria pelo seu identificador.
        /// </summary>
        /// <param name="id">Identificador da categoria.</param>
        /// <returns>Categoria correspondente ao identificador informado.</returns>
        /// <response code="200">Categoria encontrada com sucesso.</response>
        /// <response code="404">Categoria não encontrada.</response>
        [EnableCors("PoliticaCORS1")]
        [HttpGet("{id:int:min(1)}", Name = "ObterCategoria")]
        [ProducesResponseType(typeof(CategoriaDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CategoriaDTO>> Get([FromRoute] int id)
        {
            var categoria = await _uof.CategoriaRepository.GetAsync(c => c.CategoriaId == id);

            if (categoria is null)
                return NotFound("Categoria não encontrada...");

            return Ok(_mapper.Map<CategoriaDTO>(categoria));
        }

        /// <summary>
        /// Cadastra uma nova categoria.
        /// </summary>
        /// <remarks>
        /// Cria uma categoria no banco de dados e retorna
        /// os dados cadastrados e a localização do novo recurso.
        /// O identificador é gerado automaticamente.
        /// </remarks>
        /// <param name="categoriaDTO">Dados da categoria a ser cadastrada.</param>
        /// <returns>Categoria criada.</returns>
        /// <response code="201">Categoria cadastrada com sucesso.</response>
        /// <response code="400">Dados da categoria inválidos.</response>
        [HttpPost]
        [ProducesResponseType(typeof(CategoriaDTO), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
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

        /// <summary>
        /// Atualiza uma categoria existente.
        /// </summary>
        /// <remarks>
        /// O identificador informado na rota deve corresponder
        /// ao identificador presente no corpo da requisição.
        /// </remarks>
        /// <param name="id">Identificador da categoria.</param>
        /// <param name="categoriaDTO">Novos dados da categoria.</param>
        /// <returns>Categoria atualizada.</returns>
        /// <response code="200">Categoria atualizada com sucesso.</response>
        /// <response code="400">Dados inválidos ou identificadores diferentes.</response>
        /// <response code="404">Categoria não encontrada.</response>
        [HttpPut("{id:int:min(1)}")]
        [ProducesResponseType(typeof(CategoriaDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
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

        /// <summary>
        /// Exclui uma categoria pelo seu identificador.
        /// </summary>
        /// <remarks>
        /// Remove a categoria do banco de dados.
        /// Requer autenticação e permissão da política AdminOnly.
        /// </remarks>
        /// <param name="id">Identificador da categoria a ser excluída.</param>
        /// <returns>Dados da categoria excluída.</returns>
        /// <response code="200">Categoria excluída com sucesso.</response>
        /// <response code="401">Usuário não autenticado.</response>
        /// <response code="403">Usuário sem permissão.</response>
        /// <response code="404">Categoria não encontrada.</response>
        [EnableCors("PoliticaCORS2")]
        [HttpDelete("{id:int:min(1)}")]
        [Authorize(Policy = "AdminOnly")]
        [ProducesResponseType(typeof(CategoriaDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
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
