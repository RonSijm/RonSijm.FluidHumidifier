// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.APIPortal;

public class PortalPublicationFactory(string resourceName = null, Action<Humidifier.APIPortal.PortalPublication> factoryAction = null) : ResourceFactory<Humidifier.APIPortal.PortalPublication>(resourceName)
{

    protected override Humidifier.APIPortal.PortalPublication Create()
    {
        var portalPublicationResult = CreatePortalPublication();
        factoryAction?.Invoke(portalPublicationResult);

        return portalPublicationResult;
    }

    private Humidifier.APIPortal.PortalPublication CreatePortalPublication()
    {
        var portalPublicationResult = new Humidifier.APIPortal.PortalPublication
        {
            GivenName = InputResourceName,
        };

        return portalPublicationResult;
    }

} // End Of Class

public static class PortalPublicationFactoryExtensions
{
}
