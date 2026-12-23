using APICatalogo.Controllers;
using APICatalogo.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;

namespace ApiCatalogoxUnitTests
{
    public class PutProdutoUnitTests :
        IClassFixture<ProdutosUnitTestController>
    {
        private readonly ProdutosController _controller;

        public PutProdutoUnitTests(ProdutosUnitTestController controller)
        {
            _controller = new ProdutosController(
                controller.repository,
                NullLogger<ProdutosController>.Instance,
                controller.mapper);
        }

        // Verifica se a atualização de um produto retorna 200 OK
        [Fact]
        public async Task PutProduto_Update_Return_OkResult()
        {
            // Arrange
            var produtoId = 1;

            var produtoAtualizado = new ProdutoDTO
            {
                ProdutoId = produtoId,
                Nome = "Coca-Cola Atualizada",
                Descricao = "Refrigerante de Cola 350 ml",
                Preco = 6.50m,
                ImagemUrl = "https://example.com/cocacola.jpg",
                Estoque = 40,
                DataCadastro = DateTime.Now,
                CategoriaId = 1
            };

            // Act
            var resultado = await _controller.Put(
                produtoId, produtoAtualizado);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(resultado);

            var produto = Assert.IsType<ProdutoDTO>(okResult.Value);

            Assert.Equal(200, okResult.StatusCode);
            Assert.Equal(produtoId, produto.ProdutoId);
            Assert.Equal(produtoAtualizado.Nome, produto.Nome);
            Assert.Equal(produtoAtualizado.Preco, produto.Preco);
        }

        // Verifica se identificadores diferentes retornam 400
        [Fact]
        public async Task PutProduto_Update_Return_BadRequest()
        {
            // Arrange
            var produtoId = 1;

            var produtoAtualizado = new ProdutoDTO
            {
                ProdutoId = 2,
                Nome = "Produto Teste",
                Descricao = "Produto para teste de atualização",
                Preco = 10.00m,
                ImagemUrl = "https://example.com/produto.jpg",
                Estoque = 10,
                DataCadastro = DateTime.Now,
                CategoriaId = 1
            };

            // Act
            var resultado = await _controller.Put(
                produtoId, produtoAtualizado);

            // Assert
            Assert.IsType<BadRequestResult>(resultado);
        }
    }
}
