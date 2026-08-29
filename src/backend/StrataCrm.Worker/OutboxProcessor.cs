using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using StrataCrm.Application.Abstractions;
using StrataCrm.Infrastructure.Persistence;

namespace StrataCrm.Worker;

public sealed partial class OutboxProcessor(
    IServiceScopeFactory scopeFactory,
    IOptions<OutboxProcessorOptions> options,
    ILogger<OutboxProcessor> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessBatchAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception exception)
            {
                LogCycleFailed(exception);
            }

            await Task.Delay(options.Value.PollingInterval, stoppingToken);
        }
    }

    private async Task ProcessBatchAsync(CancellationToken cancellationToken)
    {
        using var scope = scopeFactory.CreateScope();
        var contextFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<StrataCrmDbContext>>();
        var dispatcher = scope.ServiceProvider.GetRequiredService<IOutboxMessageDispatcher>();
        var clock = scope.ServiceProvider.GetRequiredService<IClock>();

        await using var dbContext = await contextFactory.CreateDbContextAsync(cancellationToken);
        var messages = await dbContext.OutboxMessages
            .Where(message => message.ProcessedOnUtc == null)
            .OrderBy(message => message.OccurredOnUtc)
            .Take(options.Value.BatchSize)
            .ToListAsync(cancellationToken);

        foreach (var message in messages)
        {
            try
            {
                await dispatcher.DispatchAsync(message, cancellationToken);
                message.MarkProcessed(clock.UtcNow);
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                message.MarkFailed(exception.Message);
                LogDispatchFailed(exception, message.Id);
            }

            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }

    [LoggerMessage(EventId = 2001, Level = LogLevel.Error, Message = "Outbox processing cycle failed.")]
    private partial void LogCycleFailed(Exception exception);

    [LoggerMessage(
        EventId = 2002,
        Level = LogLevel.Error,
        Message = "Failed to dispatch outbox message {OutboxMessageId}.")]
    private partial void LogDispatchFailed(Exception exception, Guid outboxMessageId);
}
