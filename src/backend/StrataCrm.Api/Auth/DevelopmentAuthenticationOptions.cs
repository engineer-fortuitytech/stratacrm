using Microsoft.AspNetCore.Authentication;
using StrataCrm.Application.Authorization;

namespace StrataCrm.Api.Auth;

public sealed class DevelopmentAuthenticationOptions : AuthenticationSchemeOptions
{
    public string UserId { get; set; } = "local-developer";

    public string UserName { get; set; } = "Local Developer";

    public string[] Roles { get; set; } = [CrmRoles.Admin];
}
