
using APICatalogo.Logging;
using APICatalogo.Filters;
using APICatalogo.Extensions;
using APICatalogo.Context;
using APICatalogo.Repositories;
using APICatalogo.DTOs.Mappings;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using APICatalogo.Models;
using APICatalogo.Services;
using Asp.Versioning;

// 1. Inicialização do builder
var builder = WebApplication.CreateBuilder(args);

// Configuração das políticas de CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("PoliticaCORS1", policy =>
    {
        policy.WithOrigins("http://www.apirequest.io",
                           "http://macoratti.net")
              .WithMethods("GET");
    });

    options.AddPolicy("PoliticaCORS2", policy =>
    {
        policy.WithOrigins("http://www.apirequest.io")
              .WithMethods("GET", "DELETE");
    });
});

// --- Registro de Serviços (ConfigureServices) ---
builder.Services.AddControllers(options =>
    options.Filters.Add<ApiExceptionFilter>())
    .AddNewtonsoftJson(options =>
        options.SerializerSettings.ReferenceLoopHandling =
            ReferenceLoopHandling.Ignore);

builder.Services.AddOpenApi();
builder.Services.AddScoped<ApiLoggingFilter>();

// Configuração do versionamento da API
builder.Services.AddApiVersioning(o =>
{
    o.DefaultApiVersion = new ApiVersion(1, 0);
    o.AssumeDefaultVersionWhenUnspecified = true;
    o.ReportApiVersions = true;
    o.ApiVersionReader = ApiVersionReader.Combine(
        new QueryStringApiVersionReader("api-version"),
        new UrlSegmentApiVersionReader());
})
.AddMvc()
.AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
});

// Configuração do ASP.NET Core Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

// Configuração da autenticação JWT Bearer
var secretKey = builder.Configuration["JWT:SecretKey"]
    ?? throw new ArgumentException("Invalid secret key!!");

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme =
        JwtBearerDefaults.AuthenticationScheme;

    options.DefaultChallengeScheme =
        JwtBearerDefaults.AuthenticationScheme;

}).AddJwtBearer(options =>
{
    options.SaveToken = true;
    options.RequireHttpsMetadata = false;

    options.TokenValidationParameters = new TokenValidationParameters()
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ClockSkew = TimeSpan.Zero,
        ValidAudience = builder.Configuration["JWT:ValidAudience"],
        ValidIssuer = builder.Configuration["JWT:ValidIssuer"],
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(secretKey))
    };
});

// Configuração das políticas de autorização
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly",
        policy => policy.RequireRole("admin2"));

    options.AddPolicy("SuperAdminOnly", policy =>
        policy.RequireRole("admin2").RequireClaim("id", "usuario_teste"));

    options.AddPolicy("UserOnly",
        policy => policy.RequireRole("User"));

    options.AddPolicy("ExclusiveOnly",
        policy => policy.RequireAssertion(context =>
            context.User.HasClaim(claim => claim.Type == "id" &&
                                           claim.Value == "usuario_teste") ||
            context.User.IsInRole("SuperAdmin")));
});

// Registro do Unit of Work
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Registro do Token Service
builder.Services.AddScoped<ITokenService, TokenService>();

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
    // Documento OpenAPI
    app.MapOpenApi();

    // Configuração do Scalar
    app.MapScalarApiReference();

    // Configuração do Swagger UI
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/openapi/v1.json",
            "APICatalogo v1");

        options.RoutePrefix = "swagger";
    });
}

app.ConfigureExceptionHandler();
app.UseHttpsRedirection();

app.UseRouting();
app.UseCors();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// 3. Inicia a API
app.Run();
