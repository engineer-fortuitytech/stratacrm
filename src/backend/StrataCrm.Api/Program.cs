using StrataCrm.Api.Auth;
using StrataCrm.Api.Endpoints;
using StrataCrm.Api.Health;
using StrataCrm.Api.Middleware;
using StrataCrm.Infrastructure;
using StrataCrm.Infrastructure.Persistence;
using StrataCrm.Infrastructure.Telemetry;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = context =>
    {
        context.ProblemDetails.Extensions["traceId"] = context.HttpContext.TraceIdentifier;
        context.ProblemDetails.Extensions["correlationId"] =
            context.HttpContext.Items[CorrelationIdMiddleware.ItemKey]?.ToString();
    };
});
builder.Services.AddStrataCrmAuthentication(builder.Configuration, builder.Environment);
builder.Services.AddStrataCrmAuthorization();
builder.Services.AddStrataCrmInfrastructure(builder.Configuration);
builder.Services.AddStrataCrmTelemetry(builder.Configuration, "stratacrm-api");
builder.Services.AddHealthChecks()
    .AddCheck("self", () => Microsoft.Extensions.Diagnostics.HealthChecks.HealthCheckResult.Healthy(), ["live"])
    .AddCheck<DatabaseHealthCheck>("postgresql", tags: ["ready"]);

var app = builder.Build();

app.UseMiddleware<CorrelationIdMiddleware>();
app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseAuthentication();
app.UseAuthorization();

app.MapOpenApi("/openapi/{documentName}.json").AllowAnonymous();
app.MapStrataCrmHealthEndpoints();
app.MapV1Endpoints();

app.Run();

public partial class Program;
