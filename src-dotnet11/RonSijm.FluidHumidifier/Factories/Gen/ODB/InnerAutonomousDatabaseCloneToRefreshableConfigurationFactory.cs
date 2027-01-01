// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ODB;

public class InnerAutonomousDatabaseCloneToRefreshableConfigurationFactory(Action<Humidifier.ODB.AutonomousDatabaseTypes.CloneToRefreshableConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.ODB.AutonomousDatabaseTypes.CloneToRefreshableConfiguration>
{

    protected override Humidifier.ODB.AutonomousDatabaseTypes.CloneToRefreshableConfiguration Create()
    {
        var cloneToRefreshableConfigurationResult = CreateCloneToRefreshableConfiguration();
        factoryAction?.Invoke(cloneToRefreshableConfigurationResult);

        return cloneToRefreshableConfigurationResult;
    }

    private Humidifier.ODB.AutonomousDatabaseTypes.CloneToRefreshableConfiguration CreateCloneToRefreshableConfiguration()
    {
        var cloneToRefreshableConfigurationResult = new Humidifier.ODB.AutonomousDatabaseTypes.CloneToRefreshableConfiguration();

        return cloneToRefreshableConfigurationResult;
    }

} // End Of Class

public static class InnerAutonomousDatabaseCloneToRefreshableConfigurationFactoryExtensions
{
}
