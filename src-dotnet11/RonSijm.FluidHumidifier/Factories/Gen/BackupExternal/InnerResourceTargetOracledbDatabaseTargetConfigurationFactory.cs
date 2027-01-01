// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.BackupExternal;

public class InnerResourceTargetOracledbDatabaseTargetConfigurationFactory(Action<Humidifier.BackupExternal.ResourceTargetTypes.OracledbDatabaseTargetConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.BackupExternal.ResourceTargetTypes.OracledbDatabaseTargetConfiguration>
{

    protected override Humidifier.BackupExternal.ResourceTargetTypes.OracledbDatabaseTargetConfiguration Create()
    {
        var oracledbDatabaseTargetConfigurationResult = CreateOracledbDatabaseTargetConfiguration();
        factoryAction?.Invoke(oracledbDatabaseTargetConfigurationResult);

        return oracledbDatabaseTargetConfigurationResult;
    }

    private Humidifier.BackupExternal.ResourceTargetTypes.OracledbDatabaseTargetConfiguration CreateOracledbDatabaseTargetConfiguration()
    {
        var oracledbDatabaseTargetConfigurationResult = new Humidifier.BackupExternal.ResourceTargetTypes.OracledbDatabaseTargetConfiguration();

        return oracledbDatabaseTargetConfigurationResult;
    }

} // End Of Class

public static class InnerResourceTargetOracledbDatabaseTargetConfigurationFactoryExtensions
{
}
