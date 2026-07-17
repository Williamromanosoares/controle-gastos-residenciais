using System.ComponentModel.DataAnnotations;

namespace ControleGastos.API.Models;

/// <summary>
/// Representa uma pessoa cadastrada no sistema. Cada pessoa pode possuir
/// N transações associadas (relacionamento 1:N com <see cref="Transacao"/>).
/// </summary>
public class Pessoa
{
    /// <summary>
    /// Identificador único, gerado automaticamente pelo banco de dados
    /// (chave primária auto-incremento).
    /// </summary>
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome é obrigatório.")]
    [MaxLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Range(0, 150, ErrorMessage = "Informe uma idade válida.")]
    public int Idade { get; set; }

    /// <summary>
    /// Regra de negócio central do desafio: pessoas com menos de 18 anos
    /// são consideradas menores de idade e só podem ter transações do
    /// tipo Despesa cadastradas em seu nome.
    /// </summary>
    public bool EhMenorDeIdade => Idade < 18;

    /// <summary>
    /// Transações vinculadas a esta pessoa. Configurado no AppDbContext
    /// com "Cascade Delete": ao remover a pessoa, todas as suas
    /// transações são apagadas automaticamente pelo banco.
    /// </summary>
    public ICollection<Transacao> Transacoes { get; set; } = new List<Transacao>();
}
