// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AmplifyGen3;

public class InnerEnvironmentAccessLogConfigFactory(Action<Humidifier.AmplifyGen3.EnvironmentTypes.AccessLogConfig> factoryAction = null) : SubResourceFactory<Humidifier.AmplifyGen3.EnvironmentTypes.AccessLogConfig>
{

    internal InnerEnvironmentAccessLogS3ConfigFactory S3ConfigFactory { get; set; }

    internal InnerEnvironmentAccessLogCloudWatchLogsConfigFactory CloudWatchLogsConfigFactory { get; set; }

    protected override Humidifier.AmplifyGen3.EnvironmentTypes.AccessLogConfig Create()
    {
        var accessLogConfigResult = CreateAccessLogConfig();
        factoryAction?.Invoke(accessLogConfigResult);

        return accessLogConfigResult;
    }

    private Humidifier.AmplifyGen3.EnvironmentTypes.AccessLogConfig CreateAccessLogConfig()
    {
        var accessLogConfigResult = new Humidifier.AmplifyGen3.EnvironmentTypes.AccessLogConfig();

        return accessLogConfigResult;
    }
    public override void CreateChildren(Humidifier.AmplifyGen3.EnvironmentTypes.AccessLogConfig result)
    {
        base.CreateChildren(result);

        result.S3Config ??= S3ConfigFactory?.Build();
        result.CloudWatchLogsConfig ??= CloudWatchLogsConfigFactory?.Build();
    }

} // End Of Class

public static class InnerEnvironmentAccessLogConfigFactoryExtensions
{
    public static CombinedResult<InnerEnvironmentAccessLogConfigFactory, InnerEnvironmentAccessLogS3ConfigFactory> WithS3Config(this InnerEnvironmentAccessLogConfigFactory parentFactory, Action<Humidifier.AmplifyGen3.EnvironmentTypes.AccessLogS3Config> subFactoryAction = null)
    {
        parentFactory.S3ConfigFactory = new InnerEnvironmentAccessLogS3ConfigFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.S3ConfigFactory);
    }

    public static CombinedResult<InnerEnvironmentAccessLogConfigFactory, InnerEnvironmentAccessLogCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig(this InnerEnvironmentAccessLogConfigFactory parentFactory, Action<Humidifier.AmplifyGen3.EnvironmentTypes.AccessLogCloudWatchLogsConfig> subFactoryAction = null)
    {
        parentFactory.CloudWatchLogsConfigFactory = new InnerEnvironmentAccessLogCloudWatchLogsConfigFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.CloudWatchLogsConfigFactory);
    }

    public static CombinedResult<InnerEnvironmentAccessLogConfigFactory, T1, InnerEnvironmentAccessLogS3ConfigFactory> WithS3Config<T1>(this CombinedResult<InnerEnvironmentAccessLogConfigFactory, T1> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.AccessLogS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, WithS3Config(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerEnvironmentAccessLogConfigFactory, InnerEnvironmentAccessLogS3ConfigFactory> WithS3Config<T1>(this CombinedResult<T1, InnerEnvironmentAccessLogConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.AccessLogS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, WithS3Config(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerEnvironmentAccessLogConfigFactory, T1, T2, InnerEnvironmentAccessLogS3ConfigFactory> WithS3Config<T1, T2>(this CombinedResult<InnerEnvironmentAccessLogConfigFactory, T1, T2> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.AccessLogS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerEnvironmentAccessLogConfigFactory, T2, InnerEnvironmentAccessLogS3ConfigFactory> WithS3Config<T1, T2>(this CombinedResult<T1, InnerEnvironmentAccessLogConfigFactory, T2> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.AccessLogS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerEnvironmentAccessLogConfigFactory, InnerEnvironmentAccessLogS3ConfigFactory> WithS3Config<T1, T2>(this CombinedResult<T1, T2, InnerEnvironmentAccessLogConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.AccessLogS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerEnvironmentAccessLogConfigFactory, T1, T2, T3, InnerEnvironmentAccessLogS3ConfigFactory> WithS3Config<T1, T2, T3>(this CombinedResult<InnerEnvironmentAccessLogConfigFactory, T1, T2, T3> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.AccessLogS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerEnvironmentAccessLogConfigFactory, T2, T3, InnerEnvironmentAccessLogS3ConfigFactory> WithS3Config<T1, T2, T3>(this CombinedResult<T1, InnerEnvironmentAccessLogConfigFactory, T2, T3> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.AccessLogS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerEnvironmentAccessLogConfigFactory, T3, InnerEnvironmentAccessLogS3ConfigFactory> WithS3Config<T1, T2, T3>(this CombinedResult<T1, T2, InnerEnvironmentAccessLogConfigFactory, T3> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.AccessLogS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerEnvironmentAccessLogConfigFactory, InnerEnvironmentAccessLogS3ConfigFactory> WithS3Config<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerEnvironmentAccessLogConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.AccessLogS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerEnvironmentAccessLogConfigFactory, T1, T2, T3, T4, InnerEnvironmentAccessLogS3ConfigFactory> WithS3Config<T1, T2, T3, T4>(this CombinedResult<InnerEnvironmentAccessLogConfigFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.AccessLogS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerEnvironmentAccessLogConfigFactory, T2, T3, T4, InnerEnvironmentAccessLogS3ConfigFactory> WithS3Config<T1, T2, T3, T4>(this CombinedResult<T1, InnerEnvironmentAccessLogConfigFactory, T2, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.AccessLogS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerEnvironmentAccessLogConfigFactory, T3, T4, InnerEnvironmentAccessLogS3ConfigFactory> WithS3Config<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerEnvironmentAccessLogConfigFactory, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.AccessLogS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerEnvironmentAccessLogConfigFactory, T4, InnerEnvironmentAccessLogS3ConfigFactory> WithS3Config<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerEnvironmentAccessLogConfigFactory, T4> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.AccessLogS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerEnvironmentAccessLogConfigFactory, InnerEnvironmentAccessLogS3ConfigFactory> WithS3Config<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerEnvironmentAccessLogConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.AccessLogS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T5, subFactoryAction).T2);
    public static CombinedResult<InnerEnvironmentAccessLogConfigFactory, T1, InnerEnvironmentAccessLogCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1>(this CombinedResult<InnerEnvironmentAccessLogConfigFactory, T1> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.AccessLogCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerEnvironmentAccessLogConfigFactory, InnerEnvironmentAccessLogCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1>(this CombinedResult<T1, InnerEnvironmentAccessLogConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.AccessLogCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerEnvironmentAccessLogConfigFactory, T1, T2, InnerEnvironmentAccessLogCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2>(this CombinedResult<InnerEnvironmentAccessLogConfigFactory, T1, T2> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.AccessLogCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerEnvironmentAccessLogConfigFactory, T2, InnerEnvironmentAccessLogCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2>(this CombinedResult<T1, InnerEnvironmentAccessLogConfigFactory, T2> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.AccessLogCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerEnvironmentAccessLogConfigFactory, InnerEnvironmentAccessLogCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2>(this CombinedResult<T1, T2, InnerEnvironmentAccessLogConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.AccessLogCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerEnvironmentAccessLogConfigFactory, T1, T2, T3, InnerEnvironmentAccessLogCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2, T3>(this CombinedResult<InnerEnvironmentAccessLogConfigFactory, T1, T2, T3> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.AccessLogCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerEnvironmentAccessLogConfigFactory, T2, T3, InnerEnvironmentAccessLogCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2, T3>(this CombinedResult<T1, InnerEnvironmentAccessLogConfigFactory, T2, T3> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.AccessLogCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerEnvironmentAccessLogConfigFactory, T3, InnerEnvironmentAccessLogCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2, T3>(this CombinedResult<T1, T2, InnerEnvironmentAccessLogConfigFactory, T3> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.AccessLogCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerEnvironmentAccessLogConfigFactory, InnerEnvironmentAccessLogCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerEnvironmentAccessLogConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.AccessLogCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerEnvironmentAccessLogConfigFactory, T1, T2, T3, T4, InnerEnvironmentAccessLogCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2, T3, T4>(this CombinedResult<InnerEnvironmentAccessLogConfigFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.AccessLogCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerEnvironmentAccessLogConfigFactory, T2, T3, T4, InnerEnvironmentAccessLogCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2, T3, T4>(this CombinedResult<T1, InnerEnvironmentAccessLogConfigFactory, T2, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.AccessLogCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerEnvironmentAccessLogConfigFactory, T3, T4, InnerEnvironmentAccessLogCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerEnvironmentAccessLogConfigFactory, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.AccessLogCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerEnvironmentAccessLogConfigFactory, T4, InnerEnvironmentAccessLogCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerEnvironmentAccessLogConfigFactory, T4> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.AccessLogCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerEnvironmentAccessLogConfigFactory, InnerEnvironmentAccessLogCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerEnvironmentAccessLogConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.AccessLogCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T5, subFactoryAction).T2);
}
