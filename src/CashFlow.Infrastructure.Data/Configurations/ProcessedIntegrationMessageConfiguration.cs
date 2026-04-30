using CashFlow.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CashFlow.Infrastructure.Data.Configurations;

public sealed class ProcessedIntegrationMessageConfiguration
    : IEntityTypeConfiguration<ProcessedIntegrationMessage>
{
    public void Configure(EntityTypeBuilder<ProcessedIntegrationMessage> builder)
    {
        builder.ToTable("ProcessedIntegrationMessages");

        builder.HasKey(x => x.MessageId);

        builder.Property(x => x.MessageId).IsRequired().HasMaxLength(128);
        builder.Property(x => x.MessageType).IsRequired().HasMaxLength(200);
        builder.Property(x => x.ProcessedAt).IsRequired();

        builder.HasIndex(x => x.ProcessedAt);
    }
}
