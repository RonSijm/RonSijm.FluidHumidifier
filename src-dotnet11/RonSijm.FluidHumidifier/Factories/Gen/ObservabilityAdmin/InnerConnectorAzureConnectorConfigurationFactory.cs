// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ObservabilityAdmin;

public class InnerConnectorAzureConnectorConfigurationFactory(Action<Humidifier.ObservabilityAdmin.ConnectorTypes.AzureConnectorConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.ObservabilityAdmin.ConnectorTypes.AzureConnectorConfiguration>
{

    protected override Humidifier.ObservabilityAdmin.ConnectorTypes.AzureConnectorConfiguration Create()
    {
        var azureConnectorConfigurationResult = CreateAzureConnectorConfiguration();
        factoryAction?.Invoke(azureConnectorConfigurationResult);

        return azureConnectorConfigurationResult;
    }

    private Humidifier.ObservabilityAdmin.ConnectorTypes.AzureConnectorConfiguration CreateAzureConnectorConfiguration()
    {
        var azureConnectorConfigurationResult = new Humidifier.ObservabilityAdmin.ConnectorTypes.AzureConnectorConfiguration();

        return azureConnectorConfigurationResult;
    }

} // End Of Class

public static class InnerConnectorAzureConnectorConfigurationFactoryExtensions
{
}
