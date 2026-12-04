// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AmplifyGen3;

public class InnerEnvironmentWafCloudWatchLogsConfigFactory(Action<Humidifier.AmplifyGen3.EnvironmentTypes.WafCloudWatchLogsConfig> factoryAction = null) : SubResourceFactory<Humidifier.AmplifyGen3.EnvironmentTypes.WafCloudWatchLogsConfig>
{

    protected override Humidifier.AmplifyGen3.EnvironmentTypes.WafCloudWatchLogsConfig Create()
    {
        var wafCloudWatchLogsConfigResult = CreateWafCloudWatchLogsConfig();
        factoryAction?.Invoke(wafCloudWatchLogsConfigResult);

        return wafCloudWatchLogsConfigResult;
    }

    private Humidifier.AmplifyGen3.EnvironmentTypes.WafCloudWatchLogsConfig CreateWafCloudWatchLogsConfig()
    {
        var wafCloudWatchLogsConfigResult = new Humidifier.AmplifyGen3.EnvironmentTypes.WafCloudWatchLogsConfig();

        return wafCloudWatchLogsConfigResult;
    }

} // End Of Class

public static class InnerEnvironmentWafCloudWatchLogsConfigFactoryExtensions
{
}
