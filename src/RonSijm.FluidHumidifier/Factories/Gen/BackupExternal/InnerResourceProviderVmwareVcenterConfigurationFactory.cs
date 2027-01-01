// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.BackupExternal;

public class InnerResourceProviderVmwareVcenterConfigurationFactory(Action<Humidifier.BackupExternal.ResourceProviderTypes.VmwareVcenterConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.BackupExternal.ResourceProviderTypes.VmwareVcenterConfiguration>
{

    protected override Humidifier.BackupExternal.ResourceProviderTypes.VmwareVcenterConfiguration Create()
    {
        var vmwareVcenterConfigurationResult = CreateVmwareVcenterConfiguration();
        factoryAction?.Invoke(vmwareVcenterConfigurationResult);

        return vmwareVcenterConfigurationResult;
    }

    private Humidifier.BackupExternal.ResourceProviderTypes.VmwareVcenterConfiguration CreateVmwareVcenterConfiguration()
    {
        var vmwareVcenterConfigurationResult = new Humidifier.BackupExternal.ResourceProviderTypes.VmwareVcenterConfiguration();

        return vmwareVcenterConfigurationResult;
    }

} // End Of Class

public static class InnerResourceProviderVmwareVcenterConfigurationFactoryExtensions
{
}
