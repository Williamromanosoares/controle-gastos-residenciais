using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ControleGastos.API.Models;

/// <summary>
/// Representa uma transação financeira (receita ou despesa) vinculada a uma
/// pessoa. Por especificação do desafio, transações não podem ser editadas
/// ou removidas individualmente após criadas — apenas criadas e listadas.
/// </summary>
public class Transacao
{
    /// <summary>
    /// Identificador único, gerado automaticamente pelo banco de dados.
    /// </summary>
    public int Id { get; set; }

    [Required(ErrorMessage = "A descrição é obrigatória.")]
    [MaxLength(150, ErrorMessage = "A descrição deve ter no máximo 150 caracteres.")]
    public string Descricao { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    [Range(0.01, double.MaxValue, ErrorMessage = "O valor deve ser maior que zero.")]
    public decimal Valor { get; set; }

    /// <summary>Indica se a transação é uma Despesa ou uma Receita.</summary>
    public TipoTransacao Tipo { get; set; }

    /// <summary>Data de criação da transação (informativa, preenchida automaticamente).</summary>
    public DateTime DataCriacao { get; set; } = DateTime.Now;

    /// <summary>
    /// Chave estrangeira para a pessoa dona da transação. Deve
    /// obrigatoriamente referenciar uma pessoa já existente no cadastro.
    /// </summary>
    [Required]
    public int PessoaId { get; set; }

    public Pessoa? Pessoa { get; set; }
}
