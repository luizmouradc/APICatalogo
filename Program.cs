using Scalar.AspNetCore;

// 1. Inicialização do builder
var builder = WebApplication.CreateBuilder(args);

// --- Registro de Serviços (ConfigureServices) ---
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// 2. Construção da aplicação
var app = builder.Build();

// --- Pipeline HTTP (Configure) ---
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(); // Interface visual da API (/scalar/v1)
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

// 3. Inicia a API
app.Run();
