using APICatalogo.Logging;
using APICatalogo.Filters;
using APICatalogo.Extensions;
using APICatalogo.Context;
using APICatalogo.Repositories;
using APICatalogo.DTOs.Mappings;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using System.Text.Json.Serialization;

// 1. Inicialização do builder
var builder = WebApplication.CreateBuilder(args);

// --- Registro de Serviços (ConfigureServices) ---
builder.Services.AddControllers(options =>
    options.Filters.Add<ApiExceptionFilter>())
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.ReferenceHandler =
            ReferenceHandler.IgnoreCycles);

builder.Services.AddOpenApi();
builder.Services.AddScoped<ApiLoggingFilter>();

// Registro do Unit of Work
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Registro do AutoMapper
builder.Services.AddAutoMapper(cfg => { },
    typeof(ProdutoDTOMappingProfile));

// Configuração do banco de dados
string mySqlConnection = builder.Configuration
    .GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Configure a conexão DefaultConnection.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(mySqlConnection,
        ServerVersion.AutoDetect(mySqlConnection)));

// 2. Construção da aplicação
builder.Logging.AddProvider(
    new CustomLoggerProvider(new CustomLoggerProviderConfiguration
    {
        Path = builder.Configuration["FileLogging:Path"] ?? "logs/api.log",
        LogLevel = LogLevel.Information
    }));

var app = builder.Build();

// --- Pipeline HTTP (Configure) ---
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.ConfigureExceptionHandler();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// 3. Inicia a API
app.Run();