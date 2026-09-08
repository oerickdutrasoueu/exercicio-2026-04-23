# Governance — Security (desafio-cashflow)

> Específico do projeto — gerado em 2026-08-24.

## Regras

- Não commitutar secrets, credentials, keystores ou service accounts.
- Não logar tokens, PII ou payloads sensíveis.
- Dependências novas: avaliar CVE / licença antes do merge.
- Dados clínicos/sensíveis só como blobs criptografados — nunca texto plano no remoto.
- Domain rico: estado muda via métodos de domínio; Application não seta campos internos.

## Integrações sob controle

- MySQL
- Redis
- RabbitMQ
- Docker Compose
- MediatR-style / Mediator
- ASP.NET Core
- MinIO
- .NET SDK / solution

## Secrets

| Tipo | Onde (esperado) | Git |
|------|-----------------|-----|
| Env / defines | `.env`, `config/*` local | gitignored |
| Cloud keys | service accounts / dart_defines | gitignored |
| Tokens CI | secrets do provedor CI | fora do repo |

## IA

- Humano aprova commit/push/release (`ask`)
- Decisões críticas com aprovação humana
- Sem feature de IA detectada — revisar se isso mudar
