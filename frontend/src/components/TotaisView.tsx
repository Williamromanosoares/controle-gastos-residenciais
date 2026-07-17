import type { ConsultaTotais } from '../types';

interface Props {
  totais: ConsultaTotais;
}

function formatarMoeda(valor: number): string {
  return valor.toLocaleString('pt-BR', { style: 'currency', currency: 'BRL' });
}

/**
 * Exibe a listagem de totais por pessoa (receitas, despesas e saldo) e,
 * ao final, o total geral consolidado de todo o sistema — conforme
 * pedido na especificação da funcionalidade "Consulta de totais".
 */
export default function TotaisView({ totais }: Props) {
  if (totais.pessoas.length === 0) {
    return <p className="vazio">Cadastre pessoas e transações para ver os totais aqui.</p>;
  }

  return (
    <div>
      <table className="tabela-totais">
        <thead>
          <tr>
            <th>Pessoa</th>
            <th>Receitas</th>
            <th>Despesas</th>
            <th>Saldo</th>
          </tr>
        </thead>
        <tbody>
          {totais.pessoas.map((p) => (
            <tr key={p.pessoaId}>
              <td>{p.pessoaNome}</td>
              <td className="valor-receita">{formatarMoeda(p.totalReceitas)}</td>
              <td className="valor-despesa">{formatarMoeda(p.totalDespesas)}</td>
              <td className={p.saldo >= 0 ? 'valor-receita' : 'valor-despesa'}>
                {formatarMoeda(p.saldo)}
              </td>
            </tr>
          ))}
        </tbody>
        <tfoot>
          <tr className="linha-total-geral">
            <td>Total geral</td>
            <td className="valor-receita">{formatarMoeda(totais.totalGeralReceitas)}</td>
            <td className="valor-despesa">{formatarMoeda(totais.totalGeralDespesas)}</td>
            <td className={totais.saldoGeral >= 0 ? 'valor-receita' : 'valor-despesa'}>
              {formatarMoeda(totais.saldoGeral)}
            </td>
          </tr>
        </tfoot>
      </table>
    </div>
  );
}
