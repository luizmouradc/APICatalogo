
using APICatalogo.Controllers;
using APICatalogo.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace ApiCatalogoxUnitTests
{
    public class GetProdutoUnitTests :
        IClassFixture<ProdutosUnitTestController>
    {
        private readonly ProdutosController _controller;

        // Recebe as dependências configuradas na classe fixture
        public GetProdutoUnitTests(ProdutosUnitTestController controller)
        {
            _controller = new ProdutosController(
                controller.repository,
                NullLogger<ProdutosController>.Instance,
                controller.mapper);
        }

        // Verifica se a busca por um produto existente retorna 200 OK
        [Fact]
        public async Task GetProdutoById_Return_OkResult()
        {
            // Arrange
            var produtoId = 1;

            // Act
            var resultado = await _controller.Get(produtoId);

            // Assert
            Assert.IsType<OkObjectResult>(resultado.Result);
        }

        // Verifica se um produto inexistente retorna 404 Not Found
        [Fact]
        public async Task GetProdutoById_Return_NotFound()
        {
            // Arrange
            var produtoId = int.MaxValue;

            // Act
            var resultado = await _controller.Get(produtoId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(resultado.Result);
        }

        // Verifica se o produto retornado é do tipo ProdutoDTO
        [Fact]
        public async Task GetProdutoById_Return_ProdutoDTO()
        {
            // Arrange
            var produtoId = 1;

            // Act
            var resultado = await _controller.Get(produtoId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(
                resultado.Result);

            var produto = Assert.IsType<ProdutoDTO>(
                okResult.Value);

            Assert.Equal(produtoId, produto.ProdutoId);
        }

        // Verifica se a consulta de todos os produtos retorna 200 OK
        [Fact]
        public async Task GetProdutos_Return_OkResult()
        {
            // Act
            var resultado = await _controller.Get();

            // Assert
            Assert.IsType<OkObjectResult>(resultado.Result);
        }

        // Verifica se o retorno contém uma coleção de ProdutoDTO
        [Fact]
        public async Task GetProdutos_Return_ListOfProdutoDTO()
        {
            // Act
            var resultado = await _controller.Get();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(
                resultado.Result);

            Assert.IsAssignableFrom<IEnumerable<ProdutoDTO>>(
                okResult.Value);
        }
    }
}
