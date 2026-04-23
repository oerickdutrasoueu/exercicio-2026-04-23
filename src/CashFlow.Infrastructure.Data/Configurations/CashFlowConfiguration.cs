using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CashFlow.Infrastructure.Data.Configurations;

public sealed class CashFlowConfiguration : IEntityTypeConfiguration<Domain.Entities.CashFlow>
{
    public void Configure(EntityTypeBuilder<Domain.Entities.CashFlow> builder)
    {
        builder.ToTable("CashFlows");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id).ValueGeneratedNever();

        builder.Property(x => x.Value).HasPrecision(18, 2).IsRequired();

        builder.Property(x => x.Type).HasConversion<int>().IsRequired();

        builder.Property(x => x.Date).IsRequired();

        builder.Property(x => x.CreatedAt).IsRequired();

        builder.Property(x => x.CreatedBy).IsRequired();

        builder.Property(x => x.UpdatedAt);
        builder.Property(x => x.UpdatedBy);
        builder.Property(x => x.DeletedAt);
        builder.Property(x => x.DeletedBy);

        builder.HasQueryFilter(x => x.DeletedAt == null);

        builder.Ignore(x => x.BalanceImpact);
    }
}
