namespace Tawseelah.Api.IntegrationTests;

[CollectionDefinition("PostgreSQL API", DisableParallelization = true)]
public sealed class ApiTestCollection : ICollectionFixture<ApiTestFixture>
{
    public const string Name = "PostgreSQL API";
}
