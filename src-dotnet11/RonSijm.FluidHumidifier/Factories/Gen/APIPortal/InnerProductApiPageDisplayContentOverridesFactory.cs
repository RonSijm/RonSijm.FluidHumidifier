// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.APIPortal;

public class InnerProductApiPageDisplayContentOverridesFactory(Action<Humidifier.APIPortal.ProductApiPageTypes.DisplayContentOverrides> factoryAction = null) : SubResourceFactory<Humidifier.APIPortal.ProductApiPageTypes.DisplayContentOverrides>
{

    protected override Humidifier.APIPortal.ProductApiPageTypes.DisplayContentOverrides Create()
    {
        var displayContentOverridesResult = CreateDisplayContentOverrides();
        factoryAction?.Invoke(displayContentOverridesResult);

        return displayContentOverridesResult;
    }

    private Humidifier.APIPortal.ProductApiPageTypes.DisplayContentOverrides CreateDisplayContentOverrides()
    {
        var displayContentOverridesResult = new Humidifier.APIPortal.ProductApiPageTypes.DisplayContentOverrides();

        return displayContentOverridesResult;
    }

} // End Of Class

public static class InnerProductApiPageDisplayContentOverridesFactoryExtensions
{
}
