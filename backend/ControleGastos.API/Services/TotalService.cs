using ControleGastos.API.Data;
using ControleGastos.API.DTOs;
using ControleGastos.API.Models;
using Microsoft.EntityFrameworkCore;

namespace ControleGastos.API.Services;

public interface ITotalService
{
    Task<ConsultaTotaisDto> ConsultarAsync();
}

/// <summary>
/// Responsável por consolidar os totais de receitas, despesas e saldo
/// de cada pessoa, além do total geral do sistema — conforme pedido na
/// funcionalidade "Consulta de totais" da especificação.
/// </summary>
public class TotalService : ITotalService
{
    private readonly AppDbContext _context;

    public TotalService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<ConsultaTotaisDto> ConsultarAsync()
    {
        // Carrega todas as pessoas junto com suas transações para calcular
        // os totais em memória (volume de dados típico de um sistema de
        // controle de gastos residenciais é pequeno, então isso é seguro
        // e mantém o código simples e legível).
        var pessoas = await _context.Pessoas
            .Include(p => p.Transacoes)
            .OrderBy(p => p.Nome)
            .ToListAsync();

        var totaisPorPessoa = pessoas.Select(p =>
        {
            var totalReceitas = p.Transacoes
                .Where(t => t.Tipo == TipoTransacao.Receita)
                .Sum(t => t.Valor);

            var totalDespesas = p.Transacoes
                .Where(t => t.Tipo == TipoTransacao.Despesa)
                .Sum(t => t.Valor);

            // Saldo = receitas - despesas, exatamente como definido na especificação.
            var saldo = totalReceitas - totalDespesas;

            return new TotalPorPessoaDto(p.Id, p.Nome, p.Idade, totalReceitas, totalDespesas, saldo);
        }).ToList();

        // Total geral: soma dos totais individuais de todas as pessoas.
        var totalGeralReceitas = totaisPorPessoa.Sum(t => t.TotalReceitas);
        var totalGeralDespesas = totaisPorPessoa.Sum(t => t.TotalDespesas);
        var saldoGeral = totalGeralReceitas - totalGeralDespesas;

        return new ConsultaTotaisDto(totaisPorPessoa, totalGeralReceitas, totalGeralDespesas, saldoGeral);
    }
}
