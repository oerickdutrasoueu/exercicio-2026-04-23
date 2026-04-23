using CashFlow.Domain.Abstractions;
using CashFlow.Domain.Enums;
using CashFlow.Domain.Exceptions;

namespace CashFlow.Domain.Entities;

public sealed class CashFlow : Entity
{
    public decimal Value { get; private set; }
    public EntryType Type { get; private set; }
    public DateTime Date { get; private set; }
    public decimal BalanceImpact => Type == EntryType.Income ? Value : -Value;

    private CashFlow() { }

    private CashFlow(decimal value, EntryType type, DateTime date)
    {
        SetAmount(value);
        SetType(type);
        SetDate(date);
    }

    public static CashFlow RegisterIncome(decimal value, DateTime date)
    {
        return new CashFlow(value, EntryType.Income, date);
    }

    public static CashFlow RegisterExpense(decimal value, DateTime date)
    {
        return new CashFlow(value, EntryType.Expense, date);
    }

    public void ChangeAmount(decimal value)
    {
        SetAmount(value);
        Update();
    }

    public void ChangeType(EntryType type)
    {
        SetType(type);
        Update();
    }

    public void ChangeDate(DateTime date)
    {
        SetDate(date);
        Update();
    }

    private void SetAmount(decimal value)
    {
        if (value <= 0)
            throw new DomainException("Entry value must be greater than zero.");

        Value = decimal.Round(value, 2, MidpointRounding.ToEven);
    }

    private void SetType(EntryType type)
    {
        if (!Enum.IsDefined(type))
            throw new DomainException("Entry type is invalid.");

        Type = type;
    }

    private void SetDate(DateTime date)
    {
        if (date == default)
            throw new DomainException("Entry date is required.");

        var dateUtc = date.Kind switch
        {
            DateTimeKind.Utc => date,
            DateTimeKind.Local => date.ToUniversalTime(),
            _ => DateTime.SpecifyKind(date, DateTimeKind.Utc),
        };

        if (dateUtc > DateTime.UtcNow)
            throw new DomainException("Entry date cannot be in the future.");

        Date = dateUtc;
    }
}
