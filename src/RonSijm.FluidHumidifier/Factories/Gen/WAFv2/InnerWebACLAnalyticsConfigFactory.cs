// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.WAFv2;

public class InnerWebACLAnalyticsConfigFactory(Action<Humidifier.WAFv2.WebACLTypes.AnalyticsConfig> factoryAction = null) : SubResourceFactory<Humidifier.WAFv2.WebACLTypes.AnalyticsConfig>
{

    protected override Humidifier.WAFv2.WebACLTypes.AnalyticsConfig Create()
    {
        var analyticsConfigResult = CreateAnalyticsConfig();
        factoryAction?.Invoke(analyticsConfigResult);

        return analyticsConfigResult;
    }

    private Humidifier.WAFv2.WebACLTypes.AnalyticsConfig CreateAnalyticsConfig()
    {
        var analyticsConfigResult = new Humidifier.WAFv2.WebACLTypes.AnalyticsConfig();

        return analyticsConfigResult;
    }

} // End Of Class

public static class InnerWebACLAnalyticsConfigFactoryExtensions
{
}
