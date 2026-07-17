using ControleGastos.API.DTOs;
using ControleGastos.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace ControleGastos.API.Controllers;

/// <summary>
/// Endpoints REST para o cadastro de pessoas: criação, listagem e remoção
/// (não há edição, pois não foi pedida na especificação).
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class PessoasController : ControllerBase
{
    private readonly IPessoaService _pessoaService;

    public PessoasController(IPessoaService pessoaService)
    {
        _pessoaService = pessoaService;
    }

    /// <summary>Lista todas as pessoas cadastradas.</summary>
    [HttpGet]
    public async Task<ActionResult<List<PessoaReadDto>>> Listar()
    {
        return Ok(await _pessoaService.ListarAsync());
    }

    /// <summary>Obtém uma pessoa específica pelo identificador.</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<PessoaReadDto>> ObterPorId(int id)
    {
        var pessoa = await _pessoaService.ObterPorIdAsync(id);
        return pessoa is null ? NotFound(new { mensagem = "Pessoa não encontrada." }) : Ok(pessoa);
    }

    /// <summary>Cadastra uma nova pessoa (identificador gerado automaticamente).</summary>
    [HttpPost]
    public async Task<ActionResult<PessoaReadDto>> Criar(PessoaCreateDto dto)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var pessoa = await _pessoaService.CriarAsync(dto);
        return CreatedAtAction(nameof(ObterPorId), new { id = pessoa.Id }, pessoa);
    }

    /// <summary>
    /// Remove uma pessoa. Por regra de negócio, todas as transações
    /// vinculadas a essa pessoa são apagadas automaticamente em cascata
    /// (configurado no AppDbContext).
    /// </summary>
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Remover(int id)
    {
        var sucesso = await _pessoaService.RemoverAsync(id);
        return sucesso ? NoContent() : NotFound(new { mensagem = "Pessoa não encontrada." });
    }
}
