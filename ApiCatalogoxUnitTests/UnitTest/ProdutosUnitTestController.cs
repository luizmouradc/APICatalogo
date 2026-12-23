using APICatalogo.Context;
using APICatalogo.Repositories;
using APICatalogo.DTOs.Mappings;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Configuration;
using MySqlConnector;

namespace ApiCatalogoxUnitTests
{
    public class ProdutosUnitTestController : IDisposable
    {
        public IUnitOfWork repository;
        public IMapper mapper;

        private readonly AppDbContext _context;

        public static DbContextOptions<AppDbContext> dbContextOptions { get; }

        public static string connectionString;

        // Configura a conexão com o banco de testes
        static ProdutosUnitTestController()
        {
            var configuration = new ConfigurationBuilder()
                .AddUserSecrets<ProdutosUnitTestController>()
                .Build();

            connectionString = configuration
                .GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "Conexão de testes não configurada.");

            // Impede a execução dos testes no banco principal
            var connection = new MySqlConnectionStringBuilder(connectionString);

            if (connection.Database != "CatalogoDB_Test")
                throw new InvalidOperationException(
                    "Utilize exclusivamente o banco CatalogoDB_Test.");

            dbContextOptions = new DbContextOptionsBuilder<AppDbContext>()
                .UseMySql(connectionString,
                    ServerVersion.AutoDetect(connectionString))
                .Options;
        }

        public ProdutosUnitTestController()
        {
            // Configura o AutoMapper
            var config = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile(new ProdutoDTOMappingProfile());
            }, NullLoggerFactory.Instance);

            mapper = config.CreateMapper();

            // Inicializa o contexto e o Unit of Work
            _context = new AppDbContext(dbContextOptions);

            repository = new UnitOfWork(_context);
        }

        // Libera o contexto após a execução dos testes
        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
