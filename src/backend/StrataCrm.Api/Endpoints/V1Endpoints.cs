using Microsoft.AspNetCore.Http.HttpResults;
using StrataCrm.Application.Abstractions;
using StrataCrm.Application.Authorization;
using StrataCrm.Contracts;

namespace StrataCrm.Api.Endpoints;

public static class V1Endpoints
{
    public static IEndpointRouteBuilder MapV1Endpoints(this IEndpointRouteBuilder endpoints)
    {
        var api = endpoints.MapGroup("/api/v1")
            .WithTags("v1")
            .RequireAuthorization();

        api.MapGet("/system/info", GetSystemInfo)
            .WithName("GetSystemInfoV1")
            .WithSummary("Returns API runtime metadata.")
            .RequireAuthorization(CrmPolicies.Read);

        return endpoints;
    }

    private static Ok<SystemInfoResponse> GetSystemInfo(IClock clock, IHostEnvironment environment) =>
        TypedResults.Ok(new SystemInfoResponse("Strata CRM API", "v1", environment.EnvironmentName, clock.UtcNow));
}
