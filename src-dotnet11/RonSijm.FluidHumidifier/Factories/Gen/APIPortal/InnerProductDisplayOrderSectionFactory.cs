// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.APIPortal;

public class InnerProductDisplayOrderSectionFactory(Action<Humidifier.APIPortal.ProductDisplayOrderTypes.Section> factoryAction = null) : SubResourceFactory<Humidifier.APIPortal.ProductDisplayOrderTypes.Section>
{

    protected override Humidifier.APIPortal.ProductDisplayOrderTypes.Section Create()
    {
        var sectionResult = CreateSection();
        factoryAction?.Invoke(sectionResult);

        return sectionResult;
    }

    private Humidifier.APIPortal.ProductDisplayOrderTypes.Section CreateSection()
    {
        var sectionResult = new Humidifier.APIPortal.ProductDisplayOrderTypes.Section();

        return sectionResult;
    }

} // End Of Class

public static class InnerProductDisplayOrderSectionFactoryExtensions
{
}
