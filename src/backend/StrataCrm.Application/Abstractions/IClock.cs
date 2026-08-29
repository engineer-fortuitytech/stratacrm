namespace StrataCrm.Application.Abstractions;

public interface IClock
{
    DateTimeOffset UtcNow { get; }
}
