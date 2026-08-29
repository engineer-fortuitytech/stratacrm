namespace StrataCrm.Application.Authorization;

public static class CrmRoles
{
    public const string Admin = "crm.admin";
    public const string Sales = "crm.sales";
    public const string Onboarding = "crm.onboarding";
    public const string ReadOnly = "crm.readonly";
    public const string Compliance = "crm.compliance";
    public const string IntegrationClient = "crm.integration";

    public static readonly string[] Readers =
    [
        Admin,
        Sales,
        Onboarding,
        ReadOnly,
        Compliance,
        IntegrationClient
    ];

    public static readonly string[] Writers =
    [
        Admin,
        Sales,
        Onboarding,
        IntegrationClient
    ];
}

public static class CrmPolicies
{
    public const string Read = "crm.read";
    public const string Write = "crm.write";
    public const string Admin = "crm.admin";
}
