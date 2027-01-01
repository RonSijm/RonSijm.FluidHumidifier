// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.BackupExternal;

public class InnerResourceProviderVmwareEsxiConfigurationFactory(Action<Humidifier.BackupExternal.ResourceProviderTypes.VmwareEsxiConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.BackupExternal.ResourceProviderTypes.VmwareEsxiConfiguration>
{

    protected override Humidifier.BackupExternal.ResourceProviderTypes.VmwareEsxiConfiguration Create()
    {
        var vmwareEsxiConfigurationResult = CreateVmwareEsxiConfiguration();
        factoryAction?.Invoke(vmwareEsxiConfigurationResult);

        return vmwareEsxiConfigurationResult;
    }

    private Humidifier.BackupExternal.ResourceProviderTypes.VmwareEsxiConfiguration CreateVmwareEsxiConfiguration()
    {
        var vmwareEsxiConfigurationResult = new Humidifier.BackupExternal.ResourceProviderTypes.VmwareEsxiConfiguration();

        return vmwareEsxiConfigurationResult;
    }

} // End Of Class

public static class InnerResourceProviderVmwareEsxiConfigurationFactoryExtensions
{
}
