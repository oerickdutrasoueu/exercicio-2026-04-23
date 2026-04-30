using Microsoft.EntityFrameworkCore;

namespace CashFlow.Infrastructure.Data;

public class CashFlowDbContext : DbContext
{
    public CashFlowDbContext(DbContextOptions<CashFlowDbContext> options)
        : base(options) { }

    public DbSet<Domain.Entities.CashFlow> CashFlows { get; set; }
    public DbSet<Domain.Entities.DailyConsolidation> DailyConsolidations { get; set; }
    public DbSet<Domain.Entities.OutboxMessage> OutboxMessages { get; set; }
    public DbSet<Domain.Entities.ProcessedIntegrationMessage> ProcessedIntegrationMessages { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CashFlowDbContext).Assembly);
    }
}
