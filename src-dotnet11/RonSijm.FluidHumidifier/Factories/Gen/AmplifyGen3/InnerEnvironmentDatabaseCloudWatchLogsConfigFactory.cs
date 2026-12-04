// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AmplifyGen3;

public class InnerEnvironmentDatabaseCloudWatchLogsConfigFactory(Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseCloudWatchLogsConfig> factoryAction = null) : SubResourceFactory<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseCloudWatchLogsConfig>
{

    protected override Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseCloudWatchLogsConfig Create()
    {
        var databaseCloudWatchLogsConfigResult = CreateDatabaseCloudWatchLogsConfig();
        factoryAction?.Invoke(databaseCloudWatchLogsConfigResult);

        return databaseCloudWatchLogsConfigResult;
    }

    private Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseCloudWatchLogsConfig CreateDatabaseCloudWatchLogsConfig()
    {
        var databaseCloudWatchLogsConfigResult = new Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseCloudWatchLogsConfig();

        return databaseCloudWatchLogsConfigResult;
    }

} // End Of Class

public static class InnerEnvironmentDatabaseCloudWatchLogsConfigFactoryExtensions
{
}
