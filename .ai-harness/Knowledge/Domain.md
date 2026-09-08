# Domain — desafio-cashflow

> Glossário enriquecido em 2026-08-24 a partir de features + código.

## Glossário

| Termo | Significado | Origem |
|-------|-------------|--------|
| Harness | Estrutura `.ai-harness/` deste repositório | `—` |
| Feature | Unidade em `Specification/features/<id>/` | `—` |
| Run | Execução do agente em `Runtime/state/runs/` | `—` |
| Acceptance | Critérios derivados de testes unitários (AC-T*) | `—` |
| cashflow-api | Projeto CashFlow.Api | `src/CashFlow.Api` |
| cashflow-application | Projeto CashFlow.Application | `src/CashFlow.Application` |
| cashflow-domain | Projeto CashFlow.Domain | `src/CashFlow.Domain` |
| cashflow-infrastructure | Projeto CashFlow.Infrastructure | `src/CashFlow.Infrastructure` |
| cashflow-infrastructure-data | Projeto CashFlow.Infrastructure.Data | `src/CashFlow.Infrastructure.Data` |
| cashflow-worker | Projeto CashFlow.Worker | `src/CashFlow.Worker` |
| AssemblyReference | class em `src/CashFlow.Application/AssemblyReference.cs` | `src/CashFlow.Application/AssemblyReference.cs` |
| OutboxWorker | class em `src/CashFlow.Worker/OutboxWorker.cs` | `src/CashFlow.Worker/OutboxWorker.cs` |
| ConsolidationWorker | class em `src/CashFlow.Worker/ConsolidationWorker.cs` | `src/CashFlow.Worker/ConsolidationWorker.cs` |
| NonRetryableMessageException | class em `src/CashFlow.Worker/ConsolidationWorker.cs` | `src/CashFlow.Worker/ConsolidationWorker.cs` |
| DailyConsolidationProjector | class em `src/CashFlow.Worker/Services/DailyConsolidationProjector.cs` | `src/CashFlow.Worker/Services/DailyConsolidationProjector.cs` |
| AuditableEntity | class em `src/CashFlow.Domain/Abstractions/AuditableEntity.cs` | `src/CashFlow.Domain/Abstractions/AuditableEntity.cs` |
| Entity | class em `src/CashFlow.Domain/Abstractions/Entity.cs` | `src/CashFlow.Domain/Abstractions/Entity.cs` |
| CashFlow | class em `src/CashFlow.Domain/Entities/CashFlow.cs` | `src/CashFlow.Domain/Entities/CashFlow.cs` |
| ProcessedIntegrationMessage | class em `src/CashFlow.Domain/Entities/ProcessedIntegrationMessage.cs` | `src/CashFlow.Domain/Entities/ProcessedIntegrationMessage.cs` |
| DailyConsolidation | class em `src/CashFlow.Domain/Entities/DailyConsolidation.cs` | `src/CashFlow.Domain/Entities/DailyConsolidation.cs` |
| OutboxMessage | class em `src/CashFlow.Domain/Entities/OutboxMessage.cs` | `src/CashFlow.Domain/Entities/OutboxMessage.cs` |
| EntryType | enum em `src/CashFlow.Domain/Enums/EntryType.cs` | `src/CashFlow.Domain/Enums/EntryType.cs` |
| DomainException | class em `src/CashFlow.Domain/Exceptions/DomainException.cs` | `src/CashFlow.Domain/Exceptions/DomainException.cs` |
| CurrentUserService | interface em `src/CashFlow.Infrastructure/Abstractions/ICurrentUserService.cs` | `src/CashFlow.Infrastructure/Abstractions/ICurrentUserService.cs` |
| provides | class em `src/CashFlow.Infrastructure/Abstractions/Result.cs` | `src/CashFlow.Infrastructure/Abstractions/Result.cs` |
| Result | class em `src/CashFlow.Infrastructure/Abstractions/Result.cs` | `src/CashFlow.Infrastructure/Abstractions/Result.cs` |
| with | class em `src/CashFlow.Infrastructure/Abstractions/Result.cs` | `src/CashFlow.Infrastructure/Abstractions/Result.cs` |
| centralizes | class em `src/CashFlow.Infrastructure/Abstractions/ApiControllerBase.cs` | `src/CashFlow.Infrastructure/Abstractions/ApiControllerBase.cs` |
| ApiControllerBase | class em `src/CashFlow.Infrastructure/Abstractions/ApiControllerBase.cs` | `src/CashFlow.Infrastructure/Abstractions/ApiControllerBase.cs` |
| DatabaseInterceptor | interface em `src/CashFlow.Infrastructure/Abstractions/IDatabaseInterceptor.cs` | `src/CashFlow.Infrastructure/Abstractions/IDatabaseInterceptor.cs` |
| PaginationMetadata | class em `src/CashFlow.Infrastructure/Abstractions/PaginationMetadata.cs` | `src/CashFlow.Infrastructure/Abstractions/PaginationMetadata.cs` |
| PaginationResult | class em `src/CashFlow.Infrastructure/Abstractions/PaginationResult.cs` | `src/CashFlow.Infrastructure/Abstractions/PaginationResult.cs` |
| MessageBus | interface em `src/CashFlow.Infrastructure/Abstractions/IMessageBus.cs` | `src/CashFlow.Infrastructure/Abstractions/IMessageBus.cs` |
| PaginationBase | class em `src/CashFlow.Infrastructure/Abstractions/PaginationBase.cs` | `src/CashFlow.Infrastructure/Abstractions/PaginationBase.cs` |
| CacheProvider | interface em `src/CashFlow.Infrastructure/Abstractions/ICacheProvider.cs` | `src/CashFlow.Infrastructure/Abstractions/ICacheProvider.cs` |
| ConfigureSwaggerOptions | class em `src/CashFlow.Infrastructure/Swagger/ConfigureSwaggerOptions.cs` | `src/CashFlow.Infrastructure/Swagger/ConfigureSwaggerOptions.cs` |
| SwaggerDefaultValues | class em `src/CashFlow.Infrastructure/Swagger/SwaggerDefaultValues.cs` | `src/CashFlow.Infrastructure/Swagger/SwaggerDefaultValues.cs` |
| RabbitMqBus | class em `src/CashFlow.Infrastructure/Bus/RabbitMqBus.cs` | `src/CashFlow.Infrastructure/Bus/RabbitMqBus.cs` |
| CacheProviderType | enum em `src/CashFlow.Infrastructure/Cache/CacheProviderType.cs` | `src/CashFlow.Infrastructure/Cache/CacheProviderType.cs` |
| MySqlCacheProvider | class em `src/CashFlow.Infrastructure/Cache/MySqlCacheProvider.cs` | `src/CashFlow.Infrastructure/Cache/MySqlCacheProvider.cs` |
| MySqlCacheOptions | class em `src/CashFlow.Infrastructure/Cache/MySqlCacheOptions.cs` | `src/CashFlow.Infrastructure/Cache/MySqlCacheOptions.cs` |
| CacheSerialization | class em `src/CashFlow.Infrastructure/Cache/CacheSerialization.cs` | `src/CashFlow.Infrastructure/Cache/CacheSerialization.cs` |
| CacheSettings | class em `src/CashFlow.Infrastructure/Cache/CacheSettings.cs` | `src/CashFlow.Infrastructure/Cache/CacheSettings.cs` |
| RedisCacheProvider | class em `src/CashFlow.Infrastructure/Cache/RedisCacheProvider.cs` | `src/CashFlow.Infrastructure/Cache/RedisCacheProvider.cs` |
| CacheKeyHelper | class em `src/CashFlow.Infrastructure/Cache/CacheKeyHelper.cs` | `src/CashFlow.Infrastructure/Cache/CacheKeyHelper.cs` |
| SqlServerCacheOptions | class em `src/CashFlow.Infrastructure/Cache/SqlServerCacheOptions.cs` | `src/CashFlow.Infrastructure/Cache/SqlServerCacheOptions.cs` |
| RedisCacheOptions | class em `src/CashFlow.Infrastructure/Cache/RedisCacheOptions.cs` | `src/CashFlow.Infrastructure/Cache/RedisCacheOptions.cs` |
| MemoryCacheProvider | class em `src/CashFlow.Infrastructure/Cache/MemoryCacheProvider.cs` | `src/CashFlow.Infrastructure/Cache/MemoryCacheProvider.cs` |
| SqlServerCacheProvider | class em `src/CashFlow.Infrastructure/Cache/SqlServerCacheProvider.cs` | `src/CashFlow.Infrastructure/Cache/SqlServerCacheProvider.cs` |
| extracts | class em `src/CashFlow.Infrastructure/Services/CurrentUserService.cs` | `src/CashFlow.Infrastructure/Services/CurrentUserService.cs` |
| LoggerExtension | class em `src/CashFlow.Infrastructure/Extensions/LoggerExtension.cs` | `src/CashFlow.Infrastructure/Extensions/LoggerExtension.cs` |
| MessageBusExtension | class em `src/CashFlow.Infrastructure/Extensions/MessageBusExtension.cs` | `src/CashFlow.Infrastructure/Extensions/MessageBusExtension.cs` |
| ClaimsExtension | class em `src/CashFlow.Infrastructure/Extensions/ClaimsExtension.cs` | `src/CashFlow.Infrastructure/Extensions/ClaimsExtension.cs` |
| CacheExtension | class em `src/CashFlow.Infrastructure/Extensions/CacheExtension.cs` | `src/CashFlow.Infrastructure/Extensions/CacheExtension.cs` |
| SwaggerExtensions | class em `src/CashFlow.Infrastructure/Extensions/SwaggerExtensions.cs` | `src/CashFlow.Infrastructure/Extensions/SwaggerExtensions.cs` |
| configures | class em `src/CashFlow.Infrastructure/Extensions/ControllerExtension.cs` | `src/CashFlow.Infrastructure/Extensions/ControllerExtension.cs` |
| ControllerExtension | class em `src/CashFlow.Infrastructure/Extensions/ControllerExtension.cs` | `src/CashFlow.Infrastructure/Extensions/ControllerExtension.cs` |
| ApiVersionExtension | class em `src/CashFlow.Infrastructure/Extensions/ApiVersionExtension.cs` | `src/CashFlow.Infrastructure/Extensions/ApiVersionExtension.cs` |
| JwtExtensions | class em `src/CashFlow.Infrastructure/Extensions/JwtExtensions.cs` | `src/CashFlow.Infrastructure/Extensions/JwtExtensions.cs` |
| GlobalExceptionMiddleware | class em `src/CashFlow.Api/Middleware/GlobalExceptionMiddleware.cs` | `src/CashFlow.Api/Middleware/GlobalExceptionMiddleware.cs` |

## Como manter

1. Novo conceito de domínio → linha neste glossário **na mesma PR**.
2. Mesmo identificador em SPEC, código e testes.
3. ADR se o termo implica trade-off arquitetural.
