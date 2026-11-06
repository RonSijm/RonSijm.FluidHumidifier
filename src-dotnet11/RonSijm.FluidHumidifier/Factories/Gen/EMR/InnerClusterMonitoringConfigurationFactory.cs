// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.EMR;

public class InnerClusterMonitoringConfigurationFactory(Action<Humidifier.EMR.ClusterTypes.MonitoringConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.EMR.ClusterTypes.MonitoringConfiguration>
{

    internal InnerClusterCloudWatchLogConfigurationFactory CloudWatchLogConfigurationFactory { get; set; }

    protected override Humidifier.EMR.ClusterTypes.MonitoringConfiguration Create()
    {
        var monitoringConfigurationResult = CreateMonitoringConfiguration();
        factoryAction?.Invoke(monitoringConfigurationResult);

        return monitoringConfigurationResult;
    }

    private Humidifier.EMR.ClusterTypes.MonitoringConfiguration CreateMonitoringConfiguration()
    {
        var monitoringConfigurationResult = new Humidifier.EMR.ClusterTypes.MonitoringConfiguration();

        return monitoringConfigurationResult;
    }
    public override void CreateChildren(Humidifier.EMR.ClusterTypes.MonitoringConfiguration result)
    {
        base.CreateChildren(result);

        result.CloudWatchLogConfiguration ??= CloudWatchLogConfigurationFactory?.Build();
    }

} // End Of Class

public static class InnerClusterMonitoringConfigurationFactoryExtensions
{
    public static CombinedResult<InnerClusterMonitoringConfigurationFactory, InnerClusterCloudWatchLogConfigurationFactory> WithCloudWatchLogConfiguration(this InnerClusterMonitoringConfigurationFactory parentFactory, Action<Humidifier.EMR.ClusterTypes.CloudWatchLogConfiguration> subFactoryAction = null)
    {
        parentFactory.CloudWatchLogConfigurationFactory = new InnerClusterCloudWatchLogConfigurationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.CloudWatchLogConfigurationFactory);
    }

    public static CombinedResult<InnerClusterMonitoringConfigurationFactory, T1, InnerClusterCloudWatchLogConfigurationFactory> WithCloudWatchLogConfiguration<T1>(this CombinedResult<InnerClusterMonitoringConfigurationFactory, T1> combinedResult, Action<Humidifier.EMR.ClusterTypes.CloudWatchLogConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithCloudWatchLogConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerClusterMonitoringConfigurationFactory, InnerClusterCloudWatchLogConfigurationFactory> WithCloudWatchLogConfiguration<T1>(this CombinedResult<T1, InnerClusterMonitoringConfigurationFactory> combinedResult, Action<Humidifier.EMR.ClusterTypes.CloudWatchLogConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithCloudWatchLogConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerClusterMonitoringConfigurationFactory, T1, T2, InnerClusterCloudWatchLogConfigurationFactory> WithCloudWatchLogConfiguration<T1, T2>(this CombinedResult<InnerClusterMonitoringConfigurationFactory, T1, T2> combinedResult, Action<Humidifier.EMR.ClusterTypes.CloudWatchLogConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCloudWatchLogConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerClusterMonitoringConfigurationFactory, T2, InnerClusterCloudWatchLogConfigurationFactory> WithCloudWatchLogConfiguration<T1, T2>(this CombinedResult<T1, InnerClusterMonitoringConfigurationFactory, T2> combinedResult, Action<Humidifier.EMR.ClusterTypes.CloudWatchLogConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCloudWatchLogConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerClusterMonitoringConfigurationFactory, InnerClusterCloudWatchLogConfigurationFactory> WithCloudWatchLogConfiguration<T1, T2>(this CombinedResult<T1, T2, InnerClusterMonitoringConfigurationFactory> combinedResult, Action<Humidifier.EMR.ClusterTypes.CloudWatchLogConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCloudWatchLogConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerClusterMonitoringConfigurationFactory, T1, T2, T3, InnerClusterCloudWatchLogConfigurationFactory> WithCloudWatchLogConfiguration<T1, T2, T3>(this CombinedResult<InnerClusterMonitoringConfigurationFactory, T1, T2, T3> combinedResult, Action<Humidifier.EMR.ClusterTypes.CloudWatchLogConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerClusterMonitoringConfigurationFactory, T2, T3, InnerClusterCloudWatchLogConfigurationFactory> WithCloudWatchLogConfiguration<T1, T2, T3>(this CombinedResult<T1, InnerClusterMonitoringConfigurationFactory, T2, T3> combinedResult, Action<Humidifier.EMR.ClusterTypes.CloudWatchLogConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerClusterMonitoringConfigurationFactory, T3, InnerClusterCloudWatchLogConfigurationFactory> WithCloudWatchLogConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, InnerClusterMonitoringConfigurationFactory, T3> combinedResult, Action<Humidifier.EMR.ClusterTypes.CloudWatchLogConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerClusterMonitoringConfigurationFactory, InnerClusterCloudWatchLogConfigurationFactory> WithCloudWatchLogConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerClusterMonitoringConfigurationFactory> combinedResult, Action<Humidifier.EMR.ClusterTypes.CloudWatchLogConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerClusterMonitoringConfigurationFactory, T1, T2, T3, T4, InnerClusterCloudWatchLogConfigurationFactory> WithCloudWatchLogConfiguration<T1, T2, T3, T4>(this CombinedResult<InnerClusterMonitoringConfigurationFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.EMR.ClusterTypes.CloudWatchLogConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerClusterMonitoringConfigurationFactory, T2, T3, T4, InnerClusterCloudWatchLogConfigurationFactory> WithCloudWatchLogConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, InnerClusterMonitoringConfigurationFactory, T2, T3, T4> combinedResult, Action<Humidifier.EMR.ClusterTypes.CloudWatchLogConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerClusterMonitoringConfigurationFactory, T3, T4, InnerClusterCloudWatchLogConfigurationFactory> WithCloudWatchLogConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerClusterMonitoringConfigurationFactory, T3, T4> combinedResult, Action<Humidifier.EMR.ClusterTypes.CloudWatchLogConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerClusterMonitoringConfigurationFactory, T4, InnerClusterCloudWatchLogConfigurationFactory> WithCloudWatchLogConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerClusterMonitoringConfigurationFactory, T4> combinedResult, Action<Humidifier.EMR.ClusterTypes.CloudWatchLogConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerClusterMonitoringConfigurationFactory, InnerClusterCloudWatchLogConfigurationFactory> WithCloudWatchLogConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerClusterMonitoringConfigurationFactory> combinedResult, Action<Humidifier.EMR.ClusterTypes.CloudWatchLogConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogConfiguration(combinedResult.T5, subFactoryAction).T2);
}
