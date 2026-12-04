// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AmplifyGen3;

public class InnerAppBuildConfigFactory(Action<Humidifier.AmplifyGen3.AppTypes.BuildConfig> factoryAction = null) : SubResourceFactory<Humidifier.AmplifyGen3.AppTypes.BuildConfig>
{

    protected override Humidifier.AmplifyGen3.AppTypes.BuildConfig Create()
    {
        var buildConfigResult = CreateBuildConfig();
        factoryAction?.Invoke(buildConfigResult);

        return buildConfigResult;
    }

    private Humidifier.AmplifyGen3.AppTypes.BuildConfig CreateBuildConfig()
    {
        var buildConfigResult = new Humidifier.AmplifyGen3.AppTypes.BuildConfig();

        return buildConfigResult;
    }

} // End Of Class

public static class InnerAppBuildConfigFactoryExtensions
{
}
