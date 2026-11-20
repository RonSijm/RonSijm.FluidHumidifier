// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Config;

public class InnerConnectorGcpConnectorConfigurationFactory(Action<Humidifier.Config.ConnectorTypes.GcpConnectorConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.Config.ConnectorTypes.GcpConnectorConfiguration>
{

    protected override Humidifier.Config.ConnectorTypes.GcpConnectorConfiguration Create()
    {
        var gcpConnectorConfigurationResult = CreateGcpConnectorConfiguration();
        factoryAction?.Invoke(gcpConnectorConfigurationResult);

        return gcpConnectorConfigurationResult;
    }

    private Humidifier.Config.ConnectorTypes.GcpConnectorConfiguration CreateGcpConnectorConfiguration()
    {
        var gcpConnectorConfigurationResult = new Humidifier.Config.ConnectorTypes.GcpConnectorConfiguration();

        return gcpConnectorConfigurationResult;
    }

} // End Of Class

public static class InnerConnectorGcpConnectorConfigurationFactoryExtensions
{
}
