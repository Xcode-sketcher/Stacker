# Guia de Consumo da API para QA e Front-end

Este guia complementa o `README.md` principal com foco operacional para times de QA e Front-end.

## 1. Objetivo e publico

Este documento foi escrito para:
- QA validar fluxos funcionais, contratos e cenarios de erro.
- Front-end integrar telas e servicos com payloads corretos.

Escopo:
- Contratos de request/response por endpoint.
- Regras de validacao relevantes para testes.
- Matriz de cenarios recomendados para regressao.

## 2. Ambiente local e base URLs

Configuracao atual em `Stacker.API/Properties/launchSettings.json`:
- `http://localhost:5172`
- `https://localhost:7184`

Nos exemplos deste guia, a base padrao e:
- `http://localhost:5172`

## 3. Convencoes de contrato

- Content-Type esperado para escrita: `application/json`.
- Respostas de sucesso por endpoint podem ser `200`, `201` ou `204`.
- Erros de validacao retornam `400` no formato `ValidationProblemDetails`.
- Recursos inexistentes retornam `404` em varias rotas de detalhe/alteracao.
- Login invalido retorna `401` em `POST /api/users/login`.

Formato padrao de erro de validacao (`400`):

```json
{
  "title": "Falha na validacao",
  "status": 400,
  "detail": "Um ou mais campos estao invalidos.",
  "errors": {
    "Campo": ["Mensagem de validacao"]
  }
}
```

## 4. Autenticacao

### 4.1 Login

Endpoint:
- `POST /api/users/login`

Request:

```json
{
  "email": "maria.silva@empresa.com",
  "password": "SenhaForte@123"
}
```

Response de sucesso (`200`):

```json
{
  "email": "maria.silva@empresa.com",
  "token": "<jwt-token>"
}
```

### 4.2 Uso do token

A API ja configura JWT Bearer no pipeline. Para chamadas autenticadas no cliente HTTP:

```http
Authorization: Bearer <jwt-token>
```

Observacao importante para QA e Front-end:
- No estado atual do codigo, os controllers nao aplicam `[Authorize]` nas rotas.
- Ainda assim, manter suporte a token no Front-end e nos testes e recomendado para evolucao de seguranca.

## 5. Contratos por recurso

## 5.1 Users

### GET `/api/users`

Response `200`:

```json
[
  {
    "id": 1,
    "fullName": "Maria Silva",
    "email": "maria.silva@empresa.com"
  }
]
```

### GET `/api/users/{id}`

Response `200`:

```json
{
  "id": 1,
  "fullName": "Maria Silva",
  "email": "maria.silva@empresa.com",
  "birthDate": "1995-04-10T00:00:00",
  "createdAt": "2026-03-31T12:00:00",
  "active": true
}
```

Possiveis status: `200`, `404`.

### POST `/api/users/register` (ou `/api/users`)

Request:

```json
{
  "fullName": "Maria Silva",
  "email": "maria.silva@empresa.com",
  "birthDate": "1995-04-10T00:00:00",
  "password": "SenhaForte@123",
  "role": "Freelancer"
}
```

Response `201` (mesma estrutura de detalhe de usuario).

Validacoes principais:
- `fullName`: obrigatorio, max 100.
- `email`: obrigatorio, formato valido, max 100.
- `birthDate`: obrigatorio, menor que hoje, idade minima 18 anos.
- `password`: obrigatoria, minimo 8, com maiuscula, minuscula, numero e especial.
- `role`: obrigatorio, max 20.

### PUT `/api/users/{id}`

Request:

```json
{
  "id": 1,
  "fullName": "Maria Souza",
  "email": "maria.souza@empresa.com"
}
```

Possiveis status: `204`, `400`, `404`.

Regra de consistencia:
- Se `{id}` da rota for diferente de `body.id`, retorna `400`.

### DELETE `/api/users/{id}`

Possiveis status: `204`, `404`.

Comportamento:
- Exclusao logica (`active = false`).

## 5.2 Skills

### GET `/api/skills`

Response `200`:

```json
[
  {
    "id": 1,
    "description": "ASP.NET Core"
  }
]
```

### GET `/api/skills/{id}`

Possiveis status: `200`, `404`.

### POST `/api/skills`

Request:

```json
{
  "description": "Entity Framework Core"
}
```

Response `201`:

```json
{
  "id": 2,
  "description": "Entity Framework Core"
}
```

Validacao principal:
- `description`: obrigatoria, max 100.

### PUT `/api/skills/{id}`

Request:

```json
{
  "id": 2,
  "description": "EF Core"
}
```

Possiveis status: `204`, `400`, `404`.

### DELETE `/api/skills/{id}`

Possiveis status: `204`, `404`.

Comportamento:
- Exclusao fisica do registro.

## 5.3 Projects

### GET `/api/projects`

Response `200`:

```json
[
  {
    "id": 1,
    "title": "API de Marketplace Freelancer",
    "createdAt": "2026-03-31T12:00:00"
  }
]
```

Observacao de contrato atual:
- A action recebe parametro de query string `query`.
- A implementacao atual do handler retorna a lista completa e nao aplica filtro textual.

### GET `/api/projects/{id}`

Response `200`:

```json
{
  "id": 1,
  "title": "API de Marketplace Freelancer",
  "description": "Implementacao de backend para gestao de projetos e contratacoes.",
  "totalCost": 12500.0,
  "startedAt": null,
  "finishedAt": null
}
```

Possiveis status: `200`, `404`.

### POST `/api/projects`

Request:

```json
{
  "title": "API de Marketplace Freelancer",
  "description": "Implementacao de backend para gestao de projetos e contratacoes.",
  "idClient": 1,
  "idFreelancer": 2,
  "totalCost": 12500.0
}
```

Possiveis status: `201`, `400`, `404`.

Validacoes principais:
- `title`: obrigatorio, max 50.
- `description`: obrigatoria, max 500.
- `idClient` e `idFreelancer`: > 0.
- `totalCost`: > 0.

Regra adicional de existencia:
- Se cliente ou freelancer nao existirem, a API responde `404`.

### PUT `/api/projects/{id}`

Request:

```json
{
  "id": 1,
  "title": "API Freelancer v2",
  "description": "Escopo revisado",
  "totalCost": 14000.0
}
```

Possiveis status: `204`, `400`, `404`.

### DELETE `/api/projects/{id}`

Possiveis status: `204`, `404`.

Comportamento:
- Cancelamento logico do projeto (`Status = Cancelled`).

### POST `/api/projects/{id}/comments`

Request:

```json
{
  "content": "Entrega parcial validada. Prosseguir para a proxima etapa.",
  "idUser": 1
}
```

Possiveis status: `204`, `400`, `404`.

Regras adicionais de existencia:
- `404` se projeto nao existir.
- `404` se usuario informado em `idUser` nao existir.

### POST `/api/projects/{id}/start`

Possiveis status: `204`, `404`.

Regra de dominio:
- Somente projetos com status `Created` sao iniciados (`InProgress`).

### POST `/api/projects/{id}/finish`

Possiveis status: `204`, `404`.

Regra de dominio:
- Somente projetos com status `InProgress` sao finalizados (`Finished`).

## 6. Cenarios recomendados para QA (regressao)

## 6.1 Happy path minimo

- Registrar usuario valido e confirmar `201`.
- Realizar login do usuario e validar retorno de `token`.
- Criar habilidade e validar retorno `201` com `id`.
- Criar projeto com `idClient` e `idFreelancer` validos.
- Iniciar projeto e depois finalizar projeto (`204` em ambos).
- Criar comentario em projeto existente com usuario existente.

## 6.2 Validacao (`400`)

- Tentar registrar usuario com email invalido.
- Tentar registrar usuario com senha fraca.
- Tentar criar skill com `description` vazia.
- Tentar criar projeto com `totalCost <= 0`.
- Tentar enviar `PUT` com `id` de rota diferente do `id` do body.

## 6.3 Autenticacao (`401`)

- Login com email inexistente.
- Login com senha incorreta.

## 6.4 Nao encontrado (`404`)

- Buscar usuario, skill e projeto com ids inexistentes.
- Atualizar/excluir recursos inexistentes.
- Comentar projeto inexistente.
- Comentar projeto com `idUser` inexistente.
- Criar projeto com `idClient` ou `idFreelancer` inexistente.

## 7. Dicas de integracao Front-end

- Centralizar base URL em variavel de ambiente do app cliente.
- Tipar DTOs conforme contratos deste guia para evitar parsing dinamico.
- Tratar `400` exibindo erros por campo (`errors`).
- Tratar `401` com fluxo de nova autenticacao.
- Tratar `404` com mensagens contextuais para o usuario.
- Planejar interceptor para `Authorization: Bearer <token>` para evolucao de rotas protegidas.

## 8. Comandos rapidos para smoke test

```bash
curl -X GET "http://localhost:5172/api/users"
curl -X GET "http://localhost:5172/api/skills"
curl -X GET "http://localhost:5172/api/projects?query=dotnet"
```

