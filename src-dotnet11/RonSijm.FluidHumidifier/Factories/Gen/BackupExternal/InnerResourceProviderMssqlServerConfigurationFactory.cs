// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.BackupExternal;

public class InnerResourceProviderMssqlServerConfigurationFactory(Action<Humidifier.BackupExternal.ResourceProviderTypes.MssqlServerConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.BackupExternal.ResourceProviderTypes.MssqlServerConfiguration>
{

    protected override Humidifier.BackupExternal.ResourceProviderTypes.MssqlServerConfiguration Create()
    {
        var mssqlServerConfigurationResult = CreateMssqlServerConfiguration();
        factoryAction?.Invoke(mssqlServerConfigurationResult);

        return mssqlServerConfigurationResult;
    }

    private Humidifier.BackupExternal.ResourceProviderTypes.MssqlServerConfiguration CreateMssqlServerConfiguration()
    {
        var mssqlServerConfigurationResult = new Humidifier.BackupExternal.ResourceProviderTypes.MssqlServerConfiguration();

        return mssqlServerConfigurationResult;
    }

} // End Of Class

public static class InnerResourceProviderMssqlServerConfigurationFactoryExtensions
{
}
