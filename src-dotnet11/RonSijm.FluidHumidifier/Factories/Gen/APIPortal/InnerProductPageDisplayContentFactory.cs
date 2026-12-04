// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.APIPortal;

public class InnerProductPageDisplayContentFactory(Action<Humidifier.APIPortal.ProductPageTypes.DisplayContent> factoryAction = null) : SubResourceFactory<Humidifier.APIPortal.ProductPageTypes.DisplayContent>
{

    protected override Humidifier.APIPortal.ProductPageTypes.DisplayContent Create()
    {
        var displayContentResult = CreateDisplayContent();
        factoryAction?.Invoke(displayContentResult);

        return displayContentResult;
    }

    private Humidifier.APIPortal.ProductPageTypes.DisplayContent CreateDisplayContent()
    {
        var displayContentResult = new Humidifier.APIPortal.ProductPageTypes.DisplayContent();

        return displayContentResult;
    }

} // End Of Class

public static class InnerProductPageDisplayContentFactoryExtensions
{
}
