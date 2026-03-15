using ArchUnitNET.Domain;
using ArchUnitNET.Fluent;
using ArchUnitNET.Loader;
using ArchUnitNET.xUnit;

using DeviceManagementChallenge.Api;
using DeviceManagementChallenge.Application.Devices.Commands.CreateDevice;
using DeviceManagementChallenge.Domain.Devices;
using DeviceManagementChallenge.Infrastructure.Persistence;

using static ArchUnitNET.Fluent.ArchRuleDefinition;

namespace DeviceManagementChallenge.Tests.Architecture;

public sealed class ArchitectureTests
{
    private static readonly string ApiAssemblyName = typeof(Program).Assembly.GetName().Name!;
    private static readonly string ApplicationAssemblyName = typeof(CreateDeviceCommand).Assembly.GetName().Name!;
    private static readonly string DomainAssemblyName = typeof(Device).Assembly.GetName().Name!;
    private static readonly string InfrastructureAssemblyName = typeof(DeviceDbContext).Assembly.GetName().Name!;

    private static readonly ArchUnitNET.Domain.Architecture Architecture = new ArchLoader()
        .LoadAssemblies(
            typeof(Program).Assembly,
            typeof(CreateDeviceCommand).Assembly,
            typeof(Device).Assembly,
            typeof(DeviceDbContext).Assembly)
        .Build();

    private readonly IObjectProvider<IType> _domainLayer = Types().That().ResideInAssembly(DomainAssemblyName).As("Domain layer");
    private readonly IObjectProvider<IType> _applicationLayer = Types().That().ResideInAssembly(ApplicationAssemblyName).As("Application layer");
    private readonly IObjectProvider<IType> _apiLayer = Types().That().ResideInAssembly(ApiAssemblyName).As("API layer");
    private readonly IObjectProvider<IType> _apiContractsLayer = Types().That().ResideInNamespace("DeviceManagementChallenge.Api.Contracts").As("API contracts layer");
    private readonly IObjectProvider<IType> _infrastructureLayer = Types().That().ResideInAssembly(InfrastructureAssemblyName).As("Infrastructure layer");
    private readonly IObjectProvider<IType> _persistenceLayer = Types().That().ResideInNamespace("DeviceManagementChallenge.Infrastructure.Persistence").As("Persistence layer");

    [Fact]
    public void Domain_ShouldNotDependOnOuterLayers()
    {
        IArchRule rule = Types().That().Are(_domainLayer)
            .Should().NotDependOnAny(_applicationLayer)
            .AndShould().NotDependOnAny(_apiLayer)
            .AndShould().NotDependOnAny(_infrastructureLayer)
            .WithoutRequiringPositiveResults();

        rule.Check(Architecture);
    }

    [Fact]
    public void Domain_ShouldNotContainRepositoryAbstractions()
    {
        IArchRule rule = Types().That().Are(_domainLayer)
            .Should().NotHaveNameContaining("Repository")
            .WithoutRequiringPositiveResults();

        rule.Check(Architecture);
    }

    [Fact]
    public void Application_ShouldNotDependOnApiOrInfrastructure()
    {
        IArchRule rule = Types().That().Are(_applicationLayer)
            .Should().NotDependOnAny(_apiLayer)
            .AndShould().NotDependOnAny(_infrastructureLayer)
            .WithoutRequiringPositiveResults();

        rule.Check(Architecture);
    }

    [Fact]
    public void Api_ShouldNotDependOnPersistenceImplementationTypes()
    {
        IArchRule rule = Types().That().Are(_apiLayer)
            .Should().NotDependOnAny(_persistenceLayer)
            .WithoutRequiringPositiveResults();

        rule.Check(Architecture);
    }

    [Fact]
    public void Api_Contracts_ShouldNotDependOnApplicationDomainOrInfrastructure()
    {
        IArchRule rule = Types().That().Are(_apiContractsLayer)
            .Should().NotDependOnAny(_applicationLayer)
            .AndShould().NotDependOnAny(_domainLayer)
            .AndShould().NotDependOnAny(_infrastructureLayer)
            .WithoutRequiringPositiveResults();

        rule.Check(Architecture);
    }

    [Fact]
    public void CommandHandlers_ShouldLiveInCommandsNamespace()
    {
        IArchRule rule = Classes()
            .That().HaveNameEndingWith("CommandHandler")
            .Should().HaveFullNameContaining(".Commands.");

        rule.Check(Architecture);
    }

    [Fact]
    public void QueryHandlers_ShouldLiveInQueriesNamespace()
    {
        IArchRule rule = Classes()
            .That().HaveNameEndingWith("QueryHandler")
            .Should().HaveFullNameContaining(".Queries.");

        rule.Check(Architecture);
    }
}
