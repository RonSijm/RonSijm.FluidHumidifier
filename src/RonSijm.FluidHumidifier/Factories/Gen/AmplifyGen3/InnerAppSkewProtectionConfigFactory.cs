// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AmplifyGen3;

public class InnerAppSkewProtectionConfigFactory(Action<Humidifier.AmplifyGen3.AppTypes.SkewProtectionConfig> factoryAction = null) : SubResourceFactory<Humidifier.AmplifyGen3.AppTypes.SkewProtectionConfig>
{

    protected override Humidifier.AmplifyGen3.AppTypes.SkewProtectionConfig Create()
    {
        var skewProtectionConfigResult = CreateSkewProtectionConfig();
        factoryAction?.Invoke(skewProtectionConfigResult);

        return skewProtectionConfigResult;
    }

    private Humidifier.AmplifyGen3.AppTypes.SkewProtectionConfig CreateSkewProtectionConfig()
    {
        var skewProtectionConfigResult = new Humidifier.AmplifyGen3.AppTypes.SkewProtectionConfig();

        return skewProtectionConfigResult;
    }

} // End Of Class

public static class InnerAppSkewProtectionConfigFactoryExtensions
{
}
