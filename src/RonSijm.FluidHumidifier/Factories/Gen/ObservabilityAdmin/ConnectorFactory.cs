// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ObservabilityAdmin;

public class ConnectorFactory(string resourceName = null, Action<Humidifier.ObservabilityAdmin.Connector> factoryAction = null) : ResourceFactory<Humidifier.ObservabilityAdmin.Connector>(resourceName)
{

    internal InnerConnectorTelemetryManifestFactory TelemetryManifestFactory { get; set; }

    internal InnerConnectorConnectorConfigurationFactory ConnectorConfigurationFactory { get; set; }

    protected override Humidifier.ObservabilityAdmin.Connector Create()
    {
        var connectorResult = CreateConnector();
        factoryAction?.Invoke(connectorResult);

        return connectorResult;
    }

    private Humidifier.ObservabilityAdmin.Connector CreateConnector()
    {
        var connectorResult = new Humidifier.ObservabilityAdmin.Connector
        {
            GivenName = InputResourceName,
        };

        return connectorResult;
    }
    public override void CreateChildren(Humidifier.ObservabilityAdmin.Connector result)
    {
        base.CreateChildren(result);

        result.TelemetryManifest ??= TelemetryManifestFactory?.Build();
        result.ConnectorConfiguration ??= ConnectorConfigurationFactory?.Build();
    }

} // End Of Class

public static class ConnectorFactoryExtensions
{
    public static CombinedResult<ConnectorFactory, InnerConnectorTelemetryManifestFactory> WithTelemetryManifest(this ConnectorFactory parentFactory, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.TelemetryManifest> subFactoryAction = null)
    {
        parentFactory.TelemetryManifestFactory = new InnerConnectorTelemetryManifestFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.TelemetryManifestFactory);
    }

    public static CombinedResult<ConnectorFactory, InnerConnectorConnectorConfigurationFactory> WithConnectorConfiguration(this ConnectorFactory parentFactory, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.ConnectorConfiguration> subFactoryAction = null)
    {
        parentFactory.ConnectorConfigurationFactory = new InnerConnectorConnectorConfigurationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.ConnectorConfigurationFactory);
    }

    public static CombinedResult<ConnectorFactory, T1, InnerConnectorTelemetryManifestFactory> WithTelemetryManifest<T1>(this CombinedResult<ConnectorFactory, T1> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.TelemetryManifest> subFactoryAction = null) => new (combinedResult, combinedResult, WithTelemetryManifest(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ConnectorFactory, InnerConnectorTelemetryManifestFactory> WithTelemetryManifest<T1>(this CombinedResult<T1, ConnectorFactory> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.TelemetryManifest> subFactoryAction = null) => new (combinedResult, combinedResult, WithTelemetryManifest(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<ConnectorFactory, T1, T2, InnerConnectorTelemetryManifestFactory> WithTelemetryManifest<T1, T2>(this CombinedResult<ConnectorFactory, T1, T2> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.TelemetryManifest> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTelemetryManifest(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ConnectorFactory, T2, InnerConnectorTelemetryManifestFactory> WithTelemetryManifest<T1, T2>(this CombinedResult<T1, ConnectorFactory, T2> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.TelemetryManifest> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTelemetryManifest(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ConnectorFactory, InnerConnectorTelemetryManifestFactory> WithTelemetryManifest<T1, T2>(this CombinedResult<T1, T2, ConnectorFactory> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.TelemetryManifest> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTelemetryManifest(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<ConnectorFactory, T1, T2, T3, InnerConnectorTelemetryManifestFactory> WithTelemetryManifest<T1, T2, T3>(this CombinedResult<ConnectorFactory, T1, T2, T3> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.TelemetryManifest> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTelemetryManifest(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ConnectorFactory, T2, T3, InnerConnectorTelemetryManifestFactory> WithTelemetryManifest<T1, T2, T3>(this CombinedResult<T1, ConnectorFactory, T2, T3> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.TelemetryManifest> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTelemetryManifest(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ConnectorFactory, T3, InnerConnectorTelemetryManifestFactory> WithTelemetryManifest<T1, T2, T3>(this CombinedResult<T1, T2, ConnectorFactory, T3> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.TelemetryManifest> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTelemetryManifest(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, ConnectorFactory, InnerConnectorTelemetryManifestFactory> WithTelemetryManifest<T1, T2, T3>(this CombinedResult<T1, T2, T3, ConnectorFactory> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.TelemetryManifest> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTelemetryManifest(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<ConnectorFactory, T1, T2, T3, T4, InnerConnectorTelemetryManifestFactory> WithTelemetryManifest<T1, T2, T3, T4>(this CombinedResult<ConnectorFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.TelemetryManifest> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTelemetryManifest(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ConnectorFactory, T2, T3, T4, InnerConnectorTelemetryManifestFactory> WithTelemetryManifest<T1, T2, T3, T4>(this CombinedResult<T1, ConnectorFactory, T2, T3, T4> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.TelemetryManifest> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTelemetryManifest(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ConnectorFactory, T3, T4, InnerConnectorTelemetryManifestFactory> WithTelemetryManifest<T1, T2, T3, T4>(this CombinedResult<T1, T2, ConnectorFactory, T3, T4> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.TelemetryManifest> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTelemetryManifest(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, ConnectorFactory, T4, InnerConnectorTelemetryManifestFactory> WithTelemetryManifest<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, ConnectorFactory, T4> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.TelemetryManifest> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTelemetryManifest(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, ConnectorFactory, InnerConnectorTelemetryManifestFactory> WithTelemetryManifest<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, ConnectorFactory> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.TelemetryManifest> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTelemetryManifest(combinedResult.T5, subFactoryAction).T2);
    public static CombinedResult<ConnectorFactory, T1, InnerConnectorConnectorConfigurationFactory> WithConnectorConfiguration<T1>(this CombinedResult<ConnectorFactory, T1> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.ConnectorConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithConnectorConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ConnectorFactory, InnerConnectorConnectorConfigurationFactory> WithConnectorConfiguration<T1>(this CombinedResult<T1, ConnectorFactory> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.ConnectorConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithConnectorConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<ConnectorFactory, T1, T2, InnerConnectorConnectorConfigurationFactory> WithConnectorConfiguration<T1, T2>(this CombinedResult<ConnectorFactory, T1, T2> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.ConnectorConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithConnectorConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ConnectorFactory, T2, InnerConnectorConnectorConfigurationFactory> WithConnectorConfiguration<T1, T2>(this CombinedResult<T1, ConnectorFactory, T2> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.ConnectorConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithConnectorConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ConnectorFactory, InnerConnectorConnectorConfigurationFactory> WithConnectorConfiguration<T1, T2>(this CombinedResult<T1, T2, ConnectorFactory> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.ConnectorConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithConnectorConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<ConnectorFactory, T1, T2, T3, InnerConnectorConnectorConfigurationFactory> WithConnectorConfiguration<T1, T2, T3>(this CombinedResult<ConnectorFactory, T1, T2, T3> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.ConnectorConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithConnectorConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ConnectorFactory, T2, T3, InnerConnectorConnectorConfigurationFactory> WithConnectorConfiguration<T1, T2, T3>(this CombinedResult<T1, ConnectorFactory, T2, T3> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.ConnectorConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithConnectorConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ConnectorFactory, T3, InnerConnectorConnectorConfigurationFactory> WithConnectorConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, ConnectorFactory, T3> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.ConnectorConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithConnectorConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, ConnectorFactory, InnerConnectorConnectorConfigurationFactory> WithConnectorConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, T3, ConnectorFactory> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.ConnectorConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithConnectorConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<ConnectorFactory, T1, T2, T3, T4, InnerConnectorConnectorConfigurationFactory> WithConnectorConfiguration<T1, T2, T3, T4>(this CombinedResult<ConnectorFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.ConnectorConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithConnectorConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ConnectorFactory, T2, T3, T4, InnerConnectorConnectorConfigurationFactory> WithConnectorConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, ConnectorFactory, T2, T3, T4> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.ConnectorConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithConnectorConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ConnectorFactory, T3, T4, InnerConnectorConnectorConfigurationFactory> WithConnectorConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, ConnectorFactory, T3, T4> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.ConnectorConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithConnectorConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, ConnectorFactory, T4, InnerConnectorConnectorConfigurationFactory> WithConnectorConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, ConnectorFactory, T4> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.ConnectorConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithConnectorConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, ConnectorFactory, InnerConnectorConnectorConfigurationFactory> WithConnectorConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, ConnectorFactory> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.ConnectorConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithConnectorConfiguration(combinedResult.T5, subFactoryAction).T2);
}
