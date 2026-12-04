// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.APIPortal;

public class DiscoveryEnablementFactory(string resourceName = null, Action<Humidifier.APIPortal.DiscoveryEnablement> factoryAction = null) : ResourceFactory<Humidifier.APIPortal.DiscoveryEnablement>(resourceName)
{

    protected override Humidifier.APIPortal.DiscoveryEnablement Create()
    {
        var discoveryEnablementResult = CreateDiscoveryEnablement();
        factoryAction?.Invoke(discoveryEnablementResult);

        return discoveryEnablementResult;
    }

    private Humidifier.APIPortal.DiscoveryEnablement CreateDiscoveryEnablement()
    {
        var discoveryEnablementResult = new Humidifier.APIPortal.DiscoveryEnablement
        {
            GivenName = InputResourceName,
        };

        return discoveryEnablementResult;
    }

} // End Of Class

public static class DiscoveryEnablementFactoryExtensions
{
}
