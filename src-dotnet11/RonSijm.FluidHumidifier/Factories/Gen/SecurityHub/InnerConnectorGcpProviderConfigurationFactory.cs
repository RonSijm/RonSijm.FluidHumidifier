// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.SecurityHub;

public class InnerConnectorGcpProviderConfigurationFactory(Action<Humidifier.SecurityHub.ConnectorTypes.GcpProviderConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.SecurityHub.ConnectorTypes.GcpProviderConfiguration>
{

    internal InnerConnectorGcpScopeConfigurationFactory ScopeConfigurationFactory { get; set; }

    protected override Humidifier.SecurityHub.ConnectorTypes.GcpProviderConfiguration Create()
    {
        var gcpProviderConfigurationResult = CreateGcpProviderConfiguration();
        factoryAction?.Invoke(gcpProviderConfigurationResult);

        return gcpProviderConfigurationResult;
    }

    private Humidifier.SecurityHub.ConnectorTypes.GcpProviderConfiguration CreateGcpProviderConfiguration()
    {
        var gcpProviderConfigurationResult = new Humidifier.SecurityHub.ConnectorTypes.GcpProviderConfiguration();

        return gcpProviderConfigurationResult;
    }
    public override void CreateChildren(Humidifier.SecurityHub.ConnectorTypes.GcpProviderConfiguration result)
    {
        base.CreateChildren(result);

        result.ScopeConfiguration ??= ScopeConfigurationFactory?.Build();
    }

} // End Of Class

public static class InnerConnectorGcpProviderConfigurationFactoryExtensions
{
    public static CombinedResult<InnerConnectorGcpProviderConfigurationFactory, InnerConnectorGcpScopeConfigurationFactory> WithScopeConfiguration(this InnerConnectorGcpProviderConfigurationFactory parentFactory, Action<Humidifier.SecurityHub.ConnectorTypes.GcpScopeConfiguration> subFactoryAction = null)
    {
        parentFactory.ScopeConfigurationFactory = new InnerConnectorGcpScopeConfigurationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.ScopeConfigurationFactory);
    }

    public static CombinedResult<InnerConnectorGcpProviderConfigurationFactory, T1, InnerConnectorGcpScopeConfigurationFactory> WithScopeConfiguration<T1>(this CombinedResult<InnerConnectorGcpProviderConfigurationFactory, T1> combinedResult, Action<Humidifier.SecurityHub.ConnectorTypes.GcpScopeConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithScopeConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerConnectorGcpProviderConfigurationFactory, InnerConnectorGcpScopeConfigurationFactory> WithScopeConfiguration<T1>(this CombinedResult<T1, InnerConnectorGcpProviderConfigurationFactory> combinedResult, Action<Humidifier.SecurityHub.ConnectorTypes.GcpScopeConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithScopeConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerConnectorGcpProviderConfigurationFactory, T1, T2, InnerConnectorGcpScopeConfigurationFactory> WithScopeConfiguration<T1, T2>(this CombinedResult<InnerConnectorGcpProviderConfigurationFactory, T1, T2> combinedResult, Action<Humidifier.SecurityHub.ConnectorTypes.GcpScopeConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithScopeConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerConnectorGcpProviderConfigurationFactory, T2, InnerConnectorGcpScopeConfigurationFactory> WithScopeConfiguration<T1, T2>(this CombinedResult<T1, InnerConnectorGcpProviderConfigurationFactory, T2> combinedResult, Action<Humidifier.SecurityHub.ConnectorTypes.GcpScopeConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithScopeConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerConnectorGcpProviderConfigurationFactory, InnerConnectorGcpScopeConfigurationFactory> WithScopeConfiguration<T1, T2>(this CombinedResult<T1, T2, InnerConnectorGcpProviderConfigurationFactory> combinedResult, Action<Humidifier.SecurityHub.ConnectorTypes.GcpScopeConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithScopeConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerConnectorGcpProviderConfigurationFactory, T1, T2, T3, InnerConnectorGcpScopeConfigurationFactory> WithScopeConfiguration<T1, T2, T3>(this CombinedResult<InnerConnectorGcpProviderConfigurationFactory, T1, T2, T3> combinedResult, Action<Humidifier.SecurityHub.ConnectorTypes.GcpScopeConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithScopeConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerConnectorGcpProviderConfigurationFactory, T2, T3, InnerConnectorGcpScopeConfigurationFactory> WithScopeConfiguration<T1, T2, T3>(this CombinedResult<T1, InnerConnectorGcpProviderConfigurationFactory, T2, T3> combinedResult, Action<Humidifier.SecurityHub.ConnectorTypes.GcpScopeConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithScopeConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerConnectorGcpProviderConfigurationFactory, T3, InnerConnectorGcpScopeConfigurationFactory> WithScopeConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, InnerConnectorGcpProviderConfigurationFactory, T3> combinedResult, Action<Humidifier.SecurityHub.ConnectorTypes.GcpScopeConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithScopeConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerConnectorGcpProviderConfigurationFactory, InnerConnectorGcpScopeConfigurationFactory> WithScopeConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerConnectorGcpProviderConfigurationFactory> combinedResult, Action<Humidifier.SecurityHub.ConnectorTypes.GcpScopeConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithScopeConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerConnectorGcpProviderConfigurationFactory, T1, T2, T3, T4, InnerConnectorGcpScopeConfigurationFactory> WithScopeConfiguration<T1, T2, T3, T4>(this CombinedResult<InnerConnectorGcpProviderConfigurationFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.SecurityHub.ConnectorTypes.GcpScopeConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithScopeConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerConnectorGcpProviderConfigurationFactory, T2, T3, T4, InnerConnectorGcpScopeConfigurationFactory> WithScopeConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, InnerConnectorGcpProviderConfigurationFactory, T2, T3, T4> combinedResult, Action<Humidifier.SecurityHub.ConnectorTypes.GcpScopeConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithScopeConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerConnectorGcpProviderConfigurationFactory, T3, T4, InnerConnectorGcpScopeConfigurationFactory> WithScopeConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerConnectorGcpProviderConfigurationFactory, T3, T4> combinedResult, Action<Humidifier.SecurityHub.ConnectorTypes.GcpScopeConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithScopeConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerConnectorGcpProviderConfigurationFactory, T4, InnerConnectorGcpScopeConfigurationFactory> WithScopeConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerConnectorGcpProviderConfigurationFactory, T4> combinedResult, Action<Humidifier.SecurityHub.ConnectorTypes.GcpScopeConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithScopeConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerConnectorGcpProviderConfigurationFactory, InnerConnectorGcpScopeConfigurationFactory> WithScopeConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerConnectorGcpProviderConfigurationFactory> combinedResult, Action<Humidifier.SecurityHub.ConnectorTypes.GcpScopeConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithScopeConfiguration(combinedResult.T5, subFactoryAction).T2);
}
