// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ODB;

public class InnerAutonomousDatabaseRestoreFromBackupConfigurationFactory(Action<Humidifier.ODB.AutonomousDatabaseTypes.RestoreFromBackupConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.ODB.AutonomousDatabaseTypes.RestoreFromBackupConfiguration>
{

    protected override Humidifier.ODB.AutonomousDatabaseTypes.RestoreFromBackupConfiguration Create()
    {
        var restoreFromBackupConfigurationResult = CreateRestoreFromBackupConfiguration();
        factoryAction?.Invoke(restoreFromBackupConfigurationResult);

        return restoreFromBackupConfigurationResult;
    }

    private Humidifier.ODB.AutonomousDatabaseTypes.RestoreFromBackupConfiguration CreateRestoreFromBackupConfiguration()
    {
        var restoreFromBackupConfigurationResult = new Humidifier.ODB.AutonomousDatabaseTypes.RestoreFromBackupConfiguration();

        return restoreFromBackupConfigurationResult;
    }

} // End Of Class

public static class InnerAutonomousDatabaseRestoreFromBackupConfigurationFactoryExtensions
{
}
