using CashFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CashFlow.Infrastructure.Data.Configurations;

public sealed class DailyConsolidationConfiguration : IEntityTypeConfiguration<DailyConsolidation>
{
    public void Configure(EntityTypeBuilder<DailyConsolidation> builder)
    {
        builder.ToTable("DailyConsolidations");

        builder.HasKey(x => x.Date);

        builder.Property(x => x.Date).ValueGeneratedNever();
        builder.Property(x => x.TotalIncome).HasPrecision(18, 2).IsRequired();
        builder.Property(x => x.TotalExpense).HasPrecision(18, 2).IsRequired();

        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.CreatedBy).IsRequired();
        builder.Property(x => x.UpdatedAt);
        builder.Property(x => x.UpdatedBy);
        builder.Property(x => x.DeletedAt);
        builder.Property(x => x.DeletedBy);

        builder.Ignore(x => x.Balance);
    }
}
