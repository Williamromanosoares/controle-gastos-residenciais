using ControleGastos.API.Data;
using ControleGastos.API.DTOs;
using ControleGastos.API.Models;
using Microsoft.EntityFrameworkCore;

namespace ControleGastos.API.Services;

/// <summary>
/// Resultado da tentativa de criação de uma transação. Usado para
/// comunicar ao controller, de forma tipada, se a operação falhou por
/// causa de uma regra de negócio (pessoa inexistente ou menor de idade
/// tentando cadastrar receita) e qual foi o motivo.
/// </summary>
public record ResultadoCriacaoTransacao(bool Sucesso, string? Erro, TransacaoReadDto? Transacao);

public interface ITransacaoService
{
    Task<List<TransacaoReadDto>> ListarAsync(int? pessoaId);
    Task<ResultadoCriacaoTransacao> CriarAsync(TransacaoCreateDto dto);
}

/// <summary>
/// Regras de negócio relacionadas ao cadastro de transações.
/// </summary>
public class TransacaoService : ITransacaoService
{
    private readonly AppDbContext _context;

    public TransacaoService(AppDbContext context)
    {
        _context = context;
    }

    private static TransacaoReadDto ParaDto(Transacao t) => new(
        t.Id,
        t.Descricao,
        t.Valor,
        t.Tipo,
        t.DataCriacao,
        t.PessoaId,
        t.Pessoa?.Nome ?? string.Empty
    );

    public async Task<List<TransacaoReadDto>> ListarAsync(int? pessoaId)
    {
        var query = _context.Transacoes.Include(t => t.Pessoa).AsQueryable();

        if (pessoaId.HasValue)
            query = query.Where(t => t.PessoaId == pessoaId.Value);

        var transacoes = await query.OrderByDescending(t => t.DataCriacao).ToListAsync();
        return transacoes.Select(ParaDto).ToList();
    }

    /// <summary>
    /// Cria uma nova transação, validando as regras de negócio do desafio:
    ///
    /// 1) A pessoa informada (PessoaId) precisa existir no cadastro.
    /// 2) Se a pessoa for menor de idade (menos de 18 anos), a transação
    ///    só pode ser do tipo Despesa — receitas são bloqueadas para
    ///    menores de idade.
    /// </summary>
    public async Task<ResultadoCriacaoTransacao> CriarAsync(TransacaoCreateDto dto)
    {
        var pessoa = await _context.Pessoas.FindAsync(dto.PessoaId);

        // Regra 1: a pessoa referenciada precisa existir.
        if (pessoa is null)
        {
            return new ResultadoCriacaoTransacao(false, "A pessoa informada não existe no cadastro.", null);
        }

        // Regra 2: menores de 18 anos só podem cadastrar despesas.
        if (pessoa.EhMenorDeIdade && dto.Tipo == TipoTransacao.Receita)
        {
            return new ResultadoCriacaoTransacao(
                false,
                "Pessoas menores de idade (menos de 18 anos) só podem cadastrar transações do tipo Despesa.",
                null
            );
        }

        var transacao = new Transacao
        {
            Descricao = dto.Descricao.Trim(),
            Valor = dto.Valor,
            Tipo = dto.Tipo,
            PessoaId = dto.PessoaId,
            DataCriacao = DateTime.Now
        };

        _context.Transacoes.Add(transacao);
        await _context.SaveChangesAsync();

        transacao.Pessoa = pessoa;
        return new ResultadoCriacaoTransacao(true, null, ParaDto(transacao));
    }
}
