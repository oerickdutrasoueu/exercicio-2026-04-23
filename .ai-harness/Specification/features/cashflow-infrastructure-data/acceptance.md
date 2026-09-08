# Acceptance Criteria — cashflow-infrastructure-data

> Gerado a partir dos **testes unitários** do repositório em 2026-08-24.

## Comando de validação (escopo)

```bash
dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj
```

## Critérios (= testes existentes)

- [ ] AC-T01 — `tests/CashFlow.UnitTests/Cashflow_Infrastructure_DataHarnessGapTests.cs` :: Feature_Cashflow_Infrastructure_Data_NeedsUnitCoverage

## Evidências

| AC | Teste | Arquivo | Comando | Resultado |
|----|-------|---------|---------|-----------|
| AC-T01 | Feature_Cashflow_Infrastructure_Data_NeedsUnitCoverage | `tests/CashFlow.UnitTests/Cashflow_Infrastructure_DataHarnessGapTests.cs` | `dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj --filter FullyQualifiedName~Feature_Cashflow_Infrastructure_Data_NeedsUnitCoverage` | pending |

## Critérios de processo

- [ ] AC-P01 — Use cases em `use-cases.md` coerentes com os testes acima
- [ ] AC-P02 — Sem violação de Knowledge / Governance
- [ ] AC-P03 — Novos comportamentos exigem novo teste antes de marcar DONE
