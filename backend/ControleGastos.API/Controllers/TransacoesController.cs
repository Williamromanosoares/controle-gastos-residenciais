using ControleGastos.API.DTOs;
using ControleGastos.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace ControleGastos.API.Controllers;

/// <summary>
/// Endpoints REST para o cadastro de transações: criação e listagem
/// apenas, conforme especificação (não há edição/deleção individual).
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class TransacoesController : ControllerBase
{
    private readonly ITransacaoService _transacaoService;

    public TransacoesController(ITransacaoService transacaoService)
    {
        _transacaoService = transacaoService;
    }

    /// <summary>Lista todas as transações, opcionalmente filtradas por pessoa.</summary>
    [HttpGet]
    public async Task<ActionResult<List<TransacaoReadDto>>> Listar([FromQuery] int? pessoaId)
    {
        return Ok(await _transacaoService.ListarAsync(pessoaId));
    }

    /// <summary>
    /// Cadastra uma nova transação. Retorna 400 (Bad Request) caso a
    /// pessoa informada não exista, ou caso a regra de "menor de idade só
    /// pode cadastrar despesa" seja violada.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<TransacaoReadDto>> Criar(TransacaoCreateDto dto)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var resultado = await _transacaoService.CriarAsync(dto);

        if (!resultado.Sucesso)
            return BadRequest(new { mensagem = resultado.Erro });

        return CreatedAtAction(nameof(Listar), new { pessoaId = resultado.Transacao!.PessoaId }, resultado.Transacao);
    }
}
