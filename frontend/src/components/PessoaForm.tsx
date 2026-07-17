import { useState, FormEvent } from 'react';
import type { PessoaInput } from '../types';

interface Props {
  aoSalvar: (input: PessoaInput) => Promise<void>;
}

/**
 * Formulário simples de cadastro de pessoa. A validação de idade mínima
 * é apenas de usabilidade (não permite valores negativos); a regra de
 * negócio "menor de idade só cadastra despesa" é aplicada depois, no
 * momento de criar a transação, e é validada pelo backend.
 */
export default function PessoaForm({ aoSalvar }: Props) {
  const [nome, setNome] = useState('');
  const [idade, setIdade] = useState('');
  const [salvando, setSalvando] = useState(false);
  const [erro, setErro] = useState('');

  async function handleSubmit(e: FormEvent) {
    e.preventDefault();
    const idadeNumerica = parseInt(idade, 10);

    if (!nome.trim()) return setErro('Informe o nome.');
    if (isNaN(idadeNumerica) || idadeNumerica < 0) return setErro('Informe uma idade válida.');

    setErro('');
    setSalvando(true);
    try {
      await aoSalvar({ nome: nome.trim(), idade: idadeNumerica });
      setNome('');
      setIdade('');
    } catch (err) {
      setErro(err instanceof Error ? err.message : 'Erro ao salvar pessoa.');
    } finally {
      setSalvando(false);
    }
  }

  return (
    <form className="card form" onSubmit={handleSubmit}>
      <h3>Nova pessoa</h3>
      {erro && <p className="erro">{erro}</p>}

      <div className="linha-campos">
        <div className="campo">
          <label htmlFor="nome-pessoa">Nome</label>
          <input
            id="nome-pessoa"
            type="text"
            value={nome}
            onChange={(e) => setNome(e.target.value)}
            placeholder="Ex: Maria Silva"
            maxLength={100}
          />
        </div>

        <div className="campo campo-pequeno">
          <label htmlFor="idade-pessoa">Idade</label>
          <input
            id="idade-pessoa"
            type="number"
            min={0}
            max={150}
            value={idade}
            onChange={(e) => setIdade(e.target.value)}
            placeholder="Ex: 30"
          />
        </div>
      </div>

      <div className="acoes">
        <button type="submit" className="botao-primario" disabled={salvando}>
          {salvando ? 'Salvando...' : 'Adicionar pessoa'}
        </button>
      </div>
    </form>
  );
}
