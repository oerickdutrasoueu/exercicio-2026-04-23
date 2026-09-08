# Architecture — desafio-cashflow

> Gerado automaticamente em 2026-08-24. Revise e refine.

## Estilo

- Clean Architecture / CQRS (.NET)

## Estrutura (topo do repositório)

```text
desafio-cashflow/
├── docs/
│   ├── cashflow-create-request.png
│   ├── cashflow-image.png
│   ├── cashflows-data.png
│   ├── daily-consolodations-data.png
│   ├── key-cloak-user.png
│   ├── mysql-view-cashflow-created.png
│   ├── mysql-view-outboxmessages-event-created.png
│   ├── outbox-messages-data.png
│   ├── processed-integration-messages-data.png
│   └── rabbitmq-view-event-created.png
├── scripts/
│   └── keycloak-bootstrap.sh
├── src/
│   ├── CashFlow.Api/
│   │   ├── Controllers/
│   │   ├── Middleware/
│   │   ├── Properties/
│   │   ├── appsettings.Development.json
│   │   ├── appsettings.json
│   │   ├── CashFlow.Api.csproj
│   │   ├── CashFlow.Api.http
│   │   ├── Dockerfile
│   │   └── Program.cs
│   ├── CashFlow.Application/
│   │   ├── CashFlow/
│   │   ├── AssemblyReference.cs
│   │   └── CashFlow.Application.csproj
│   ├── CashFlow.Domain/
│   │   ├── Abstractions/
│   │   ├── Entities/
│   │   ├── Enums/
│   │   ├── Exceptions/
│   │   └── CashFlow.Domain.csproj
```

## Raiz de código principal

`src`

## Stack detectada

| Camada | Tecnologia |
|--------|------------|
| Runtime | .NET (csproj) |
| Containers | Docker / docker-compose |
| Harness | `.ai-harness/` |

## Relação harness ↔ código

| Spec feature | Código |
|--------------|--------|
| `Specification/features/<id>/` | módulo/pasta correspondente |

## Cross-cutting (preencher)

| Peça | Papel |
|------|--------|
| DI | ver README / código |
| Auth | ver README / código |
| Persistência | ver README / código |
| Observability | ver README / código |

## Fora de escopo arquitetural (atual)

- Consultar README.md e issues abertas


## Detalhes do README

### Arquitetura

- Clean Architecture por projetos:
  - CashFlow.Api
  - CashFlow.Application
  - CashFlow.Domain
  - CashFlow.Infrastructure
  - CashFlow.Infrastructure.Data
  - CashFlow.Worker
- Escritas via API usando handlers de comando com persistencia no MySQL
- Outbox Pattern para garantir publicacao assincrona confiavel dos eventos de integracao
- Eventos de integracao tipados em CashFlow/Models/Events
- O processo `CashFlow.Worker` hospeda `OutboxWorker` e `ConsolidationWorker` para publicacao e projecao do read model diario
- Consultas transacionais leem `CashFlows`, enquanto o endpoint de consolidado le o read model `DailyConsolidations`
- Soft delete com filtro global no EF Core
- Versionamento de API + Swagger
- Logging estruturado com Serilog no console
