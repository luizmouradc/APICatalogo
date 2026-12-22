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
    [Route("api/[controller]")]
    [ApiController]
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

        [HttpGet]
        [Authorize(Policy = "UserOnly")]
        public async Task<ActionResult<IEnumerable<ProdutoDTO>>> Get()
        {
            var produtos = await _uof.ProdutoRepository.GetAllAsync();

            var produtosDTO = _mapper.Map<IEnumerable<ProdutoDTO>>(produtos);

            return Ok(produtosDTO);
        }

        [HttpGet("pagination")]
        public async Task<ActionResult<IEnumerable<ProdutoDTO>>> GetProdutos(
            [FromQuery] ProdutosParameters produtosParams)
        {
            var produtos = await _uof.ProdutoRepository
                .GetProdutosAsync(produtosParams);

            return ObterProdutos(produtos);
        }

        [HttpGet("filter/preco/pagination")]
        public async Task<ActionResult<IEnumerable<ProdutoDTO>>> GetProdutosFiltroPreco(
            [FromQuery] ProdutosFiltroPreco produtosFiltroParams)
        {
            var produtos = await _uof.ProdutoRepository
                .GetProdutosFiltroPrecoAsync(produtosFiltroParams);

            return ObterProdutos(produtos);
        }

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

        [HttpGet("filtro")]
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

        [HttpGet("categoria/{id:int:min(1)}")]
        public async Task<ActionResult<IEnumerable<ProdutoDTO>>> GetProdutosPorCategoria(
            [FromRoute] int id)
        {
            var produtos = await _uof.ProdutoRepository.GetProdutosPorCategoriaAsync(id);

            var produtosDTO = _mapper.Map<IEnumerable<ProdutoDTO>>(produtos);

            return Ok(produtosDTO);
        }

        [HttpGet("{id:int:min(1)}", Name = "ObterProduto")]
        public async Task<ActionResult<ProdutoDTO>> Get([FromRoute] int id)
        {
            var produto = await _uof.ProdutoRepository.GetAsync(p => p.ProdutoId == id);

            if (produto is null)
                return NotFound("Produto não encontrado");

            var produtoDTO = _mapper.Map<ProdutoDTO>(produto);

            return Ok(produtoDTO);
        }

        [HttpPost]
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

        [HttpPut("{id:int:min(1)}")]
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

        [HttpPatch("{id:int:min(1)}")]
        [Consumes("application/json-patch+json")]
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

        [HttpDelete("{id:int:min(1)}")]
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
