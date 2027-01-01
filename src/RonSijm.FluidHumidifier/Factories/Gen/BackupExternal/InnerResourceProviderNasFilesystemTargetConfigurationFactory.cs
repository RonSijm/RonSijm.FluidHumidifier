// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.BackupExternal;

public class InnerResourceProviderNasFilesystemTargetConfigurationFactory(Action<Humidifier.BackupExternal.ResourceProviderTypes.NasFilesystemTargetConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.BackupExternal.ResourceProviderTypes.NasFilesystemTargetConfiguration>
{

    protected override Humidifier.BackupExternal.ResourceProviderTypes.NasFilesystemTargetConfiguration Create()
    {
        var nasFilesystemTargetConfigurationResult = CreateNasFilesystemTargetConfiguration();
        factoryAction?.Invoke(nasFilesystemTargetConfigurationResult);

        return nasFilesystemTargetConfigurationResult;
    }

    private Humidifier.BackupExternal.ResourceProviderTypes.NasFilesystemTargetConfiguration CreateNasFilesystemTargetConfiguration()
    {
        var nasFilesystemTargetConfigurationResult = new Humidifier.BackupExternal.ResourceProviderTypes.NasFilesystemTargetConfiguration();

        return nasFilesystemTargetConfigurationResult;
    }

} // End Of Class

public static class InnerResourceProviderNasFilesystemTargetConfigurationFactoryExtensions
{
}
