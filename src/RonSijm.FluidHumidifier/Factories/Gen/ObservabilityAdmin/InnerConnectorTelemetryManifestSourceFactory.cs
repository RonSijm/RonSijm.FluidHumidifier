// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ObservabilityAdmin;

public class InnerConnectorTelemetryManifestSourceFactory(Action<Humidifier.ObservabilityAdmin.ConnectorTypes.TelemetryManifestSource> factoryAction = null) : SubResourceFactory<Humidifier.ObservabilityAdmin.ConnectorTypes.TelemetryManifestSource>
{

    protected override Humidifier.ObservabilityAdmin.ConnectorTypes.TelemetryManifestSource Create()
    {
        var telemetryManifestSourceResult = CreateTelemetryManifestSource();
        factoryAction?.Invoke(telemetryManifestSourceResult);

        return telemetryManifestSourceResult;
    }

    private Humidifier.ObservabilityAdmin.ConnectorTypes.TelemetryManifestSource CreateTelemetryManifestSource()
    {
        var telemetryManifestSourceResult = new Humidifier.ObservabilityAdmin.ConnectorTypes.TelemetryManifestSource();

        return telemetryManifestSourceResult;
    }

} // End Of Class

public static class InnerConnectorTelemetryManifestSourceFactoryExtensions
{
}
