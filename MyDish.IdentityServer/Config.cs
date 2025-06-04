using Duende.IdentityServer.Models;

namespace MyDish.IdentityServer;

public static class Config
{
    public static IEnumerable<IdentityResource> IdentityResources =>
        new IdentityResource[]
        {
            new IdentityResources.OpenId(),
            new IdentityResources.Profile()
        };

    public static IEnumerable<ApiScope> ApiScopes =>
        new ApiScope[]
            { 
                new ApiScope(
                    name: "voedselvoorraadbeheer.api",
                    displayName: "MyDish VoedselVoorraadbeheer Api"
                )
            };

    public static IEnumerable<Client> Clients =>
        new Client[]
            {
                new Client{
                    ClientId = "devtest-client",
                    AllowedGrantTypes = GrantTypes.ClientCredentials,
                    ClientSecrets = {new Secret("eenGrootGeheim123".Sha256())},
                    AllowedScopes = {"voedselvoorraadbeheer.api"}
                },
                new Client{
                    ClientId="react-frontend-client",
                    AllowedGrantTypes = GrantTypes.ClientCredentials,
                    ClientSecrets = {new Secret("eenGrootGeheim123".Sha256()) },
                    AllowedScopes = { "voedselvoorraadbeheer.api" },
                    // CORS
                    AllowedCorsOrigins = { "http://localhost:5173" },
                }
            };
}