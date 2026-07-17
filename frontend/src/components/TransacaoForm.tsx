import { useState, FormEvent, useMemo } from 'react';
import type { Pessoa, TransacaoInput, TipoTransacao } from '../types';

interface Props {
  pessoas: Pessoa[];
  aoSalvar: (input: TransacaoInput) => Promise<void>;
}

/**
 * Formulário de cadastro de transação. Quando a pessoa selecionada é
 * menor de idade, a opção "Receita" é desabilitada na UI — refletindo a
 * regra de negócio que também é validada (e é a fonte da verdade) no
 * backend.
 */
export default function TransacaoForm({ pessoas, aoSalvar }: Props) {
  const [descricao, setDescricao] = useState('');
  const [valor, setValor] = useState('');
  const [tipo, setTipo] = useState<TipoTransacao>('Despesa');
  const [pessoaId, setPessoaId] = useState<number | ''>(pessoas[0]?.id ?? '');
  const [salvando, setSalvando] = useState(false);
  const [erro, setErro] = useState('');

  const pessoaSelecionada = useMemo(
    () => pessoas.find((p) => p.id === pessoaId) ?? null,
    [pessoas, pessoaId]
  );

  function handlePessoaChange(id: number | '') {
    setPessoaId(id);
    const pessoa = pessoas.find((p) => p.id === id);
    // Se a pessoa escolhida for menor de idade e "Receita" estava
    // selecionada, força de volta para "Despesa" automaticamente.
    if (pessoa?.ehMenorDeIdade && tipo === 'Receita') {
      setTipo('Despesa');
    }
  }

  async function handleSubmit(e: FormEvent) {
    e.preventDefault();
    const valorNumerico = parseFloat(valor.replace(',', '.'));

    if (!descricao.trim()) return setErro('Informe uma descrição.');
    if (!valorNumerico || valorNumerico <= 0) return setErro('Informe um valor válido maior que zero.');
    if (!pessoaId) return setErro('Selecione uma pessoa.');

    setErro('');
    setSalvando(true);
    try {
      await aoSalvar({ descricao: descricao.trim(), valor: valorNumerico, tipo, pessoaId: Number(pessoaId) });
      setDescricao('');
      setValor('');
    } catch (err) {
      setErro(err instanceof Error ? err.message : 'Erro ao salvar transação.');
    } finally {
      setSalvando(false);
    }
  }

  if (pessoas.length === 0) {
    return (
      <div className="card form">
        <h3>Nova transação</h3>
        <p className="vazio">Cadastre ao menos uma pessoa antes de lançar transações.</p>
      </div>
    );
  }

  return (
    <form className="card form" onSubmit={handleSubmit}>
      <h3>Nova transação</h3>
      {erro && <p className="erro">{erro}</p>}

      <div className="campo">
        <label htmlFor="pessoa">Pessoa</label>
        <select
          id="pessoa"
          value={pessoaId}
          onChange={(e) => handlePessoaChange(e.target.value ? Number(e.target.value) : '')}
        >
          {pessoas.map((p) => (
            <option key={p.id} value={p.id}>
              {p.nome} {p.ehMenorDeIdade ? '(menor de idade)' : ''}
            </option>
          ))}
        </select>
      </div>

      <div className="campo">
        <label htmlFor="descricao-transacao">Descrição</label>
        <input
          id="descricao-transacao"
          type="text"
          value={descricao}
          onChange={(e) => setDescricao(e.target.value)}
          placeholder="Ex: Salário, Conta de luz..."
          maxLength={150}
        />
      </div>

      <div className="linha-campos">
        <div className="campo">
          <label htmlFor="valor-transacao">Valor (R$)</label>
          <input
            id="valor-transacao"
            type="text"
            inputMode="decimal"
            value={valor}
            onChange={(e) => setValor(e.target.value)}
            placeholder="0,00"
          />
        </div>

        <div className="campo">
          <label>Tipo</label>
          <div className="opcoes-tipo">
            <button
              type="button"
              className={`opcao-tipo despesa ${tipo === 'Despesa' ? 'ativa' : ''}`}
              onClick={() => setTipo('Despesa')}
            >
              Despesa
            </button>
            <button
              type="button"
              className={`opcao-tipo receita ${tipo === 'Receita' ? 'ativa' : ''}`}
              disabled={pessoaSelecionada?.ehMenorDeIdade}
              title={pessoaSelecionada?.ehMenorDeIdade ? 'Menores de idade só podem cadastrar despesas' : ''}
              onClick={() => setTipo('Receita')}
            >
              Receita
            </button>
          </div>
        </div>
      </div>

      {pessoaSelecionada?.ehMenorDeIdade && (
        <p className="aviso">
          {pessoaSelecionada.nome} é menor de idade — apenas despesas podem ser cadastradas.
        </p>
      )}

      <div className="acoes">
        <button type="submit" className="botao-primario" disabled={salvando}>
          {salvando ? 'Salvando...' : 'Adicionar transação'}
        </button>
      </div>
    </form>
  );
}
