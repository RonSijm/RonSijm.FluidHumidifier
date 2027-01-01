// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.BackupExternal;

public class InnerApplianceNetworkConfigurationFactory(Action<Humidifier.BackupExternal.ApplianceTypes.NetworkConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.BackupExternal.ApplianceTypes.NetworkConfiguration>
{

    protected override Humidifier.BackupExternal.ApplianceTypes.NetworkConfiguration Create()
    {
        var networkConfigurationResult = CreateNetworkConfiguration();
        factoryAction?.Invoke(networkConfigurationResult);

        return networkConfigurationResult;
    }

    private Humidifier.BackupExternal.ApplianceTypes.NetworkConfiguration CreateNetworkConfiguration()
    {
        var networkConfigurationResult = new Humidifier.BackupExternal.ApplianceTypes.NetworkConfiguration();

        return networkConfigurationResult;
    }

} // End Of Class

public static class InnerApplianceNetworkConfigurationFactoryExtensions
{
}
