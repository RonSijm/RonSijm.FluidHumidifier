// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.SecurityHub;

public class InnerConnectorV2GcpScopeConfigurationFactory(Action<Humidifier.SecurityHub.ConnectorV2Types.GcpScopeConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.SecurityHub.ConnectorV2Types.GcpScopeConfiguration>
{

    protected override Humidifier.SecurityHub.ConnectorV2Types.GcpScopeConfiguration Create()
    {
        var gcpScopeConfigurationResult = CreateGcpScopeConfiguration();
        factoryAction?.Invoke(gcpScopeConfigurationResult);

        return gcpScopeConfigurationResult;
    }

    private Humidifier.SecurityHub.ConnectorV2Types.GcpScopeConfiguration CreateGcpScopeConfiguration()
    {
        var gcpScopeConfigurationResult = new Humidifier.SecurityHub.ConnectorV2Types.GcpScopeConfiguration();

        return gcpScopeConfigurationResult;
    }

} // End Of Class

public static class InnerConnectorV2GcpScopeConfigurationFactoryExtensions
{
}
