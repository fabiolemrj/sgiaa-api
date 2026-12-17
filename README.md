# SGIAA — Backend (API)

API .NET 10 do SGIAA — Sistema de Gestão de Instrutores e Agenda Acadêmica.

Este repositório foi extraído do monorepo `fabiolemrj/SGIAA`, que permanece como versão de referência.

## Estrutura

```text
SGIAA.sln
src/
  SGIAA.Domain/          # Entidades, VOs, enums, regras de domínio
  SGIAA.Application/     # Casos de uso, DTOs, contratos, validações
  SGIAA.Infrastructure/  # EF Core, MySQL, repositórios, integrações
  SGIAA.Api/             # Controllers, autenticação, middlewares
tests/
  SGIAA.*.Tests/
deploy/
  docker/backend-entrypoint.sh
  scripts/seed-demo.ps1
Dockerfile
docker-compose.yml
render.yaml
```

## Requisitos

- .NET SDK 10.0.405 (`global.json`)
- Docker e Docker Compose (opcional para banco/API em container)
- MySQL 8.4 (LTS)

## Build e testes

```powershell
dotnet restore
dotnet build --configuration Release --no-restore
dotnet test --configuration Release --no-build
```

Publish da API:

```powershell
dotnet publish src/SGIAA.Api/SGIAA.Api.csproj --configuration Release --no-restore --output artifacts/api /p:UseAppHost=false
```

## Execução local

```powershell
cp .env.example .env   # ajustar credenciais locais
docker compose up -d mysql
dotnet run --project src/SGIAA.Api/SGIAA.Api.csproj
```

Stack completa (MySQL + API):

```powershell
docker compose up --build -d
```

- API: `http://localhost:5116` (Swagger em `http://localhost:5116/swagger` em Development)
- Health check: `http://localhost:5116/health`

Em `Development`, a API aplica migrations e executa o seed inicial. Para produção, usar `ASPNETCORE_ENVIRONMENT=Production` e aplicar migrations de forma controlada (`dotnet SGIAA.Api.dll migrate [--seed]`).

## Docker

O `Dockerfile` está na raiz da solution e é o único Dockerfile do backend:

```powershell
docker build -f Dockerfile -t sgiaa-api:local .
```

O container escuta na porta definida por `PORT` (padrão `8080`) via `deploy/docker/backend-entrypoint.sh`.

## Deploy no Render

O `render.yaml` define os serviços `sgiaa-mysql` (Private Service) e `sgiaa-api` (Web Service) com `dockerfilePath: ./Dockerfile`.

## Documentação

A documentação funcional, técnica, contrato da API e manuais permanecem no repositório de referência `fabiolemrj/SGIAA` (`docs/`).
