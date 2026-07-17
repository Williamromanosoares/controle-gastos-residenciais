<<<<<<< HEAD
# Controle de Gastos Residenciais

Sistema para cadastro de pessoas, cadastro de transações (receitas/despesas) e consulta de totais consolidados.

- **Backend:** .NET 8 (ASP.NET Core Web API) + Entity Framework Core + SQLite
- **Frontend:** React + TypeScript (Vite)
- **Persistência:** os dados são gravados em um arquivo `ControleGastos.db` (SQLite) na pasta do backend, portanto continuam disponíveis mesmo após fechar a aplicação.

## Estrutura

```
controle-gastos-residenciais/
├── backend/
│   └── ControleGastos.API/
│       ├── Controllers/     # PessoasController, TransacoesController, TotaisController
│       ├── Data/            # AppDbContext (EF Core)
│       ├── DTOs/            # Objetos de entrada/saída da API
│       ├── Models/          # Pessoa, Transacao, TipoTransacao
│       ├── Services/        # Regras de negócio (PessoaService, TransacaoService, TotalService)
│       ├── Program.cs
│       └── appsettings.json
│
├── frontend/
│   ├── src/
│   │   ├── components/      # PessoaForm/List, TransacaoForm/List, TotaisView
│   │   ├── pages/           # Dashboard (abas: Pessoas, Transações, Totais)
│   │   ├── services/        # api.ts (chamadas HTTP)
│   │   └── types/
│   └── package.json
│
└── README.md
```

## Regras de negócio implementadas

1. **Cadastro de pessoas** — criação, listagem e remoção. Identificador (`Id`) gerado automaticamente pelo banco.
2. **Exclusão em cascata** — ao remover uma pessoa, todas as suas transações são apagadas automaticamente (configurado via `OnDelete(DeleteBehavior.Cascade)` em `AppDbContext.cs`).
3. **Cadastro de transações** — criação e listagem (sem edição/deleção, conforme especificado). A pessoa referenciada precisa existir.
4. **Menor de idade só cadastra despesa** — se a pessoa tiver menos de 18 anos, a API rejeita (HTTP 400) qualquer tentativa de cadastrar uma transação do tipo `Receita` para ela. A regra está centralizada em `TransacaoService.CriarAsync` e também é refletida na UI (opção "Receita" desabilitada no formulário quando a pessoa selecionada é menor de idade).
5. **Consulta de totais** — lista todas as pessoas com total de receitas, despesas e saldo (`receita - despesa`), seguida do total geral do sistema. Implementada em `TotalService.ConsultarAsync`.

Todo o código está comentado explicando a lógica de cada regra — veja principalmente `Models/Pessoa.cs`, `Data/AppDbContext.cs`, `Services/TransacaoService.cs` e `Services/TotalService.cs`.

## Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js 18+](https://nodejs.org/) e npm

## Como rodar o backend

```bash
cd backend/ControleGastos.API
dotnet restore
dotnet run
```

A API sobe em `http://localhost:5000` (Swagger em `http://localhost:5000/swagger`).

Na primeira execução, o Entity Framework cria automaticamente o arquivo `ControleGastos.db` (SQLite) com o schema do banco. Esse arquivo persiste os dados entre execuções.

## Como rodar o frontend

Em outro terminal:

```bash
cd frontend
npm install
npm run dev
```

A aplicação abre em `http://localhost:5173`. O arquivo `.env` já aponta para `http://localhost:5000/api` (ajuste `VITE_API_URL` se mudar a porta do backend).

## Endpoints da API

| Método | Rota                     | Descrição                                                |
|--------|---------------------------|-----------------------------------------------------------|
| GET    | `/api/pessoas`            | Lista pessoas                                              |
| GET    | `/api/pessoas/{id}`       | Obtém uma pessoa                                           |
| POST   | `/api/pessoas`            | Cria pessoa                                                 |
| DELETE | `/api/pessoas/{id}`       | Remove pessoa (e suas transações, em cascata)              |
| GET    | `/api/transacoes`         | Lista transações (filtro opcional: `?pessoaId=`)           |
| POST   | `/api/transacoes`         | Cria transação (valida pessoa existente e regra do menor)  |
| GET    | `/api/totais`             | Totais por pessoa + total geral                             |

## Publicando no Git (para envio do desafio)

```bash
cd controle-gastos-residenciais
git init
git add .
git commit -m "Implementação do desafio: controle de gastos residenciais"
git branch -M main
git remote add origin <URL_DO_SEU_REPOSITORIO_VAZIO>
git push -u origin main
```

Lembre-se de deixar o repositório **público** antes de enviar o link.

## Build de produção

```bash
# Backend
cd backend/ControleGastos.API
dotnet publish -c Release -o ./publish

# Frontend
cd frontend
npm run build
```
=======
# controle-gastos-residenciais
controle-gastos-residenciais
>>>>>>> 67cd3fbafbd03f0511248dc104442992b26ad875
