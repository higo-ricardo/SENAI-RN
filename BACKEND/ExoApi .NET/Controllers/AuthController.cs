using ExoApi.Contracts;
using ExoApi.Data;
using ExoApi.DTOs;
using ExoApi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExoApi.Controllers;

[ApiController]
[Route("api/auth")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly TokenService _tokenService;

    public AuthController(AppDbContext context, TokenService tokenService)
    {
        _context = context;
        _tokenService = tokenService;
    }

    /// <summary>
    /// Realiza o login e retorna um token JWT.
    /// </summary>
    /// <param name="login">Credenciais do usuário.</param>
    /// <returns>Token JWT para autenticação.</returns>
    /// <response code="200">Login realizado com sucesso.</response>
    /// <response code="400">Dados de login inválidos.</response>
    /// <response code="401">Credenciais incorretas.</response>
    [HttpPost("login")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginDto login)
    {
        var usuario = await _context.Usuarios
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email == login.Email && u.Senha == login.Senha);

        if (usuario == null)
        {
            return Unauthorized(ApiResponse.Falha("E-mail ou senha inválidos."));
        }

        var token = _tokenService.GenerateToken(usuario);

        return Ok(new
        {
            sucesso = true,
            mensagem = "Login realizado com sucesso.",
            token,
            usuario = new { usuario.Email, usuario.Perfil }
        });
    }
}
