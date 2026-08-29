using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using StrataCrm.Application.Authorization;

namespace StrataCrm.Api.Auth;

public static class AuthExtensions
{
    private const string DevelopmentMode = "Development";
    private const string DevelopmentScheme = "Development";

    public static IServiceCollection AddStrataCrmAuthentication(
        this IServiceCollection services,
        IConfiguration configuration,
        IHostEnvironment environment)
    {
        var mode = configuration["Authentication:Mode"] ?? "EntraId";

        if (string.Equals(mode, DevelopmentMode, StringComparison.OrdinalIgnoreCase))
        {
            if (!environment.IsDevelopment())
            {
                throw new InvalidOperationException(
                    "Development authentication is permitted only in the Development environment.");
            }

            services.Configure<DevelopmentAuthenticationOptions>(
                configuration.GetSection("Authentication:Development"));
            services.AddAuthentication(DevelopmentScheme)
                .AddScheme<DevelopmentAuthenticationOptions, DevelopmentAuthenticationHandler>(
                    DevelopmentScheme,
                    _ => { });

            return services;
        }

        var authority = configuration["Authentication:Authority"];
        var audience = configuration["Authentication:Audience"];

        if (string.IsNullOrWhiteSpace(authority) || string.IsNullOrWhiteSpace(audience))
        {
            throw new InvalidOperationException(
                "Authentication:Authority and Authentication:Audience are required outside development mode.");
        }

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.Authority = authority;
                options.Audience = audience;
                options.RequireHttpsMetadata = true;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    NameClaimType = "name",
                    RoleClaimType = "roles",
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true
                };
            });

        return services;
    }

    public static IServiceCollection AddStrataCrmAuthorization(this IServiceCollection services)
    {
        services.AddAuthorizationBuilder()
            .AddPolicy(CrmPolicies.Read, policy => policy.RequireRole(CrmRoles.Readers))
            .AddPolicy(CrmPolicies.Write, policy => policy.RequireRole(CrmRoles.Writers))
            .AddPolicy(CrmPolicies.Admin, policy => policy.RequireRole(CrmRoles.Admin))
            .SetFallbackPolicy(new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build());

        return services;
    }
}
