using StrataCrm.Infrastructure;
using StrataCrm.Infrastructure.Telemetry;
using StrataCrm.Worker;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddStrataCrmInfrastructure(builder.Configuration);
builder.Services.AddStrataCrmTelemetry(builder.Configuration, "stratacrm-worker");
builder.Services.Configure<OutboxProcessorOptions>(builder.Configuration.GetSection("Outbox"));
builder.Services.AddHostedService<OutboxProcessor>();

var host = builder.Build();
host.Run();
