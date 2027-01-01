// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.BackupExternal;

public class ApplianceFactory(string resourceName = null, Action<Humidifier.BackupExternal.Appliance> factoryAction = null) : ResourceFactory<Humidifier.BackupExternal.Appliance>(resourceName)
{

    internal InnerApplianceNetworkConfigurationFactory NetworkConfigurationFactory { get; set; }

    protected override Humidifier.BackupExternal.Appliance Create()
    {
        var applianceResult = CreateAppliance();
        factoryAction?.Invoke(applianceResult);

        return applianceResult;
    }

    private Humidifier.BackupExternal.Appliance CreateAppliance()
    {
        var applianceResult = new Humidifier.BackupExternal.Appliance
        {
            GivenName = InputResourceName,
        };

        return applianceResult;
    }
    public override void CreateChildren(Humidifier.BackupExternal.Appliance result)
    {
        base.CreateChildren(result);

        result.NetworkConfiguration ??= NetworkConfigurationFactory?.Build();
    }

} // End Of Class

public static class ApplianceFactoryExtensions
{
    public static CombinedResult<ApplianceFactory, InnerApplianceNetworkConfigurationFactory> WithNetworkConfiguration(this ApplianceFactory parentFactory, Action<Humidifier.BackupExternal.ApplianceTypes.NetworkConfiguration> subFactoryAction = null)
    {
        parentFactory.NetworkConfigurationFactory = new InnerApplianceNetworkConfigurationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.NetworkConfigurationFactory);
    }

    public static CombinedResult<ApplianceFactory, T1, InnerApplianceNetworkConfigurationFactory> WithNetworkConfiguration<T1>(this CombinedResult<ApplianceFactory, T1> combinedResult, Action<Humidifier.BackupExternal.ApplianceTypes.NetworkConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithNetworkConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ApplianceFactory, InnerApplianceNetworkConfigurationFactory> WithNetworkConfiguration<T1>(this CombinedResult<T1, ApplianceFactory> combinedResult, Action<Humidifier.BackupExternal.ApplianceTypes.NetworkConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithNetworkConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<ApplianceFactory, T1, T2, InnerApplianceNetworkConfigurationFactory> WithNetworkConfiguration<T1, T2>(this CombinedResult<ApplianceFactory, T1, T2> combinedResult, Action<Humidifier.BackupExternal.ApplianceTypes.NetworkConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithNetworkConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ApplianceFactory, T2, InnerApplianceNetworkConfigurationFactory> WithNetworkConfiguration<T1, T2>(this CombinedResult<T1, ApplianceFactory, T2> combinedResult, Action<Humidifier.BackupExternal.ApplianceTypes.NetworkConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithNetworkConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ApplianceFactory, InnerApplianceNetworkConfigurationFactory> WithNetworkConfiguration<T1, T2>(this CombinedResult<T1, T2, ApplianceFactory> combinedResult, Action<Humidifier.BackupExternal.ApplianceTypes.NetworkConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithNetworkConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<ApplianceFactory, T1, T2, T3, InnerApplianceNetworkConfigurationFactory> WithNetworkConfiguration<T1, T2, T3>(this CombinedResult<ApplianceFactory, T1, T2, T3> combinedResult, Action<Humidifier.BackupExternal.ApplianceTypes.NetworkConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithNetworkConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ApplianceFactory, T2, T3, InnerApplianceNetworkConfigurationFactory> WithNetworkConfiguration<T1, T2, T3>(this CombinedResult<T1, ApplianceFactory, T2, T3> combinedResult, Action<Humidifier.BackupExternal.ApplianceTypes.NetworkConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithNetworkConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ApplianceFactory, T3, InnerApplianceNetworkConfigurationFactory> WithNetworkConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, ApplianceFactory, T3> combinedResult, Action<Humidifier.BackupExternal.ApplianceTypes.NetworkConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithNetworkConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, ApplianceFactory, InnerApplianceNetworkConfigurationFactory> WithNetworkConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, T3, ApplianceFactory> combinedResult, Action<Humidifier.BackupExternal.ApplianceTypes.NetworkConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithNetworkConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<ApplianceFactory, T1, T2, T3, T4, InnerApplianceNetworkConfigurationFactory> WithNetworkConfiguration<T1, T2, T3, T4>(this CombinedResult<ApplianceFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.BackupExternal.ApplianceTypes.NetworkConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNetworkConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, ApplianceFactory, T2, T3, T4, InnerApplianceNetworkConfigurationFactory> WithNetworkConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, ApplianceFactory, T2, T3, T4> combinedResult, Action<Humidifier.BackupExternal.ApplianceTypes.NetworkConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNetworkConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, ApplianceFactory, T3, T4, InnerApplianceNetworkConfigurationFactory> WithNetworkConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, ApplianceFactory, T3, T4> combinedResult, Action<Humidifier.BackupExternal.ApplianceTypes.NetworkConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNetworkConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, ApplianceFactory, T4, InnerApplianceNetworkConfigurationFactory> WithNetworkConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, ApplianceFactory, T4> combinedResult, Action<Humidifier.BackupExternal.ApplianceTypes.NetworkConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNetworkConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, ApplianceFactory, InnerApplianceNetworkConfigurationFactory> WithNetworkConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, ApplianceFactory> combinedResult, Action<Humidifier.BackupExternal.ApplianceTypes.NetworkConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNetworkConfiguration(combinedResult.T5, subFactoryAction).T2);
}
