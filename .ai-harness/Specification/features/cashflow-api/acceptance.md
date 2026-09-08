# Acceptance Criteria — cashflow-api

> Gerado a partir dos **testes unitários** do repositório em 2026-08-24.

## Comando de validação (escopo)

```bash
dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj
```

## Critérios (= testes existentes)

- [ ] AC-T01 — `tests/CashFlow.UnitTests/Domain/CashFlowEntityTests.cs` :: RegisterIncome_ValidArguments_SetsIncomeTypeAndValue
- [ ] AC-T02 — `tests/CashFlow.UnitTests/Domain/CashFlowEntityTests.cs` :: RegisterIncome_ValueRoundedToTwoDecimals
- [ ] AC-T03 — `tests/CashFlow.UnitTests/Domain/CashFlowEntityTests.cs` :: RegisterIncome_FutureDate_ThrowsDomainException
- [ ] AC-T04 — `tests/CashFlow.UnitTests/Domain/CashFlowEntityTests.cs` :: RegisterIncome_DefaultDate_ThrowsDomainException
- [ ] AC-T05 — `tests/CashFlow.UnitTests/Domain/CashFlowEntityTests.cs` :: RegisterExpense_ValidArguments_SetsExpenseTypeAndValue
- [ ] AC-T06 — `tests/CashFlow.UnitTests/Domain/CashFlowEntityTests.cs` :: RegisterExpense_FutureDate_ThrowsDomainException
- [ ] AC-T07 — `tests/CashFlow.UnitTests/Domain/CashFlowEntityTests.cs` :: BalanceImpact_Income_IsPositive
- [ ] AC-T08 — `tests/CashFlow.UnitTests/Domain/CashFlowEntityTests.cs` :: BalanceImpact_Expense_IsNegative
- [ ] AC-T09 — `tests/CashFlow.UnitTests/Domain/CashFlowEntityTests.cs` :: ChangeAmount_ValidValue_UpdatesValueAndSetsUpdatedAt
- [ ] AC-T10 — `tests/CashFlow.UnitTests/Domain/CashFlowEntityTests.cs` :: ChangeType_ValidType_UpdatesType
- [ ] AC-T11 — `tests/CashFlow.UnitTests/Domain/CashFlowEntityTests.cs` :: ChangeType_InvalidValue_ThrowsDomainException
- [ ] AC-T12 — `tests/CashFlow.UnitTests/Domain/CashFlowEntityTests.cs` :: ChangeDate_PastDate_UpdatesDate
- [ ] AC-T13 — `tests/CashFlow.UnitTests/Domain/CashFlowEntityTests.cs` :: ChangeDate_FutureDate_ThrowsDomainException
- [ ] AC-T14 — `tests/CashFlow.UnitTests/Domain/CashFlowEntityTests.cs` :: Delete_SetsDeletedAt
- [ ] AC-T15 — `tests/CashFlow.UnitTests/Controllers/CashFlowControllerTests.cs` :: GetAll_ReturnsOkWithPaginatedResult
- [ ] AC-T16 — `tests/CashFlow.UnitTests/Controllers/CashFlowControllerTests.cs` :: GetById_EntityFound_ReturnsOk
- [ ] AC-T17 — `tests/CashFlow.UnitTests/Controllers/CashFlowControllerTests.cs` :: GetById_EntityNotFound_ReturnsNotFound
- [ ] AC-T18 — `tests/CashFlow.UnitTests/Controllers/CashFlowControllerTests.cs` :: GetSummary_ReturnsOkWithSummary
- [ ] AC-T19 — `tests/CashFlow.UnitTests/Controllers/CashFlowControllerTests.cs` :: Create_ReturnsOkWithCreatedEntry
- [ ] AC-T20 — `tests/CashFlow.UnitTests/Controllers/CashFlowControllerTests.cs` :: Update_EntityFound_ReturnsOk
- [ ] AC-T21 — `tests/CashFlow.UnitTests/Controllers/CashFlowControllerTests.cs` :: Update_EntityNotFound_ReturnsNotFound
- [ ] AC-T22 — `tests/CashFlow.UnitTests/Controllers/CashFlowControllerTests.cs` :: Delete_EntityDeleted_ReturnsOk
- [ ] AC-T23 — `tests/CashFlow.UnitTests/Controllers/CashFlowControllerTests.cs` :: Delete_EntityNotFound_ReturnsNotFound
- [ ] AC-T24 — `tests/CashFlow.UnitTests/Handlers/Queries/GetCashFlowByIdHandlerTests.cs` :: Handle_EntityNotFound_ReturnsNull
- [ ] AC-T25 — `tests/CashFlow.UnitTests/Handlers/Queries/GetCashFlowByIdHandlerTests.cs` :: Handle_CacheMiss_QueriesDbAndCachesResult
- [ ] AC-T26 — `tests/CashFlow.UnitTests/Handlers/Queries/GetCashFlowByIdHandlerTests.cs` :: Handle_CacheHit_ReturnsCachedValueWithoutHittingDb
- [ ] AC-T27 — `tests/CashFlow.UnitTests/Handlers/Queries/GetCashFlowsHandlerTests.cs` :: Handle_NoRecords_ReturnsEmptyPaginationResult
- [ ] AC-T28 — `tests/CashFlow.UnitTests/Handlers/Queries/GetCashFlowsHandlerTests.cs` :: Handle_WithRecords_ReturnsPagedItems
- [ ] AC-T29 — `tests/CashFlow.UnitTests/Handlers/Queries/GetCashFlowsHandlerTests.cs` :: Handle_FilterByIncomeType_ReturnsOnlyIncomeEntries
- [ ] AC-T30 — `tests/CashFlow.UnitTests/Handlers/Queries/GetCashFlowsHandlerTests.cs` :: Handle_PaginationPageSize1_ReturnsOnlyOneItem
- [ ] AC-T31 — `tests/CashFlow.UnitTests/Handlers/Queries/GetCashFlowsHandlerTests.cs` :: Handle_CacheHit_ReturnsCachedResultWithoutHittingDb
- [ ] AC-T32 — `tests/CashFlow.UnitTests/Handlers/Queries/GetCashFlowSummaryHandlerTests.cs` :: Handle_NoRecords_ReturnsZeroSummary
- [ ] AC-T33 — `tests/CashFlow.UnitTests/Handlers/Queries/GetCashFlowSummaryHandlerTests.cs` :: Handle_DailyConsolidations_CalculatesCorrectSummary
- [ ] AC-T34 — `tests/CashFlow.UnitTests/Handlers/Queries/GetCashFlowSummaryHandlerTests.cs` :: Handle_CacheHit_ReturnsCachedSummaryWithoutHittingDb
- [ ] AC-T35 — `tests/CashFlow.UnitTests/Handlers/Commands/CreateCashFlowHandlerTests.cs` :: Handle_IncomeRequest_ReturnsCashFlowResponseWithIncomeType
- [ ] AC-T36 — `tests/CashFlow.UnitTests/Handlers/Commands/CreateCashFlowHandlerTests.cs` :: Handle_ExpenseRequest_ReturnsCashFlowResponseWithNegativeBalanceImpact
- [ ] AC-T37 — `tests/CashFlow.UnitTests/Handlers/Commands/CreateCashFlowHandlerTests.cs` :: Handle_PersistsEntityInDatabase
- [ ] AC-T38 — `tests/CashFlow.UnitTests/Handlers/Commands/CreateCashFlowHandlerTests.cs` :: Handle_AddsOutboxMessageWithCorrectType
- [ ] AC-T39 — `tests/CashFlow.UnitTests/Handlers/Commands/DeleteCashFlowHandlerTests.cs` :: Handle_EntityNotFound_ReturnsFalse
- [ ] AC-T40 — `tests/CashFlow.UnitTests/Handlers/Commands/DeleteCashFlowHandlerTests.cs` :: Handle_ExistingEntity_ReturnsTrue
- [ ] AC-T41 — `tests/CashFlow.UnitTests/Handlers/Commands/DeleteCashFlowHandlerTests.cs` :: Handle_ExistingEntity_SoftDeletesSetsDeletedAt
- [ ] AC-T42 — `tests/CashFlow.UnitTests/Handlers/Commands/DeleteCashFlowHandlerTests.cs` :: Handle_DeletedEntityIsHiddenByGlobalFilter
- [ ] AC-T43 — `tests/CashFlow.UnitTests/Handlers/Commands/DeleteCashFlowHandlerTests.cs` :: Handle_AddsOutboxMessageWithCorrectType
- [ ] AC-T44 — `tests/CashFlow.UnitTests/Handlers/Commands/UpdateCashFlowHandlerTests.cs` :: Handle_EntityNotFound_ReturnsNull
- [ ] AC-T45 — `tests/CashFlow.UnitTests/Handlers/Commands/UpdateCashFlowHandlerTests.cs` :: Handle_ValidRequest_ReturnsUpdatedResponse
- [ ] AC-T46 — `tests/CashFlow.UnitTests/Handlers/Commands/UpdateCashFlowHandlerTests.cs` :: Handle_AddsOutboxMessageWithCorrectType
- [ ] AC-T47 — `tests/CashFlow.UnitTests/Handlers/Projection/DailyConsolidationProjectorTests.cs` :: ProjectAsync_CreatedEvent_CreatesDailyConsolidation
- [ ] AC-T48 — `tests/CashFlow.UnitTests/Handlers/Projection/DailyConsolidationProjectorTests.cs` :: ProjectAsync_UpdatedEvent_MovesValueAcrossDays
- [ ] AC-T49 — `tests/CashFlow.UnitTests/Handlers/Projection/DailyConsolidationProjectorTests.cs` :: ProjectAsync_DeletedEvent_RemovesEmptyDailyConsolidation
- [ ] AC-T50 — `tests/CashFlow.UnitTests/Handlers/Projection/DailyConsolidationProjectorTests.cs` :: ProjectAsync_UnsupportedMessageType_ThrowsInvalidOperationException

## Evidências

| AC | Teste | Arquivo | Comando | Resultado |
|----|-------|---------|---------|-----------|
| AC-T01 | RegisterIncome_ValidArguments_SetsIncomeTypeAndValue | `tests/CashFlow.UnitTests/Domain/CashFlowEntityTests.cs` | `dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj --filter FullyQualifiedName~RegisterIncome_ValidArguments_SetsIncomeTypeAndValue` | pending |
| AC-T02 | RegisterIncome_ValueRoundedToTwoDecimals | `tests/CashFlow.UnitTests/Domain/CashFlowEntityTests.cs` | `dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj --filter FullyQualifiedName~RegisterIncome_ValueRoundedToTwoDecimals` | pending |
| AC-T03 | RegisterIncome_FutureDate_ThrowsDomainException | `tests/CashFlow.UnitTests/Domain/CashFlowEntityTests.cs` | `dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj --filter FullyQualifiedName~RegisterIncome_FutureDate_ThrowsDomainException` | pending |
| AC-T04 | RegisterIncome_DefaultDate_ThrowsDomainException | `tests/CashFlow.UnitTests/Domain/CashFlowEntityTests.cs` | `dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj --filter FullyQualifiedName~RegisterIncome_DefaultDate_ThrowsDomainException` | pending |
| AC-T05 | RegisterExpense_ValidArguments_SetsExpenseTypeAndValue | `tests/CashFlow.UnitTests/Domain/CashFlowEntityTests.cs` | `dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj --filter FullyQualifiedName~RegisterExpense_ValidArguments_SetsExpenseTypeAndValue` | pending |
| AC-T06 | RegisterExpense_FutureDate_ThrowsDomainException | `tests/CashFlow.UnitTests/Domain/CashFlowEntityTests.cs` | `dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj --filter FullyQualifiedName~RegisterExpense_FutureDate_ThrowsDomainException` | pending |
| AC-T07 | BalanceImpact_Income_IsPositive | `tests/CashFlow.UnitTests/Domain/CashFlowEntityTests.cs` | `dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj --filter FullyQualifiedName~BalanceImpact_Income_IsPositive` | pending |
| AC-T08 | BalanceImpact_Expense_IsNegative | `tests/CashFlow.UnitTests/Domain/CashFlowEntityTests.cs` | `dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj --filter FullyQualifiedName~BalanceImpact_Expense_IsNegative` | pending |
| AC-T09 | ChangeAmount_ValidValue_UpdatesValueAndSetsUpdatedAt | `tests/CashFlow.UnitTests/Domain/CashFlowEntityTests.cs` | `dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj --filter FullyQualifiedName~ChangeAmount_ValidValue_UpdatesValueAndSetsUpdatedAt` | pending |
| AC-T10 | ChangeType_ValidType_UpdatesType | `tests/CashFlow.UnitTests/Domain/CashFlowEntityTests.cs` | `dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj --filter FullyQualifiedName~ChangeType_ValidType_UpdatesType` | pending |
| AC-T11 | ChangeType_InvalidValue_ThrowsDomainException | `tests/CashFlow.UnitTests/Domain/CashFlowEntityTests.cs` | `dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj --filter FullyQualifiedName~ChangeType_InvalidValue_ThrowsDomainException` | pending |
| AC-T12 | ChangeDate_PastDate_UpdatesDate | `tests/CashFlow.UnitTests/Domain/CashFlowEntityTests.cs` | `dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj --filter FullyQualifiedName~ChangeDate_PastDate_UpdatesDate` | pending |
| AC-T13 | ChangeDate_FutureDate_ThrowsDomainException | `tests/CashFlow.UnitTests/Domain/CashFlowEntityTests.cs` | `dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj --filter FullyQualifiedName~ChangeDate_FutureDate_ThrowsDomainException` | pending |
| AC-T14 | Delete_SetsDeletedAt | `tests/CashFlow.UnitTests/Domain/CashFlowEntityTests.cs` | `dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj --filter FullyQualifiedName~Delete_SetsDeletedAt` | pending |
| AC-T15 | GetAll_ReturnsOkWithPaginatedResult | `tests/CashFlow.UnitTests/Controllers/CashFlowControllerTests.cs` | `dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj --filter FullyQualifiedName~GetAll_ReturnsOkWithPaginatedResult` | pending |
| AC-T16 | GetById_EntityFound_ReturnsOk | `tests/CashFlow.UnitTests/Controllers/CashFlowControllerTests.cs` | `dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj --filter FullyQualifiedName~GetById_EntityFound_ReturnsOk` | pending |
| AC-T17 | GetById_EntityNotFound_ReturnsNotFound | `tests/CashFlow.UnitTests/Controllers/CashFlowControllerTests.cs` | `dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj --filter FullyQualifiedName~GetById_EntityNotFound_ReturnsNotFound` | pending |
| AC-T18 | GetSummary_ReturnsOkWithSummary | `tests/CashFlow.UnitTests/Controllers/CashFlowControllerTests.cs` | `dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj --filter FullyQualifiedName~GetSummary_ReturnsOkWithSummary` | pending |
| AC-T19 | Create_ReturnsOkWithCreatedEntry | `tests/CashFlow.UnitTests/Controllers/CashFlowControllerTests.cs` | `dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj --filter FullyQualifiedName~Create_ReturnsOkWithCreatedEntry` | pending |
| AC-T20 | Update_EntityFound_ReturnsOk | `tests/CashFlow.UnitTests/Controllers/CashFlowControllerTests.cs` | `dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj --filter FullyQualifiedName~Update_EntityFound_ReturnsOk` | pending |
| AC-T21 | Update_EntityNotFound_ReturnsNotFound | `tests/CashFlow.UnitTests/Controllers/CashFlowControllerTests.cs` | `dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj --filter FullyQualifiedName~Update_EntityNotFound_ReturnsNotFound` | pending |
| AC-T22 | Delete_EntityDeleted_ReturnsOk | `tests/CashFlow.UnitTests/Controllers/CashFlowControllerTests.cs` | `dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj --filter FullyQualifiedName~Delete_EntityDeleted_ReturnsOk` | pending |
| AC-T23 | Delete_EntityNotFound_ReturnsNotFound | `tests/CashFlow.UnitTests/Controllers/CashFlowControllerTests.cs` | `dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj --filter FullyQualifiedName~Delete_EntityNotFound_ReturnsNotFound` | pending |
| AC-T24 | Handle_EntityNotFound_ReturnsNull | `tests/CashFlow.UnitTests/Handlers/Queries/GetCashFlowByIdHandlerTests.cs` | `dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj --filter FullyQualifiedName~Handle_EntityNotFound_ReturnsNull` | pending |
| AC-T25 | Handle_CacheMiss_QueriesDbAndCachesResult | `tests/CashFlow.UnitTests/Handlers/Queries/GetCashFlowByIdHandlerTests.cs` | `dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj --filter FullyQualifiedName~Handle_CacheMiss_QueriesDbAndCachesResult` | pending |
| AC-T26 | Handle_CacheHit_ReturnsCachedValueWithoutHittingDb | `tests/CashFlow.UnitTests/Handlers/Queries/GetCashFlowByIdHandlerTests.cs` | `dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj --filter FullyQualifiedName~Handle_CacheHit_ReturnsCachedValueWithoutHittingDb` | pending |
| AC-T27 | Handle_NoRecords_ReturnsEmptyPaginationResult | `tests/CashFlow.UnitTests/Handlers/Queries/GetCashFlowsHandlerTests.cs` | `dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj --filter FullyQualifiedName~Handle_NoRecords_ReturnsEmptyPaginationResult` | pending |
| AC-T28 | Handle_WithRecords_ReturnsPagedItems | `tests/CashFlow.UnitTests/Handlers/Queries/GetCashFlowsHandlerTests.cs` | `dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj --filter FullyQualifiedName~Handle_WithRecords_ReturnsPagedItems` | pending |
| AC-T29 | Handle_FilterByIncomeType_ReturnsOnlyIncomeEntries | `tests/CashFlow.UnitTests/Handlers/Queries/GetCashFlowsHandlerTests.cs` | `dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj --filter FullyQualifiedName~Handle_FilterByIncomeType_ReturnsOnlyIncomeEntries` | pending |
| AC-T30 | Handle_PaginationPageSize1_ReturnsOnlyOneItem | `tests/CashFlow.UnitTests/Handlers/Queries/GetCashFlowsHandlerTests.cs` | `dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj --filter FullyQualifiedName~Handle_PaginationPageSize1_ReturnsOnlyOneItem` | pending |
| AC-T31 | Handle_CacheHit_ReturnsCachedResultWithoutHittingDb | `tests/CashFlow.UnitTests/Handlers/Queries/GetCashFlowsHandlerTests.cs` | `dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj --filter FullyQualifiedName~Handle_CacheHit_ReturnsCachedResultWithoutHittingDb` | pending |
| AC-T32 | Handle_NoRecords_ReturnsZeroSummary | `tests/CashFlow.UnitTests/Handlers/Queries/GetCashFlowSummaryHandlerTests.cs` | `dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj --filter FullyQualifiedName~Handle_NoRecords_ReturnsZeroSummary` | pending |
| AC-T33 | Handle_DailyConsolidations_CalculatesCorrectSummary | `tests/CashFlow.UnitTests/Handlers/Queries/GetCashFlowSummaryHandlerTests.cs` | `dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj --filter FullyQualifiedName~Handle_DailyConsolidations_CalculatesCorrectSummary` | pending |
| AC-T34 | Handle_CacheHit_ReturnsCachedSummaryWithoutHittingDb | `tests/CashFlow.UnitTests/Handlers/Queries/GetCashFlowSummaryHandlerTests.cs` | `dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj --filter FullyQualifiedName~Handle_CacheHit_ReturnsCachedSummaryWithoutHittingDb` | pending |
| AC-T35 | Handle_IncomeRequest_ReturnsCashFlowResponseWithIncomeType | `tests/CashFlow.UnitTests/Handlers/Commands/CreateCashFlowHandlerTests.cs` | `dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj --filter FullyQualifiedName~Handle_IncomeRequest_ReturnsCashFlowResponseWithIncomeType` | pending |
| AC-T36 | Handle_ExpenseRequest_ReturnsCashFlowResponseWithNegativeBal | `tests/CashFlow.UnitTests/Handlers/Commands/CreateCashFlowHandlerTests.cs` | `dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj --filter FullyQualifiedName~Handle_ExpenseRequest_ReturnsCashFlowResponseWithNegativeBalanceImpact` | pending |
| AC-T37 | Handle_PersistsEntityInDatabase | `tests/CashFlow.UnitTests/Handlers/Commands/CreateCashFlowHandlerTests.cs` | `dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj --filter FullyQualifiedName~Handle_PersistsEntityInDatabase` | pending |
| AC-T38 | Handle_AddsOutboxMessageWithCorrectType | `tests/CashFlow.UnitTests/Handlers/Commands/CreateCashFlowHandlerTests.cs` | `dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj --filter FullyQualifiedName~Handle_AddsOutboxMessageWithCorrectType` | pending |
| AC-T39 | Handle_EntityNotFound_ReturnsFalse | `tests/CashFlow.UnitTests/Handlers/Commands/DeleteCashFlowHandlerTests.cs` | `dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj --filter FullyQualifiedName~Handle_EntityNotFound_ReturnsFalse` | pending |
| AC-T40 | Handle_ExistingEntity_ReturnsTrue | `tests/CashFlow.UnitTests/Handlers/Commands/DeleteCashFlowHandlerTests.cs` | `dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj --filter FullyQualifiedName~Handle_ExistingEntity_ReturnsTrue` | pending |
| AC-T41 | Handle_ExistingEntity_SoftDeletesSetsDeletedAt | `tests/CashFlow.UnitTests/Handlers/Commands/DeleteCashFlowHandlerTests.cs` | `dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj --filter FullyQualifiedName~Handle_ExistingEntity_SoftDeletesSetsDeletedAt` | pending |
| AC-T42 | Handle_DeletedEntityIsHiddenByGlobalFilter | `tests/CashFlow.UnitTests/Handlers/Commands/DeleteCashFlowHandlerTests.cs` | `dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj --filter FullyQualifiedName~Handle_DeletedEntityIsHiddenByGlobalFilter` | pending |
| AC-T43 | Handle_AddsOutboxMessageWithCorrectType | `tests/CashFlow.UnitTests/Handlers/Commands/DeleteCashFlowHandlerTests.cs` | `dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj --filter FullyQualifiedName~Handle_AddsOutboxMessageWithCorrectType` | pending |
| AC-T44 | Handle_EntityNotFound_ReturnsNull | `tests/CashFlow.UnitTests/Handlers/Commands/UpdateCashFlowHandlerTests.cs` | `dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj --filter FullyQualifiedName~Handle_EntityNotFound_ReturnsNull` | pending |
| AC-T45 | Handle_ValidRequest_ReturnsUpdatedResponse | `tests/CashFlow.UnitTests/Handlers/Commands/UpdateCashFlowHandlerTests.cs` | `dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj --filter FullyQualifiedName~Handle_ValidRequest_ReturnsUpdatedResponse` | pending |
| AC-T46 | Handle_AddsOutboxMessageWithCorrectType | `tests/CashFlow.UnitTests/Handlers/Commands/UpdateCashFlowHandlerTests.cs` | `dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj --filter FullyQualifiedName~Handle_AddsOutboxMessageWithCorrectType` | pending |
| AC-T47 | ProjectAsync_CreatedEvent_CreatesDailyConsolidation | `tests/CashFlow.UnitTests/Handlers/Projection/DailyConsolidationProjectorTests.cs` | `dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj --filter FullyQualifiedName~ProjectAsync_CreatedEvent_CreatesDailyConsolidation` | pending |
| AC-T48 | ProjectAsync_UpdatedEvent_MovesValueAcrossDays | `tests/CashFlow.UnitTests/Handlers/Projection/DailyConsolidationProjectorTests.cs` | `dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj --filter FullyQualifiedName~ProjectAsync_UpdatedEvent_MovesValueAcrossDays` | pending |
| AC-T49 | ProjectAsync_DeletedEvent_RemovesEmptyDailyConsolidation | `tests/CashFlow.UnitTests/Handlers/Projection/DailyConsolidationProjectorTests.cs` | `dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj --filter FullyQualifiedName~ProjectAsync_DeletedEvent_RemovesEmptyDailyConsolidation` | pending |
| AC-T50 | ProjectAsync_UnsupportedMessageType_ThrowsInvalidOperationEx | `tests/CashFlow.UnitTests/Handlers/Projection/DailyConsolidationProjectorTests.cs` | `dotnet test tests/CashFlow.UnitTests/CashFlow.UnitTests.csproj --filter FullyQualifiedName~ProjectAsync_UnsupportedMessageType_ThrowsInvalidOperationException` | pending |

## Critérios de processo

- [ ] AC-P01 — Use cases em `use-cases.md` coerentes com os testes acima
- [ ] AC-P02 — Sem violação de Knowledge / Governance
- [ ] AC-P03 — Novos comportamentos exigem novo teste antes de marcar DONE
