// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AmplifyGen3;

public class InnerEnvironmentWafLogConfigFactory(Action<Humidifier.AmplifyGen3.EnvironmentTypes.WafLogConfig> factoryAction = null) : SubResourceFactory<Humidifier.AmplifyGen3.EnvironmentTypes.WafLogConfig>
{

    internal InnerEnvironmentWafS3ConfigFactory S3ConfigFactory { get; set; }

    internal InnerEnvironmentWafCloudWatchLogsConfigFactory CloudWatchLogsConfigFactory { get; set; }

    protected override Humidifier.AmplifyGen3.EnvironmentTypes.WafLogConfig Create()
    {
        var wafLogConfigResult = CreateWafLogConfig();
        factoryAction?.Invoke(wafLogConfigResult);

        return wafLogConfigResult;
    }

    private Humidifier.AmplifyGen3.EnvironmentTypes.WafLogConfig CreateWafLogConfig()
    {
        var wafLogConfigResult = new Humidifier.AmplifyGen3.EnvironmentTypes.WafLogConfig();

        return wafLogConfigResult;
    }
    public override void CreateChildren(Humidifier.AmplifyGen3.EnvironmentTypes.WafLogConfig result)
    {
        base.CreateChildren(result);

        result.S3Config ??= S3ConfigFactory?.Build();
        result.CloudWatchLogsConfig ??= CloudWatchLogsConfigFactory?.Build();
    }

} // End Of Class

public static class InnerEnvironmentWafLogConfigFactoryExtensions
{
    public static CombinedResult<InnerEnvironmentWafLogConfigFactory, InnerEnvironmentWafS3ConfigFactory> WithS3Config(this InnerEnvironmentWafLogConfigFactory parentFactory, Action<Humidifier.AmplifyGen3.EnvironmentTypes.WafS3Config> subFactoryAction = null)
    {
        parentFactory.S3ConfigFactory = new InnerEnvironmentWafS3ConfigFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.S3ConfigFactory);
    }

    public static CombinedResult<InnerEnvironmentWafLogConfigFactory, InnerEnvironmentWafCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig(this InnerEnvironmentWafLogConfigFactory parentFactory, Action<Humidifier.AmplifyGen3.EnvironmentTypes.WafCloudWatchLogsConfig> subFactoryAction = null)
    {
        parentFactory.CloudWatchLogsConfigFactory = new InnerEnvironmentWafCloudWatchLogsConfigFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.CloudWatchLogsConfigFactory);
    }

    public static CombinedResult<InnerEnvironmentWafLogConfigFactory, T1, InnerEnvironmentWafS3ConfigFactory> WithS3Config<T1>(this CombinedResult<InnerEnvironmentWafLogConfigFactory, T1> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.WafS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, WithS3Config(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerEnvironmentWafLogConfigFactory, InnerEnvironmentWafS3ConfigFactory> WithS3Config<T1>(this CombinedResult<T1, InnerEnvironmentWafLogConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.WafS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, WithS3Config(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerEnvironmentWafLogConfigFactory, T1, T2, InnerEnvironmentWafS3ConfigFactory> WithS3Config<T1, T2>(this CombinedResult<InnerEnvironmentWafLogConfigFactory, T1, T2> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.WafS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerEnvironmentWafLogConfigFactory, T2, InnerEnvironmentWafS3ConfigFactory> WithS3Config<T1, T2>(this CombinedResult<T1, InnerEnvironmentWafLogConfigFactory, T2> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.WafS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerEnvironmentWafLogConfigFactory, InnerEnvironmentWafS3ConfigFactory> WithS3Config<T1, T2>(this CombinedResult<T1, T2, InnerEnvironmentWafLogConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.WafS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerEnvironmentWafLogConfigFactory, T1, T2, T3, InnerEnvironmentWafS3ConfigFactory> WithS3Config<T1, T2, T3>(this CombinedResult<InnerEnvironmentWafLogConfigFactory, T1, T2, T3> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.WafS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerEnvironmentWafLogConfigFactory, T2, T3, InnerEnvironmentWafS3ConfigFactory> WithS3Config<T1, T2, T3>(this CombinedResult<T1, InnerEnvironmentWafLogConfigFactory, T2, T3> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.WafS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerEnvironmentWafLogConfigFactory, T3, InnerEnvironmentWafS3ConfigFactory> WithS3Config<T1, T2, T3>(this CombinedResult<T1, T2, InnerEnvironmentWafLogConfigFactory, T3> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.WafS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerEnvironmentWafLogConfigFactory, InnerEnvironmentWafS3ConfigFactory> WithS3Config<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerEnvironmentWafLogConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.WafS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerEnvironmentWafLogConfigFactory, T1, T2, T3, T4, InnerEnvironmentWafS3ConfigFactory> WithS3Config<T1, T2, T3, T4>(this CombinedResult<InnerEnvironmentWafLogConfigFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.WafS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerEnvironmentWafLogConfigFactory, T2, T3, T4, InnerEnvironmentWafS3ConfigFactory> WithS3Config<T1, T2, T3, T4>(this CombinedResult<T1, InnerEnvironmentWafLogConfigFactory, T2, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.WafS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerEnvironmentWafLogConfigFactory, T3, T4, InnerEnvironmentWafS3ConfigFactory> WithS3Config<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerEnvironmentWafLogConfigFactory, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.WafS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerEnvironmentWafLogConfigFactory, T4, InnerEnvironmentWafS3ConfigFactory> WithS3Config<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerEnvironmentWafLogConfigFactory, T4> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.WafS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerEnvironmentWafLogConfigFactory, InnerEnvironmentWafS3ConfigFactory> WithS3Config<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerEnvironmentWafLogConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.WafS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T5, subFactoryAction).T2);
    public static CombinedResult<InnerEnvironmentWafLogConfigFactory, T1, InnerEnvironmentWafCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1>(this CombinedResult<InnerEnvironmentWafLogConfigFactory, T1> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.WafCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerEnvironmentWafLogConfigFactory, InnerEnvironmentWafCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1>(this CombinedResult<T1, InnerEnvironmentWafLogConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.WafCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerEnvironmentWafLogConfigFactory, T1, T2, InnerEnvironmentWafCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2>(this CombinedResult<InnerEnvironmentWafLogConfigFactory, T1, T2> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.WafCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerEnvironmentWafLogConfigFactory, T2, InnerEnvironmentWafCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2>(this CombinedResult<T1, InnerEnvironmentWafLogConfigFactory, T2> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.WafCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerEnvironmentWafLogConfigFactory, InnerEnvironmentWafCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2>(this CombinedResult<T1, T2, InnerEnvironmentWafLogConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.WafCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerEnvironmentWafLogConfigFactory, T1, T2, T3, InnerEnvironmentWafCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2, T3>(this CombinedResult<InnerEnvironmentWafLogConfigFactory, T1, T2, T3> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.WafCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerEnvironmentWafLogConfigFactory, T2, T3, InnerEnvironmentWafCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2, T3>(this CombinedResult<T1, InnerEnvironmentWafLogConfigFactory, T2, T3> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.WafCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerEnvironmentWafLogConfigFactory, T3, InnerEnvironmentWafCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2, T3>(this CombinedResult<T1, T2, InnerEnvironmentWafLogConfigFactory, T3> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.WafCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerEnvironmentWafLogConfigFactory, InnerEnvironmentWafCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerEnvironmentWafLogConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.WafCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerEnvironmentWafLogConfigFactory, T1, T2, T3, T4, InnerEnvironmentWafCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2, T3, T4>(this CombinedResult<InnerEnvironmentWafLogConfigFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.WafCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerEnvironmentWafLogConfigFactory, T2, T3, T4, InnerEnvironmentWafCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2, T3, T4>(this CombinedResult<T1, InnerEnvironmentWafLogConfigFactory, T2, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.WafCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerEnvironmentWafLogConfigFactory, T3, T4, InnerEnvironmentWafCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerEnvironmentWafLogConfigFactory, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.WafCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerEnvironmentWafLogConfigFactory, T4, InnerEnvironmentWafCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerEnvironmentWafLogConfigFactory, T4> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.WafCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerEnvironmentWafLogConfigFactory, InnerEnvironmentWafCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerEnvironmentWafLogConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.WafCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T5, subFactoryAction).T2);
}
