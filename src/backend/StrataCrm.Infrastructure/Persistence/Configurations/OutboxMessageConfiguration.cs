using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StrataCrm.Domain.Outbox;

namespace StrataCrm.Infrastructure.Persistence.Configurations;

internal sealed class OutboxMessageConfiguration : IEntityTypeConfiguration<OutboxMessage>
{
    public void Configure(EntityTypeBuilder<OutboxMessage> builder)
    {
        builder.ToTable("outbox_messages");
        builder.HasKey(message => message.Id);
        builder.Property(message => message.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(message => message.OccurredOnUtc).HasColumnName("occurred_on_utc").IsRequired();
        builder.Property(message => message.Type).HasColumnName("type").HasMaxLength(1024).IsRequired();
        builder.Property(message => message.Payload).HasColumnName("payload").HasColumnType("jsonb").IsRequired();
        builder.Property(message => message.CorrelationId).HasColumnName("correlation_id").HasMaxLength(128);
        builder.Property(message => message.ProcessedOnUtc).HasColumnName("processed_on_utc");
        builder.Property(message => message.Error).HasColumnName("error").HasMaxLength(4000);
        builder.HasIndex(message => new { message.ProcessedOnUtc, message.OccurredOnUtc })
            .HasDatabaseName("ix_outbox_messages_pending");
    }
}
