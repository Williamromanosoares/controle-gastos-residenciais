import type { Pessoa } from '../types';

interface Props {
  pessoas: Pessoa[];
  aoRemover: (id: number) => void;
}

export default function PessoaList({ pessoas, aoRemover }: Props) {
  if (pessoas.length === 0) {
    return <p className="vazio">Nenhuma pessoa cadastrada ainda.</p>;
  }

  return (
    <ul className="lista-pessoas">
      {pessoas.map((p) => (
        <li key={p.id} className="item-pessoa">
          <div className="info-pessoa">
            <span className="nome-pessoa">{p.nome}</span>
            <span className="idade-pessoa">
              {p.idade} anos
              {p.ehMenorDeIdade && <span className="badge-menor">menor de idade</span>}
            </span>
          </div>
          <button
            type="button"
            className="botao-remover"
            onClick={() => aoRemover(p.id)}
            title="Remover pessoa (remove também as transações dela)"
          >
            ✕
          </button>
        </li>
      ))}
    </ul>
  );
}
