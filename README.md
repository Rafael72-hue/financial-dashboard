# Financial Dashboard

Aplicacao web para ajudar usuarios a acompanhar suas financas pessoais. O projeto contem uma API ASP.NET Core, um frontend Angular e PostgreSQL.

## Tecnologias

- .NET 10
- Entity Framework Core
- PostgreSQL 17
- Angular 22
- Docker Compose

## Estrutura

- `backend/src`: API, models, DbContext e migrations
- `frontend`: aplicacao Angular
- `docker/docker-compose.yml`: banco PostgreSQL
- `docs`: documentacao do projeto

## Pre-requisitos

- Docker Desktop ou Docker Engine
- .NET SDK 10
- Node.js compativel com Angular 22
- npm
- EF Core CLI:

```bash
dotnet tool install --global dotnet-ef --version 10.*
```

## Instalar dependencias

Na raiz do projeto:

```bash
dotnet restore backend/src/MinhaApi.csproj
npm --prefix frontend install
```

## Banco de dados

Iniciar o PostgreSQL:

```bash
docker compose -f docker/docker-compose.yml up -d db
```

Aplicar as migrations do EF Core:

```bash
dotnet ef database update \
  --project backend/src/MinhaApi.csproj \
  --startup-project backend/src/MinhaApi.csproj \
  --context AppDbContext
```

Criar uma nova migration depois de alterar os models:

```bash
dotnet ef migrations add NomeDaMigration \
  --project backend/src/MinhaApi.csproj \
  --startup-project backend/src/MinhaApi.csproj \
  --context AppDbContext \
  --output-dir Migrations
```

Conexao padrao:

- Host: `localhost`
- Porta: `5432`
- Database: `app_db`
- Usuario: `admin`
- Senha: `changeme`

Parar o banco:

```bash
docker compose -f docker/docker-compose.yml stop db
```

Remover o banco e todos os dados:

```bash
docker compose -f docker/docker-compose.yml down -v
```

## Executar a API

```bash
dotnet run --project backend/src/MinhaApi.csproj
```

A API usa HTTPS conforme a configuracao do launch profile. Em ambiente de desenvolvimento, a documentacao OpenAPI/Scalar e exibida pela aplicacao.

Compilar a API:

```bash
dotnet build backend/src/MinhaApi.csproj
```

## Executar o frontend

```bash
npm --prefix frontend start
```

O Angular inicia normalmente em `http://localhost:4200`.

Compilar o frontend:

```bash
npm --prefix frontend run build
```

Executar os testes do frontend:

```bash
npm --prefix frontend test
```

## Enums

Os campos com valores especificos foram definidos em enums do namespace `backend.Models`:

- `AccountType`: `Checking`, `Savings`, `Cash`, `Investment`, `CreditCard`
- `CategoryType`: `Income`, `Expense`
- `TransactionType`: `Income`, `Expense`
- `TransactionStatus`: `Pending`, `Paid`, `Cancelled`
