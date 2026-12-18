# CR Digital — nova API

Backend em .NET 10 (Controllers, Npgsql e Dapper) que substitui a aplicação em `../legado/`, com as mesmas rotas e os mesmos campos JSON. As escolhas e diferenças de comportamento estão em [`DECISOES.md`](DECISOES.md).

Esta pasta deve ficar na raiz do repositório do desafio, ao lado de `legado/`, `scripts/` e `sql/`, porque usa o banco e a carga de dados de lá.

## Pré-requisitos

- .NET 10 SDK (o `global.json` desta pasta fixa a versão)
- Docker e Node.js 20+, para o banco e a carga de dados

## Execução

Todos os comandos partem desta pasta (`net10`).

### Windows PowerShell

```powershell
# 1. Banco e dados
$env:PGR_DB_PORT = "55432"
..\scripts\carga.ps1

# 2. Índices
docker cp .\migracoes\001_indices.sql pgr-postgres:/tmp/001_indices.sql
docker exec pgr-postgres psql -v ON_ERROR_STOP=1 -U pgr_dev -d pgr_teste -f /tmp/001_indices.sql

# 3. API, em http://localhost:3400
dotnet run --project .\src\CrDigital.Api -c Release
```

### Linux, macOS ou WSL

```bash
PGR_DB_PORT=55432 ../scripts/carga.sh
docker exec -i pgr-postgres psql -v ON_ERROR_STOP=1 -U pgr_dev -d pgr_teste < migracoes/001_indices.sql
dotnet run --project src/CrDigital.Api -c Release
```

Verificação rápida: `curl http://localhost:3400/health`

## Swagger

Com `dotnet run`, a API sobe em modo de desenvolvimento e o Swagger fica em <http://localhost:3400/swagger>. Fora desse modo, ele não é exposto.

Como no legado, as rotas não exigem autenticação.

## Configuração

| Variável | Padrão |
| --- | --- |
| `PORT` | `3400` (o legado usa 3300, então os dois podem rodar juntos) |
| `ASPNETCORE_URLS` | não definida; usada quando `PORT` está ausente |
| `PGR_DB_HOST` | `localhost` |
| `PGR_DB_PORT` | `55432` |
| `PGR_DB_NAME` | `pgr_teste` |
| `PGR_DB_USER` | `pgr_dev` |
| `PGR_DB_PASSWORD` | `pgr_dev_password` |

## Testes

Não precisam de banco nem de Docker.

```bash
dotnet test CrDigital.slnx

# Uma classe ou um teste
dotnet test CrDigital.slnx --filter "FullyQualifiedName~MontadorTestes"
dotnet test CrDigital.slnx --filter "Name=Banco_fora_do_ar_retorna_503"
```
