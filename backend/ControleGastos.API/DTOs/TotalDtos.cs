namespace ControleGastos.API.DTOs;

/// <summary>
/// Totais consolidados de uma única pessoa: soma de receitas, soma de
/// despesas e saldo (receitas - despesas).
/// </summary>
public record TotalPorPessoaDto(
    int PessoaId,
    string PessoaNome,
    int Idade,
    decimal TotalReceitas,
    decimal TotalDespesas,
    decimal Saldo
);

/// <summary>
/// Resposta completa da consulta de totais: a lista de totais por pessoa
/// seguida do total geral (soma de todas as pessoas), conforme pedido na
/// especificação ("Ao final da listagem, deverá ser exibido o total
/// geral de todas as pessoas").
/// </summary>
public record ConsultaTotaisDto(
    List<TotalPorPessoaDto> Pessoas,
    decimal TotalGeralReceitas,
    decimal TotalGeralDespesas,
    decimal SaldoGeral
);
