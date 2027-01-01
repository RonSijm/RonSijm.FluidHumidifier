// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.BackupExternal;

public class InnerResourceProviderVmwareVmTargetConfigurationFactory(Action<Humidifier.BackupExternal.ResourceProviderTypes.VmwareVmTargetConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.BackupExternal.ResourceProviderTypes.VmwareVmTargetConfiguration>
{

    protected override Humidifier.BackupExternal.ResourceProviderTypes.VmwareVmTargetConfiguration Create()
    {
        var vmwareVmTargetConfigurationResult = CreateVmwareVmTargetConfiguration();
        factoryAction?.Invoke(vmwareVmTargetConfigurationResult);

        return vmwareVmTargetConfigurationResult;
    }

    private Humidifier.BackupExternal.ResourceProviderTypes.VmwareVmTargetConfiguration CreateVmwareVmTargetConfiguration()
    {
        var vmwareVmTargetConfigurationResult = new Humidifier.BackupExternal.ResourceProviderTypes.VmwareVmTargetConfiguration();

        return vmwareVmTargetConfigurationResult;
    }

} // End Of Class

public static class InnerResourceProviderVmwareVmTargetConfigurationFactoryExtensions
{
}
