using CashFlow.Domain.Enums;
using CashFlow.Domain.Exceptions;

namespace CashFlow.UnitTests.Domain;

public sealed class CashFlowEntityTests
{
    // -----------------------------------------------------------------------
    // RegisterIncome
    // -----------------------------------------------------------------------

    [Fact]
    public void RegisterIncome_ValidArguments_SetsIncomeTypeAndValue()
    {
        var date = DateTime.UtcNow.AddHours(-1);

        var entity = CashFlowEntity.RegisterIncome(100m, date);

        Assert.Equal(EntryType.Income, entity.Type);
        Assert.Equal(100m, entity.Value);
        Assert.NotEqual(Guid.Empty, entity.Id);
    }

    [Fact]
    public void RegisterIncome_ValueRoundedToTwoDecimals()
    {
        var entity = CashFlowEntity.RegisterIncome(10.005m, DateTime.UtcNow.AddHours(-1));

        Assert.Equal(10.00m, entity.Value);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    public void RegisterIncome_ValueNotPositive_ThrowsDomainException(decimal value)
    {
        Assert.Throws<DomainException>(() =>
            CashFlowEntity.RegisterIncome(value, DateTime.UtcNow.AddHours(-1))
        );
    }

    [Fact]
    public void RegisterIncome_FutureDate_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() =>
            CashFlowEntity.RegisterIncome(50m, DateTime.UtcNow.AddHours(1))
        );
    }

    [Fact]
    public void RegisterIncome_DefaultDate_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() => CashFlowEntity.RegisterIncome(50m, default));
    }

    // -----------------------------------------------------------------------
    // RegisterExpense
    // -----------------------------------------------------------------------

    [Fact]
    public void RegisterExpense_ValidArguments_SetsExpenseTypeAndValue()
    {
        var date = DateTime.UtcNow.AddHours(-1);

        var entity = CashFlowEntity.RegisterExpense(200m, date);

        Assert.Equal(EntryType.Expense, entity.Type);
        Assert.Equal(200m, entity.Value);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-50)]
    public void RegisterExpense_ValueNotPositive_ThrowsDomainException(decimal value)
    {
        Assert.Throws<DomainException>(() =>
            CashFlowEntity.RegisterExpense(value, DateTime.UtcNow.AddHours(-1))
        );
    }

    [Fact]
    public void RegisterExpense_FutureDate_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() =>
            CashFlowEntity.RegisterExpense(50m, DateTime.UtcNow.AddHours(1))
        );
    }

    // -----------------------------------------------------------------------
    // BalanceImpact
    // -----------------------------------------------------------------------

    [Fact]
    public void BalanceImpact_Income_IsPositive()
    {
        var entity = CashFlowEntity.RegisterIncome(300m, DateTime.UtcNow.AddHours(-1));

        Assert.Equal(300m, entity.BalanceImpact);
    }

    [Fact]
    public void BalanceImpact_Expense_IsNegative()
    {
        var entity = CashFlowEntity.RegisterExpense(150m, DateTime.UtcNow.AddHours(-1));

        Assert.Equal(-150m, entity.BalanceImpact);
    }

    // -----------------------------------------------------------------------
    // ChangeAmount
    // -----------------------------------------------------------------------

    [Fact]
    public void ChangeAmount_ValidValue_UpdatesValueAndSetsUpdatedAt()
    {
        var entity = CashFlowEntity.RegisterIncome(100m, DateTime.UtcNow.AddHours(-1));

        entity.ChangeAmount(250m);

        Assert.Equal(250m, entity.Value);
        Assert.NotNull(entity.UpdatedAt);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void ChangeAmount_InvalidValue_ThrowsDomainException(decimal value)
    {
        var entity = CashFlowEntity.RegisterIncome(100m, DateTime.UtcNow.AddHours(-1));

        Assert.Throws<DomainException>(() => entity.ChangeAmount(value));
    }

    // -----------------------------------------------------------------------
    // ChangeType
    // -----------------------------------------------------------------------

    [Fact]
    public void ChangeType_ValidType_UpdatesType()
    {
        var entity = CashFlowEntity.RegisterIncome(100m, DateTime.UtcNow.AddHours(-1));

        entity.ChangeType(EntryType.Expense);

        Assert.Equal(EntryType.Expense, entity.Type);
        Assert.NotNull(entity.UpdatedAt);
    }

    [Fact]
    public void ChangeType_InvalidValue_ThrowsDomainException()
    {
        var entity = CashFlowEntity.RegisterIncome(100m, DateTime.UtcNow.AddHours(-1));

        Assert.Throws<DomainException>(() => entity.ChangeType((EntryType)99));
    }

    // -----------------------------------------------------------------------
    // ChangeDate
    // -----------------------------------------------------------------------

    [Fact]
    public void ChangeDate_PastDate_UpdatesDate()
    {
        var entity = CashFlowEntity.RegisterIncome(100m, DateTime.UtcNow.AddHours(-1));
        var newDate = DateTime.UtcNow.AddDays(-7);

        entity.ChangeDate(newDate);

        Assert.NotNull(entity.UpdatedAt);
    }

    [Fact]
    public void ChangeDate_FutureDate_ThrowsDomainException()
    {
        var entity = CashFlowEntity.RegisterIncome(100m, DateTime.UtcNow.AddHours(-1));

        Assert.Throws<DomainException>(() => entity.ChangeDate(DateTime.UtcNow.AddDays(1)));
    }

    // -----------------------------------------------------------------------
    // Delete (soft delete)
    // -----------------------------------------------------------------------

    [Fact]
    public void Delete_SetsDeletedAt()
    {
        var entity = CashFlowEntity.RegisterIncome(100m, DateTime.UtcNow.AddHours(-1));

        Assert.Null(entity.DeletedAt);

        entity.Delete();

        Assert.NotNull(entity.DeletedAt);
    }
}
