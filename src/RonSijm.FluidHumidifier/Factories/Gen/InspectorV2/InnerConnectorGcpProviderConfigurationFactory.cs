// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.InspectorV2;

public class InnerConnectorGcpProviderConfigurationFactory(Action<Humidifier.InspectorV2.ConnectorTypes.GcpProviderConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.InspectorV2.ConnectorTypes.GcpProviderConfiguration>
{

    internal InnerConnectorGcpScopeConfigurationMapFactory ScopeConfigurationFactory { get; set; }

    protected override Humidifier.InspectorV2.ConnectorTypes.GcpProviderConfiguration Create()
    {
        var gcpProviderConfigurationResult = CreateGcpProviderConfiguration();
        factoryAction?.Invoke(gcpProviderConfigurationResult);

        return gcpProviderConfigurationResult;
    }

    private Humidifier.InspectorV2.ConnectorTypes.GcpProviderConfiguration CreateGcpProviderConfiguration()
    {
        var gcpProviderConfigurationResult = new Humidifier.InspectorV2.ConnectorTypes.GcpProviderConfiguration();

        return gcpProviderConfigurationResult;
    }
    public override void CreateChildren(Humidifier.InspectorV2.ConnectorTypes.GcpProviderConfiguration result)
    {
        base.CreateChildren(result);

        result.ScopeConfiguration ??= ScopeConfigurationFactory?.Build();
    }

} // End Of Class

public static class InnerConnectorGcpProviderConfigurationFactoryExtensions
{
    public static CombinedResult<InnerConnectorGcpProviderConfigurationFactory, InnerConnectorGcpScopeConfigurationMapFactory> WithScopeConfiguration(this InnerConnectorGcpProviderConfigurationFactory parentFactory, Action<Humidifier.InspectorV2.ConnectorTypes.GcpScopeConfigurationMap> subFactoryAction = null)
    {
        parentFactory.ScopeConfigurationFactory = new InnerConnectorGcpScopeConfigurationMapFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.ScopeConfigurationFactory);
    }

    public static CombinedResult<InnerConnectorGcpProviderConfigurationFactory, T1, InnerConnectorGcpScopeConfigurationMapFactory> WithScopeConfiguration<T1>(this CombinedResult<InnerConnectorGcpProviderConfigurationFactory, T1> combinedResult, Action<Humidifier.InspectorV2.ConnectorTypes.GcpScopeConfigurationMap> subFactoryAction = null) => new (combinedResult, combinedResult, WithScopeConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerConnectorGcpProviderConfigurationFactory, InnerConnectorGcpScopeConfigurationMapFactory> WithScopeConfiguration<T1>(this CombinedResult<T1, InnerConnectorGcpProviderConfigurationFactory> combinedResult, Action<Humidifier.InspectorV2.ConnectorTypes.GcpScopeConfigurationMap> subFactoryAction = null) => new (combinedResult, combinedResult, WithScopeConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerConnectorGcpProviderConfigurationFactory, T1, T2, InnerConnectorGcpScopeConfigurationMapFactory> WithScopeConfiguration<T1, T2>(this CombinedResult<InnerConnectorGcpProviderConfigurationFactory, T1, T2> combinedResult, Action<Humidifier.InspectorV2.ConnectorTypes.GcpScopeConfigurationMap> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithScopeConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerConnectorGcpProviderConfigurationFactory, T2, InnerConnectorGcpScopeConfigurationMapFactory> WithScopeConfiguration<T1, T2>(this CombinedResult<T1, InnerConnectorGcpProviderConfigurationFactory, T2> combinedResult, Action<Humidifier.InspectorV2.ConnectorTypes.GcpScopeConfigurationMap> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithScopeConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerConnectorGcpProviderConfigurationFactory, InnerConnectorGcpScopeConfigurationMapFactory> WithScopeConfiguration<T1, T2>(this CombinedResult<T1, T2, InnerConnectorGcpProviderConfigurationFactory> combinedResult, Action<Humidifier.InspectorV2.ConnectorTypes.GcpScopeConfigurationMap> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithScopeConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerConnectorGcpProviderConfigurationFactory, T1, T2, T3, InnerConnectorGcpScopeConfigurationMapFactory> WithScopeConfiguration<T1, T2, T3>(this CombinedResult<InnerConnectorGcpProviderConfigurationFactory, T1, T2, T3> combinedResult, Action<Humidifier.InspectorV2.ConnectorTypes.GcpScopeConfigurationMap> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithScopeConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerConnectorGcpProviderConfigurationFactory, T2, T3, InnerConnectorGcpScopeConfigurationMapFactory> WithScopeConfiguration<T1, T2, T3>(this CombinedResult<T1, InnerConnectorGcpProviderConfigurationFactory, T2, T3> combinedResult, Action<Humidifier.InspectorV2.ConnectorTypes.GcpScopeConfigurationMap> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithScopeConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerConnectorGcpProviderConfigurationFactory, T3, InnerConnectorGcpScopeConfigurationMapFactory> WithScopeConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, InnerConnectorGcpProviderConfigurationFactory, T3> combinedResult, Action<Humidifier.InspectorV2.ConnectorTypes.GcpScopeConfigurationMap> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithScopeConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerConnectorGcpProviderConfigurationFactory, InnerConnectorGcpScopeConfigurationMapFactory> WithScopeConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerConnectorGcpProviderConfigurationFactory> combinedResult, Action<Humidifier.InspectorV2.ConnectorTypes.GcpScopeConfigurationMap> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithScopeConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerConnectorGcpProviderConfigurationFactory, T1, T2, T3, T4, InnerConnectorGcpScopeConfigurationMapFactory> WithScopeConfiguration<T1, T2, T3, T4>(this CombinedResult<InnerConnectorGcpProviderConfigurationFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.InspectorV2.ConnectorTypes.GcpScopeConfigurationMap> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithScopeConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerConnectorGcpProviderConfigurationFactory, T2, T3, T4, InnerConnectorGcpScopeConfigurationMapFactory> WithScopeConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, InnerConnectorGcpProviderConfigurationFactory, T2, T3, T4> combinedResult, Action<Humidifier.InspectorV2.ConnectorTypes.GcpScopeConfigurationMap> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithScopeConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerConnectorGcpProviderConfigurationFactory, T3, T4, InnerConnectorGcpScopeConfigurationMapFactory> WithScopeConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerConnectorGcpProviderConfigurationFactory, T3, T4> combinedResult, Action<Humidifier.InspectorV2.ConnectorTypes.GcpScopeConfigurationMap> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithScopeConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerConnectorGcpProviderConfigurationFactory, T4, InnerConnectorGcpScopeConfigurationMapFactory> WithScopeConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerConnectorGcpProviderConfigurationFactory, T4> combinedResult, Action<Humidifier.InspectorV2.ConnectorTypes.GcpScopeConfigurationMap> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithScopeConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerConnectorGcpProviderConfigurationFactory, InnerConnectorGcpScopeConfigurationMapFactory> WithScopeConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerConnectorGcpProviderConfigurationFactory> combinedResult, Action<Humidifier.InspectorV2.ConnectorTypes.GcpScopeConfigurationMap> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithScopeConfiguration(combinedResult.T5, subFactoryAction).T2);
}
