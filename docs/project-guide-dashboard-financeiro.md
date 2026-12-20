# Projeto: Dashboard Financeiro Pessoal

> Guia de produto, arquitetura e desenvolvimento  
> Stack principal: Angular + C# / ASP.NET Core + PostgreSQL  
> Objetivo: construir uma aplicação web responsiva para organizar receitas, despesas, contas, cartões, metas e acompanhar a saúde financeira.

---

## 1. Visão geral

A aplicação permitirá que uma pessoa registre e acompanhe sua vida financeira num único lugar. O painel principal deverá responder rapidamente:

- Quanto recebi neste mês?
- Quanto gastei?
- Quanto ainda tenho disponível?
- Em que categorias estou gastando mais?
- Como meus gastos evoluíram nos últimos meses?
- Quanto estou conseguindo poupar?
- Quais contas e faturas estão próximas do vencimento?
- Como está meu patrimônio?

A aplicação será inicialmente um **monólito modular**: uma API ASP.NET Core, uma aplicação Angular e um banco PostgreSQL. Não começar com microsserviços. Um monólito bem organizado é mais simples de desenvolver, testar, publicar e manter para este escopo.

### Objetivos do MVP

A primeira versão utilizável deve permitir:

1. Criar uma conta e entrar com segurança.
2. Cadastrar contas financeiras (ex.: conta corrente, carteira, poupança).
3. Cadastrar categorias de receitas e despesas.
4. Registrar, editar, consultar e excluir movimentações.
5. Registrar transferências entre contas sem distorcer receitas e despesas.
6. Filtrar movimentações por período, conta, categoria e tipo.
7. Exibir um dashboard mensal com indicadores e gráficos.
8. Usar a aplicação em desktop, tablet e celular.

### Fora do MVP

Deixar para versões futuras:

- Integração automática com bancos / Open Finance.
- Importação automática de extratos e faturas.
- Sincronização bancária em tempo real.
- Investimentos com cotações de mercado.
- Aplicativo nativo.
- Compartilhamento de finanças entre várias pessoas.
- Inteligência artificial para classificar despesas.
- Multi-moeda avançada.

É melhor terminar um núcleo pequeno e correto do que começar muitas funcionalidades sem concluir nenhuma.

---

## 2. Decisões tecnológicas

### 2.1 Banco relacional (SQL) ou NoSQL?

**Recomendação: PostgreSQL (SQL).**

Este domínio possui relações claras e precisa preservar a consistência dos valores. Uma movimentação pertence a uma conta, pode estar associada a uma categoria e a um usuário. Uma fatura possui lançamentos. Uma transferência relaciona duas contas.

| Critério | SQL / PostgreSQL | NoSQL / documento |
|---|---|---|
| Relações entre entidades | Natural, com chaves estrangeiras | Exige referências ou documentos embutidos |
| Transações | Muito adequado | Depende do banco e do modelo |
| Integridade dos dados | Constraints, FKs e transações | Geralmente mais responsabilidade na aplicação |
| Relatórios e agregações | SQL é excelente para consultas financeiras | Pode exigir modelagem específica |
| Alterações de estrutura | Migrações explícitas | Estrutura mais flexível |
| Melhor uso neste projeto | **Sim** | Não há necessidade inicial |

NoSQL não é inferior; resolve problemas diferentes. É útil quando a estrutura dos documentos varia bastante, quando há grande volume distribuído ou quando o acesso é naturalmente orientado a documentos. Não é a necessidade principal deste produto.

**Por que PostgreSQL?**

- É maduro, open source e amplamente utilizado.
- Tem transações e constraints para proteger a consistência.
- Suporta `numeric` / `decimal` para valores monetários.
- Possui bons recursos de índices e consultas agregadas.
- Pode armazenar JSONB quando houver um caso real para dados flexíveis.
- Integra-se ao Entity Framework Core pelo provider Npgsql.

Não armazenar dinheiro em `float` ou `double`. Usar `decimal` no C# e `numeric(18,2)` (ou precisão definida conscientemente) no PostgreSQL. Para moedas com outras escalas, definir a precisão de acordo com a moeda.

### 2.2 Stack recomendada

| Camada | Tecnologia | Responsabilidade |
|---|---|---|
| Front-end | Angular + TypeScript | Interface e experiência responsiva |
| Componentes visuais | Angular Material (opcional) | Inputs, tabelas, diálogos e acessibilidade |
| Estilo | CSS/SCSS + CSS Grid/Flexbox | Layout responsivo e identidade visual |
| Gráficos | Chart.js com integração Angular | Gráficos do dashboard |
| Back-end | C# + ASP.NET Core Web API | Regras de negócio e endpoints |
| ORM | Entity Framework Core | Persistência e consultas |
| Banco | PostgreSQL | Dados relacionais |
| Provider | Npgsql.EntityFrameworkCore.PostgreSQL | Comunicação EF Core/PostgreSQL |
| Autenticação | ASP.NET Core Identity | Cadastro, login e gestão de credenciais |
| Testes back-end | xUnit | Testes unitários e de integração |
| Testes front-end | Ferramentas de teste do Angular | Componentes, serviços e fluxos |
| Testes de API | Swagger / OpenAPI | Exploração e documentação da API |
| Ambiente local | Docker Compose | Subir banco e dependências |
| Versionamento | Git + GitHub | Histórico, branches e issues |
| CI | GitHub Actions (mais tarde) | Build e testes automatizados |

**Versões:** consultar as páginas oficiais antes de iniciar. Em dezembro de 2026, .NET 10 é uma opção LTS suportada; .NET 11 também está disponível, mas é STS. Para um projeto que prioriza estabilidade e tempo de suporte, começar com .NET 10 LTS é uma escolha conservadora. Usar uma versão estável e suportada do Angular no momento da criação, sem misturar versões incompatíveis de bibliotecas.

### 2.3 Bibliotecas: começar simples

Não instalar dezenas de pacotes no início.

- Angular: Router, HttpClient, Reactive Forms e Signals quando fizer sentido.
- UI: Angular Material **ou** componentes próprios. Não misturar vários kits visuais.
- Gráficos: Chart.js.
- Back-end: ASP.NET Core, EF Core, Npgsql, Identity.
- Validação: regras no domínio / aplicação e validação de entrada na API.
- Documentação: OpenAPI / Swagger.

Escolher Angular Material acelera formulários, menus, tabelas e diálogos. Ainda assim, o layout do dashboard deve ser construído com CSS Grid e Flexbox para controlar melhor a responsividade.

---

## 3. Arquitetura da aplicação

```text
┌──────────────────────────────────────────────┐
│                Navegador                     │
│                                              │
│  Angular                                    │
│  ├── Páginas / componentes                   │
│  ├── Serviços HTTP                           │
│  ├── Estado da interface                     │
│  └── Gráficos e formulários                  │
└──────────────────────┬───────────────────────┘
                       │ HTTPS / JSON
                       ▼
┌──────────────────────────────────────────────┐
│             ASP.NET Core Web API             │
│                                              │
│  ├── Endpoints / Controllers                 │
│  ├── Aplicação: casos de uso                 │
│  ├── Domínio: regras financeiras             │
│  ├── Infraestrutura: EF Core / Identity      │
│  └── Autorização e validação                 │
└──────────────────────┬───────────────────────┘
                       │ SQL
                       ▼
┌──────────────────────────────────────────────┐
│                  PostgreSQL                  │
│  Usuários, contas, categorias, lançamentos,  │
│  transferências, metas e faturas             │
└──────────────────────────────────────────────┘
```

### Organização sugerida do repositório

```text
finance-dashboard/
├── docs/
│   ├── project-guide.md
│   └── decisions/
├── frontend/
│   └── finance-dashboard-ui/
├── backend/
│   ├── FinanceDashboard.Api/
│   ├── FinanceDashboard.Application/
│   ├── FinanceDashboard.Domain/
│   ├── FinanceDashboard.Infrastructure/
│   └── FinanceDashboard.Tests/
├── docker/
│   └── docker-compose.yml
├── .gitignore
└── README.md
```

Não é obrigatório criar quatro projetos .NET logo no primeiro dia. Pode-se iniciar com uma API e separar os projetos conforme a estrutura estiver clara. Se optar pela estrutura acima, manter as dependências apontando para dentro: Domain não depende de Infrastructure nem de Api.

### Responsabilidade de cada camada

- **Domain:** entidades, enums, regras e invariantes financeiras. Não conhece banco, HTTP ou Angular.
- **Application:** casos de uso, contratos, DTOs e orquestração.
- **Infrastructure:** EF Core, PostgreSQL, Identity e implementações de persistência.
- **Api:** endpoints HTTP, autenticação, autorização, configuração e documentação.

Evitar criar abstrações sem necessidade. O objetivo é separar responsabilidades, não criar camadas só por formalidade.

---

## 4. Modelo inicial de dados

Este é um modelo inicial, não uma especificação imutável. Ajustar antes de criar as migrações.

### Entidades principais

#### User
- `Id`
- `Name`
- `Email`
- Campos de autenticação gerenciados pelo ASP.NET Core Identity
- `CreatedAt`

#### FinancialAccount
Representa onde o dinheiro está ou de onde sai.

- `Id`
- `UserId`
- `Name` (ex.: Conta principal)
- `Type` (Checking, Savings, Cash, Investment, CreditCard — avaliar cartão separadamente)
- `CurrencyCode` (ex.: BRL)
- `InitialBalance`
- `IsActive`
- `CreatedAt`

#### Category
- `Id`
- `UserId` (nulo apenas para categorias padrão globais, se forem implementadas)
- `Name`
- `Type` (Income ou Expense)
- `Color`
- `Icon`
- `IsActive`

#### Transaction
Uma movimentação financeira.

- `Id`
- `UserId`
- `AccountId`
- `CategoryId` (opcional em alguns casos)
- `Type` (Income ou Expense)
- `Description`
- `Amount` (`decimal`)
- `OccurredAt` (data em que ocorreu)
- `DueDate` (opcional)
- `Status` (Pending, Paid, Cancelled)
- `Notes` (opcional)
- `CreatedAt`
- `UpdatedAt`

#### Transfer
Transferência entre contas próprias.

- `Id`
- `UserId`
- `SourceAccountId`
- `DestinationAccountId`
- `Amount`
- `OccurredAt`
- `Description`

#### Goal
- `Id`
- `UserId`
- `Name`
- `TargetAmount`
- `TargetDate`
- `CreatedAt`
- `IsCompleted`

O progresso da meta deve ser calculado a partir de contribuições ou de uma relação explícita de movimentações, conforme a regra escolhida. Não duplicar dinheiro em uma tabela de saldo sem definir como ele será reconciliado.

### Diagrama simplificado

```text
User 1 ─── N FinancialAccount
User 1 ─── N Category
User 1 ─── N Transaction
User 1 ─── N Transfer
User 1 ─── N Goal

FinancialAccount 1 ─── N Transaction
Category         1 ─── N Transaction

Transfer ─── conta de origem
         └── conta de destino
```

### Regras financeiras que devem ser definidas antes de programar

Estas decisões são fundamentais:

1. **Transferência não é receita nem despesa.** Mover R$ 500 da conta corrente para a poupança não significa ganhar ou gastar R$ 500.
2. **Cartão de crédito exige cuidado para não duplicar despesas.** Se uma compra de R$ 100 já foi registrada como despesa, o pagamento da fatura não pode ser contado novamente como despesa. Modelar compra, fatura e liquidação de forma coerente.
3. **Saldo de conta e resultado mensal são conceitos diferentes.** Saldo considera o histórico da conta; resultado mensal considera receitas menos despesas do período.
4. **Agendado não significa pago.** Separar movimentações previstas das efetivamente liquidadas.
5. **Estornos e cancelamentos precisam de regra explícita.** Não apagar silenciosamente movimentações já contabilizadas; considerar cancelamento ou lançamento de estorno.
6. **Valores monetários usam decimal/numeric.** Nunca usar ponto flutuante binário para dinheiro.
7. **Definir moeda.** Para o MVP, pode-se limitar a BRL. Se houver mais moedas, não somar valores de moedas diferentes sem conversão explícita.
8. **Definir datas.** Guardar instantes em UTC quando houver horário; para lançamentos financeiros, considerar também a data civil local do usuário. Evitar que uma movimentação mude de dia por conversão de fuso.
9. **Isolamento por usuário.** Toda consulta e alteração deve ser limitada ao usuário autenticado. Nunca confiar em `UserId` enviado livremente pelo navegador.
10. **Histórico e auditoria.** Registrar criação e atualização. Avaliar trilha de auditoria para operações financeiras relevantes.

### Índices e integridade

- Chaves estrangeiras entre contas, categorias e movimentações.
- Índices em `UserId`, `OccurredAt`, `AccountId` e `CategoryId`, conforme consultas reais.
- Constraints para valores positivos, tipos válidos e origem diferente do destino.
- Garantir que a conta e a categoria pertençam ao usuário autenticado.
- Usar transações de banco ao criar operações que alterem mais de uma entidade.

---

## 5. Exemplo de dashboard

Os valores abaixo são fictícios. O objetivo é mostrar hierarquia e distribuição dos elementos, não impor uma identidade visual definitiva.

### 5.1 Wireframe para desktop

```text
┌─────────────────────────────────────────────────────────────────────────────┐
│ FINANCEIRO        Visão geral   Movimentações   Contas   Metas      Perfil  │
├───────────────┬─────────────────────────────────────────────────────────────┤
│               │  Bom dia!                                  [Dezembro 2026 ▼]│
│  Visão geral  │  Aqui está o resumo das tuas finanças.                      │
│               │                                                             │
│  Lançamentos  │  ┌────────────────┐ ┌────────────────┐ ┌────────────────┐   │
│               │  │ RECEITAS       │ │ DESPESAS       │ │ SALDO DO MÊS   │   │
│  Contas       │  │ R$ 7.500,00    │ │ R$ 4.820,00    │ │ R$ 2.680,00    │   │
│               │  │ + 4% vs mês    │ │ - 2% vs mês    │ │ 35,7% poupado  │   │
│  Cartões      │  └────────────────┘ └────────────────┘ └────────────────┘   │
│               │                                                             │
│  Categorias   │  ┌────────────────────────────┐ ┌────────────────────────┐  │
│               │  │ Receitas x despesas         │ │ Despesas por categoria │  │
│  Metas        │  │                            │ │                        │  │
│               │  │        [gráfico barras]     │ │     [gráfico rosca]    │  │
│  Relatórios   │  │                            │ │                        │  │
│               │  └────────────────────────────┘ └────────────────────────┘  │
│               │                                                             │
│               │  ┌────────────────────────────┐ ┌────────────────────────┐  │
│               │  │ Últimas movimentações      │ │ Contas a vencer        │  │
│               │  │ 02/12 Salário  +7.500       │ │ Internet  20/12 R$ 120 │  │
│               │  │ 03/12 Mercado    -450       │ │ Energia   22/12 R$ 180 │  │
│               │  │ 05/12 Internet   -120       │ │ Cartão    25/12 R$ 900 │  │
│               │  └────────────────────────────┘ └────────────────────────┘  │
└───────────────┴─────────────────────────────────────────────────────────────┘
```

### 5.2 Wireframe para celular

Em telas pequenas, não tentar comprimir o dashboard desktop. Reorganizar os elementos em uma única coluna.

```text
┌──────────────────────────────┐
│ ☰  FINANCEIRO             ◉  │
├──────────────────────────────┤
│ Olá!                         │
│ [ Dezembro de 2026       ▼ ] │
│                              │
│ ┌──────────────────────────┐ │
│ │ SALDO DO MÊS             │ │
│ │ R$ 2.680,00              │ │
│ │ 35,7% da receita         │ │
│ └──────────────────────────┘ │
│                              │
│ ┌────────────┐ ┌────────────┐│
│ │ RECEITAS   │ │ DESPESAS   ││
│ │ R$ 7.500   │ │ R$ 4.820   ││
│ └────────────┘ └────────────┘│
│                              │
│ Receitas x despesas          │
│ ┌──────────────────────────┐ │
│ │       gráfico            │ │
│ └──────────────────────────┘ │
│                              │
│ Despesas por categoria       │
│ ┌──────────────────────────┐ │
│ │       gráfico            │ │
│ └──────────────────────────┘ │
│                              │
│ Últimas movimentações        │
│ Salário             +7.500   │
│ Mercado               -450   │
│ Internet              -120   │
│                              │
│ [Visão geral] [ + ] [Perfil] │
└──────────────────────────────┘
```

### 5.3 Regras de responsividade

Usar primeiro uma abordagem mobile-first.

- **Celular (até ~600 px):** menu recolhido, indicadores em uma ou duas colunas conforme a largura, gráficos empilhados, tabelas transformadas em listas/cartões ou com rolagem horizontal controlada.
- **Tablet (~600–900 px):** menu lateral recolhível, indicadores em duas colunas e gráficos em uma ou duas colunas.
- **Desktop (acima de ~900 px):** menu lateral fixo, indicadores em três ou quatro colunas, gráficos lado a lado.
- **Telas largas:** limitar a largura do conteúdo para evitar linhas excessivamente longas.
- Não depender somente de breakpoints fixos: usar `minmax()`, `auto-fit`, `clamp()` e unidades flexíveis.
- Garantir áreas de toque confortáveis, fontes legíveis, contraste e foco visível.
- Não comunicar receitas/despesas apenas por cor; incluir texto, ícone ou sinal.
- Testar em larguras reais e com zoom do navegador.

Exemplo de estrutura CSS:

```scss
.dashboard-grid {
  display: grid;
  grid-template-columns: repeat(2, minmax(0, 1fr));
  gap: 1rem;
}

.summary-cards {
  display: grid;
  grid-template-columns: repeat(3, minmax(0, 1fr));
  gap: 1rem;
}

@media (max-width: 900px) {
  .dashboard-layout {
    grid-template-columns: 1fr;
  }

  .summary-cards {
    grid-template-columns: repeat(2, minmax(0, 1fr));
  }
}

@media (max-width: 600px) {
  .dashboard-grid,
  .summary-cards {
    grid-template-columns: 1fr;
  }
}
```

Este CSS é apenas um ponto de partida. Ajustar conforme o conteúdo e testar com dados reais.

### 5.4 Conteúdo e significado dos indicadores

- **Receitas do período:** soma das receitas efetivadas no intervalo.
- **Despesas do período:** soma das despesas efetivadas no intervalo.
- **Resultado:** receitas menos despesas no intervalo.
- **Taxa de poupança:** resultado positivo dividido pelas receitas; definir como tratar resultado negativo ou receita zero.
- **Despesas por categoria:** soma das despesas efetivadas agrupadas por categoria.
- **Evolução mensal:** receitas e despesas agrupadas por mês.
- **Próximos vencimentos:** compromissos pendentes ordenados por data.

Mostrar o período aplicado e permitir que o usuário saiba se está vendo valores pagos, previstos ou ambos.

---

## 6. Contrato inicial da API

Definir contratos claros antes de ligar o Angular ao back-end. Os nomes abaixo são sugestões.

### Autenticação

| Método | Rota | Objetivo |
|---|---|---|
| POST | `/api/auth/register` | Criar usuário |
| POST | `/api/auth/login` | Entrar |
| POST | `/api/auth/logout` | Sair |
| GET | `/api/auth/me` | Obter usuário atual |

### Contas

| Método | Rota | Objetivo |
|---|---|---|
| GET | `/api/accounts` | Listar contas |
| POST | `/api/accounts` | Criar conta |
| GET | `/api/accounts/{id}` | Consultar conta |
| PUT | `/api/accounts/{id}` | Atualizar conta |
| DELETE | `/api/accounts/{id}` | Desativar conta |

### Categorias

| Método | Rota | Objetivo |
|---|---|---|
| GET | `/api/categories` | Listar categorias |
| POST | `/api/categories` | Criar categoria |
| PUT | `/api/categories/{id}` | Atualizar categoria |
| DELETE | `/api/categories/{id}` | Desativar categoria |

### Movimentações

| Método | Rota | Objetivo |
|---|---|---|
| GET | `/api/transactions` | Listar com filtros e paginação |
| POST | `/api/transactions` | Criar movimentação |
| GET | `/api/transactions/{id}` | Consultar |
| PUT | `/api/transactions/{id}` | Atualizar |
| DELETE | `/api/transactions/{id}` | Cancelar ou excluir conforme regra |

Filtros recomendados: `from`, `to`, `accountId`, `categoryId`, `type`, `status`, `page`, `pageSize`.

### Transferências e dashboard

| Método | Rota | Objetivo |
|---|---|---|
| POST | `/api/transfers` | Criar transferência |
| GET | `/api/transfers` | Consultar transferências |
| GET | `/api/dashboard/summary` | Indicadores do período |
| GET | `/api/dashboard/cash-flow` | Série mensal de receitas e despesas |
| GET | `/api/dashboard/expenses-by-category` | Distribuição de despesas |
| GET | `/api/dashboard/upcoming` | Próximos vencimentos |

Exemplo de resposta resumida:

```json
{
  "period": {
    "from": "2026-12-01",
    "to": "2026-12-31"
  },
  "income": 7500.00,
  "expenses": 4820.00,
  "result": 2680.00,
  "savingsRate": 35.73,
  "currency": "BRL"
}
```

A API deve devolver valores numéricos em formato consistente. A formatação `R$ 7.500,00` é responsabilidade da interface.

---

## 7. Plano de desenvolvimento — etapa por etapa

A ordem abaixo foi pensada para reduzir retrabalho. Não avançar só porque o código compila: cumprir os critérios de conclusão de cada etapa.

### Fase 0 — Preparação e escopo

**Objetivo:** saber exatamente o que será construído na primeira versão.

Tarefas:
- [ ] Criar repositório Git.
- [ ] Criar este diretório `docs/`.
- [ ] Escrever o objetivo do produto em poucas linhas.
- [ ] Definir o que entra e o que não entra no MVP.
- [ ] Definir regras de receitas, despesas, transferências e cartões.
- [ ] Definir moeda inicial (sugestão: BRL).
- [ ] Desenhar as telas principais em papel, Figma ou ferramenta semelhante.
- [ ] Criar um quadro de tarefas: Backlog → To Do → Doing → Tests → Done.

**Concluída quando:** o MVP e as regras financeiras estiverem documentados, sem dúvidas sobre o significado de saldo, despesa e transferência.

### Fase 1 — Preparar o ambiente

**Objetivo:** conseguir executar todos os componentes localmente.

Tarefas:
- [ ] Instalar SDK do .NET escolhido.
- [ ] Instalar Node.js em versão LTS compatível com Angular.
- [ ] Instalar Angular CLI.
- [ ] Instalar PostgreSQL localmente ou usar Docker.
- [ ] Instalar Docker e Docker Compose (se escolhidos).
- [ ] Configurar editor/IDE.
- [ ] Criar `.gitignore`.
- [ ] Criar `docker-compose.yml` para PostgreSQL.
- [ ] Criar um banco de desenvolvimento.
- [ ] Testar conexão com o banco.

**Concluída quando:** banco sobe com um comando e os ambientes front-end e back-end executam sem erro.

### Fase 2 — Criar a estrutura do back-end

**Objetivo:** preparar a API antes de implementar funcionalidades.

Tarefas:
- [ ] Criar solução .NET.
- [ ] Criar projeto ASP.NET Core Web API.
- [ ] Criar projetos Domain, Application e Infrastructure se a separação for adotada.
- [ ] Configurar referências entre projetos.
- [ ] Configurar EF Core e provider Npgsql.
- [ ] Configurar connection string por variável de ambiente ou secrets locais.
- [ ] Configurar OpenAPI.
- [ ] Criar endpoint de health check.
- [ ] Criar primeiro teste automatizado.
- [ ] Fazer primeiro commit funcional.

**Concluída quando:** API inicia, health check responde e a documentação OpenAPI está acessível em desenvolvimento.

### Fase 3 — Modelar banco e persistência

**Objetivo:** criar uma base confiável para os dados financeiros.

Tarefas:
- [ ] Criar entidades e enums.
- [ ] Configurar relacionamentos e constraints.
- [ ] Definir precisão decimal dos valores.
- [ ] Configurar datas e moeda.
- [ ] Criar `DbContext`.
- [ ] Criar primeira migration.
- [ ] Aplicar migration no banco local.
- [ ] Criar dados de desenvolvimento (seed) sem dados pessoais reais.
- [ ] Testar criação e leitura de entidades.
- [ ] Verificar que um usuário não consegue acessar dados de outro.

**Concluída quando:** estrutura do banco existe e os relacionamentos e restrições são testados.

### Fase 4 — Autenticação e segurança básica

**Objetivo:** garantir que cada pessoa veja somente os próprios dados.

Tarefas:
- [ ] Integrar ASP.NET Core Identity.
- [ ] Implementar cadastro.
- [ ] Implementar login e logout.
- [ ] Implementar endpoint do usuário atual.
- [ ] Definir estratégia de autenticação para SPA.
- [ ] Se usar cookies, configurar `HttpOnly`, `Secure`, `SameSite` e proteção contra CSRF conforme o cenário.
- [ ] Se usar tokens, não guardar tokens sensíveis em `localStorage` sem avaliar os riscos; preferir arquitetura segura com cookies ou BFF quando apropriado.
- [ ] Implementar autorização.
- [ ] Validar propriedade dos recursos no servidor.
- [ ] Adicionar rate limiting nos endpoints sensíveis.
- [ ] Não registrar senhas, tokens ou dados financeiros sensíveis nos logs.

**Concluída quando:** cadastro/login/logout funcionam e testes provam isolamento entre usuários.

### Fase 5 — Primeira funcionalidade vertical: contas

**Objetivo:** concluir uma funcionalidade de ponta a ponta.

Tarefas:
- [ ] Criar endpoints de contas.
- [ ] Implementar regras de validação.
- [ ] Implementar persistência.
- [ ] Criar testes unitários e de integração.
- [ ] Criar projeto Angular.
- [ ] Configurar rotas.
- [ ] Criar tela de listagem de contas.
- [ ] Criar formulário de cadastro/edição.
- [ ] Integrar Angular com API.
- [ ] Exibir estados de carregamento, vazio e erro.
- [ ] Testar em celular e desktop.

**Concluída quando:** é possível cadastrar, listar, editar e desativar uma conta pela interface.

### Fase 6 — Categorias

**Objetivo:** organizar as movimentações.

Tarefas:
- [ ] Definir categorias iniciais de receita e despesa.
- [ ] Criar endpoints.
- [ ] Implementar validações e autorização.
- [ ] Criar tela de categorias.
- [ ] Permitir criar e editar categorias próprias.
- [ ] Diferenciar categoria de receita e de despesa.
- [ ] Impedir associação inválida entre tipo de movimentação e categoria.
- [ ] Testar.

**Concluída quando:** categorias podem ser gerenciadas e aparecem corretamente nos formulários.

### Fase 7 — Movimentações

**Objetivo:** implementar o núcleo do produto.

Tarefas:
- [ ] Criar endpoint de criação de receita.
- [ ] Criar endpoint de criação de despesa.
- [ ] Criar listagem paginada.
- [ ] Criar filtros por período, conta, categoria, tipo e status.
- [ ] Criar edição e cancelamento.
- [ ] Validar valores e datas.
- [ ] Garantir que conta e categoria pertencem ao usuário.
- [ ] Implementar formulário Angular.
- [ ] Implementar tabela/lista responsiva.
- [ ] Adicionar paginação e filtros.
- [ ] Criar testes para cada regra financeira.

**Concluída quando:** é possível registrar e consultar receitas e despesas, e os filtros retornam resultados corretos.

### Fase 8 — Transferências e consistência financeira

**Objetivo:** evitar que transferências sejam confundidas com receitas ou despesas.

Tarefas:
- [ ] Criar operação de transferência.
- [ ] Validar conta de origem e destino.
- [ ] Impedir transferência para a mesma conta.
- [ ] Validar saldo se a regra do produto exigir.
- [ ] Executar a operação numa transação do banco.
- [ ] Exibir transferência no histórico das duas contas.
- [ ] Garantir que ela não entra nos totais de receita/despesa.
- [ ] Criar testes de consistência.

**Concluída quando:** transferências atualizam corretamente a posição das contas sem alterar os totais de receitas e despesas.

### Fase 9 — Dashboard e relatórios

**Objetivo:** transformar dados em informação útil.

Tarefas:
- [ ] Definir exatamente cada KPI.
- [ ] Criar endpoint de resumo por período.
- [ ] Criar endpoint de fluxo mensal.
- [ ] Criar endpoint de despesas por categoria.
- [ ] Criar endpoint de próximos vencimentos.
- [ ] Fazer agregações no banco quando adequado, evitando carregar todos os lançamentos sem necessidade.
- [ ] Criar cards de indicadores no Angular.
- [ ] Criar gráficos.
- [ ] Implementar filtro de período.
- [ ] Implementar estados sem dados.
- [ ] Conferir os números com cálculos manuais e cenários de teste.

**Concluída quando:** os números do dashboard batem com os lançamentos e mudam corretamente ao alterar o período.

### Fase 10 — Responsividade e acessibilidade

**Objetivo:** entregar uma experiência confortável em qualquer tamanho de tela.

Tarefas:
- [ ] Definir tokens de cor, espaçamento, tipografia, bordas e sombras.
- [ ] Implementar navegação desktop e mobile.
- [ ] Testar em larguras de 360, 390, 768, 1024 e 1440 px.
- [ ] Corrigir overflow horizontal.
- [ ] Adaptar tabelas para telas pequenas.
- [ ] Verificar legibilidade dos gráficos.
- [ ] Garantir foco por teclado.
- [ ] Adicionar labels aos campos.
- [ ] Verificar contraste.
- [ ] Não usar somente cor para representar estado.
- [ ] Testar zoom de 200%.

**Concluída quando:** fluxos essenciais funcionam sem perda de conteúdo ou ações em celular, tablet e desktop.

### Fase 11 — Testes, qualidade e proteção de dados

**Objetivo:** reduzir erros antes de publicar.

Tarefas:
- [ ] Testes unitários das regras do domínio.
- [ ] Testes de integração da API com banco de teste.
- [ ] Testes dos serviços e componentes Angular.
- [ ] Testes dos fluxos principais (cadastro, login, lançamento, transferência, dashboard).
- [ ] Testar usuário A tentando acessar dados do usuário B.
- [ ] Testar valores zero, negativos, muito grandes e casas decimais.
- [ ] Testar datas no limite de mês e ano.
- [ ] Testar lançamentos pendentes, pagos, cancelados e estornados.
- [ ] Verificar logs e mensagens de erro.
- [ ] Revisar dependências e segredos.
- [ ] Criar rotina de backup e testar restauração.

**Concluída quando:** os cenários críticos têm testes repetíveis e não há falhas conhecidas nos fluxos principais.

### Fase 12 — Publicação

**Objetivo:** disponibilizar a aplicação com segurança.

Tarefas:
- [ ] Escolher hospedagem para front-end, API e PostgreSQL.
- [ ] Configurar domínio e HTTPS.
- [ ] Separar ambientes de desenvolvimento e produção.
- [ ] Configurar variáveis e secrets fora do repositório.
- [ ] Executar migrations com procedimento controlado.
- [ ] Configurar backup automático.
- [ ] Configurar logs e monitoramento.
- [ ] Configurar pipeline de build e testes.
- [ ] Fazer publicação inicial.
- [ ] Executar smoke tests em produção.
- [ ] Documentar como atualizar e restaurar o sistema.

**Concluída quando:** aplicação está publicada, HTTPS ativo, backup verificado e processo de atualização documentado.

---

## 8. Estratégia de testes

Priorizar testes que protegem os cálculos financeiros.

### Exemplos de cenários obrigatórios

| Cenário | Resultado esperado |
|---|---|
| Receita de R$ 1.000 | Receitas aumentam em R$ 1.000 |
| Despesa de R$ 200 | Despesas aumentam em R$ 200 |
| Transferência de R$ 300 | Não altera receita nem despesa |
| Lançamento pendente | Não entra no total efetivado, se essa for a regra |
| Lançamento cancelado | Não entra nos totais |
| Usuário A consulta conta do B | API responde sem revelar os dados |
| Receita zero no período | Taxa de poupança não gera divisão por zero |
| Despesa no último dia do mês | Entra no mês correto |
| Compra no cartão e pagamento da fatura | Não duplica a despesa |
| Estorno | Reverte o efeito conforme a regra definida |

### Pirâmide de testes

- Muitos testes unitários para regras simples e cálculos.
- Testes de integração para persistência, autorização e endpoints.
- Alguns testes ponta a ponta para os principais fluxos da interface.

---

## 9. Segurança e privacidade

Embora seja um projeto pessoal/portfólio, dados financeiros exigem cuidado.

- Usar HTTPS em produção.
- Usar ASP.NET Core Identity; não implementar armazenamento de senha manualmente.
- Nunca salvar senhas em texto puro.
- Não colocar secrets no Git.
- Validar toda entrada no servidor.
- Aplicar autorização por usuário em todas as consultas e mutações.
- Usar proteção contra CSRF quando a autenticação for baseada em cookies.
- Configurar CORS apenas para origens necessárias.
- Limitar tentativas em endpoints de autenticação.
- Não enviar valores financeiros para serviços externos sem consentimento.
- Minimizar dados pessoais coletados.
- Ter política de backup, retenção e exclusão.
- Considerar obrigações da LGPD antes de disponibilizar o produto a terceiros.

---

## 10. Padrão visual e experiência

### Direção visual sugerida

- Aparência limpa, moderna e discreta.
- Fundo neutro e cartões com contraste suficiente.
- Uma cor primária para ações e navegação.
- Verde para valores positivos e vermelho para negativos, sempre acompanhados de texto/sinal.
- Tipografia legível e números alinhados.
- Evitar excesso de gráficos: cada gráfico deve responder a uma pergunta.
- Usar ícones consistentes.
- Formulários curtos, com validação próxima ao campo.
- Ações destrutivas devem pedir confirmação.

### Navegação principal

1. Visão geral
2. Movimentações
3. Contas
4. Cartões (depois do MVP, se o modelo estiver definido)
5. Categorias
6. Metas
7. Relatórios
8. Configurações

### Estados que toda tela deve contemplar

- Carregando.
- Com dados.
- Sem dados (com orientação para começar).
- Erro (com opção de tentar novamente).
- Sem resultados para os filtros.
- Ação concluída.

---

## 11. Organização do trabalho

Sugestão de colunas para o quadro:

`Backlog → To Do → Doing → Tests → Done`

Cada tarefa deve ser pequena o suficiente para ser concluída e testada. Exemplo:

- “Criar endpoint de contas” é grande.
- “Criar endpoint GET para listar contas do usuário autenticado” é mais claro.
- “Criar teste garantindo que contas de outro usuário não aparecem” é uma tarefa própria.

### Definição de pronto (Definition of Done)

Uma tarefa só vai para Done quando:

- [ ] Código implementado.
- [ ] Validações e erros tratados.
- [ ] Testes relevantes executados.
- [ ] Interface responsiva, se houver UI.
- [ ] Autorização verificada, se envolver dados do usuário.
- [ ] Documentação atualizada quando necessário.
- [ ] Alterações commitadas no Git.

---

## 12. Primeiro sprint sugerido

Não começar pelo dashboard. Primeiro construir a fundação.

### Sprint 1 — Fundação técnica

1. Criar repositório.
2. Criar estrutura de pastas.
3. Criar API ASP.NET Core.
4. Criar aplicação Angular.
5. Subir PostgreSQL via Docker Compose.
6. Conectar API ao PostgreSQL.
7. Configurar OpenAPI.
8. Criar endpoint de health check.
9. Criar página inicial simples no Angular.
10. Confirmar que front-end e back-end se comunicam.
11. Adicionar instruções para executar o projeto no README.
12. Fazer commit e registrar decisões técnicas.

**Resultado esperado:** uma página Angular consegue chamar a API ASP.NET Core, e a API consegue consultar o PostgreSQL.

Depois disso, seguir para autenticação e a primeira funcionalidade vertical (contas).

---

## 13. Referências oficiais para estudo

Consultar sempre a documentação correspondente à versão instalada.

- .NET — política de suporte: https://dotnet.microsoft.com/en-us/platform/support/policy
- ASP.NET Core — documentação: https://learn.microsoft.com/aspnet/core
- Entity Framework Core — documentação: https://learn.microsoft.com/ef/core
- Npgsql — provider PostgreSQL para EF Core: https://www.npgsql.org/efcore/
- PostgreSQL — documentação: https://www.postgresql.org/docs/
- Angular — documentação oficial: https://angular.dev/
- Angular — boas práticas: https://angular.dev/best-practices
- Angular Material: https://material.angular.dev/
- Chart.js: https://www.chartjs.org/docs/
- Docker Compose: https://docs.docker.com/compose/

---

## 14. Decisões em aberto — preencher antes de avançar

- [ ] Nome do produto.
- [ ] Será somente para uso pessoal ou terá vários usuários?
- [ ] A moeda inicial será somente BRL?
- [ ] O MVP terá cartão de crédito ou isso ficará para a segunda versão?
- [ ] Lançamentos serão registrados somente depois de pagos ou também serão previstos?
- [ ] O saldo inicial das contas será informado manualmente?
- [ ] A aplicação será publicada na internet ou ficará local durante o desenvolvimento?
- [ ] Qual estratégia de autenticação será usada para Angular + API?

Não é necessário resolver tudo no primeiro dia. As decisões que afetam o modelo de dados (cartão, moeda, datas e status) devem ser resolvidas antes de implementar essas funcionalidades.

---

## 15. Como usar este documento

1. Manter este arquivo em `docs/project-guide.md`.
2. Trabalhar uma fase de cada vez.
3. Transformar cada checklist em tarefas no quadro.
4. Não marcar uma fase como concluída sem cumprir seus critérios.
5. Registrar decisões importantes em `docs/decisions/`.
6. Atualizar este documento quando uma decisão mudar.
7. Fazer commits pequenos e frequentes.

**Regra principal:** primeiro garantir que os dados e cálculos financeiros estão corretos; depois investir em gráficos, animações e refinamento visual. Um dashboard bonito com números incorretos é pior do que uma interface simples e confiável.
