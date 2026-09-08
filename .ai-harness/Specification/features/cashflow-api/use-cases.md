# Use Cases — cashflow-api

> Derivados de testes/código em 2026-08-24.

## UC-01 — RegisterIncome_ValidArguments_SetsIncomeTypeAndValue

- **Actor:** sistema sob teste
- **Fonte:** `tests/CashFlow.UnitTests/Domain/CashFlowEntityTests.cs` (fact)
- **Given** o sistema está no estado inicial do teste
- **When** executa o cenário `RegisterIncome_ValidArguments_SetsIncomeTypeAndValue`
- **Then** o comportamento `Register Income Valid Arguments Sets Income Type And Value` é satisfeito

## UC-02 — RegisterIncome_ValueRoundedToTwoDecimals

- **Actor:** sistema sob teste
- **Fonte:** `tests/CashFlow.UnitTests/Domain/CashFlowEntityTests.cs` (fact)
- **Given** o sistema está no estado inicial do teste
- **When** executa o cenário `RegisterIncome_ValueRoundedToTwoDecimals`
- **Then** o comportamento `Register Income Value Rounded To Two Decimals` é satisfeito

## UC-03 — RegisterIncome_FutureDate_ThrowsDomainException

- **Actor:** sistema sob teste
- **Fonte:** `tests/CashFlow.UnitTests/Domain/CashFlowEntityTests.cs` (fact)
- **Given** o sistema está no estado inicial do teste
- **When** executa o cenário `RegisterIncome_FutureDate_ThrowsDomainException`
- **Then** Register Income Future Date Throws Domain Exception

## UC-04 — RegisterIncome_DefaultDate_ThrowsDomainException

- **Actor:** sistema sob teste
- **Fonte:** `tests/CashFlow.UnitTests/Domain/CashFlowEntityTests.cs` (fact)
- **Given** o sistema está no estado inicial do teste
- **When** executa o cenário `RegisterIncome_DefaultDate_ThrowsDomainException`
- **Then** Register Income Default Date Throws Domain Exception

## UC-05 — RegisterExpense_ValidArguments_SetsExpenseTypeAndValue

- **Actor:** sistema sob teste
- **Fonte:** `tests/CashFlow.UnitTests/Domain/CashFlowEntityTests.cs` (fact)
- **Given** o sistema está no estado inicial do teste
- **When** executa o cenário `RegisterExpense_ValidArguments_SetsExpenseTypeAndValue`
- **Then** o comportamento `Register Expense Valid Arguments Sets Expense Type And Value` é satisfeito

## UC-06 — RegisterExpense_FutureDate_ThrowsDomainException

- **Actor:** sistema sob teste
- **Fonte:** `tests/CashFlow.UnitTests/Domain/CashFlowEntityTests.cs` (fact)
- **Given** o sistema está no estado inicial do teste
- **When** executa o cenário `RegisterExpense_FutureDate_ThrowsDomainException`
- **Then** Register Expense Future Date Throws Domain Exception

## UC-07 — BalanceImpact_Income_IsPositive

- **Actor:** sistema sob teste
- **Fonte:** `tests/CashFlow.UnitTests/Domain/CashFlowEntityTests.cs` (fact)
- **Given** o sistema está no estado inicial do teste
- **When** executa o cenário `BalanceImpact_Income_IsPositive`
- **Then** o comportamento `Balance Impact Income Is Positive` é satisfeito

## UC-08 — BalanceImpact_Expense_IsNegative

- **Actor:** sistema sob teste
- **Fonte:** `tests/CashFlow.UnitTests/Domain/CashFlowEntityTests.cs` (fact)
- **Given** o sistema está no estado inicial do teste
- **When** executa o cenário `BalanceImpact_Expense_IsNegative`
- **Then** o comportamento `Balance Impact Expense Is Negative` é satisfeito

## UC-09 — ChangeAmount_ValidValue_UpdatesValueAndSetsUpdatedAt

- **Actor:** sistema sob teste
- **Fonte:** `tests/CashFlow.UnitTests/Domain/CashFlowEntityTests.cs` (fact)
- **Given** o sistema está no estado inicial do teste
- **When** executa o cenário `ChangeAmount_ValidValue_UpdatesValueAndSetsUpdatedAt`
- **Then** o comportamento `Change Amount Valid Value Updates Value And Sets Updated At` é satisfeito

## UC-10 — ChangeType_ValidType_UpdatesType

- **Actor:** sistema sob teste
- **Fonte:** `tests/CashFlow.UnitTests/Domain/CashFlowEntityTests.cs` (fact)
- **Given** o sistema está no estado inicial do teste
- **When** executa o cenário `ChangeType_ValidType_UpdatesType`
- **Then** o comportamento `Change Type Valid Type Updates Type` é satisfeito

## UC-11 — ChangeType_InvalidValue_ThrowsDomainException

- **Actor:** sistema sob teste
- **Fonte:** `tests/CashFlow.UnitTests/Domain/CashFlowEntityTests.cs` (fact)
- **Given** o sistema está no estado inicial do teste
- **When** executa o cenário `ChangeType_InvalidValue_ThrowsDomainException`
- **Then** Change Type Invalid Value Throws Domain Exception

## UC-12 — ChangeDate_PastDate_UpdatesDate

- **Actor:** sistema sob teste
- **Fonte:** `tests/CashFlow.UnitTests/Domain/CashFlowEntityTests.cs` (fact)
- **Given** o sistema está no estado inicial do teste
- **When** executa o cenário `ChangeDate_PastDate_UpdatesDate`
- **Then** o comportamento `Change Date Past Date Updates Date` é satisfeito
