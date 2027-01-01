// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ConnectCampaignsV2;

public class InstanceIntegrationFactory(string resourceName = null, Action<Humidifier.ConnectCampaignsV2.InstanceIntegration> factoryAction = null) : ResourceFactory<Humidifier.ConnectCampaignsV2.InstanceIntegration>(resourceName)
{

    protected override Humidifier.ConnectCampaignsV2.InstanceIntegration Create()
    {
        var instanceIntegrationResult = CreateInstanceIntegration();
        factoryAction?.Invoke(instanceIntegrationResult);

        return instanceIntegrationResult;
    }

    private Humidifier.ConnectCampaignsV2.InstanceIntegration CreateInstanceIntegration()
    {
        var instanceIntegrationResult = new Humidifier.ConnectCampaignsV2.InstanceIntegration
        {
            GivenName = InputResourceName,
        };

        return instanceIntegrationResult;
    }

} // End Of Class

public static class InstanceIntegrationFactoryExtensions
{
}
