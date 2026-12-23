using APICatalogo.Controllers;
using APICatalogo.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;

namespace ApiCatalogoxUnitTests
{
    public class PostProdutoUnitTests :
        IClassFixture<ProdutosUnitTestController>
    {
        private readonly ProdutosController _controller;

        public PostProdutoUnitTests(ProdutosUnitTestController controller)
        {
            _controller = new ProdutosController(
                controller.repository,
                NullLogger<ProdutosController>.Instance,
                controller.mapper);
        }

        // Verifica se o cadastro de um produto retorna 201 Created
        [Fact]
        public async Task PostProduto_Return_CreatedStatusCode()
        {
            // Arrange
            var novoProduto = new ProdutoDTO
            {
                Nome = "Produto Teste xUnit",
                Descricao = "Produto criado durante o teste POST",
                Preco = 15.90m,
                ImagemUrl = "https://example.com/produto.jpg",
                Estoque = 10,
                DataCadastro = DateTime.Now,
                CategoriaId = 1
            };

            // Act
            var resultado = await _controller.Post(novoProduto);

            // Assert
            var createdResult = Assert.IsType<CreatedAtRouteResult>(
                resultado);

            var produto = Assert.IsType<ProdutoDTO>(
                createdResult.Value);

            Assert.Equal(201, createdResult.StatusCode);
            Assert.True(produto.ProdutoId > 0);
            Assert.Equal(novoProduto.Nome, produto.Nome);
        }

        // Verifica se o envio de um produto nulo retorna 400
        [Fact]
        public async Task PostProduto_Return_BadRequest()
        {
            // Arrange
            ProdutoDTO? produto = null;

            // Act
            var resultado = await _controller.Post(produto!);

            // Assert
            Assert.IsType<BadRequestResult>(resultado);
        }
    }
}
