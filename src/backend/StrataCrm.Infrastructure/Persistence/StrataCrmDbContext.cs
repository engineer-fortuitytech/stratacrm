using Microsoft.EntityFrameworkCore;
using StrataCrm.Domain.Outbox;

namespace StrataCrm.Infrastructure.Persistence;

public sealed class StrataCrmDbContext(DbContextOptions<StrataCrmDbContext> options) : DbContext(options)
{
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(StrataCrmDbContext).Assembly);
    }
}
