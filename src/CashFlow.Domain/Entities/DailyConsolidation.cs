using CashFlow.Domain.Abstractions;
using CashFlow.Domain.Enums;

namespace CashFlow.Domain.Entities;

public sealed class DailyConsolidation : AuditableEntity
{
    public DateTime Date { get; private set; }
    public decimal TotalIncome { get; private set; }
    public decimal TotalExpense { get; private set; }
    public decimal Balance => TotalIncome - TotalExpense;

    private DailyConsolidation() { }

    private DailyConsolidation(DateTime date)
    {
        Date = NormalizeDate(date);
        CreatedBy = "system";
    }

    public static DailyConsolidation Create(DateTime date)
    {
        return new DailyConsolidation(date);
    }

    public void AddEntry(EntryType type, decimal value)
    {
        ApplyDelta(type, value);
    }

    public void RemoveEntry(EntryType type, decimal value)
    {
        ApplyDelta(type, -value);
    }

    public bool IsEmpty()
    {
        return TotalIncome == 0m && TotalExpense == 0m;
    }

    private void ApplyDelta(EntryType type, decimal delta)
    {
        var roundedDelta = decimal.Round(delta, 2, MidpointRounding.ToEven);

        if (type == EntryType.Income)
        {
            TotalIncome = decimal.Round(TotalIncome + roundedDelta, 2, MidpointRounding.ToEven);
        }
        else
        {
            TotalExpense = decimal.Round(TotalExpense + roundedDelta, 2, MidpointRounding.ToEven);
        }

        if (TotalIncome == -0m)
            TotalIncome = 0m;

        if (TotalExpense == -0m)
            TotalExpense = 0m;

        Update();
        UpdatedBy = "system";
    }

    private static DateTime NormalizeDate(DateTime date)
    {
        var utcDate = date.Kind switch
        {
            DateTimeKind.Utc => date,
            DateTimeKind.Local => date.ToUniversalTime(),
            _ => DateTime.SpecifyKind(date, DateTimeKind.Utc),
        };

        return DateTime.SpecifyKind(utcDate.Date, DateTimeKind.Utc);
    }
}
