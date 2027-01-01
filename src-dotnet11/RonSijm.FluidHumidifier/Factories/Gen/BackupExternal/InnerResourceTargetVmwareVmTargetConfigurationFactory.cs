// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.BackupExternal;

public class InnerResourceTargetVmwareVmTargetConfigurationFactory(Action<Humidifier.BackupExternal.ResourceTargetTypes.VmwareVmTargetConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.BackupExternal.ResourceTargetTypes.VmwareVmTargetConfiguration>
{

    protected override Humidifier.BackupExternal.ResourceTargetTypes.VmwareVmTargetConfiguration Create()
    {
        var vmwareVmTargetConfigurationResult = CreateVmwareVmTargetConfiguration();
        factoryAction?.Invoke(vmwareVmTargetConfigurationResult);

        return vmwareVmTargetConfigurationResult;
    }

    private Humidifier.BackupExternal.ResourceTargetTypes.VmwareVmTargetConfiguration CreateVmwareVmTargetConfiguration()
    {
        var vmwareVmTargetConfigurationResult = new Humidifier.BackupExternal.ResourceTargetTypes.VmwareVmTargetConfiguration();

        return vmwareVmTargetConfigurationResult;
    }

} // End Of Class

public static class InnerResourceTargetVmwareVmTargetConfigurationFactoryExtensions
{
}
