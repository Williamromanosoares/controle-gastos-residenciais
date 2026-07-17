using ControleGastos.API.DTOs;
using ControleGastos.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace ControleGastos.API.Controllers;

/// <summary>
/// Endpoint da funcionalidade "Consulta de totais": lista todas as
/// pessoas com seus totais de receitas, despesas e saldo, seguido do
/// total geral consolidado de todo o sistema.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class TotaisController : ControllerBase
{
    private readonly ITotalService _totalService;

    public TotaisController(ITotalService totalService)
    {
        _totalService = totalService;
    }

    [HttpGet]
    public async Task<ActionResult<ConsultaTotaisDto>> Consultar()
    {
        return Ok(await _totalService.ConsultarAsync());
    }
}
