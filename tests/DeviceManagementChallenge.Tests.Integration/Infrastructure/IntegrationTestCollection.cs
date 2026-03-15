namespace DeviceManagementChallenge.Tests.Integration.Infrastructure;

[CollectionDefinition(Name, DisableParallelization = true)]
public sealed class IntegrationTestCollection : ICollectionFixture<DeviceApiFactory>
{
    public const string Name = "IntegrationTests";
}
