using ControleGastos.API.Data;
using ControleGastos.API.DTOs;
using ControleGastos.API.Models;
using Microsoft.EntityFrameworkCore;

namespace ControleGastos.API.Services;

public interface IPessoaService
{
    Task<List<PessoaReadDto>> ListarAsync();
    Task<PessoaReadDto?> ObterPorIdAsync(int id);
    Task<PessoaReadDto> CriarAsync(PessoaCreateDto dto);
    Task<bool> RemoverAsync(int id);
}

/// <summary>
/// Regras de negócio relacionadas ao cadastro de pessoas.
/// </summary>
public class PessoaService : IPessoaService
{
    private readonly AppDbContext _context;

    public PessoaService(AppDbContext context)
    {
        _context = context;
    }

    private static PessoaReadDto ParaDto(Pessoa p) => new(p.Id, p.Nome, p.Idade, p.EhMenorDeIdade);

    public async Task<List<PessoaReadDto>> ListarAsync()
    {
        var pessoas = await _context.Pessoas.OrderBy(p => p.Nome).ToListAsync();
        return pessoas.Select(ParaDto).ToList();
    }

    public async Task<PessoaReadDto?> ObterPorIdAsync(int id)
    {
        var pessoa = await _context.Pessoas.FindAsync(id);
        return pessoa is null ? null : ParaDto(pessoa);
    }

    public async Task<PessoaReadDto> CriarAsync(PessoaCreateDto dto)
    {
        var pessoa = new Pessoa
        {
            Nome = dto.Nome.Trim(),
            Idade = dto.Idade
        };

        _context.Pessoas.Add(pessoa);
        await _context.SaveChangesAsync();

        return ParaDto(pessoa);
    }

    /// <summary>
    /// Remove a pessoa do banco. Graças à configuração de cascade delete
    /// no AppDbContext (OnDelete(DeleteBehavior.Cascade) no relacionamento
    /// Pessoa -> Transacao), o próprio EF Core/SQLite se encarrega de
    /// apagar automaticamente todas as transações vinculadas a essa
    /// pessoa, sem necessidade de removê-las manualmente aqui.
    /// </summary>
    public async Task<bool> RemoverAsync(int id)
    {
        var pessoa = await _context.Pessoas.FindAsync(id);
        if (pessoa is null) return false;

        _context.Pessoas.Remove(pessoa);
        await _context.SaveChangesAsync();
        return true;
    }
}
