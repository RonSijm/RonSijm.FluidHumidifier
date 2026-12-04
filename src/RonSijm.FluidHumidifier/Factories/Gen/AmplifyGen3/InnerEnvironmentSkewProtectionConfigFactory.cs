// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AmplifyGen3;

public class InnerEnvironmentSkewProtectionConfigFactory(Action<Humidifier.AmplifyGen3.EnvironmentTypes.SkewProtectionConfig> factoryAction = null) : SubResourceFactory<Humidifier.AmplifyGen3.EnvironmentTypes.SkewProtectionConfig>
{

    protected override Humidifier.AmplifyGen3.EnvironmentTypes.SkewProtectionConfig Create()
    {
        var skewProtectionConfigResult = CreateSkewProtectionConfig();
        factoryAction?.Invoke(skewProtectionConfigResult);

        return skewProtectionConfigResult;
    }

    private Humidifier.AmplifyGen3.EnvironmentTypes.SkewProtectionConfig CreateSkewProtectionConfig()
    {
        var skewProtectionConfigResult = new Humidifier.AmplifyGen3.EnvironmentTypes.SkewProtectionConfig();

        return skewProtectionConfigResult;
    }

} // End Of Class

public static class InnerEnvironmentSkewProtectionConfigFactoryExtensions
{
}
