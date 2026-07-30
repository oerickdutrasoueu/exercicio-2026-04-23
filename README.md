<p align="center">
  <img src="banner.jpg" alt="desafio-cashflow — Cash Flow · .NET · Distributed Systems" width="100%" />
</p>

# CashFlow Architecture


## Stack da solucao

- .NET 8
- ASP.NET Core Web API
- EF Core + MySQL
- RabbitMQ
- Redis
- Keycloak
- MediatR
- Serilog (Console)

## Arquitetura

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

## O que esta implementado nesta entrega

- Existe um `OutboxWorker` em `CashFlow.Worker`.
- Esse worker faz polling da tabela `OutboxMessages`, publica cada evento pendente no RabbitMQ e marca a mensagem como processada.
- Existe um `ConsolidationWorker` no projeto `CashFlow.Worker`.
- Esse worker consome eventos do RabbitMQ e materializa o read model `DailyConsolidations`.
- A projecao do read model e idempotente por `message-id`, com persistencia no ledger `ProcessedIntegrationMessages`.
- Mensagens nao recuperaveis sao enviadas para dead-letter queue (`<EventName>.dead`) e falhas transientes recebem uma tentativa de reprocessamento.
- As queries `GetCashFlowById` e `GetCashFlows` leem `CashFlows` com `AsNoTracking()` e usam Redis para cache.
- A query `GetCashFlowSummary` le o read model `DailyConsolidations`, retornando o consolidado diario do periodo.
- A API usa autenticacao JWT integrada ao Keycloak e registra logs HTTP com Serilog.
- O projeto `CashFlow.Worker` hospeda os workers de publicacao e de projecao, ambos com configuracao de Serilog.
- Existe um `Read Model` fisicamente separado do modelo transacional, armazenado em `DailyConsolidations`.
- Existem endpoints de health check da API em `/health/live` e `/health/ready`, com verificacoes de MySQL, RabbitMQ e Redis para readiness.
- Existe pipeline de observabilidade com OpenTelemetry para traces e metrics na API e no processo `CashFlow.Worker`.
- Nao existem politicas de resiliencia configuradas em runtime, como retry ou circuit breaker.
- Em outras palavras: o servico de lancamentos e o servico de consolidado agora operam em fluxos independentes, com projecao assincrona e consistencia eventual.

## Aderencia ao desafio

- O requisito tecnico obrigatorio de implementacao em C# foi atendido.
- O requisito tecnico obrigatorio de testes foi atendido pelo projeto `tests/CashFlow.UnitTests`.
- O requisito tecnico obrigatorio de README com instrucoes de execucao foi atendido por este documento.
- O requisito tecnico obrigatorio de desenho da solucao foi atendido com o diagrama e a descricao arquitetural abaixo.
- O servico de controle de lancamentos esta implementado e exposto pela API.
- O servico de consolidado diario esta materializado em um read model proprio e atualizado assincronamente por um worker dedicado.
- O requisito nao funcional critico e atendido pelo isolamento operacional entre escrita e consolidacao diaria.
- Portanto, a entrega demonstra direcao arquitetural, uso de Outbox Pattern, seguranca, cache, segregacao de responsabilidades e independencia entre lancamentos e consolidado.

## Decisao arquitetural adotada

- A API de lancamentos continua responsavel apenas por receber comandos, persistir no MySQL e registrar eventos na Outbox.
- O `OutboxWorker` publica os eventos de integracao no RabbitMQ sem bloquear o fluxo de escrita e inclui `message-id` para deduplicacao no consumidor.
- O `ConsolidationWorker` consome esses eventos, aplica projecao no `Daily Consolidation Read Model`, registra o evento processado em `ProcessedIntegrationMessages` e evita duplicidade.
- Mensagens com falha nao recuperavel seguem para dead-letter queue, preservando a continuidade do consumo.
- Assim, uma falha ou degradacao no fluxo de consolidacao nao indisponibiliza o servico de lancamentos.
- Esse e o desenho adotado para suportar o cenario descrito de picos no consolidado com preservacao da disponibilidade da escrita.

## Pitch de 2 minutos

O CashFlow e uma plataforma de controle financeiro pensada para operar com confiabilidade em cenarios reais de alta demanda.

Nossa proposta e simples: registrar e consultar lancamentos financeiros com velocidade, consistencia e resiliencia, sem perder rastreabilidade.

Na pratica, usamos uma arquitetura limpa para separar dominio, aplicacao e infraestrutura, o que facilita evolucao continua sem acoplamento desnecessario. Para garantir performance, o consolidado diario e servido por um read model proprio, enquanto as consultas transacionais usam Redis com TTL configuravel. Para garantir confiabilidade em integracoes, implementamos Outbox Pattern: toda escrita persiste dados e evento na mesma transacao, um worker dedicado publica esses eventos no RabbitMQ e outro worker materializa o consolidado diario de forma assincrona.

Isso resolve um problema classico de sistemas distribuidos: o risco de salvar no banco e falhar ao publicar mensagem. Com o Outbox, ganhamos consistencia transacional e previsibilidade operacional.

Em seguranca e governanca, a API esta integrada ao Keycloak para autenticacao JWT, alem de versionamento de endpoints e documentacao via Swagger. Em operacao, a entrega atual conta com logging estruturado, cache Redis, publicacao assincrona da Outbox e projecao assincrona via RabbitMQ; health checks, traces, metrics e politicas de resiliencia ficam como evolucao posterior.

Em resumo: o CashFlow entrega base tecnica de nivel produtivo para um dominio critico, combinando velocidade nas consultas, confiabilidade nas escritas e isolamento arquitetural entre lancamentos e consolidado diario.

## Fluxo implementado atualmente

1. A API recebe a requisicao de escrita (create/update/delete).
2. O handler persiste a entidade `CashFlows` no MySQL.
3. No mesmo commit, grava o evento na tabela OutboxMessages.
4. O `OutboxWorker` le eventos pendentes da Outbox, publica no RabbitMQ com header `message-id` e marca a mensagem como processada.
5. O `ConsolidationWorker` consome os eventos no RabbitMQ, valida idempotencia pelo `message-id`, projeta os eventos em `DailyConsolidations` e registra em `ProcessedIntegrationMessages`.
6. Em falha transiente, a mensagem recebe uma tentativa de reprocessamento; em falha nao recuperavel, vai para dead-letter queue (`<EventName>.dead`).
7. As consultas transacionais leem `CashFlows`, com cache Redis para reduzir latencia e carga no banco.
8. O endpoint de consolidado le `DailyConsolidations`, sem depender da tabela transacional no caminho de leitura.
9. Todos os logs aplicacionais sao enviados para console e para o pipeline de observabilidade.

## Diagrama de arquitetura

![Diagrama de arquitetura](docs/cashflow-image.png)

Observacao: o diagrama acima representa a implementacao atual da solution, com servico de consolidado diario desacoplado do fluxo de lancamentos.

## Requisito nao funcional obrigatorio

- O servico de lancamentos continua funcional mesmo que o `ConsolidationWorker` esteja indisponivel, porque o fluxo de escrita depende apenas da API, do banco transacional e da persistencia na Outbox.
- O consolidado diario passa a operar sobre um read model proprio (`DailyConsolidations`), atualizado assincronamente.
- A projecao assincrona possui idempotencia por `message-id` e tratamento de poison message via dead-letter queue, reduzindo risco de inconsistencias em reentregas.
- Isso permite atender o objetivo de isolamento entre controle de lancamentos e consolidado diario, com consistencia eventual no relatorio.

## Health Checks e Observabilidade

- API health liveness: `GET /health/live`
- API health readiness: `GET /health/ready`
- API metrics (Prometheus): `GET /metrics`
- OpenTelemetry ativo na API (`CashFlow.Api`) e no Worker (`CashFlow.Worker`) com:
  - tracing: ASP.NET Core (API), HttpClient, Entity Framework Core
  - metrics: ASP.NET Core (API), HttpClient, runtime
- Exportacao OTLP configuravel por `OpenTelemetry:Otlp:Endpoint`.
- Exportacao para console configuravel por `OpenTelemetry:ConsoleExporter:Enabled`.

## Leitura e cache

- As consultas transacionais tentam primeiro o Redis.
- Se a chave nao existir, a aplicacao consulta a tabela `CashFlows` no MySQL, monta a resposta e grava o resultado no cache.
- O endpoint de consolidado nao depende do cache transacional; ele le diretamente o read model `DailyConsolidations`.
- TTL configuravel em appsettings pela secao Cache.

## Evolucao possivel

- Incluir invalidacao ativa de cache nas escritas, alem do TTL atual.
- Introduzir politicas de resiliencia para dependencias externas, como retry e circuit breaker em runtime.

## Regra de documentacao

- Sempre que houver mudanca arquitetural na solution, o README deve ser atualizado no mesmo ciclo de entrega.

## Testes unitarios

O projeto de testes esta em `tests/CashFlow.UnitTests` e cobre dominio, handlers e controllers.

### Stack de testes

- **xUnit** — framework de testes
- **Moq** — mocks de `ICacheProvider` e `IMediator`
- **Microsoft.EntityFrameworkCore.InMemory** — DbContext real em memória, sem dependencia de banco

### Cobertura

| Camada | Arquivo | Cenarios cobertos |
|---|---|---|
| Dominio | `Domain/CashFlowEntityTests.cs` | RegisterIncome/Expense, BalanceImpact, ChangeAmount/Type/Date, soft delete, validacoes |
| Handler (comando) | `Handlers/Commands/CreateCashFlowHandlerTests.cs` | Criacao de income e expense, persistencia, outbox |
| Handler (comando) | `Handlers/Commands/UpdateCashFlowHandlerTests.cs` | Not found, update, outbox |
| Handler (comando) | `Handlers/Commands/DeleteCashFlowHandlerTests.cs` | Not found, soft delete, filtro global, outbox |
| Handler (query) | `Handlers/Queries/GetCashFlowByIdHandlerTests.cs` | Not found, cache miss, cache hit |
| Handler (query) | `Handlers/Queries/GetCashFlowsHandlerTests.cs` | Lista vazia, paginacao, filtro por tipo, cache hit |
| Handler (query) | `Handlers/Queries/GetCashFlowSummaryHandlerTests.cs` | Saldo zero, consolidado diario materializado, cache hit |
| Projection | `Handlers/Projection/DailyConsolidationProjectorTests.cs` | Create, update entre dias, delete com limpeza do read model |
| Projection | `Handlers/Projection/DailyConsolidationProjectorTests.cs` | Tipo de mensagem desconhecido gera falha explicita |
| Controller | `Controllers/CashFlowControllerTests.cs` | Todos endpoints: respostas 200 e 404 por cenario |

**Total: 57 testes.**

### Executar os testes

```bash
dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj
```

Com cobertura (requer `dotnet-coverage` ou `coverlet`):

```bash
dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj \
  --collect:"XPlat Code Coverage"
```

## Proximos passos sugeridos

- Invalidação ativa de cache nas escritas (alem do TTL)
- Health checks de readiness para API, OutboxWorker e ConsolidationWorker
- Health checks para MySQL, RabbitMQ e Redis no compose
- Observabilidade completa com metrics, traces e correlacao de logs
- Politicas de resiliencia para dependencias externas, como retry e circuit breaker
- Politicas de resiliencia para dependencias externas, como retry e circuit breaker

## Como rodar

Fluxo recomendado (Docker Compose completo):

1. Exporte os segredos no ambiente do sistema operacional (na sessao atual):

  export CONNECTIONSTRINGS__DEFAULTCONNECTION='server=mysql;port=3306;database=cashflow;user=root;password=SUA_SENHA_MYSQL'
  export MYSQL_ROOT_PASSWORD='SUA_SENHA_MYSQL'
  export KEYCLOAK_ADMIN='SEU_USUARIO_ADMIN'
  export KEYCLOAK_ADMIN_PASSWORD='SUA_SENHA_KEYCLOAK'
  export RABBITMQ_DEFAULT_USER='SEU_USUARIO_RABBIT'
  export RABBITMQ_DEFAULT_PASS='SUA_SENHA_RABBIT'
  export CASHFLOW_API_SWAGGER__OAUTHCLIENTID='cashflow-swagger'
  export CASHFLOW_API_KEYCLOAK_CLIENT_ID='cashflow-api'
  export CASHFLOW_WORKER_KEYCLOAK_CLIENT_ID='cashflow-worker'
  export CASHFLOW_API_KEYCLOAK_CLIENT_SECRET='SEGREDO_API'
  export CASHFLOW_WORKER_KEYCLOAK_CLIENT_SECRET='SEGREDO_WORKER'
  export KEYCLOAK_CASHFLOW_TEST_USERNAME='swagger.user'
  export KEYCLOAK_CASHFLOW_TEST_PASSWORD='SUA_SENHA_USUARIO_TESTE'

2. Suba a infraestrutura:

  docker-compose up -d mysql rabbitmq redis keycloak

3. Faça o bootstrap do Keycloak (realm, clients e usuario de teste):

  docker-compose --profile tools run --rm keycloak-bootstrap

4. Aplique as migrations (job one-shot):

  docker-compose --profile tools run --rm migrator

5. Suba API e os workers:

  docker-compose build api worker
  docker rm -f cashflow_api_1 cashflow_worker_1 2>/dev/null || true
  docker-compose up -d --no-recreate api worker

6. Confira os servicos:

  docker-compose ps

7. Swagger da API:

  http://localhost:5000/swagger

8. Para parar tudo:

  Se voce ainda estiver na mesma sessao com os `export` carregados:

  docker-compose down

  Se estiver em uma nova sessao e so quiser derrubar os containers sem reaproveitar os segredos reais, use placeholders inline:

  CONNECTIONSTRINGS__DEFAULTCONNECTION='x' MYSQL_ROOT_PASSWORD='x' KEYCLOAK_ADMIN='x' KEYCLOAK_ADMIN_PASSWORD='x' RABBITMQ_DEFAULT_USER='x' RABBITMQ_DEFAULT_PASS='x' CASHFLOW_API_SWAGGER__OAUTHCLIENTID='x' CASHFLOW_API_KEYCLOAK_CLIENT_ID='x' CASHFLOW_WORKER_KEYCLOAK_CLIENT_ID='x' CASHFLOW_API_KEYCLOAK_CLIENT_SECRET='x' CASHFLOW_WORKER_KEYCLOAK_CLIENT_SECRET='x' KEYCLOAK_CASHFLOW_TEST_PASSWORD='x' docker-compose down

### Bootstrap rapido (copiar e colar)

Use este bloco para subir tudo do zero em uma sessao Linux:

```bash
export CONNECTIONSTRINGS__DEFAULTCONNECTION='server=mysql;port=3306;database=cashflow;user=SEU_USUARIO_MYSQL;password=SUA_SENHA_MYSQL'
export MYSQL_ROOT_PASSWORD='SUA_SENHA_MYSQL'
export KEYCLOAK_ADMIN='SEU_USUARIO_ADMIN'
export KEYCLOAK_ADMIN_PASSWORD='SUA_SENHA_KEYCLOAK'
export RABBITMQ_DEFAULT_USER='SEU_USUARIO_RABBIT'
export RABBITMQ_DEFAULT_PASS='SUA_SENHA_RABBIT'
export CASHFLOW_API_SWAGGER__OAUTHCLIENTID='cashflow-swagger'
export CASHFLOW_API_KEYCLOAK_CLIENT_ID='cashflow-api'
export CASHFLOW_WORKER_KEYCLOAK_CLIENT_ID='cashflow-worker'
export CASHFLOW_API_KEYCLOAK_CLIENT_SECRET='SEGREDO_API'
export CASHFLOW_WORKER_KEYCLOAK_CLIENT_SECRET='SEGREDO_WORKER'
export KEYCLOAK_CASHFLOW_TEST_USERNAME='swagger.user'
export KEYCLOAK_CASHFLOW_TEST_PASSWORD='SUA_SENHA_USUARIO_TESTE'

docker-compose up -d mysql rabbitmq redis keycloak && \
docker-compose --profile tools run --rm keycloak-bootstrap && \
docker-compose --profile tools run --rm migrator && \
docker-compose build api worker && \
docker rm -f cashflow_api_1 cashflow_worker_1 2>/dev/null || true && \
docker-compose up -d --no-recreate api worker && \
docker-compose ps
```

Para derrubar depois, na mesma sessao:

```bash
docker-compose down
```

Para derrubar em outra sessao sem reexportar os segredos reais:

```bash
CONNECTIONSTRINGS__DEFAULTCONNECTION='x' MYSQL_ROOT_PASSWORD='x' KEYCLOAK_ADMIN='x' KEYCLOAK_ADMIN_PASSWORD='x' RABBITMQ_DEFAULT_USER='x' RABBITMQ_DEFAULT_PASS='x' CASHFLOW_API_SWAGGER__OAUTHCLIENTID='x' CASHFLOW_API_KEYCLOAK_CLIENT_ID='x' CASHFLOW_WORKER_KEYCLOAK_CLIENT_ID='x' CASHFLOW_API_KEYCLOAK_CLIENT_SECRET='x' CASHFLOW_WORKER_KEYCLOAK_CLIENT_SECRET='x' KEYCLOAK_CASHFLOW_TEST_PASSWORD='x' docker-compose down
```

Swagger:

- http://localhost:5000/swagger
    
## Primeiro passo (obrigatorio)

### Configuracao importante

- ConnectionStrings:DefaultConnection
- RabbitMq:Host, User, Password
- Redis:Host, Port, Password, Database, ConnectTimeoutMs
- Cache:KeyPrefix, DefaultTtlMinutes, QueryTtlMinutes
- Keycloak:Url, Realm, Authority, ClientId, ClientSecret, RequireHttpsMetadata

### Segredos via variaveis de ambiente (Linux)

Nao coloque segredos em arquivo versionado (appsettings, docker-compose, .env no repositorio).

O projeto usa segredos via variaveis de ambiente do SO:

- API e workers no .NET: chaves no formato com `__` (exemplo: ConnectionStrings__DefaultConnection).
- Docker Compose: variaveis obrigatorias sem default para credenciais sensiveis.

O .NET ja carrega variaveis de ambiente automaticamente e a solucao tambem aceita prefixo por servico:

- Sem prefixo: vale para API e para todos os hosted services do processo `CashFlow.Worker`.
- CASHFLOW_API_: so para API
- CASHFLOW_WORKER_: so para o processo `CashFlow.Worker` (OutboxWorker + ConsolidationWorker)

Exemplo rapido no terminal (sessao atual):

  export ConnectionStrings__DefaultConnection='server=localhost;port=3306;database=cashflow;user=SEU_USUARIO_MYSQL;password=SUA_SENHA'
  export RabbitMq__Host='localhost'
  export RabbitMq__User='SEU_USUARIO_RABBIT'
  export RabbitMq__Password='SUA_SENHA_RABBIT'
  export Redis__Host='localhost'
  export Redis__Port='6379'

  export CASHFLOW_API_Keycloak__Authority='http://localhost:8085/realms/cashflow'
  export CASHFLOW_API_Keycloak__ClientId='ID_CLIENTE_API'
  export CASHFLOW_API_Keycloak__ClientSecret='SEGREDO_API'
  export CASHFLOW_API_Swagger__OAuthClientId='ID_CLIENTE_SWAGGER'

  export CASHFLOW_WORKER_Keycloak__Authority='http://localhost:8085/realms/cashflow'
  export CASHFLOW_WORKER_Keycloak__ClientId='ID_CLIENTE_WORKER'
  export CASHFLOW_WORKER_Keycloak__ClientSecret='SEGREDO_WORKER'

Para persistir no usuario atual do Linux, adicione os exports no ~/.bashrc e rode:

  source ~/.bashrc

Mapa de nomes (JSON -> variavel de ambiente no .NET):

- ConnectionStrings:DefaultConnection -> ConnectionStrings__DefaultConnection
- RabbitMq:Host -> RabbitMq__Host
- RabbitMq:User -> RabbitMq__User
- RabbitMq:Password -> RabbitMq__Password
- Redis:Password -> Redis__Password
- Keycloak:ClientSecret (API) -> CASHFLOW_API_Keycloak__ClientSecret
- Keycloak:ClientSecret (Worker) -> CASHFLOW_WORKER_Keycloak__ClientSecret

Arquivo de exemplo:

- Veja .env.example na raiz do projeto para a lista completa.

Variaveis obrigatorias para Docker Compose (sem fallback sensivel):

- CONNECTIONSTRINGS__DEFAULTCONNECTION
- MYSQL_ROOT_PASSWORD
- KEYCLOAK_ADMIN
- KEYCLOAK_ADMIN_PASSWORD
- RABBITMQ_DEFAULT_USER
- RABBITMQ_DEFAULT_PASS
- CASHFLOW_API_SWAGGER__OAUTHCLIENTID
- CASHFLOW_API_KEYCLOAK_CLIENT_ID
- CASHFLOW_WORKER_KEYCLOAK_CLIENT_ID
- CASHFLOW_API_KEYCLOAK_CLIENT_SECRET
- CASHFLOW_WORKER_KEYCLOAK_CLIENT_SECRET
- KEYCLOAK_CASHFLOW_TEST_PASSWORD

Observacao:

- O compose ja define `CASHFLOW_API_Swagger__OAuthAuthority=http://localhost:8085/realms/cashflow`
- O valor de `CASHFLOW_API_Swagger__OAuthClientId` vem da variavel de ambiente `CASHFLOW_API_SWAGGER__OAUTHCLIENTID`
- O valor de `CASHFLOW_API_Keycloak__ClientId` vem da variavel de ambiente `CASHFLOW_API_KEYCLOAK_CLIENT_ID`
- O servico `keycloak-bootstrap` recria realm, clients e usuario de teste quando executado


### Configurar Keycloak para login no Swagger

Fluxo recomendado:

1. Suba `mysql`, `rabbitmq`, `redis` e `keycloak`
2. Execute `docker-compose --profile tools run --rm keycloak-bootstrap`
3. Abra o Swagger e autentique com o usuario provisionado

Configuracao manual alternativa:

1. Suba os servicos com Docker:

  docker-compose up -d

2. Acesse o Keycloak:

  http://localhost:8085

3. Entre com o usuario admin configurado no docker-compose.

4. Crie (ou use) o Realm:

  cashflow

5. Crie um client para o Swagger:

  - Client ID: cashflow-swagger
  - Client authentication: Off (public client)
  - Standard flow: Enabled
  - Direct access grants: Optional

6. Configure Redirect URI do client:

  - http://localhost:5000/swagger/oauth2-redirect.html

7. Configure Web Origins do client:

  - http://localhost:5000

8. Crie um usuario para testes:

  - Menu Users > Add user
  - Defina username (exemplo: swagger.user)
  - Em Credentials, defina senha e marque como permanente (Temporary = Off)

9. Confirme as variaveis efetivas da API no ambiente:

  - CASHFLOW_API_Keycloak__Authority = http://keycloak:8080/realms/cashflow
  - CASHFLOW_API_Swagger__OAuthAuthority = http://localhost:8085/realms/cashflow
  - CASHFLOW_API_Swagger__OAuthClientId = ${CASHFLOW_API_SWAGGER__OAUTHCLIENTID}
  - CASHFLOW_API_Keycloak__ClientId = ${CASHFLOW_API_KEYCLOAK_CLIENT_ID}

10. Execute a API:

   dotnet run --project src/CashFlow.Api

11. Abra o Swagger:

   http://localhost:5000/swagger

12. Clique em Authorize, escolha oauth2, selecione os scopes `openid`, `profile` e `email`, faca login no Keycloak e aprove a autenticacao.

13. Execute endpoints protegidos normalmente com o token aplicado automaticamente.

#### Troubleshooting de autenticacao (Swagger)

Se um endpoint protegido retornar `401 Unauthorized`, verifique:

1. No Swagger, o `curl` gerado deve conter o header `Authorization: Bearer <token>`.
2. Refaca o login em `Authorize` e confirme os scopes `openid`, `profile` e `email`.
3. Se aparecer `www-authenticate: Bearer error="invalid_token", error_description="The issuer ... is invalid"`:

  - Rebuild/recreate da API para aplicar a configuracao mais recente de validacao de issuer:

  ```bash
  docker-compose build api
  docker rm -f cashflow_api_1 2>/dev/null || true
  docker-compose up -d --no-recreate api
  ```

4. Faca hard refresh da UI (`Ctrl+Shift+R`) e autentique novamente.

#### Provisionamento via linha de comando (opcional)

O compose ja possui um job one-shot para isso:

```bash
docker-compose --profile tools run --rm keycloak-bootstrap
```

Se preferir rodar o `kcadm` manualmente, use:

```bash
docker-compose exec -T keycloak sh -lc '
set -e
/opt/keycloak/bin/kcadm.sh config credentials --server http://localhost:8080 --realm master --user "$KEYCLOAK_ADMIN" --password "$KEYCLOAK_ADMIN_PASSWORD" >/dev/null

# Realm cashflow (cria somente se nao existir)
if ! /opt/keycloak/bin/kcadm.sh get realms/cashflow >/dev/null 2>&1; then
  /opt/keycloak/bin/kcadm.sh create realms -s realm=cashflow -s enabled=true >/dev/null
fi

# Client cashflow-swagger (public + authorization code)
SWAGGER_CLIENT_ID=$(/opt/keycloak/bin/kcadm.sh get clients -r cashflow -q clientId="$CASHFLOW_API_SWAGGER__OAUTHCLIENTID" --fields id --format csv --noquotes 2>/dev/null || true)
if [[ -z "$SWAGGER_CLIENT_ID" ]]; then
  /opt/keycloak/bin/kcadm.sh create clients -r cashflow \
    -s clientId="$CASHFLOW_API_SWAGGER__OAUTHCLIENTID" \
    -s enabled=true \
    -s publicClient=true \
    -s standardFlowEnabled=true \
    -s "redirectUris=[\"http://localhost:5000/swagger/oauth2-redirect.html\"]" \
    -s "webOrigins=[\"http://localhost:5000\"]" >/dev/null
fi

# Client cashflow-api (confidential)
API_CLIENT_ID=$(/opt/keycloak/bin/kcadm.sh get clients -r cashflow -q clientId="$CASHFLOW_API_KEYCLOAK_CLIENT_ID" --fields id --format csv --noquotes 2>/dev/null || true)
if [[ -z "$API_CLIENT_ID" ]]; then
  /opt/keycloak/bin/kcadm.sh create clients -r cashflow \
    -s clientId="$CASHFLOW_API_KEYCLOAK_CLIENT_ID" \
    -s enabled=true \
    -s publicClient=false \
    -s secret="$CASHFLOW_API_KEYCLOAK_CLIENT_SECRET" \
    -s standardFlowEnabled=false \
    -s directAccessGrantsEnabled=true \
    -s serviceAccountsEnabled=true >/dev/null
fi

# Client cashflow-worker (confidential)
WORKER_CLIENT_ID=$(/opt/keycloak/bin/kcadm.sh get clients -r cashflow -q clientId="$CASHFLOW_WORKER_KEYCLOAK_CLIENT_ID" --fields id --format csv --noquotes 2>/dev/null || true)
if [[ -z "$WORKER_CLIENT_ID" ]]; then
  /opt/keycloak/bin/kcadm.sh create clients -r cashflow \
    -s clientId="$CASHFLOW_WORKER_KEYCLOAK_CLIENT_ID" \
    -s enabled=true \
    -s publicClient=false \
    -s secret="$CASHFLOW_WORKER_KEYCLOAK_CLIENT_SECRET" \
    -s standardFlowEnabled=false \
    -s directAccessGrantsEnabled=true \
    -s serviceAccountsEnabled=true >/dev/null
fi

# Usuario de teste
USER_ID=$(/opt/keycloak/bin/kcadm.sh get users -r cashflow -q username="$KEYCLOAK_CASHFLOW_TEST_USERNAME" --fields id --format csv --noquotes 2>/dev/null || true)
if [[ -z "$USER_ID" ]]; then
  /opt/keycloak/bin/kcadm.sh create users -r cashflow -s username="$KEYCLOAK_CASHFLOW_TEST_USERNAME" -s enabled=true >/dev/null
  USER_ID=$(/opt/keycloak/bin/kcadm.sh get users -r cashflow -q username="$KEYCLOAK_CASHFLOW_TEST_USERNAME" --fields id --format csv --noquotes)
fi
/opt/keycloak/bin/kcadm.sh set-password -r cashflow --userid "$USER_ID" --new-password "$KEYCLOAK_CASHFLOW_TEST_PASSWORD" >/dev/null
echo "Provisionado: realm=cashflow swagger-client=$CASHFLOW_API_SWAGGER__OAUTHCLIENTID api-client=$CASHFLOW_API_KEYCLOAK_CLIENT_ID worker-client=$CASHFLOW_WORKER_KEYCLOAK_CLIENT_ID user=$KEYCLOAK_CASHFLOW_TEST_USERNAME"
'
```

### Atualizacao/criacao do banco via migration

1. Criar uma nova migration (quando houver mudanca de modelo):

  dotnet ef migrations add NomeDaMigration --project src/CashFlow.Infrastructure.Data --startup-project src/CashFlow.Api --context CashFlowDbContext --output-dir Migrations

2. Aplicar as migrations no banco (criar/atualizar schema) local:

  dotnet ef database update --project src/CashFlow.Infrastructure.Data --startup-project src/CashFlow.Api --context CashFlowDbContext

2.1. Aplicar via Docker Compose (recomendado para fluxo conteinerizado):

  docker-compose --profile tools run --rm migrator

3. Exemplo validado recentemente nesta solution:

  Migration aplicada com sucesso: 20260423043815_InitialCreate

4. Opcional: validar compilacao da solution apos gerar/aplicar migration:

  dotnet build src/CashFlow.sln

## Como testar (E2E)

### 1. Subir a infraestrutura

```bash
docker-compose up -d mysql rabbitmq redis keycloak
```

Confirme que os containers estao rodando:

```bash
docker-compose ps
```

Servicos esperados: `mysql`, `rabbitmq`, `redis`, `keycloak`.

---

### 2. Configurar variaveis de ambiente (se necessario)

Exporte os segredos obrigatorios do compose:

```bash
export CONNECTIONSTRINGS__DEFAULTCONNECTION='server=mysql;port=3306;database=cashflow;user=<DB_USER>;password=<DB_PASSWORD>'
export MYSQL_ROOT_PASSWORD='<DB_PASSWORD>'
export KEYCLOAK_ADMIN='<KEYCLOAK_ADMIN_USER>'
export KEYCLOAK_ADMIN_PASSWORD='<KEYCLOAK_ADMIN_PASSWORD>'
export RABBITMQ_DEFAULT_USER='<RABBIT_USER>'
export RABBITMQ_DEFAULT_PASS='<RABBIT_PASSWORD>'
export CASHFLOW_API_SWAGGER__OAUTHCLIENTID='cashflow-swagger'
export CASHFLOW_API_KEYCLOAK_CLIENT_ID='cashflow-api'
export CASHFLOW_WORKER_KEYCLOAK_CLIENT_ID='cashflow-worker'
export CASHFLOW_API_KEYCLOAK_CLIENT_SECRET='<API_CLIENT_SECRET>'
export CASHFLOW_WORKER_KEYCLOAK_CLIENT_SECRET='<WORKER_CLIENT_SECRET>'
export KEYCLOAK_CASHFLOW_TEST_USERNAME='swagger.user'
export KEYCLOAK_CASHFLOW_TEST_PASSWORD='<TEST_USER_PASSWORD>'
```

---

### 3. Aplicar as migrations no banco

Antes das migrations, provisiona o Keycloak:

```bash
docker-compose --profile tools run --rm keycloak-bootstrap
```

Depois aplique as migrations:

```bash
docker-compose --profile tools run --rm migrator
```

Para banco remoto, passe a connection string inline:

```bash
ConnectionStrings__DefaultConnection='server=<DB_HOST>;port=<DB_PORT>;database=<DB_NAME>;user=<DB_USER>;password=<DB_PASSWORD>' \
  dotnet ef database update \
  --project src/CashFlow.Infrastructure.Data \
  --startup-project src/CashFlow.Api \
  --context CashFlowDbContext
```

Confirme que as tabelas foram criadas no MySQL:

```sql
SHOW TABLES;
-- esperado: CashFlows, DailyConsolidations, OutboxMessages, __EFMigrationsHistory
```

---

### 4. Configurar Keycloak

Siga os passos da secao **Configurar Keycloak para login no Swagger** acima.

Resumo rapido:
- Acesse `http://localhost:8085`
- Crie realm `cashflow`
- Crie client `cashflow-swagger` (public, standard flow)
- Crie client `cashflow-api` (confidential)
- Crie client `cashflow-worker` (confidential)
- Crie usuario de teste com senha permanente

---

### 5. Rodar a API e os workers

```bash
docker-compose build api worker
docker rm -f cashflow_api_1 cashflow_worker_1 2>/dev/null || true
docker-compose up -d --no-recreate api worker
```

Confirme:

```bash
docker-compose ps
```

Se voce estiver usando `docker-compose` v1.29.2 e aparecer erro `KeyError: 'ContainerConfig'`, use o fluxo acima (remocao dos containers + `--no-recreate`) para evitar o caminho de recreate com bug.

---

### 6. Testar endpoints via Swagger

1. Abra `http://localhost:5000/swagger`
2. Clique em **Authorize** e faca login com o usuario Keycloak criado
3. Execute `POST /api/v1/cashflow` com body de exemplo:

```json
{
  "value": 150.00,
  "type": 0,
  "date": "2026-04-23T10:00:00",
  "description": "Venda produto X"
}
```

4. Confirme `201 Created` com o ID gerado
5. Execute `GET /api/v1/cashflow/{id}` com o ID retornado — deve retornar `200 OK`
6. Execute `GET /api/v1/cashflow/summary` para ver o consolidado diario materializado do periodo consultado

---

### 7. Validar Outbox e RabbitMQ

Apos o `POST`, verifique o registro na tabela `OutboxMessages` no MySQL:

```sql
SELECT Id, Type, Processed, CreatedAt FROM OutboxMessages ORDER BY CreatedAt DESC LIMIT 5;
```

- Imediatamente apos o POST: `Processed = 0`
- Apos o `OutboxWorker` processar (em ate ~2 segundos): `Processed = 1`
- O `ConsolidationWorker` consome o evento no RabbitMQ e projeta o read model `DailyConsolidations`

Valide tambem o read model diario no MySQL:

```sql
SELECT Date, TotalIncome, TotalExpense FROM DailyConsolidations ORDER BY Date DESC LIMIT 10;
```

Valide tambem o ledger de idempotencia da projecao:

```sql
SELECT MessageId, MessageType, ProcessedAt FROM ProcessedIntegrationMessages ORDER BY ProcessedAt DESC LIMIT 10;
```

No RabbitMQ Management UI (`http://localhost:15672`, usuario/senha definidos em `RABBITMQ_DEFAULT_USER` e `RABBITMQ_DEFAULT_PASS`):
- Acesse a aba **Queues**
- Confirme que a fila do evento foi criada e a mensagem foi entregue
- Em caso de erro nao recuperavel, confirme a fila dead-letter `<EventName>.dead`

---

### 8. Validar cache Redis

Faca dois GETs identicos para o mesmo recurso:

```bash
# Primeira chamada: vai ao banco (cache miss)
GET /api/v1/cashflow/{id}

# Segunda chamada: servida pelo Redis (cache hit)
GET /api/v1/cashflow/{id}
```

Para inspecionar as chaves diretamente no Redis:

```bash
docker exec -it $(docker-compose ps -q redis) redis-cli KEYS "cashflow:*"
```

Para ver o valor de uma chave:

```bash
docker exec -it $(docker-compose ps -q redis) redis-cli GET "cashflow:query:by-id:<id>"
```

---

### 9. Validar logs com Serilog

**Console**: os logs aparecem diretamente nos terminais da API, do OutboxWorker e do ConsolidationWorker com timestamp, nivel e contexto.

**Importante**: esta entrega nao persiste logs em MySQL (nao existe uso da tabela `__Logs`).

Voce deve ver logs de requests HTTP (via `UseSerilogRequestLogging`) e eventuais erros dos workers durante publicacao da Outbox e projecao do consolidado.

---

## Evidencias

As capturas abaixo documentam o fluxo validado (autenticacao, escrita, persistencia, outbox e entrega no RabbitMQ):

Observacao: as capturas de MySQL abaixo representam somente dados transacionais e Outbox (nao logs aplicacionais).

### 1. Swagger - POST autenticado com sucesso

Arquivo: `docs/cashflow-create-request.png`

![Swagger POST CashFlow](docs/cashflow-create-request.png)

### 2. Keycloak - usuario de teste no realm cashflow

Arquivo: `docs/key-cloak-user.png`

![Keycloak usuario swagger.user](docs/key-cloak-user.png)

### 3. MySQL - registro criado na tabela CashFlows

Arquivo: `docs/mysql-view-cashflow-created.png`

![MySQL tabela CashFlows](docs/mysql-view-cashflow-created.png)

### 4. MySQL - evento na tabela OutboxMessages

Arquivo: `docs/mysql-view-outboxmessages-event-created.png`

![MySQL tabela OutboxMessages](docs/mysql-view-outboxmessages-event-created.png)

### 5. RabbitMQ - fila do evento criada e com mensagem

Arquivo: `docs/rabbitmq-view-event-created.png`

![RabbitMQ fila CashFlowCreatedEvent](docs/rabbitmq-view-event-created.png)


### 6. MySQL - registros criados na tabela CashFlows

Arquivo: `docs/cashflows-data.png`

![MySQL tabela CashFlows](docs/cashflows-data.png)

### 7. MySQL - registros criados na tabela OutBoxMessages

Arquivo: `docs/outbox-messages-data.png`

![MySQL tabela OutBoxMessages](docs/outbox-messages-data.png)

### 8. MySQL - registros criados na tabela DailyConsolidations

Arquivo: `docs/daily-consolodations-data.png`

![MySQL tabela DailyConsolidations](docs/daily-consolodations-data.png)

### 9. MySQL - registros criados na tabela ProcessedIntegrationMessages

Arquivo: `docs/processed-integration-messages-data.png`

![MySQL tabela ProcessedIntegrationMessages](docs/processed-integration-messages-data.png)

---