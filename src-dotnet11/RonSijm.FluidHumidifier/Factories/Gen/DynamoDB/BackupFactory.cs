// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.DynamoDB;

public class BackupFactory(string resourceName = null, Action<Humidifier.DynamoDB.Backup> factoryAction = null) : ResourceFactory<Humidifier.DynamoDB.Backup>(resourceName)
{

    protected override Humidifier.DynamoDB.Backup Create()
    {
        var backupResult = CreateBackup();
        factoryAction?.Invoke(backupResult);

        return backupResult;
    }

    private Humidifier.DynamoDB.Backup CreateBackup()
    {
        var backupResult = new Humidifier.DynamoDB.Backup
        {
            GivenName = InputResourceName,
        };

        return backupResult;
    }

} // End Of Class

public static class BackupFactoryExtensions
{
}
