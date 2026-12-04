// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AmplifyGen3;

public class InnerAppAccessLogConfigFactory(Action<Humidifier.AmplifyGen3.AppTypes.AccessLogConfig> factoryAction = null) : SubResourceFactory<Humidifier.AmplifyGen3.AppTypes.AccessLogConfig>
{

    internal InnerAppAccessLogS3ConfigFactory S3ConfigFactory { get; set; }

    internal InnerAppAccessLogCloudWatchLogsConfigFactory CloudWatchLogsConfigFactory { get; set; }

    protected override Humidifier.AmplifyGen3.AppTypes.AccessLogConfig Create()
    {
        var accessLogConfigResult = CreateAccessLogConfig();
        factoryAction?.Invoke(accessLogConfigResult);

        return accessLogConfigResult;
    }

    private Humidifier.AmplifyGen3.AppTypes.AccessLogConfig CreateAccessLogConfig()
    {
        var accessLogConfigResult = new Humidifier.AmplifyGen3.AppTypes.AccessLogConfig();

        return accessLogConfigResult;
    }
    public override void CreateChildren(Humidifier.AmplifyGen3.AppTypes.AccessLogConfig result)
    {
        base.CreateChildren(result);

        result.S3Config ??= S3ConfigFactory?.Build();
        result.CloudWatchLogsConfig ??= CloudWatchLogsConfigFactory?.Build();
    }

} // End Of Class

public static class InnerAppAccessLogConfigFactoryExtensions
{
    public static CombinedResult<InnerAppAccessLogConfigFactory, InnerAppAccessLogS3ConfigFactory> WithS3Config(this InnerAppAccessLogConfigFactory parentFactory, Action<Humidifier.AmplifyGen3.AppTypes.AccessLogS3Config> subFactoryAction = null)
    {
        parentFactory.S3ConfigFactory = new InnerAppAccessLogS3ConfigFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.S3ConfigFactory);
    }

    public static CombinedResult<InnerAppAccessLogConfigFactory, InnerAppAccessLogCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig(this InnerAppAccessLogConfigFactory parentFactory, Action<Humidifier.AmplifyGen3.AppTypes.AccessLogCloudWatchLogsConfig> subFactoryAction = null)
    {
        parentFactory.CloudWatchLogsConfigFactory = new InnerAppAccessLogCloudWatchLogsConfigFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.CloudWatchLogsConfigFactory);
    }

    public static CombinedResult<InnerAppAccessLogConfigFactory, T1, InnerAppAccessLogS3ConfigFactory> WithS3Config<T1>(this CombinedResult<InnerAppAccessLogConfigFactory, T1> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.AccessLogS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, WithS3Config(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAppAccessLogConfigFactory, InnerAppAccessLogS3ConfigFactory> WithS3Config<T1>(this CombinedResult<T1, InnerAppAccessLogConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.AccessLogS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, WithS3Config(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerAppAccessLogConfigFactory, T1, T2, InnerAppAccessLogS3ConfigFactory> WithS3Config<T1, T2>(this CombinedResult<InnerAppAccessLogConfigFactory, T1, T2> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.AccessLogS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAppAccessLogConfigFactory, T2, InnerAppAccessLogS3ConfigFactory> WithS3Config<T1, T2>(this CombinedResult<T1, InnerAppAccessLogConfigFactory, T2> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.AccessLogS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAppAccessLogConfigFactory, InnerAppAccessLogS3ConfigFactory> WithS3Config<T1, T2>(this CombinedResult<T1, T2, InnerAppAccessLogConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.AccessLogS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerAppAccessLogConfigFactory, T1, T2, T3, InnerAppAccessLogS3ConfigFactory> WithS3Config<T1, T2, T3>(this CombinedResult<InnerAppAccessLogConfigFactory, T1, T2, T3> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.AccessLogS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAppAccessLogConfigFactory, T2, T3, InnerAppAccessLogS3ConfigFactory> WithS3Config<T1, T2, T3>(this CombinedResult<T1, InnerAppAccessLogConfigFactory, T2, T3> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.AccessLogS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAppAccessLogConfigFactory, T3, InnerAppAccessLogS3ConfigFactory> WithS3Config<T1, T2, T3>(this CombinedResult<T1, T2, InnerAppAccessLogConfigFactory, T3> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.AccessLogS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAppAccessLogConfigFactory, InnerAppAccessLogS3ConfigFactory> WithS3Config<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerAppAccessLogConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.AccessLogS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerAppAccessLogConfigFactory, T1, T2, T3, T4, InnerAppAccessLogS3ConfigFactory> WithS3Config<T1, T2, T3, T4>(this CombinedResult<InnerAppAccessLogConfigFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.AccessLogS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAppAccessLogConfigFactory, T2, T3, T4, InnerAppAccessLogS3ConfigFactory> WithS3Config<T1, T2, T3, T4>(this CombinedResult<T1, InnerAppAccessLogConfigFactory, T2, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.AccessLogS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAppAccessLogConfigFactory, T3, T4, InnerAppAccessLogS3ConfigFactory> WithS3Config<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerAppAccessLogConfigFactory, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.AccessLogS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAppAccessLogConfigFactory, T4, InnerAppAccessLogS3ConfigFactory> WithS3Config<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerAppAccessLogConfigFactory, T4> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.AccessLogS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerAppAccessLogConfigFactory, InnerAppAccessLogS3ConfigFactory> WithS3Config<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerAppAccessLogConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.AccessLogS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T5, subFactoryAction).T2);
    public static CombinedResult<InnerAppAccessLogConfigFactory, T1, InnerAppAccessLogCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1>(this CombinedResult<InnerAppAccessLogConfigFactory, T1> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.AccessLogCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAppAccessLogConfigFactory, InnerAppAccessLogCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1>(this CombinedResult<T1, InnerAppAccessLogConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.AccessLogCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerAppAccessLogConfigFactory, T1, T2, InnerAppAccessLogCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2>(this CombinedResult<InnerAppAccessLogConfigFactory, T1, T2> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.AccessLogCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAppAccessLogConfigFactory, T2, InnerAppAccessLogCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2>(this CombinedResult<T1, InnerAppAccessLogConfigFactory, T2> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.AccessLogCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAppAccessLogConfigFactory, InnerAppAccessLogCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2>(this CombinedResult<T1, T2, InnerAppAccessLogConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.AccessLogCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerAppAccessLogConfigFactory, T1, T2, T3, InnerAppAccessLogCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2, T3>(this CombinedResult<InnerAppAccessLogConfigFactory, T1, T2, T3> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.AccessLogCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAppAccessLogConfigFactory, T2, T3, InnerAppAccessLogCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2, T3>(this CombinedResult<T1, InnerAppAccessLogConfigFactory, T2, T3> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.AccessLogCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAppAccessLogConfigFactory, T3, InnerAppAccessLogCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2, T3>(this CombinedResult<T1, T2, InnerAppAccessLogConfigFactory, T3> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.AccessLogCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAppAccessLogConfigFactory, InnerAppAccessLogCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerAppAccessLogConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.AccessLogCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerAppAccessLogConfigFactory, T1, T2, T3, T4, InnerAppAccessLogCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2, T3, T4>(this CombinedResult<InnerAppAccessLogConfigFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.AccessLogCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAppAccessLogConfigFactory, T2, T3, T4, InnerAppAccessLogCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2, T3, T4>(this CombinedResult<T1, InnerAppAccessLogConfigFactory, T2, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.AccessLogCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAppAccessLogConfigFactory, T3, T4, InnerAppAccessLogCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerAppAccessLogConfigFactory, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.AccessLogCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAppAccessLogConfigFactory, T4, InnerAppAccessLogCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerAppAccessLogConfigFactory, T4> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.AccessLogCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerAppAccessLogConfigFactory, InnerAppAccessLogCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerAppAccessLogConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.AccessLogCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T5, subFactoryAction).T2);
}
