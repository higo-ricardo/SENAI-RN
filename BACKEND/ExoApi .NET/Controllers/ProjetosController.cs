using ExoApi.Contracts;
using ExoApi.Data;
using ExoApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExoApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ProjetosController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProjetosController(AppDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Lista todos os projetos cadastrados.
    /// </summary>
    /// <returns>Lista de projetos.</returns>
    /// <response code="200">Projetos listados com sucesso.</response>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll()
    {
        var projetos = await _context.Projetos.AsNoTracking().ToListAsync();
        return Ok(ApiResponse.Sucesso("Projetos listados com sucesso.", projetos));
    }

    /// <summary>
    /// Consulta um projeto pelo ID.
    /// </summary>
    /// <param name="id">ID do projeto.</param>
    /// <returns>Projeto encontrado.</returns>
    /// <response code="200">Projeto encontrado com sucesso.</response>
    /// <response code="400">ID inválido.</response>
    /// <response code="404">Projeto não encontrado.</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id)
    {
        if (id <= 0)
        {
            return BadRequest(ApiResponse.Falha("O ID informado é inválido."));
        }

        var projeto = await _context.Projetos.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
        if (projeto == null)
        {
            return NotFound(ApiResponse.Falha($"Projeto com ID {id} não encontrado."));
        }

        return Ok(ApiResponse.Sucesso("Projeto encontrado com sucesso.", projeto));
    }

    /// <summary>
    /// Cadastra um novo projeto.
    /// </summary>
    /// <param name="projeto">Dados do projeto.</param>
    /// <returns>Projeto cadastrado.</returns>
    /// <response code="201">Projeto cadastrado com sucesso.</response>
    /// <response code="400">Dados inválidos.</response>
    /// <response code="401">Usuário não autenticado.</response>
    [Authorize]
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Create([FromBody] Projeto projeto)
    {
        ValidarRegrasDeNegocio(projeto);

        _context.Projetos.Add(projeto);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = projeto.Id },
            ApiResponse.Sucesso("Projeto cadastrado com sucesso.", projeto));
    }

    /// <summary>
    /// Atualiza um projeto existente.
    /// </summary>
    /// <param name="id">ID do projeto.</param>
    /// <param name="projeto">Dados atualizados do projeto.</param>
    /// <returns>Projeto atualizado.</returns>
    /// <response code="200">Projeto atualizado com sucesso.</response>
    /// <response code="400">Dados inválidos.</response>
    /// <response code="401">Usuário não autenticado.</response>
    /// <response code="404">Projeto não encontrado.</response>
    [Authorize]
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] Projeto projeto)
    {
        if (id <= 0)
        {
            return BadRequest(ApiResponse.Falha("O ID informado é inválido."));
        }

        ValidarRegrasDeNegocio(projeto);

        var projetoExistente = await _context.Projetos.FindAsync(id);
        if (projetoExistente == null)
        {
            return NotFound(ApiResponse.Falha($"Projeto com ID {id} não encontrado."));
        }

        projetoExistente.Nome = projeto.Nome;
        projetoExistente.Descricao = projeto.Descricao;
        projetoExistente.DataInicio = projeto.DataInicio;
        projetoExistente.DataFim = projeto.DataFim;
        projetoExistente.Ativo = projeto.Ativo;

        await _context.SaveChangesAsync();

        return Ok(ApiResponse.Sucesso("Projeto atualizado com sucesso.", projetoExistente));
    }

    /// <summary>
    /// Exclui um projeto pelo ID. Operação restrita ao perfil Administrador.
    /// </summary>
    /// <param name="id">ID do projeto.</param>
    /// <returns>Confirmação da exclusão.</returns>
    /// <response code="200">Projeto excluído com sucesso.</response>
    /// <response code="400">ID inválido.</response>
    /// <response code="401">Usuário não autenticado.</response>
    /// <response code="403">Usuário sem permissão para excluir.</response>
    /// <response code="404">Projeto não encontrado.</response>
    [Authorize(Roles = "Administrador")]
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        if (id <= 0)
        {
            return BadRequest(ApiResponse.Falha("O ID informado é inválido."));
        }

        var projeto = await _context.Projetos.FindAsync(id);
        if (projeto == null)
        {
            return NotFound(ApiResponse.Falha($"Projeto com ID {id} não encontrado."));
        }

        _context.Projetos.Remove(projeto);
        await _context.SaveChangesAsync();

        return Ok(ApiResponse.Sucesso("Projeto excluído com sucesso."));
    }

    private static void ValidarRegrasDeNegocio(Projeto projeto)
    {
        if (projeto is null)
        {
            throw new ArgumentException("Os dados do projeto são obrigatórios.");
        }

        if (projeto.DataFim < projeto.DataInicio)
        {
            throw new ArgumentException("A data de término não pode ser menor que a data de início.");
        }
    }
}
