
using APICatalogo.DTOs;
using APICatalogo.Models;
using APICatalogo.Repositories;
using AutoMapper;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using APICatalogo.Pagination;
using X.PagedList;
using Newtonsoft.Json;

namespace APICatalogo.Controllers
{
    /// <summary>
    /// Gerencia o cadastro, a consulta, a atualização
    /// e a exclusão dos produtos do catálogo.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class ProdutosController : ControllerBase
    {
        private readonly IUnitOfWork _uof;
        private readonly ILogger<ProdutosController> _logger;
        private readonly IMapper _mapper;

        public ProdutosController(
            IUnitOfWork uof,
            ILogger<ProdutosController> logger,
            IMapper mapper)
        {
            _uof = uof;
            _logger = logger;
            _mapper = mapper;
        }

        /// <summary>
        /// Obtém todos os produtos cadastrados.
        /// </summary>
        /// <remarks>
        /// Requer autenticação e permissão da política UserOnly.
        /// </remarks>
        /// <returns>Lista de produtos.</returns>
        /// <response code="200">Consulta realizada com sucesso.</response>
        /// <response code="401">Usuário não autenticado.</response>
        /// <response code="403">Usuário sem permissão.</response>
        [HttpGet]
        [Authorize(Policy = "UserOnly")]
        [ProducesResponseType(typeof(IEnumerable<ProdutoDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<IEnumerable<ProdutoDTO>>> Get()
        {
            var produtos = await _uof.ProdutoRepository.GetAllAsync();

            var produtosDTO = _mapper.Map<IEnumerable<ProdutoDTO>>(produtos);

            return Ok(produtosDTO);
        }

        /// <summary>
        /// Obtém os produtos de forma paginada.
        /// </summary>
        /// <remarks>
        /// Permite consultar os produtos em páginas.
        /// As informações de paginação são retornadas
        /// no cabeçalho X-Pagination da resposta.
        /// </remarks>
        /// <param name="produtosParams">Parâmetros de paginação.</param>
        /// <returns>Lista paginada de produtos.</returns>
        /// <response code="200">Consulta realizada com sucesso.</response>
        /// <response code="400">Parâmetros inválidos.</response>
        [HttpGet("pagination")]
        [ProducesResponseType(typeof(IEnumerable<ProdutoDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<ProdutoDTO>>> GetProdutos(
            [FromQuery] ProdutosParameters produtosParams)
        {
            var produtos = await _uof.ProdutoRepository
                .GetProdutosAsync(produtosParams);

            return ObterProdutos(produtos);
        }

        /// <summary>
        /// Obtém produtos filtrados pelo preço e paginados.
        /// </summary>
        /// <remarks>
        /// Permite consultar produtos utilizando critérios de preço
        /// e retornar os resultados de forma paginada.
        /// Os metadados são retornados no cabeçalho X-Pagination.
        /// </remarks>
        /// <param name="produtosFiltroParams">
        /// Parâmetros de filtragem por preço e paginação.
        /// </param>
        /// <returns>Lista paginada de produtos filtrados.</returns>
        /// <response code="200">Consulta realizada com sucesso.</response>
        /// <response code="400">Parâmetros inválidos.</response>
        [HttpGet("filter/preco/pagination")]
        [ProducesResponseType(typeof(IEnumerable<ProdutoDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<ProdutoDTO>>> GetProdutosFiltroPreco(
            [FromQuery] ProdutosFiltroPreco produtosFiltroParams)
        {
            var produtos = await _uof.ProdutoRepository
                .GetProdutosFiltroPrecoAsync(produtosFiltroParams);

            return ObterProdutos(produtos);
        }

        /// <summary>
        /// Formata o resultado paginado dos produtos.
        /// </summary>
        /// <param name="produtos">Lista paginada de produtos.</param>
        /// <returns>Produtos convertidos em DTOs.</returns>
        private ActionResult<IEnumerable<ProdutoDTO>> ObterProdutos(
            IPagedList<Produto> produtos)
        {
            var metadata = new
            {
                TotalCount = produtos.TotalItemCount,
                produtos.PageSize,
                CurrentPage = produtos.PageNumber,
                TotalPages = produtos.PageCount,
                HasNext = produtos.HasNextPage,
                HasPrevious = produtos.HasPreviousPage
            };

            Response.Headers["X-Pagination"] =
                JsonConvert.SerializeObject(metadata);

            var produtosDTO = _mapper
                .Map<IEnumerable<ProdutoDTO>>(produtos);

            return Ok(produtosDTO);
        }

        /// <summary>
        /// Filtra os produtos por nome, categoria e preço máximo.
        /// </summary>
        /// <remarks>
        /// Os filtros são opcionais e podem ser combinados.
        /// O identificador da categoria deve ser maior que zero
        /// e o preço máximo não pode ser negativo.
        /// </remarks>
        /// <param name="nome">Nome do produto.</param>
        /// <param name="categoriaId">Identificador da categoria.</param>
        /// <param name="precoMaximo">Preço máximo do produto.</param>
        /// <returns>Lista de produtos que atendem aos filtros.</returns>
        /// <response code="200">Consulta realizada com sucesso.</response>
        /// <response code="400">Filtros inválidos.</response>
        [HttpGet("filtro")]
        [ProducesResponseType(typeof(IEnumerable<ProdutoDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<IEnumerable<ProdutoDTO>>> Filtrar(
            [FromQuery] string? nome,
            [FromQuery] int? categoriaId,
            [FromQuery] decimal? precoMaximo)
        {
            if (categoriaId is <= 0 || precoMaximo is < 0)
                return BadRequest("Filtros inválidos.");

            var produtos = await _uof.ProdutoRepository.FiltrarProdutosAsync(
                nome,
                categoriaId,
                precoMaximo);

            var produtosDTO = _mapper.Map<IEnumerable<ProdutoDTO>>(produtos);

            return Ok(produtosDTO);
        }

        /// <summary>
        /// Obtém os produtos de uma determinada categoria.
        /// </summary>
        /// <param name="id">Identificador da categoria.</param>
        /// <returns>Lista de produtos associados à categoria.</returns>
        /// <response code="200">Consulta realizada com sucesso.</response>
        [HttpGet("categoria/{id:int:min(1)}")]
        [ProducesResponseType(typeof(IEnumerable<ProdutoDTO>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ProdutoDTO>>> GetProdutosPorCategoria(
            [FromRoute] int id)
        {
            var produtos = await _uof.ProdutoRepository.GetProdutosPorCategoriaAsync(id);

            var produtosDTO = _mapper.Map<IEnumerable<ProdutoDTO>>(produtos);

            return Ok(produtosDTO);
        }

        /// <summary>
        /// Obtém um produto pelo seu identificador.
        /// </summary>
        /// <param name="id">Identificador do produto.</param>
        /// <returns>Produto correspondente ao identificador informado.</returns>
        /// <response code="200">Produto encontrado com sucesso.</response>
        /// <response code="404">Produto não encontrado.</response>
        [HttpGet("{id:int:min(1)}", Name = "ObterProduto")]
        [ProducesResponseType(typeof(ProdutoDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ProdutoDTO>> Get([FromRoute] int id)
        {
            var produto = await _uof.ProdutoRepository.GetAsync(p => p.ProdutoId == id);

            if (produto is null)
                return NotFound("Produto não encontrado");

            var produtoDTO = _mapper.Map<ProdutoDTO>(produto);

            return Ok(produtoDTO);
        }

        /// <summary>
        /// Cadastra um novo produto.
        /// </summary>
        /// <remarks>
        /// Cria um produto no banco de dados e retorna
        /// os dados cadastrados e a localização do novo recurso.
        /// O identificador é gerado automaticamente.
        /// </remarks>
        /// <param name="produtoDTO">Dados do produto a ser cadastrado.</param>
        /// <returns>Produto criado.</returns>
        /// <response code="201">Produto cadastrado com sucesso.</response>
        /// <response code="400">Dados do produto inválidos.</response>
        [HttpPost]
        [ProducesResponseType(typeof(ProdutoDTO), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult> Post([FromBody] ProdutoDTO produtoDTO)
        {
            if (produtoDTO is null)
                return BadRequest();

            var produto = _mapper.Map<Produto>(produtoDTO);

            produto.ProdutoId = 0;

            var produtoCriado = _uof.ProdutoRepository.Create(produto);

            await _uof.CommitAsync();

            _logger.LogInformation("Produto cadastrado");

            var produtoCriadoDTO = _mapper.Map<ProdutoDTO>(produtoCriado);

            return new CreatedAtRouteResult("ObterProduto",
                new { id = produtoCriadoDTO.ProdutoId },
                produtoCriadoDTO);
        }

        /// <summary>
        /// Atualiza um produto existente.
        /// </summary>
        /// <remarks>
        /// O identificador informado na rota deve corresponder
        /// ao identificador presente no corpo da requisição.
        /// </remarks>
        /// <param name="id">Identificador do produto.</param>
        /// <param name="produtoDTO">Novos dados do produto.</param>
        /// <returns>Produto atualizado.</returns>
        /// <response code="200">Produto atualizado com sucesso.</response>
        /// <response code="400">Dados inválidos ou identificadores diferentes.</response>
        /// <response code="404">Produto não encontrado.</response>
        [HttpPut("{id:int:min(1)}")]
        [ProducesResponseType(typeof(ProdutoDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Put(
            [FromRoute] int id,
            [FromBody] ProdutoDTO produtoDTO)
        {
            if (produtoDTO is null || id != produtoDTO.ProdutoId)
                return BadRequest();

            var produtoExistente = await _uof.ProdutoRepository.GetAsync(p => p.ProdutoId == id);

            if (produtoExistente is null)
                return NotFound("Produto não encontrado");

            var produto = _mapper.Map<Produto>(produtoDTO);

            var produtoAtualizado = _uof.ProdutoRepository.Update(produto);

            await _uof.CommitAsync();

            var produtoAtualizadoDTO = _mapper.Map<ProdutoDTO>(produtoAtualizado);

            return Ok(produtoAtualizadoDTO);
        }

        /// <summary>
        /// Atualiza parcialmente um produto existente.
        /// </summary>
        /// <remarks>
        /// Utiliza JSON Patch para modificar propriedades específicas
        /// do produto sem substituir todos os seus dados.
        /// O documento deve conter pelo menos uma operação válida.
        /// O Content-Type deve ser application/json-patch+json.
        /// </remarks>
        /// <param name="id">Identificador do produto.</param>
        /// <param name="patchDoc">Documento JSON Patch com as alterações.</param>
        /// <returns>Dados do produto após a atualização parcial.</returns>
        /// <response code="200">Produto atualizado parcialmente com sucesso.</response>
        /// <response code="400">Documento PATCH ou dados inválidos.</response>
        /// <response code="404">Produto não encontrado.</response>
        /// <response code="415">Tipo de conteúdo não suportado.</response>
        [HttpPatch("{id:int:min(1)}")]
        [Consumes("application/json-patch+json")]
        [ProducesResponseType(typeof(ProdutoDTOUpdateResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status415UnsupportedMediaType)]
        public async Task<ActionResult<ProdutoDTOUpdateResponse>> Patch(
            [FromRoute] int id,
            [FromBody] JsonPatchDocument<ProdutoDTOUpdateRequest> patchDoc)
        {
            if (patchDoc is null)
                return BadRequest("Documento PATCH inválido.");

            if (patchDoc.Operations.Count == 0)
                return BadRequest("Nenhuma alteração informada.");

            var produto = await _uof.ProdutoRepository.GetAsync(p => p.ProdutoId == id);

            if (produto is null)
                return NotFound("Produto não encontrado");

            var produtoUpdateRequest =
                _mapper.Map<ProdutoDTOUpdateRequest>(produto);

            patchDoc.ApplyTo(produtoUpdateRequest, ModelState);

            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            if (!TryValidateModel(produtoUpdateRequest))
                return ValidationProblem(ModelState);

            _mapper.Map(produtoUpdateRequest, produto);

            var produtoAtualizado = _uof.ProdutoRepository.Update(produto);

            await _uof.CommitAsync();

            _logger.LogInformation(
                "Produto {ProdutoId} atualizado parcialmente", id);

            var produtoUpdateResponse =
                _mapper.Map<ProdutoDTOUpdateResponse>(produtoAtualizado);

            return Ok(produtoUpdateResponse);
        }

        /// <summary>
        /// Exclui um produto pelo seu identificador.
        /// </summary>
        /// <param name="id">Identificador do produto a ser excluído.</param>
        /// <returns>Dados do produto excluído.</returns>
        /// <response code="200">Produto excluído com sucesso.</response>
        /// <response code="404">Produto não encontrado.</response>
        [HttpDelete("{id:int:min(1)}")]
        [ProducesResponseType(typeof(ProdutoDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ProdutoDTO>> Delete([FromRoute] int id)
        {
            var produto = await _uof.ProdutoRepository.GetAsync(p => p.ProdutoId == id);

            if (produto is null)
                return NotFound("Produto não localizado...");

            var produtoExcluido = _uof.ProdutoRepository.Delete(produto);

            await _uof.CommitAsync();

            var produtoExcluidoDTO = _mapper.Map<ProdutoDTO>(produtoExcluido);

            return Ok(produtoExcluidoDTO);
        }
    }
}
