// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ObservabilityAdmin;

public class InnerConnectorTelemetryManifestInfrastructureFactory(Action<Humidifier.ObservabilityAdmin.ConnectorTypes.TelemetryManifestInfrastructure> factoryAction = null) : SubResourceFactory<Humidifier.ObservabilityAdmin.ConnectorTypes.TelemetryManifestInfrastructure>
{

    internal InnerConnectorAzureInfrastructureFactory AzureFactory { get; set; }

    protected override Humidifier.ObservabilityAdmin.ConnectorTypes.TelemetryManifestInfrastructure Create()
    {
        var telemetryManifestInfrastructureResult = CreateTelemetryManifestInfrastructure();
        factoryAction?.Invoke(telemetryManifestInfrastructureResult);

        return telemetryManifestInfrastructureResult;
    }

    private Humidifier.ObservabilityAdmin.ConnectorTypes.TelemetryManifestInfrastructure CreateTelemetryManifestInfrastructure()
    {
        var telemetryManifestInfrastructureResult = new Humidifier.ObservabilityAdmin.ConnectorTypes.TelemetryManifestInfrastructure();

        return telemetryManifestInfrastructureResult;
    }
    public override void CreateChildren(Humidifier.ObservabilityAdmin.ConnectorTypes.TelemetryManifestInfrastructure result)
    {
        base.CreateChildren(result);

        result.Azure ??= AzureFactory?.Build();
    }

} // End Of Class

public static class InnerConnectorTelemetryManifestInfrastructureFactoryExtensions
{
    public static CombinedResult<InnerConnectorTelemetryManifestInfrastructureFactory, InnerConnectorAzureInfrastructureFactory> WithAzure(this InnerConnectorTelemetryManifestInfrastructureFactory parentFactory, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.AzureInfrastructure> subFactoryAction = null)
    {
        parentFactory.AzureFactory = new InnerConnectorAzureInfrastructureFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.AzureFactory);
    }

    public static CombinedResult<InnerConnectorTelemetryManifestInfrastructureFactory, T1, InnerConnectorAzureInfrastructureFactory> WithAzure<T1>(this CombinedResult<InnerConnectorTelemetryManifestInfrastructureFactory, T1> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.AzureInfrastructure> subFactoryAction = null) => new (combinedResult, combinedResult, WithAzure(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerConnectorTelemetryManifestInfrastructureFactory, InnerConnectorAzureInfrastructureFactory> WithAzure<T1>(this CombinedResult<T1, InnerConnectorTelemetryManifestInfrastructureFactory> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.AzureInfrastructure> subFactoryAction = null) => new (combinedResult, combinedResult, WithAzure(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerConnectorTelemetryManifestInfrastructureFactory, T1, T2, InnerConnectorAzureInfrastructureFactory> WithAzure<T1, T2>(this CombinedResult<InnerConnectorTelemetryManifestInfrastructureFactory, T1, T2> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.AzureInfrastructure> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAzure(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerConnectorTelemetryManifestInfrastructureFactory, T2, InnerConnectorAzureInfrastructureFactory> WithAzure<T1, T2>(this CombinedResult<T1, InnerConnectorTelemetryManifestInfrastructureFactory, T2> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.AzureInfrastructure> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAzure(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerConnectorTelemetryManifestInfrastructureFactory, InnerConnectorAzureInfrastructureFactory> WithAzure<T1, T2>(this CombinedResult<T1, T2, InnerConnectorTelemetryManifestInfrastructureFactory> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.AzureInfrastructure> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAzure(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerConnectorTelemetryManifestInfrastructureFactory, T1, T2, T3, InnerConnectorAzureInfrastructureFactory> WithAzure<T1, T2, T3>(this CombinedResult<InnerConnectorTelemetryManifestInfrastructureFactory, T1, T2, T3> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.AzureInfrastructure> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAzure(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerConnectorTelemetryManifestInfrastructureFactory, T2, T3, InnerConnectorAzureInfrastructureFactory> WithAzure<T1, T2, T3>(this CombinedResult<T1, InnerConnectorTelemetryManifestInfrastructureFactory, T2, T3> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.AzureInfrastructure> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAzure(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerConnectorTelemetryManifestInfrastructureFactory, T3, InnerConnectorAzureInfrastructureFactory> WithAzure<T1, T2, T3>(this CombinedResult<T1, T2, InnerConnectorTelemetryManifestInfrastructureFactory, T3> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.AzureInfrastructure> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAzure(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerConnectorTelemetryManifestInfrastructureFactory, InnerConnectorAzureInfrastructureFactory> WithAzure<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerConnectorTelemetryManifestInfrastructureFactory> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.AzureInfrastructure> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAzure(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerConnectorTelemetryManifestInfrastructureFactory, T1, T2, T3, T4, InnerConnectorAzureInfrastructureFactory> WithAzure<T1, T2, T3, T4>(this CombinedResult<InnerConnectorTelemetryManifestInfrastructureFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.AzureInfrastructure> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAzure(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerConnectorTelemetryManifestInfrastructureFactory, T2, T3, T4, InnerConnectorAzureInfrastructureFactory> WithAzure<T1, T2, T3, T4>(this CombinedResult<T1, InnerConnectorTelemetryManifestInfrastructureFactory, T2, T3, T4> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.AzureInfrastructure> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAzure(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerConnectorTelemetryManifestInfrastructureFactory, T3, T4, InnerConnectorAzureInfrastructureFactory> WithAzure<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerConnectorTelemetryManifestInfrastructureFactory, T3, T4> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.AzureInfrastructure> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAzure(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerConnectorTelemetryManifestInfrastructureFactory, T4, InnerConnectorAzureInfrastructureFactory> WithAzure<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerConnectorTelemetryManifestInfrastructureFactory, T4> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.AzureInfrastructure> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAzure(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerConnectorTelemetryManifestInfrastructureFactory, InnerConnectorAzureInfrastructureFactory> WithAzure<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerConnectorTelemetryManifestInfrastructureFactory> combinedResult, Action<Humidifier.ObservabilityAdmin.ConnectorTypes.AzureInfrastructure> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAzure(combinedResult.T5, subFactoryAction).T2);
}
