// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.APIPortal;

public class InnerPortalCustomColorsFactory(Action<Humidifier.APIPortal.PortalTypes.CustomColors> factoryAction = null) : SubResourceFactory<Humidifier.APIPortal.PortalTypes.CustomColors>
{

    protected override Humidifier.APIPortal.PortalTypes.CustomColors Create()
    {
        var customColorsResult = CreateCustomColors();
        factoryAction?.Invoke(customColorsResult);

        return customColorsResult;
    }

    private Humidifier.APIPortal.PortalTypes.CustomColors CreateCustomColors()
    {
        var customColorsResult = new Humidifier.APIPortal.PortalTypes.CustomColors();

        return customColorsResult;
    }

} // End Of Class

public static class InnerPortalCustomColorsFactoryExtensions
{
}
