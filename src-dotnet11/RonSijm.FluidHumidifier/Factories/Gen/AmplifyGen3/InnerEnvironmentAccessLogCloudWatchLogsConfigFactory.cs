// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AmplifyGen3;

public class InnerEnvironmentAccessLogCloudWatchLogsConfigFactory(Action<Humidifier.AmplifyGen3.EnvironmentTypes.AccessLogCloudWatchLogsConfig> factoryAction = null) : SubResourceFactory<Humidifier.AmplifyGen3.EnvironmentTypes.AccessLogCloudWatchLogsConfig>
{

    protected override Humidifier.AmplifyGen3.EnvironmentTypes.AccessLogCloudWatchLogsConfig Create()
    {
        var accessLogCloudWatchLogsConfigResult = CreateAccessLogCloudWatchLogsConfig();
        factoryAction?.Invoke(accessLogCloudWatchLogsConfigResult);

        return accessLogCloudWatchLogsConfigResult;
    }

    private Humidifier.AmplifyGen3.EnvironmentTypes.AccessLogCloudWatchLogsConfig CreateAccessLogCloudWatchLogsConfig()
    {
        var accessLogCloudWatchLogsConfigResult = new Humidifier.AmplifyGen3.EnvironmentTypes.AccessLogCloudWatchLogsConfig();

        return accessLogCloudWatchLogsConfigResult;
    }

} // End Of Class

public static class InnerEnvironmentAccessLogCloudWatchLogsConfigFactoryExtensions
{
}
