// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Backup;

public class BackupAccessPointFactory(string resourceName = null, Action<Humidifier.Backup.BackupAccessPoint> factoryAction = null) : ResourceFactory<Humidifier.Backup.BackupAccessPoint>(resourceName)
{

    protected override Humidifier.Backup.BackupAccessPoint Create()
    {
        var backupAccessPointResult = CreateBackupAccessPoint();
        factoryAction?.Invoke(backupAccessPointResult);

        return backupAccessPointResult;
    }

    private Humidifier.Backup.BackupAccessPoint CreateBackupAccessPoint()
    {
        var backupAccessPointResult = new Humidifier.Backup.BackupAccessPoint
        {
            GivenName = InputResourceName,
        };

        return backupAccessPointResult;
    }

} // End Of Class

public static class BackupAccessPointFactoryExtensions
{
}
