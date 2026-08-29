namespace StrataCrm.Contracts;

public sealed record SystemInfoResponse(
    string Name,
    string ApiVersion,
    string Environment,
    DateTimeOffset UtcNow);
