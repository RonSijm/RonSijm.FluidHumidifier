// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ODB;

public class AutonomousDatabaseBackupFactory(string resourceName = null, Action<Humidifier.ODB.AutonomousDatabaseBackup> factoryAction = null) : ResourceFactory<Humidifier.ODB.AutonomousDatabaseBackup>(resourceName)
{

    protected override Humidifier.ODB.AutonomousDatabaseBackup Create()
    {
        var autonomousDatabaseBackupResult = CreateAutonomousDatabaseBackup();
        factoryAction?.Invoke(autonomousDatabaseBackupResult);

        return autonomousDatabaseBackupResult;
    }

    private Humidifier.ODB.AutonomousDatabaseBackup CreateAutonomousDatabaseBackup()
    {
        var autonomousDatabaseBackupResult = new Humidifier.ODB.AutonomousDatabaseBackup
        {
            GivenName = InputResourceName,
        };

        return autonomousDatabaseBackupResult;
    }

} // End Of Class

public static class AutonomousDatabaseBackupFactoryExtensions
{
}
