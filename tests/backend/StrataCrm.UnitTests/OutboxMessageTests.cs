using StrataCrm.Domain.Outbox;

namespace StrataCrm.UnitTests;

public sealed class OutboxMessageTests
{
    [Fact]
    public void CreateSerializesMessageAndCapturesCorrelationId()
    {
        var occurredOn = new DateTimeOffset(2026, 8, 29, 12, 0, 0, TimeSpan.Zero);

        var message = OutboxMessage.Create(new { CustomerId = 42 }, occurredOn, "corr-42");

        Assert.NotEqual(Guid.Empty, message.Id);
        Assert.Equal(occurredOn, message.OccurredOnUtc);
        Assert.Equal("corr-42", message.CorrelationId);
        Assert.Contains("42", message.Payload, StringComparison.Ordinal);
        Assert.Null(message.ProcessedOnUtc);
    }

    [Fact]
    public void MarkProcessedClearsPreviousError()
    {
        var message = OutboxMessage.Create(new { Value = "test" }, DateTimeOffset.UtcNow);
        message.MarkFailed("temporary failure");
        var processedOn = DateTimeOffset.UtcNow;

        message.MarkProcessed(processedOn);

        Assert.Equal(processedOn, message.ProcessedOnUtc);
        Assert.Null(message.Error);
    }
}
