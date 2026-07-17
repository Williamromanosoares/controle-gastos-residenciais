using ControleGastos.API.Models;
using Microsoft.EntityFrameworkCore;

namespace ControleGastos.API.Data;

/// <summary>
/// Contexto do Entity Framework Core responsável pelo acesso ao banco
/// SQLite. O arquivo do banco (ControleGastos.db) é criado automaticamente
/// na primeira execução e persiste os dados em disco entre execuções da
/// aplicação — ou seja, os dados continuam existindo mesmo depois de
/// fechar o backend.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Pessoa> Pessoas => Set<Pessoa>();
    public DbSet<Transacao> Transacoes => Set<Transacao>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Relacionamento Pessoa (1) -> Transacao (N).
        // OnDelete(DeleteBehavior.Cascade) implementa a regra do desafio:
        // "Em casos que se delete uma pessoa, todas as transações dessa
        // pessoa deverão ser apagadas." O próprio banco de dados cuida
        // da exclusão em cascata quando uma Pessoa é removida.
        modelBuilder.Entity<Transacao>()
            .HasOne(t => t.Pessoa)
            .WithMany(p => p.Transacoes)
            .HasForeignKey(t => t.PessoaId)
            .OnDelete(DeleteBehavior.Cascade);

        // Guarda o enum Tipo como texto no banco (mais legível que salvar
        // como número inteiro ao inspecionar o arquivo .db diretamente).
        modelBuilder.Entity<Transacao>()
            .Property(t => t.Tipo)
            .HasConversion<string>();
    }
}
