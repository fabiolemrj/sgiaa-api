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

## Autorização (RBAC)

As operações de escrita em cadastros (incluindo ocorrências de turma), programações e encontros exigem a permissão `REGISTROS_GERENCIAR`, concedida por padrão aos perfis **Administrador** e **Coordenação**. Operações específicas usam `USUARIOS_ADMINISTRAR`, `INSTRUTOR_APTIDAO_ALTERAR`, `EMAIL_ENVIAR`, `CALENDARIO_REORGANIZAR_PERIODOS` e `AUDITORIA_CONSULTAR`.

O perfil **Consulta** não recebe permissões de escrita por padrão e não pode adicionar, editar ou apagar registros; chamadas às rotas de escrita retornam `403 Forbidden`. A migration `RegistrosGerenciarPermissao` cria a permissão e a vincula aos perfis iniciais em bancos existentes.

## Ocorrências da turma

A sublista de ocorrências é exposta em `/api/v1/turmas/{turmaId}/ocorrencias`:

- `GET` (lista) e `GET /{id}`: qualquer usuário autenticado (inclui perfil Consulta).
- `POST`, `PUT /{id}` e `DELETE /{id}`: exigem `REGISTROS_GERENCIAR`.
- Tipos: Problema, Deficiência, Caso de sucesso, Observação de participante e Pontuação do instrutor (pontuação inteira 0–10 e instrutor obrigatórios).
- Turmas canceladas permitem apenas consulta; inclusão, alteração e remoção são auditadas no módulo `Turmas`.
- A migration `Fase9TurmaOcorrencias` cria a tabela `turma_ocorrencia` e o índice `(turma_id, data_ocorrencia, id)`.

## Docker

O `Dockerfile` está na raiz da solution e é o único Dockerfile do backend:

```powershell
docker build -f Dockerfile -t sgiaa-api:local .
```

O container escuta na porta definida por `PORT` (padrão `8080`) via `deploy/docker/backend-entrypoint.sh`.

## Envio de e-mail

O envio manual de e-mails usa a interface `IEmailSender`, selecionada por `EmailApi__Provider`:

- `Smtp` (padrão): usa `SMTP__Host`, `SMTP__Port`, `SMTP__User`, `SMTP__Password`, `SMTP__From`, `SMTP__EnableSsl`, `SMTP__TimeoutSeconds`. Portas 465/587 são bloqueadas em serviços Free do Render.
- `Resend`: usa a API HTTP da Resend (`EmailApi__ApiKey`, `EmailApi__From`, `EmailApi__FromName`).
- `SendGrid`: usa a API HTTP do SendGrid (`EmailApi__ApiKey`, `EmailApi__From`, `EmailApi__FromName`).

Na Resend e no SendGrid o remetente (`EmailApi__From`) precisa estar verificado na conta do provedor.

O corpo é enviado em texto puro e inclui assinatura com o nome do usuário responsável pelo envio.

## Deploy no Render

O `render.yaml` define os serviços `sgiaa-mysql` (Private Service) e `sgiaa-api` (Web Service) com `dockerfilePath: ./Dockerfile`.

## Documentação

A documentação funcional, técnica, contrato da API e manuais permanecem no repositório de referência `fabiolemrj/SGIAA` (`docs/`).
