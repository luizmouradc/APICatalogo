using APICatalogo.Context;
using APICatalogo.Controllers;
using APICatalogo.DTOs;
using APICatalogo.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;

namespace ApiCatalogoxUnitTests
{
    public class DeleteProdutoUnitTests :
        IClassFixture<ProdutosUnitTestController>
    {
        private readonly ProdutosController _controller;
        private readonly ProdutosUnitTestController _fixture;

        public DeleteProdutoUnitTests(
            ProdutosUnitTestController controller)
        {
            _fixture = controller;

            _controller = new ProdutosController(
                controller.repository,
                NullLogger<ProdutosController>.Instance,
                controller.mapper);
        }

        // Verifica se a exclusão de um produto retorna 200 OK
        [Fact]
        public async Task DeleteProdutoById_Return_OkResult()
        {
            // Arrange
            var novoProduto = new ProdutoDTO
            {
                Nome = "Produto Teste Delete",
                Descricao = "Produto criado para teste de exclusão",
                Preco = 12.50m,
                ImagemUrl = "https://example.com/produto.jpg",
                Estoque = 10,
                DataCadastro = DateTime.Now,
                CategoriaId = 1
            };

            var cadastro = await _controller.Post(novoProduto);

            var createdResult = Assert.IsType<CreatedAtRouteResult>(
                cadastro);

            var produto = Assert.IsType<ProdutoDTO>(
                createdResult.Value);

            // Cria um novo contexto para evitar conflitos de tracking
            using var context = new AppDbContext(
                ProdutosUnitTestController.dbContextOptions);

            var controllerDelete = new ProdutosController(
                new UnitOfWork(context),
                NullLogger<ProdutosController>.Instance,
                _fixture.mapper);

            // Act
            var resultado = await controllerDelete.Delete(
                produto.ProdutoId);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(resultado.Result);

            Assert.Equal(200, okResult.StatusCode);

            // Confirma que o produto não existe mais
            var consulta = await controllerDelete.Get(
                produto.ProdutoId);

            Assert.IsType<NotFoundObjectResult>(consulta.Result);
        }

        // Verifica se um produto inexistente retorna 404
        [Fact]
        public async Task DeleteProdutoById_Return_NotFound()
        {
            // Arrange
            var produtoId = int.MaxValue;

            // Act
            var resultado = await _controller.Delete(produtoId);

            // Assert
            Assert.IsType<NotFoundObjectResult>(resultado.Result);
        }
    }
}
