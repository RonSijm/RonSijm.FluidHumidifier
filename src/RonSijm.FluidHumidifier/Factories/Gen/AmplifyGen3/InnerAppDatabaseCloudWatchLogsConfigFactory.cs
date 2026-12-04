// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AmplifyGen3;

public class InnerAppDatabaseCloudWatchLogsConfigFactory(Action<Humidifier.AmplifyGen3.AppTypes.DatabaseCloudWatchLogsConfig> factoryAction = null) : SubResourceFactory<Humidifier.AmplifyGen3.AppTypes.DatabaseCloudWatchLogsConfig>
{

    protected override Humidifier.AmplifyGen3.AppTypes.DatabaseCloudWatchLogsConfig Create()
    {
        var databaseCloudWatchLogsConfigResult = CreateDatabaseCloudWatchLogsConfig();
        factoryAction?.Invoke(databaseCloudWatchLogsConfigResult);

        return databaseCloudWatchLogsConfigResult;
    }

    private Humidifier.AmplifyGen3.AppTypes.DatabaseCloudWatchLogsConfig CreateDatabaseCloudWatchLogsConfig()
    {
        var databaseCloudWatchLogsConfigResult = new Humidifier.AmplifyGen3.AppTypes.DatabaseCloudWatchLogsConfig();

        return databaseCloudWatchLogsConfigResult;
    }

} // End Of Class

public static class InnerAppDatabaseCloudWatchLogsConfigFactoryExtensions
{
}
