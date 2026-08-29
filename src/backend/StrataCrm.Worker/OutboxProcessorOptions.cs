namespace StrataCrm.Worker;

public sealed class OutboxProcessorOptions
{
    public int BatchSize { get; set; } = 50;

    public TimeSpan PollingInterval { get; set; } = TimeSpan.FromSeconds(5);
}
