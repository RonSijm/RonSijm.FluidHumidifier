// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.BackupExternal;

public class InnerResourceProviderServerHostConfigurationFactory(Action<Humidifier.BackupExternal.ResourceProviderTypes.ServerHostConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.BackupExternal.ResourceProviderTypes.ServerHostConfiguration>
{

    protected override Humidifier.BackupExternal.ResourceProviderTypes.ServerHostConfiguration Create()
    {
        var serverHostConfigurationResult = CreateServerHostConfiguration();
        factoryAction?.Invoke(serverHostConfigurationResult);

        return serverHostConfigurationResult;
    }

    private Humidifier.BackupExternal.ResourceProviderTypes.ServerHostConfiguration CreateServerHostConfiguration()
    {
        var serverHostConfigurationResult = new Humidifier.BackupExternal.ResourceProviderTypes.ServerHostConfiguration();

        return serverHostConfigurationResult;
    }

} // End Of Class

public static class InnerResourceProviderServerHostConfigurationFactoryExtensions
{
}
