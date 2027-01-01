// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.BackupExternal;

public class InnerResourceProviderOracledbServerConfigurationFactory(Action<Humidifier.BackupExternal.ResourceProviderTypes.OracledbServerConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.BackupExternal.ResourceProviderTypes.OracledbServerConfiguration>
{

    protected override Humidifier.BackupExternal.ResourceProviderTypes.OracledbServerConfiguration Create()
    {
        var oracledbServerConfigurationResult = CreateOracledbServerConfiguration();
        factoryAction?.Invoke(oracledbServerConfigurationResult);

        return oracledbServerConfigurationResult;
    }

    private Humidifier.BackupExternal.ResourceProviderTypes.OracledbServerConfiguration CreateOracledbServerConfiguration()
    {
        var oracledbServerConfigurationResult = new Humidifier.BackupExternal.ResourceProviderTypes.OracledbServerConfiguration();

        return oracledbServerConfigurationResult;
    }

} // End Of Class

public static class InnerResourceProviderOracledbServerConfigurationFactoryExtensions
{
}
