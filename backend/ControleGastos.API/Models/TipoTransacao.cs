namespace ControleGastos.API.Models;

/// <summary>
/// Define a natureza de uma transação financeira.
/// Usado tanto no cadastro quanto na regra de negócio que restringe
/// pessoas menores de idade a cadastrarem apenas despesas.
/// </summary>
public enum TipoTransacao
{
    Despesa = 0,
    Receita = 1
}
