# Order Management API

Backend para sistema de gestão de pedidos de um e-commerce simples, construído com foco em qualidade arquitetural.

## Decisão Arquitetural: Controllers vs Minimal API

Optou-se por **Controllers** em vez de Minimal API pelos seguintes motivos:

- Melhor organização em projetos corporativos com múltiplos endpoints
- Suporte nativo a atributos de autorização, validação e documentação no nível da classe
- Maior familiaridade no contexto de equipes .NET sênior
- Facilita testes de integração com `WebApplicationFactory`
- Separação clara de responsabilidades por recurso (AuthController, OrdersController)

## Tecnologias

- **.NET 10** com ASP.NET Core (Controllers)
- **C#** com nullable reference types habilitado
- **Clean Architecture** — camadas Domain, Application, Infrastructure, Api
- **CQRS com MediatR** — commands e queries separados
- **FluentValidation** com pipeline behavior no MediatR
- **Entity Framework Core 10** com SQLite
- **JWT Authentication** com endpoint de login fixo
- **Serilog** para logging estruturado com pipeline behavior
- **OpenTelemetry** com export para console
- **xUnit** + Moq + FluentAssertions para testes unitários
- **Swagger/OpenAPI** com suporte a autenticação JWT
- **Docker** + Docker Compose

## Requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Docker e Docker Compose (para execução containerizada)

## Execução Local

### 1. Restaurar pacotes

```bash
dotnet restore
```

### 2. Aplicar migrations (opcional — aplicadas automaticamente na inicialização)

Caso o comando `dotnet ef` não seja encontrado, instale a ferramenta global:

```bash
dotnet tool install --global dotnet-ef
```

```bash
dotnet ef database update --project src/OrderManagement.Infrastructure --startup-project src/OrderManagement.Api
```

### 3. Executar a API

```bash
dotnet run --project src/OrderManagement.Api
```

A API estará disponível em `http://localhost:53465` (HTTP) e `https://localhost:53464` (HTTPS).

Swagger: `https://localhost:53464/swagger`

## Execução via Docker

### Build e start (padrao, volume nomeado)

```bash
docker compose -f src/OrderManagement.Api/docker-compose.yml up --build
```

A API estará disponível em `http://localhost:8080`.

Swagger: `http://localhost:8080/swagger`

### Build e start (desenvolvimento local, banco em pasta fisica)

Use este modo para gerar o arquivo SQLite ao lado do compose em `src/OrderManagement.Api/sqlite_data`.

```bash
docker compose \
  -f src/OrderManagement.Api/docker-compose.yml \
  -f src/OrderManagement.Api/docker-compose.local.yml \
  up --build
```

### Parar

```bash
docker compose -f src/OrderManagement.Api/docker-compose.yml down
```

## Endpoints

| Método | Rota                        | Descrição                         | Auth |
|--------|-----------------------------|-----------------------------------|------|
| POST   | /auth/login                 | Retorna JWT                       | Não  |
| POST   | /api/orders                 | Cria um novo pedido               | Sim  |
| GET    | /api/orders                 | Lista pedidos com paginação       | Sim  |
| GET    | /api/orders/{id}            | Retorna pedido por ID             | Sim  |
| PATCH  | /api/orders/{id}/cancel     | Cancela um pedido                 | Sim  |

### Credenciais fixas

```
Email: dev@martech.com
Senha: Senha@123
```

### Exemplo de login

Exemplo local (profile `OrderManagement.Api`):

```bash
curl -X POST http://localhost:53465/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"dev@martech.com","password":"Senha@123"}'
```

Exemplo via Docker:

```bash
curl -X POST http://localhost:8080/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"dev@martech.com","password":"Senha@123"}'
```

### Exemplo de criação de pedido

Exemplo local (profile `OrderManagement.Api`):

```bash
curl -X POST http://localhost:53465/api/orders \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer {TOKEN}" \
  -d '{
    "customerId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "items": [
      { "productName": "Produto A", "quantity": 2, "unitPrice": 49.90 },
      { "productName": "Produto B", "quantity": 1, "unitPrice": 99.00 }
    ]
  }'
```

Exemplo via Docker:

```bash
curl -X POST http://localhost:8080/api/orders \
  -H "Content-Type: application/json" \
  -H "Authorization: Bearer {TOKEN}" \
  -d '{
    "customerId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "items": [
      { "productName": "Produto A", "quantity": 2, "unitPrice": 49.90 },
      { "productName": "Produto B", "quantity": 1, "unitPrice": 99.00 }
    ]
  }'
```

### Paginação

```bash
GET /api/orders?page=1&pageSize=10
```

## Migrations

As migrations são aplicadas automaticamente na inicialização da aplicação.

Para gerar uma nova migration após alterações no modelo:

```bash
dotnet ef migrations add NomeDaMigration \
  --project src/OrderManagement.Infrastructure \
  --startup-project src/OrderManagement.Api
```

## Testes

### Executar todos os testes

```bash
dotnet test
```

### Executar com cobertura

```bash
dotnet test --collect:"XPlat Code Coverage"
```

Cobertura atual de testes:

Unitários:

- `OrderEntityTests` — regras de negócio do agregado Order
- `CreateOrderCommandHandlerTests` — handler de criação de pedido
- `CancelOrderCommandHandlerTests` — handler de cancelamento
- `GetOrderByIdQueryHandlerTests` — handler de consulta por ID
- `GetOrdersQueryHandlerTests` — handler de listagem paginada
- `LoginCommandHandlerTests` — handler de autenticação

Integração:

- `AuthLoginIntegrationTests` — teste de integração via `WebApplicationFactory`

## Regras de Negócio

- Um pedido deve ter pelo menos 1 item
- `UnitPrice` e `Quantity` devem ser maiores que zero
- Apenas pedidos com status `Pending` podem ser cancelados
- `TotalAmount` é calculado no domínio: `∑(UnitPrice × Quantity)`

## Estrutura do Projeto

```
src/
  OrderManagement.Domain/
    Entities/          # Order, OrderItem
    Enums/             # OrderStatus
    Exceptions/        # DomainExceptions

  OrderManagement.Application/
    Auth/Commands/     # LoginCommand
    Orders/Commands/   # CreateOrderCommand, CancelOrderCommand
    Orders/Queries/    # GetOrderByIdQuery, GetOrdersQuery
    Common/Behaviors/  # ValidationBehavior, LoggingBehavior
    Common/Interfaces/ # IOrderRepository, IUnitOfWork, IJwtTokenService
    Common/Models/     # PagedResult

  OrderManagement.Infrastructure/
    Auth/              # JwtTokenService
    Persistence/       # AppDbContext, Configurations, Migrations
    Repositories/      # OrderRepository

  OrderManagement.Api/
    Controllers/       # AuthController, OrdersController
    Extensions/        # ServiceCollectionExtensions
    Middlewares/       # ExceptionHandlingMiddleware

tests/
  OrderManagement.UnitTests/
    Auth/              # LoginCommandHandlerTests
    Integration/       # AuthLoginIntegrationTests
    Orders/            # CreateOrder, CancelOrder, GetOrderById, GetOrders, Entity tests
```
