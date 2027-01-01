// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.BackupExternal;

public class InnerResourceProviderOracledbDatabaseTargetConfigurationFactory(Action<Humidifier.BackupExternal.ResourceProviderTypes.OracledbDatabaseTargetConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.BackupExternal.ResourceProviderTypes.OracledbDatabaseTargetConfiguration>
{

    protected override Humidifier.BackupExternal.ResourceProviderTypes.OracledbDatabaseTargetConfiguration Create()
    {
        var oracledbDatabaseTargetConfigurationResult = CreateOracledbDatabaseTargetConfiguration();
        factoryAction?.Invoke(oracledbDatabaseTargetConfigurationResult);

        return oracledbDatabaseTargetConfigurationResult;
    }

    private Humidifier.BackupExternal.ResourceProviderTypes.OracledbDatabaseTargetConfiguration CreateOracledbDatabaseTargetConfiguration()
    {
        var oracledbDatabaseTargetConfigurationResult = new Humidifier.BackupExternal.ResourceProviderTypes.OracledbDatabaseTargetConfiguration();

        return oracledbDatabaseTargetConfigurationResult;
    }

} // End Of Class

public static class InnerResourceProviderOracledbDatabaseTargetConfigurationFactoryExtensions
{
}
