using Microsoft.Extensions.Logging;
using StrataCrm.Application.Abstractions;
using StrataCrm.Domain.Outbox;

namespace StrataCrm.Infrastructure;

internal sealed partial class LoggingOutboxMessageDispatcher(
    ILogger<LoggingOutboxMessageDispatcher> logger) : IOutboxMessageDispatcher
{
    public Task DispatchAsync(OutboxMessage message, CancellationToken cancellationToken)
    {
        LogMessageReady(message.Id, message.Type);

        return Task.CompletedTask;
    }

    [LoggerMessage(
        EventId = 1001,
        Level = LogLevel.Information,
        Message = "Outbox message {OutboxMessageId} of type {OutboxMessageType} is ready for a registered integration handler.")]
    private partial void LogMessageReady(Guid outboxMessageId, string outboxMessageType);
}
