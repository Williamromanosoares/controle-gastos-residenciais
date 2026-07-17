import { useEffect, useState, useCallback } from 'react';
import type { Pessoa, Transacao, PessoaInput, TransacaoInput, ConsultaTotais } from '../types';
import { pessoaService, transacaoService, totalService, extrairMensagemErro } from '../services/api';
import PessoaForm from '../components/PessoaForm';
import PessoaList from '../components/PessoaList';
import TransacaoForm from '../components/TransacaoForm';
import TransacaoList from '../components/TransacaoList';
import TotaisView from '../components/TotaisView';

type Aba = 'pessoas' | 'transacoes' | 'totais';

export default function Dashboard() {
  const [pessoas, setPessoas] = useState<Pessoa[]>([]);
  const [transacoes, setTransacoes] = useState<Transacao[]>([]);
  const [totais, setTotais] = useState<ConsultaTotais | null>(null);
  const [carregando, setCarregando] = useState(true);
  const [erroGeral, setErroGeral] = useState('');
  const [aba, setAba] = useState<Aba>('pessoas');

  // Recarrega os três recursos de uma vez, mantendo tudo sincronizado
  // sempre que uma pessoa ou transação é criada/removida.
  const carregarDados = useCallback(async () => {
    try {
      setErroGeral('');
      const [listaPessoas, listaTransacoes, resumoTotais] = await Promise.all([
        pessoaService.listar(),
        transacaoService.listar(),
        totalService.consultar()
      ]);
      setPessoas(listaPessoas);
      setTransacoes(listaTransacoes);
      setTotais(resumoTotais);
    } catch (err) {
      setErroGeral(extrairMensagemErro(err));
    } finally {
      setCarregando(false);
    }
  }, []);

  useEffect(() => {
    carregarDados();
  }, [carregarDados]);

  async function handleSalvarPessoa(input: PessoaInput) {
    await pessoaService.criar(input);
    await carregarDados();
  }

  async function handleRemoverPessoa(id: number) {
    if (!confirm('Remover esta pessoa também apaga todas as transações dela. Deseja continuar?')) return;
    try {
      await pessoaService.remover(id);
      await carregarDados();
    } catch (err) {
      alert(extrairMensagemErro(err));
    }
  }

  async function handleSalvarTransacao(input: TransacaoInput) {
    try {
      await transacaoService.criar(input);
      await carregarDados();
    } catch (err) {
      // Propaga a mensagem de erro de regra de negócio (ex: menor de
      // idade tentando cadastrar receita) para o formulário exibir.
      throw new Error(extrairMensagemErro(err));
    }
  }

  if (carregando) {
    return <div className="carregando">Carregando...</div>;
  }

  return (
    <div className="dashboard">
      <header className="cabecalho">
        <h1>💰 Controle de Gastos Residenciais</h1>
      </header>

      {erroGeral && <p className="erro erro-geral">{erroGeral}</p>}

      <nav className="abas">
        <button className={aba === 'pessoas' ? 'aba ativa' : 'aba'} onClick={() => setAba('pessoas')}>
          Pessoas
        </button>
        <button className={aba === 'transacoes' ? 'aba ativa' : 'aba'} onClick={() => setAba('transacoes')}>
          Transações
        </button>
        <button className={aba === 'totais' ? 'aba ativa' : 'aba'} onClick={() => setAba('totais')}>
          Totais
        </button>
      </nav>

      {aba === 'pessoas' && (
        <div className="conteudo-aba">
          <PessoaForm aoSalvar={handleSalvarPessoa} />
          <div className="card">
            <h3>Pessoas cadastradas</h3>
            <PessoaList pessoas={pessoas} aoRemover={handleRemoverPessoa} />
          </div>
        </div>
      )}

      {aba === 'transacoes' && (
        <div className="conteudo-aba">
          <TransacaoForm pessoas={pessoas} aoSalvar={handleSalvarTransacao} />
          <div className="card">
            <h3>Transações</h3>
            <TransacaoList transacoes={transacoes} />
          </div>
        </div>
      )}

      {aba === 'totais' && (
        <div className="conteudo-aba">
          <div className="card">
            <h3>Totais por pessoa</h3>
            {totais && <TotaisView totais={totais} />}
          </div>
        </div>
      )}
    </div>
  );
}
