// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.APIPortal;

public class DiscoveryConfigurationFactory(string resourceName = null, Action<Humidifier.APIPortal.DiscoveryConfiguration> factoryAction = null) : ResourceFactory<Humidifier.APIPortal.DiscoveryConfiguration>(resourceName)
{

    protected override Humidifier.APIPortal.DiscoveryConfiguration Create()
    {
        var discoveryConfigurationResult = CreateDiscoveryConfiguration();
        factoryAction?.Invoke(discoveryConfigurationResult);

        return discoveryConfigurationResult;
    }

    private Humidifier.APIPortal.DiscoveryConfiguration CreateDiscoveryConfiguration()
    {
        var discoveryConfigurationResult = new Humidifier.APIPortal.DiscoveryConfiguration
        {
            GivenName = InputResourceName,
        };

        return discoveryConfigurationResult;
    }

} // End Of Class

public static class DiscoveryConfigurationFactoryExtensions
{
}
