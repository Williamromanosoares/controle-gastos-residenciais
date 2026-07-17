/**
 * Tipos que espelham os DTOs expostos pela API .NET, garantindo
 * tipagem forte entre o front e o back.
 */

export interface Pessoa {
  id: number;
  nome: string;
  idade: number;
  ehMenorDeIdade: boolean;
}

export interface PessoaInput {
  nome: string;
  idade: number;
}

/** Tipo de transação, espelhando o enum TipoTransacao do backend (serializado como string). */
export type TipoTransacao = 'Despesa' | 'Receita';

export interface Transacao {
  id: number;
  descricao: string;
  valor: number;
  tipo: TipoTransacao;
  dataCriacao: string;
  pessoaId: number;
  pessoaNome: string;
}

export interface TransacaoInput {
  descricao: string;
  valor: number;
  tipo: TipoTransacao;
  pessoaId: number;
}

export interface TotalPorPessoa {
  pessoaId: number;
  pessoaNome: string;
  idade: number;
  totalReceitas: number;
  totalDespesas: number;
  saldo: number;
}

export interface ConsultaTotais {
  pessoas: TotalPorPessoa[];
  totalGeralReceitas: number;
  totalGeralDespesas: number;
  saldoGeral: number;
}
