namespace CashFlow.Application.CashFlow.Models.Settings;

public sealed class CashFlowQueryCacheSettings
{
    public int QueryTtlMinutes { get; set; } = 5;
}
