
using APICatalogo.DTOs;
using APICatalogo.Models;
using APICatalogo.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace APICatalogo.Controllers;

/// <summary>
/// Gerencia a autenticação, o registro de usuários,
/// os tokens de acesso e as funções de autorização.
/// </summary>
[Route("api/[controller]")]
[ApiController]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly ITokenService _tokenService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AuthController> _logger;

    public AuthController(ITokenService tokenService,
                          UserManager<ApplicationUser> userManager,
                          RoleManager<IdentityRole> roleManager,
                          IConfiguration configuration,
                          ILogger<AuthController> logger)
    {
        _tokenService = tokenService;
        _userManager = userManager;
        _roleManager = roleManager;
        _configuration = configuration;
        _logger = logger;
    }

    /// <summary>
    /// Cria uma nova função de autorização.
    /// </summary>
    /// <remarks>
    /// Requer autenticação e permissão da política SuperAdminOnly.
    /// A função não pode estar previamente cadastrada.
    /// </remarks>
    /// <param name="roleName">Nome da função a ser criada.</param>
    /// <returns>Resultado da criação da função.</returns>
    /// <response code="200">Função criada com sucesso.</response>
    /// <response code="400">Função já existente ou falha na criação.</response>
    /// <response code="401">Usuário não autenticado.</response>
    /// <response code="403">Usuário sem permissão.</response>
    [HttpPost]
    [Route("CreateRole")]
    [Authorize(Policy = "SuperAdminOnly")]
    [ProducesResponseType(typeof(ResponseDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> CreateRole(string roleName)
    {
        var roleExist = await _roleManager.RoleExistsAsync(roleName);

        if (!roleExist)
        {
            var roleResult = await _roleManager.CreateAsync(new IdentityRole(roleName));

            if (roleResult.Succeeded)
            {
                _logger.LogInformation(1, "Roles Added");

                return StatusCode(StatusCodes.Status200OK,
                    new ResponseDTO
                    {
                        Status = "Success",
                        Message = $"Role {roleName} added successfully"
                    });
            }
            else
            {
                _logger.LogInformation(2, "Error");

                return StatusCode(StatusCodes.Status400BadRequest,
                    new ResponseDTO
                    {
                        Status = "Error",
                        Message = $"Issue adding the new {roleName} role"
                    });
            }
        }

        return StatusCode(StatusCodes.Status400BadRequest,
            new ResponseDTO
            {
                Status = "Error",
                Message = "Role already exist."
            });
    }

    /// <summary>
    /// Associa um usuário a uma função de autorização.
    /// </summary>
    /// <remarks>
    /// Localiza o usuário pelo e-mail e associa a função informada.
    /// Requer permissão da política SuperAdminOnly.
    /// </remarks>
    /// <param name="email">E-mail do usuário cadastrado.</param>
    /// <param name="roleName">Nome da função a ser atribuída.</param>
    /// <returns>Resultado da associação do usuário à função.</returns>
    /// <response code="200">Função atribuída com sucesso.</response>
    /// <response code="400">Usuário não encontrado ou falha na associação.</response>
    /// <response code="401">Usuário não autenticado.</response>
    /// <response code="403">Usuário sem permissão.</response>
    [HttpPost]
    [Route("AddUserToRole")]
    [Authorize(Policy = "SuperAdminOnly")]
    [ProducesResponseType(typeof(ResponseDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> AddUserToRole(string email, string roleName)
    {
        var user = await _userManager.FindByEmailAsync(email);

        if (user != null)
        {
            var result = await _userManager.AddToRoleAsync(user, roleName);

            if (result.Succeeded)
            {
                _logger.LogInformation(1, $"User {user.Email} added to the {roleName} role");

                return StatusCode(StatusCodes.Status200OK,
                    new ResponseDTO
                    {
                        Status = "Success",
                        Message = $"User {user.Email} added to the {roleName} role"
                    });
            }
            else
            {
                _logger.LogInformation(1, $"Error: Unable to add user {user.Email} to the {roleName} role");

                return StatusCode(StatusCodes.Status400BadRequest,
                    new ResponseDTO
                    {
                        Status = "Error",
                        Message = $"Error: Unable to add user {user.Email} to the {roleName} role"
                    });
            }
        }

        return BadRequest(new { error = "Unable to find user" });
    }

    /// <summary>
    /// Autentica um usuário e gera os tokens de acesso.
    /// </summary>
    /// <remarks>
    /// Valida as credenciais do usuário e gera um token JWT
    /// e um refresh token. O token JWT contém as claims
    /// e as funções de autorização do usuário.
    /// </remarks>
    /// <param name="model">Nome de usuário e senha.</param>
    /// <returns>Token JWT, refresh token e data de expiração.</returns>
    /// <response code="200">Autenticação realizada com sucesso.</response>
    /// <response code="400">Dados da requisição inválidos.</response>
    /// <response code="401">Credenciais inválidas.</response>
    [HttpPost]
    [Route("login")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginModelDTO model)
    {
        var user = await _userManager.FindByNameAsync(model.Username!);

        if (user is not null && await _userManager.CheckPasswordAsync(user, model.Password!))
        {
            var userRoles = await _userManager.GetRolesAsync(user);

            var authClaims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.UserName!),
                new Claim(ClaimTypes.Email, user.Email!),
                new Claim("id", user.UserName!),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            };

            foreach (var userRole in userRoles)
            {
                authClaims.Add(new Claim(ClaimTypes.Role, userRole));
            }

            var token = _tokenService.GenerateAccessToken(authClaims,
                _configuration);

            var refreshToken = _tokenService.GenerateRefreshToken();

            _ = int.TryParse(_configuration["JWT:RefreshTokenValidityInMinutes"],
                out int refreshTokenValidityInMinutes);

            user.RefreshToken = refreshToken;

            user.RefreshTokenExpiryTime =
                DateTime.UtcNow.AddMinutes(refreshTokenValidityInMinutes);

            await _userManager.UpdateAsync(user);

            return Ok(new
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                RefreshToken = refreshToken,
                Expiration = token.ValidTo
            });
        }

        return Unauthorized();
    }

    /// <summary>
    /// Registra um novo usuário na aplicação.
    /// </summary>
    /// <remarks>
    /// Utiliza o ASP.NET Core Identity para cadastrar o usuário
    /// e armazenar suas credenciais de forma segura.
    /// O nome de usuário não pode estar previamente cadastrado.
    /// </remarks>
    /// <param name="model">Dados necessários para o cadastro do usuário.</param>
    /// <returns>Resultado do registro do usuário.</returns>
    /// <response code="200">Usuário cadastrado com sucesso.</response>
    /// <response code="400">Dados da requisição inválidos.</response>
    /// <response code="500">Usuário já existente ou falha no cadastro.</response>
    [HttpPost]
    [Route("register")]
    [ProducesResponseType(typeof(ResponseDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ResponseDTO), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Register([FromBody] RegisterModelDTO model)
    {
        var userExists = await _userManager.FindByNameAsync(model.Username!);

        if (userExists != null)
        {
            return StatusCode(StatusCodes.Status500InternalServerError,
                new ResponseDTO { Status = "Error", Message = "User already exists!" });
        }

        ApplicationUser user = new()
        {
            Email = model.Email,
            SecurityStamp = Guid.NewGuid().ToString(),
            UserName = model.Username
        };

        var result = await _userManager.CreateAsync(user, model.Password!);

        if (!result.Succeeded)
        {
            return StatusCode(StatusCodes.Status500InternalServerError,
                new ResponseDTO { Status = "Error", Message = "User creation failed." });
        }

        return Ok(new ResponseDTO
        {
            Status = "Success",
            Message = "User created successfully!"
        });
    }

    /// <summary>
    /// Renova os tokens de autenticação do usuário.
    /// </summary>
    /// <remarks>
    /// Permite obter um novo token de acesso sem realizar
    /// novamente o login, desde que o refresh token seja válido
    /// e não esteja expirado.
    /// </remarks>
    /// <param name="tokenModel">Token de acesso e refresh token atuais.</param>
    /// <returns>Novo token de acesso e novo refresh token.</returns>
    /// <response code="200">Tokens renovados com sucesso.</response>
    /// <response code="400">Requisição inválida ou tokens inválidos.</response>
    [HttpPost]
    [Route("refresh-token")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RefreshToken(TokenModelDTO tokenModel)
    {
        if (tokenModel is null)
        {
            return BadRequest("Invalid client request");
        }

        string? accessToken = tokenModel.AccessToken
            ?? throw new ArgumentNullException(nameof(tokenModel));

        string? refreshToken = tokenModel.RefreshToken
            ?? throw new ArgumentException(nameof(tokenModel));

        var principal = _tokenService.GetPrincipalFromExpiredToken(
            accessToken!, _configuration);

        if (principal == null)
        {
            return BadRequest("Invalid access token/refresh token");
        }

        string username = principal.Identity!.Name!;

        var user = await _userManager.FindByNameAsync(username!);

        if (user == null || user.RefreshToken != refreshToken
            || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
        {
            return BadRequest("Invalid access token/refresh token");
        }

        var newAccessToken = _tokenService.GenerateAccessToken(
            principal.Claims.ToList(), _configuration);

        var newRefreshToken = _tokenService.GenerateRefreshToken();

        user.RefreshToken = newRefreshToken;
        await _userManager.UpdateAsync(user);

        return new ObjectResult(new
        {
            accessToken = new JwtSecurityTokenHandler().WriteToken(newAccessToken),
            refreshToken = newRefreshToken
        });
    }

    /// <summary>
    /// Revoga o refresh token de um usuário.
    /// </summary>
    /// <remarks>
    /// Remove o refresh token armazenado, impedindo sua utilização
    /// para renovar o token de acesso.
    /// Requer permissão da política ExclusiveOnly.
    /// O token de acesso já emitido permanece válido até sua expiração.
    /// </remarks>
    /// <param name="username">Nome do usuário.</param>
    /// <returns>Resposta sem conteúdo após a revogação.</returns>
    /// <response code="204">Refresh token revogado com sucesso.</response>
    /// <response code="400">Usuário não encontrado.</response>
    /// <response code="401">Usuário não autenticado.</response>
    /// <response code="403">Usuário sem permissão.</response>
    [HttpPost]
    [Route("revoke/{username}")]
    [Authorize(Policy = "ExclusiveOnly")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Revoke(string username)
    {
        var user = await _userManager.FindByNameAsync(username);

        if (user == null) return BadRequest("Invalid user name");

        user.RefreshToken = null;

        await _userManager.UpdateAsync(user);

        return NoContent();
    }
}
