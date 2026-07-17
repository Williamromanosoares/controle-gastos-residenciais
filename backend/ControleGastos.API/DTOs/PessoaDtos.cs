using System.ComponentModel.DataAnnotations;

namespace ControleGastos.API.DTOs;

/// <summary>DTO de leitura, retornado pela API ao consultar pessoas.</summary>
public record PessoaReadDto(int Id, string Nome, int Idade, bool EhMenorDeIdade);

/// <summary>DTO de entrada para criação de uma nova pessoa.</summary>
public class PessoaCreateDto
{
    [Required(ErrorMessage = "O nome é obrigatório.")]
    [MaxLength(100)]
    public string Nome { get; set; } = string.Empty;

    [Range(0, 150, ErrorMessage = "Informe uma idade válida (entre 0 e 150).")]
    public int Idade { get; set; }
}
