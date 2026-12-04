// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.APIPortal;

public class InnerPortalACMManagedFactory(Action<Humidifier.APIPortal.PortalTypes.ACMManaged> factoryAction = null) : SubResourceFactory<Humidifier.APIPortal.PortalTypes.ACMManaged>
{

    protected override Humidifier.APIPortal.PortalTypes.ACMManaged Create()
    {
        var aCMManagedResult = CreateACMManaged();
        factoryAction?.Invoke(aCMManagedResult);

        return aCMManagedResult;
    }

    private Humidifier.APIPortal.PortalTypes.ACMManaged CreateACMManaged()
    {
        var aCMManagedResult = new Humidifier.APIPortal.PortalTypes.ACMManaged();

        return aCMManagedResult;
    }

} // End Of Class

public static class InnerPortalACMManagedFactoryExtensions
{
}
