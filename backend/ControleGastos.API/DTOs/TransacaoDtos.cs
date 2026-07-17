using System.ComponentModel.DataAnnotations;
using ControleGastos.API.Models;

namespace ControleGastos.API.DTOs;

/// <summary>DTO de leitura, retornado pela API ao consultar transações.</summary>
public record TransacaoReadDto(
    int Id,
    string Descricao,
    decimal Valor,
    TipoTransacao Tipo,
    DateTime DataCriacao,
    int PessoaId,
    string PessoaNome
);

/// <summary>DTO de entrada para criação de uma nova transação.</summary>
public class TransacaoCreateDto
{
    [Required(ErrorMessage = "A descrição é obrigatória.")]
    [MaxLength(150)]
    public string Descricao { get; set; } = string.Empty;

    [Range(0.01, double.MaxValue, ErrorMessage = "O valor deve ser maior que zero.")]
    public decimal Valor { get; set; }

    [Required(ErrorMessage = "O tipo (Despesa/Receita) é obrigatório.")]
    public TipoTransacao Tipo { get; set; }

    [Required(ErrorMessage = "A pessoa é obrigatória.")]
    public int PessoaId { get; set; }
}
