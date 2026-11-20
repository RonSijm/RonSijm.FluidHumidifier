// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.SecurityHub;

public class InnerConnectorGcpScopeConfigurationFactory(Action<Humidifier.SecurityHub.ConnectorTypes.GcpScopeConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.SecurityHub.ConnectorTypes.GcpScopeConfiguration>
{

    protected override Humidifier.SecurityHub.ConnectorTypes.GcpScopeConfiguration Create()
    {
        var gcpScopeConfigurationResult = CreateGcpScopeConfiguration();
        factoryAction?.Invoke(gcpScopeConfigurationResult);

        return gcpScopeConfigurationResult;
    }

    private Humidifier.SecurityHub.ConnectorTypes.GcpScopeConfiguration CreateGcpScopeConfiguration()
    {
        var gcpScopeConfigurationResult = new Humidifier.SecurityHub.ConnectorTypes.GcpScopeConfiguration();

        return gcpScopeConfigurationResult;
    }

} // End Of Class

public static class InnerConnectorGcpScopeConfigurationFactoryExtensions
{
}
