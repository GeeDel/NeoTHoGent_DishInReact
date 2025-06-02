using Duende.IdentityServer.Models;

namespace ResreveIt.IdentityServer;

public static class Config
{
    public static IEnumerable<IdentityResource> IdentityResources =>
        new IdentityResource[]
        { 
            new IdentityResources.OpenId()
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
                    ClientId = "mydish-client",
                    AllowedGrantTypes = GrantTypes.ClientCredentials,
                    ClientSecrets = {new Secret("eenGraatGeheim123".Sha256())},
                    AllowedScopes = {"voedselvoorraadbeheer.api"}
                }
            };
}