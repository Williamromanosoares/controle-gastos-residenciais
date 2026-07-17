import axios from 'axios';
import type { Pessoa, PessoaInput, Transacao, TransacaoInput, ConsultaTotais } from '../types';

const API_URL = import.meta.env.VITE_API_URL ?? 'http://localhost:5000/api';

const api = axios.create({
  baseURL: API_URL,
  headers: { 'Content-Type': 'application/json' }
});

/** Chamadas relacionadas ao cadastro de pessoas. */
export const pessoaService = {
  listar: async (): Promise<Pessoa[]> => {
    const { data } = await api.get<Pessoa[]>('/pessoas');
    return data;
  },
  criar: async (input: PessoaInput): Promise<Pessoa> => {
    const { data } = await api.post<Pessoa>('/pessoas', input);
    return data;
  },
  remover: async (id: number): Promise<void> => {
    await api.delete(`/pessoas/${id}`);
  }
};

/** Chamadas relacionadas ao cadastro de transações. */
export const transacaoService = {
  listar: async (pessoaId?: number): Promise<Transacao[]> => {
    const params: Record<string, number> = {};
    if (pessoaId) params.pessoaId = pessoaId;
    const { data } = await api.get<Transacao[]>('/transacoes', { params });
    return data;
  },
  criar: async (input: TransacaoInput): Promise<Transacao> => {
    const { data } = await api.post<Transacao>('/transacoes', input);
    return data;
  }
};

/** Chamada da consulta de totais consolidados. */
export const totalService = {
  consultar: async (): Promise<ConsultaTotais> => {
    const { data } = await api.get<ConsultaTotais>('/totais');
    return data;
  }
};

/** Extrai uma mensagem de erro amigável a partir de uma falha de requisição. */
export function extrairMensagemErro(erro: unknown): string {
  if (axios.isAxiosError(erro)) {
    const dados = erro.response?.data;
    if (dados?.mensagem) return dados.mensagem;
    if (dados?.errors) {
      const primeiraChave = Object.keys(dados.errors)[0];
      return dados.errors[primeiraChave]?.[0] ?? 'Ocorreu um erro inesperado.';
    }
  }
  return 'Não foi possível conectar à API. Verifique se o backend está em execução.';
}

export default api;
