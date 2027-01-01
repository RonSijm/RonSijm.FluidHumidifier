// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.BackupExternal;

public class InnerResourceTargetMssqlDatabaseTargetConfigurationFactory(Action<Humidifier.BackupExternal.ResourceTargetTypes.MssqlDatabaseTargetConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.BackupExternal.ResourceTargetTypes.MssqlDatabaseTargetConfiguration>
{

    protected override Humidifier.BackupExternal.ResourceTargetTypes.MssqlDatabaseTargetConfiguration Create()
    {
        var mssqlDatabaseTargetConfigurationResult = CreateMssqlDatabaseTargetConfiguration();
        factoryAction?.Invoke(mssqlDatabaseTargetConfigurationResult);

        return mssqlDatabaseTargetConfigurationResult;
    }

    private Humidifier.BackupExternal.ResourceTargetTypes.MssqlDatabaseTargetConfiguration CreateMssqlDatabaseTargetConfiguration()
    {
        var mssqlDatabaseTargetConfigurationResult = new Humidifier.BackupExternal.ResourceTargetTypes.MssqlDatabaseTargetConfiguration();

        return mssqlDatabaseTargetConfigurationResult;
    }

} // End Of Class

public static class InnerResourceTargetMssqlDatabaseTargetConfigurationFactoryExtensions
{
}
