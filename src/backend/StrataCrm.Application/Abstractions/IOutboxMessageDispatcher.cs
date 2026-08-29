using StrataCrm.Domain.Outbox;

namespace StrataCrm.Application.Abstractions;

public interface IOutboxMessageDispatcher
{
    Task DispatchAsync(OutboxMessage message, CancellationToken cancellationToken);
}
