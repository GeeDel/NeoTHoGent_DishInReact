using Duende.IdentityServer.Models;

namespace MyDish.IdentityServer;

public static class Config
{

    public static IEnumerable<Client> GetClients() =>
        new[]
        {
            new Client
            {
                ClientId = "react-client",
                AllowedGrantTypes = GrantTypes.Code,
                RequirePkce = true,
                RequireClientSecret = false,
                RedirectUris = { "http://localhost:5173/callback" },
                PostLogoutRedirectUris = { "http://localhost:5173" },
                AllowedCorsOrigins = { "http://localhost:5173" },
                AllowedScopes = { "openid", "profile", "voedselvoorraadbeheer.api", "offline_access" },
                AllowOfflineAccess = true
            }
        };

    public static IEnumerable<IdentityResource> GetIdentityResources() =>
        new IdentityResource[]
        {
            new IdentityResources.OpenId(),
            new IdentityResources.Profile(),
        };

    public static IEnumerable<ApiScope> GetApiScopes() =>
        new[]
        {
            new ApiScope("voedselvoorraadbeheer.api")
        };
}