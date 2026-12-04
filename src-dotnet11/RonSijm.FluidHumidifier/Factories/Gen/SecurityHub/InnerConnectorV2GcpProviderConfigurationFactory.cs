// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.SecurityHub;

public class InnerConnectorV2GcpProviderConfigurationFactory(Action<Humidifier.SecurityHub.ConnectorV2Types.GcpProviderConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.SecurityHub.ConnectorV2Types.GcpProviderConfiguration>
{

    internal InnerConnectorV2GcpScopeConfigurationFactory ScopeConfigurationFactory { get; set; }

    protected override Humidifier.SecurityHub.ConnectorV2Types.GcpProviderConfiguration Create()
    {
        var gcpProviderConfigurationResult = CreateGcpProviderConfiguration();
        factoryAction?.Invoke(gcpProviderConfigurationResult);

        return gcpProviderConfigurationResult;
    }

    private Humidifier.SecurityHub.ConnectorV2Types.GcpProviderConfiguration CreateGcpProviderConfiguration()
    {
        var gcpProviderConfigurationResult = new Humidifier.SecurityHub.ConnectorV2Types.GcpProviderConfiguration();

        return gcpProviderConfigurationResult;
    }
    public override void CreateChildren(Humidifier.SecurityHub.ConnectorV2Types.GcpProviderConfiguration result)
    {
        base.CreateChildren(result);

        result.ScopeConfiguration ??= ScopeConfigurationFactory?.Build();
    }

} // End Of Class

public static class InnerConnectorV2GcpProviderConfigurationFactoryExtensions
{
    public static CombinedResult<InnerConnectorV2GcpProviderConfigurationFactory, InnerConnectorV2GcpScopeConfigurationFactory> WithScopeConfiguration(this InnerConnectorV2GcpProviderConfigurationFactory parentFactory, Action<Humidifier.SecurityHub.ConnectorV2Types.GcpScopeConfiguration> subFactoryAction = null)
    {
        parentFactory.ScopeConfigurationFactory = new InnerConnectorV2GcpScopeConfigurationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.ScopeConfigurationFactory);
    }

    public static CombinedResult<InnerConnectorV2GcpProviderConfigurationFactory, T1, InnerConnectorV2GcpScopeConfigurationFactory> WithScopeConfiguration<T1>(this CombinedResult<InnerConnectorV2GcpProviderConfigurationFactory, T1> combinedResult, Action<Humidifier.SecurityHub.ConnectorV2Types.GcpScopeConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithScopeConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerConnectorV2GcpProviderConfigurationFactory, InnerConnectorV2GcpScopeConfigurationFactory> WithScopeConfiguration<T1>(this CombinedResult<T1, InnerConnectorV2GcpProviderConfigurationFactory> combinedResult, Action<Humidifier.SecurityHub.ConnectorV2Types.GcpScopeConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithScopeConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerConnectorV2GcpProviderConfigurationFactory, T1, T2, InnerConnectorV2GcpScopeConfigurationFactory> WithScopeConfiguration<T1, T2>(this CombinedResult<InnerConnectorV2GcpProviderConfigurationFactory, T1, T2> combinedResult, Action<Humidifier.SecurityHub.ConnectorV2Types.GcpScopeConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithScopeConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerConnectorV2GcpProviderConfigurationFactory, T2, InnerConnectorV2GcpScopeConfigurationFactory> WithScopeConfiguration<T1, T2>(this CombinedResult<T1, InnerConnectorV2GcpProviderConfigurationFactory, T2> combinedResult, Action<Humidifier.SecurityHub.ConnectorV2Types.GcpScopeConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithScopeConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerConnectorV2GcpProviderConfigurationFactory, InnerConnectorV2GcpScopeConfigurationFactory> WithScopeConfiguration<T1, T2>(this CombinedResult<T1, T2, InnerConnectorV2GcpProviderConfigurationFactory> combinedResult, Action<Humidifier.SecurityHub.ConnectorV2Types.GcpScopeConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithScopeConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerConnectorV2GcpProviderConfigurationFactory, T1, T2, T3, InnerConnectorV2GcpScopeConfigurationFactory> WithScopeConfiguration<T1, T2, T3>(this CombinedResult<InnerConnectorV2GcpProviderConfigurationFactory, T1, T2, T3> combinedResult, Action<Humidifier.SecurityHub.ConnectorV2Types.GcpScopeConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithScopeConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerConnectorV2GcpProviderConfigurationFactory, T2, T3, InnerConnectorV2GcpScopeConfigurationFactory> WithScopeConfiguration<T1, T2, T3>(this CombinedResult<T1, InnerConnectorV2GcpProviderConfigurationFactory, T2, T3> combinedResult, Action<Humidifier.SecurityHub.ConnectorV2Types.GcpScopeConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithScopeConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerConnectorV2GcpProviderConfigurationFactory, T3, InnerConnectorV2GcpScopeConfigurationFactory> WithScopeConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, InnerConnectorV2GcpProviderConfigurationFactory, T3> combinedResult, Action<Humidifier.SecurityHub.ConnectorV2Types.GcpScopeConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithScopeConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerConnectorV2GcpProviderConfigurationFactory, InnerConnectorV2GcpScopeConfigurationFactory> WithScopeConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerConnectorV2GcpProviderConfigurationFactory> combinedResult, Action<Humidifier.SecurityHub.ConnectorV2Types.GcpScopeConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithScopeConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerConnectorV2GcpProviderConfigurationFactory, T1, T2, T3, T4, InnerConnectorV2GcpScopeConfigurationFactory> WithScopeConfiguration<T1, T2, T3, T4>(this CombinedResult<InnerConnectorV2GcpProviderConfigurationFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.SecurityHub.ConnectorV2Types.GcpScopeConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithScopeConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerConnectorV2GcpProviderConfigurationFactory, T2, T3, T4, InnerConnectorV2GcpScopeConfigurationFactory> WithScopeConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, InnerConnectorV2GcpProviderConfigurationFactory, T2, T3, T4> combinedResult, Action<Humidifier.SecurityHub.ConnectorV2Types.GcpScopeConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithScopeConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerConnectorV2GcpProviderConfigurationFactory, T3, T4, InnerConnectorV2GcpScopeConfigurationFactory> WithScopeConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerConnectorV2GcpProviderConfigurationFactory, T3, T4> combinedResult, Action<Humidifier.SecurityHub.ConnectorV2Types.GcpScopeConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithScopeConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerConnectorV2GcpProviderConfigurationFactory, T4, InnerConnectorV2GcpScopeConfigurationFactory> WithScopeConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerConnectorV2GcpProviderConfigurationFactory, T4> combinedResult, Action<Humidifier.SecurityHub.ConnectorV2Types.GcpScopeConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithScopeConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerConnectorV2GcpProviderConfigurationFactory, InnerConnectorV2GcpScopeConfigurationFactory> WithScopeConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerConnectorV2GcpProviderConfigurationFactory> combinedResult, Action<Humidifier.SecurityHub.ConnectorV2Types.GcpScopeConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithScopeConfiguration(combinedResult.T5, subFactoryAction).T2);
}
