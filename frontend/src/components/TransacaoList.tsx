import type { Transacao } from '../types';

interface Props {
  transacoes: Transacao[];
}

function formatarMoeda(valor: number): string {
  return valor.toLocaleString('pt-BR', { style: 'currency', currency: 'BRL' });
}

function formatarData(data: string): string {
  return new Date(data).toLocaleDateString('pt-BR');
}

export default function TransacaoList({ transacoes }: Props) {
  if (transacoes.length === 0) {
    return <p className="vazio">Nenhuma transação registrada ainda.</p>;
  }

  return (
    <table className="tabela-transacoes">
      <thead>
        <tr>
          <th>Descrição</th>
          <th>Pessoa</th>
          <th>Tipo</th>
          <th>Data</th>
          <th>Valor</th>
        </tr>
      </thead>
      <tbody>
        {transacoes.map((t) => (
          <tr key={t.id}>
            <td>{t.descricao}</td>
            <td>{t.pessoaNome}</td>
            <td>
              <span className={`tag-tipo ${t.tipo === 'Despesa' ? 'despesa' : 'receita'}`}>{t.tipo}</span>
            </td>
            <td>{formatarData(t.dataCriacao)}</td>
            <td className={`valor ${t.tipo === 'Despesa' ? 'valor-despesa' : 'valor-receita'}`}>
              {t.tipo === 'Despesa' ? '-' : '+'} {formatarMoeda(t.valor)}
            </td>
          </tr>
        ))}
      </tbody>
    </table>
  );
}
