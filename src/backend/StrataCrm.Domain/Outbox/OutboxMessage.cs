using System.Text.Json;

namespace StrataCrm.Domain.Outbox;

public sealed class OutboxMessage
{
    private OutboxMessage()
    {
    }

    private OutboxMessage(
        Guid id,
        DateTimeOffset occurredOnUtc,
        string type,
        string payload,
        string? correlationId)
    {
        Id = id;
        OccurredOnUtc = occurredOnUtc;
        Type = type;
        Payload = payload;
        CorrelationId = correlationId;
    }

    public Guid Id { get; private set; }

    public DateTimeOffset OccurredOnUtc { get; private set; }

    public string Type { get; private set; } = string.Empty;

    public string Payload { get; private set; } = string.Empty;

    public string? CorrelationId { get; private set; }

    public DateTimeOffset? ProcessedOnUtc { get; private set; }

    public string? Error { get; private set; }

    public static OutboxMessage Create<T>(
        T message,
        DateTimeOffset occurredOnUtc,
        string? correlationId = null,
        JsonSerializerOptions? serializerOptions = null)
        where T : notnull
    {
        var type = typeof(T).AssemblyQualifiedName ?? typeof(T).FullName ?? typeof(T).Name;
        var payload = JsonSerializer.Serialize(message, serializerOptions);

        return new OutboxMessage(Guid.NewGuid(), occurredOnUtc, type, payload, correlationId);
    }

    public void MarkProcessed(DateTimeOffset processedOnUtc)
    {
        ProcessedOnUtc = processedOnUtc;
        Error = null;
    }

    public void MarkFailed(string error)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(error);
        Error = error.Length <= 4000 ? error : error[..4000];
    }
}
