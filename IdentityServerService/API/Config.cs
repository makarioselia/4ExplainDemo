using Duende.IdentityServer.Models;

public static class Config
{
    public static IEnumerable<ApiScope> ApiScopes =>
    new List<ApiScope>
    {
        new ApiScope("product.read", "Read access to Product API"),
        new ApiScope("product.write", "Write access to Product API"),
        new ApiScope("order.read", "Read access to Order API"),
        new ApiScope("order.write", "Write access to Order API")
    };

    public static IEnumerable<ApiResource> ApiResources =>
    new List<ApiResource>
    {
        new ApiResource("productapi", "Product Service")
        {
            Scopes = { "product.read", "product.write" }
        },
        new ApiResource("orderapi", "Order Service")
        {
            Scopes = { "order.read", "order.write" }
        }
    };

    public static IEnumerable<Client> Clients =>
    new List<Client>
    {
        new Client
        {
            ClientId = "gateway_client",
            ClientName = "API Gateway",
            AllowedGrantTypes = GrantTypes.ClientCredentials,
            ClientSecrets = { new Secret("secret".Sha256()) },
            AllowedScopes = { "product.read", "order.read", "order.write" }
        },

        new Client
        {
            ClientId = "user_client",
            AllowedGrantTypes = GrantTypes.ResourceOwnerPassword,
            ClientSecrets = { new Secret("secret".Sha256()) },
            AllowedScopes = { "product.read", "product.write", "order.read", "order.write" }
        }
    };
}
