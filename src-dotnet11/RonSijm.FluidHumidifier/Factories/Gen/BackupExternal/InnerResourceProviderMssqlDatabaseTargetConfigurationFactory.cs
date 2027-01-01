// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.BackupExternal;

public class InnerResourceProviderMssqlDatabaseTargetConfigurationFactory(Action<Humidifier.BackupExternal.ResourceProviderTypes.MssqlDatabaseTargetConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.BackupExternal.ResourceProviderTypes.MssqlDatabaseTargetConfiguration>
{

    protected override Humidifier.BackupExternal.ResourceProviderTypes.MssqlDatabaseTargetConfiguration Create()
    {
        var mssqlDatabaseTargetConfigurationResult = CreateMssqlDatabaseTargetConfiguration();
        factoryAction?.Invoke(mssqlDatabaseTargetConfigurationResult);

        return mssqlDatabaseTargetConfigurationResult;
    }

    private Humidifier.BackupExternal.ResourceProviderTypes.MssqlDatabaseTargetConfiguration CreateMssqlDatabaseTargetConfiguration()
    {
        var mssqlDatabaseTargetConfigurationResult = new Humidifier.BackupExternal.ResourceProviderTypes.MssqlDatabaseTargetConfiguration();

        return mssqlDatabaseTargetConfigurationResult;
    }

} // End Of Class

public static class InnerResourceProviderMssqlDatabaseTargetConfigurationFactoryExtensions
{
}
