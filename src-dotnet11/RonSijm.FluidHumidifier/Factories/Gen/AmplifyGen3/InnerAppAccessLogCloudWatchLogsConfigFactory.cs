// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AmplifyGen3;

public class InnerAppAccessLogCloudWatchLogsConfigFactory(Action<Humidifier.AmplifyGen3.AppTypes.AccessLogCloudWatchLogsConfig> factoryAction = null) : SubResourceFactory<Humidifier.AmplifyGen3.AppTypes.AccessLogCloudWatchLogsConfig>
{

    protected override Humidifier.AmplifyGen3.AppTypes.AccessLogCloudWatchLogsConfig Create()
    {
        var accessLogCloudWatchLogsConfigResult = CreateAccessLogCloudWatchLogsConfig();
        factoryAction?.Invoke(accessLogCloudWatchLogsConfigResult);

        return accessLogCloudWatchLogsConfigResult;
    }

    private Humidifier.AmplifyGen3.AppTypes.AccessLogCloudWatchLogsConfig CreateAccessLogCloudWatchLogsConfig()
    {
        var accessLogCloudWatchLogsConfigResult = new Humidifier.AmplifyGen3.AppTypes.AccessLogCloudWatchLogsConfig();

        return accessLogCloudWatchLogsConfigResult;
    }

} // End Of Class

public static class InnerAppAccessLogCloudWatchLogsConfigFactoryExtensions
{
}
