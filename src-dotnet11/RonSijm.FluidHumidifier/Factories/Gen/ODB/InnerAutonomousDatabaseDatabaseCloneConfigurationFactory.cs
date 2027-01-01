// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ODB;

public class InnerAutonomousDatabaseDatabaseCloneConfigurationFactory(Action<Humidifier.ODB.AutonomousDatabaseTypes.DatabaseCloneConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.ODB.AutonomousDatabaseTypes.DatabaseCloneConfiguration>
{

    protected override Humidifier.ODB.AutonomousDatabaseTypes.DatabaseCloneConfiguration Create()
    {
        var databaseCloneConfigurationResult = CreateDatabaseCloneConfiguration();
        factoryAction?.Invoke(databaseCloneConfigurationResult);

        return databaseCloneConfigurationResult;
    }

    private Humidifier.ODB.AutonomousDatabaseTypes.DatabaseCloneConfiguration CreateDatabaseCloneConfiguration()
    {
        var databaseCloneConfigurationResult = new Humidifier.ODB.AutonomousDatabaseTypes.DatabaseCloneConfiguration();

        return databaseCloneConfigurationResult;
    }

} // End Of Class

public static class InnerAutonomousDatabaseDatabaseCloneConfigurationFactoryExtensions
{
}
