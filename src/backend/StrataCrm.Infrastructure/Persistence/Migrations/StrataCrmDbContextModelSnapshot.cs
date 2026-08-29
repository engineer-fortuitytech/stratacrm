using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;

#nullable disable

namespace StrataCrm.Infrastructure.Persistence.Migrations;

[DbContext(typeof(StrataCrmDbContext))]
internal sealed partial class StrataCrmDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
#pragma warning disable 612, 618
        modelBuilder.HasAnnotation("ProductVersion", "10.0.0");
        modelBuilder.HasAnnotation("Relational:MaxIdentifierLength", 63);

        modelBuilder.Entity("StrataCrm.Domain.Outbox.OutboxMessage", entity =>
        {
            entity.Property<Guid>("Id").HasColumnType("uuid").HasColumnName("id");
            entity.Property<string>("CorrelationId").HasMaxLength(128).HasColumnType("character varying(128)").HasColumnName("correlation_id");
            entity.Property<string>("Error").HasMaxLength(4000).HasColumnType("character varying(4000)").HasColumnName("error");
            entity.Property<DateTimeOffset>("OccurredOnUtc").HasColumnType("timestamp with time zone").HasColumnName("occurred_on_utc");
            entity.Property<string>("Payload").IsRequired().HasColumnType("jsonb").HasColumnName("payload");
            entity.Property<DateTimeOffset?>("ProcessedOnUtc").HasColumnType("timestamp with time zone").HasColumnName("processed_on_utc");
            entity.Property<string>("Type").IsRequired().HasMaxLength(1024).HasColumnType("character varying(1024)").HasColumnName("type");
            entity.HasKey("Id");
            entity.HasIndex("ProcessedOnUtc", "OccurredOnUtc").HasDatabaseName("ix_outbox_messages_pending");
            entity.ToTable("outbox_messages");
        });
#pragma warning restore 612, 618
    }
}
