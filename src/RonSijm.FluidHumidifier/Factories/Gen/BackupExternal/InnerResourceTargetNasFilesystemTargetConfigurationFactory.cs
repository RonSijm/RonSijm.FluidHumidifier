// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.BackupExternal;

public class InnerResourceTargetNasFilesystemTargetConfigurationFactory(Action<Humidifier.BackupExternal.ResourceTargetTypes.NasFilesystemTargetConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.BackupExternal.ResourceTargetTypes.NasFilesystemTargetConfiguration>
{

    protected override Humidifier.BackupExternal.ResourceTargetTypes.NasFilesystemTargetConfiguration Create()
    {
        var nasFilesystemTargetConfigurationResult = CreateNasFilesystemTargetConfiguration();
        factoryAction?.Invoke(nasFilesystemTargetConfigurationResult);

        return nasFilesystemTargetConfigurationResult;
    }

    private Humidifier.BackupExternal.ResourceTargetTypes.NasFilesystemTargetConfiguration CreateNasFilesystemTargetConfiguration()
    {
        var nasFilesystemTargetConfigurationResult = new Humidifier.BackupExternal.ResourceTargetTypes.NasFilesystemTargetConfiguration();

        return nasFilesystemTargetConfigurationResult;
    }

} // End Of Class

public static class InnerResourceTargetNasFilesystemTargetConfigurationFactoryExtensions
{
}
