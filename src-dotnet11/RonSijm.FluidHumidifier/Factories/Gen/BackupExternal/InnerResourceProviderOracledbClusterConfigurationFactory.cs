// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.BackupExternal;

public class InnerResourceProviderOracledbClusterConfigurationFactory(Action<Humidifier.BackupExternal.ResourceProviderTypes.OracledbClusterConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.BackupExternal.ResourceProviderTypes.OracledbClusterConfiguration>
{

    protected override Humidifier.BackupExternal.ResourceProviderTypes.OracledbClusterConfiguration Create()
    {
        var oracledbClusterConfigurationResult = CreateOracledbClusterConfiguration();
        factoryAction?.Invoke(oracledbClusterConfigurationResult);

        return oracledbClusterConfigurationResult;
    }

    private Humidifier.BackupExternal.ResourceProviderTypes.OracledbClusterConfiguration CreateOracledbClusterConfiguration()
    {
        var oracledbClusterConfigurationResult = new Humidifier.BackupExternal.ResourceProviderTypes.OracledbClusterConfiguration();

        return oracledbClusterConfigurationResult;
    }

} // End Of Class

public static class InnerResourceProviderOracledbClusterConfigurationFactoryExtensions
{
}
