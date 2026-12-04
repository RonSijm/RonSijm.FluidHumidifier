// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AmplifyGen3;

public class InnerAppDatabaseLogConfigFactory(Action<Humidifier.AmplifyGen3.AppTypes.DatabaseLogConfig> factoryAction = null) : SubResourceFactory<Humidifier.AmplifyGen3.AppTypes.DatabaseLogConfig>
{

    internal InnerAppDatabaseS3ConfigFactory S3ConfigFactory { get; set; }

    internal InnerAppDatabaseCloudWatchLogsConfigFactory CloudWatchLogsConfigFactory { get; set; }

    protected override Humidifier.AmplifyGen3.AppTypes.DatabaseLogConfig Create()
    {
        var databaseLogConfigResult = CreateDatabaseLogConfig();
        factoryAction?.Invoke(databaseLogConfigResult);

        return databaseLogConfigResult;
    }

    private Humidifier.AmplifyGen3.AppTypes.DatabaseLogConfig CreateDatabaseLogConfig()
    {
        var databaseLogConfigResult = new Humidifier.AmplifyGen3.AppTypes.DatabaseLogConfig();

        return databaseLogConfigResult;
    }
    public override void CreateChildren(Humidifier.AmplifyGen3.AppTypes.DatabaseLogConfig result)
    {
        base.CreateChildren(result);

        result.S3Config ??= S3ConfigFactory?.Build();
        result.CloudWatchLogsConfig ??= CloudWatchLogsConfigFactory?.Build();
    }

} // End Of Class

public static class InnerAppDatabaseLogConfigFactoryExtensions
{
    public static CombinedResult<InnerAppDatabaseLogConfigFactory, InnerAppDatabaseS3ConfigFactory> WithS3Config(this InnerAppDatabaseLogConfigFactory parentFactory, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseS3Config> subFactoryAction = null)
    {
        parentFactory.S3ConfigFactory = new InnerAppDatabaseS3ConfigFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.S3ConfigFactory);
    }

    public static CombinedResult<InnerAppDatabaseLogConfigFactory, InnerAppDatabaseCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig(this InnerAppDatabaseLogConfigFactory parentFactory, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseCloudWatchLogsConfig> subFactoryAction = null)
    {
        parentFactory.CloudWatchLogsConfigFactory = new InnerAppDatabaseCloudWatchLogsConfigFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.CloudWatchLogsConfigFactory);
    }

    public static CombinedResult<InnerAppDatabaseLogConfigFactory, T1, InnerAppDatabaseS3ConfigFactory> WithS3Config<T1>(this CombinedResult<InnerAppDatabaseLogConfigFactory, T1> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, WithS3Config(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAppDatabaseLogConfigFactory, InnerAppDatabaseS3ConfigFactory> WithS3Config<T1>(this CombinedResult<T1, InnerAppDatabaseLogConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, WithS3Config(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerAppDatabaseLogConfigFactory, T1, T2, InnerAppDatabaseS3ConfigFactory> WithS3Config<T1, T2>(this CombinedResult<InnerAppDatabaseLogConfigFactory, T1, T2> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAppDatabaseLogConfigFactory, T2, InnerAppDatabaseS3ConfigFactory> WithS3Config<T1, T2>(this CombinedResult<T1, InnerAppDatabaseLogConfigFactory, T2> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAppDatabaseLogConfigFactory, InnerAppDatabaseS3ConfigFactory> WithS3Config<T1, T2>(this CombinedResult<T1, T2, InnerAppDatabaseLogConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerAppDatabaseLogConfigFactory, T1, T2, T3, InnerAppDatabaseS3ConfigFactory> WithS3Config<T1, T2, T3>(this CombinedResult<InnerAppDatabaseLogConfigFactory, T1, T2, T3> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAppDatabaseLogConfigFactory, T2, T3, InnerAppDatabaseS3ConfigFactory> WithS3Config<T1, T2, T3>(this CombinedResult<T1, InnerAppDatabaseLogConfigFactory, T2, T3> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAppDatabaseLogConfigFactory, T3, InnerAppDatabaseS3ConfigFactory> WithS3Config<T1, T2, T3>(this CombinedResult<T1, T2, InnerAppDatabaseLogConfigFactory, T3> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAppDatabaseLogConfigFactory, InnerAppDatabaseS3ConfigFactory> WithS3Config<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerAppDatabaseLogConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerAppDatabaseLogConfigFactory, T1, T2, T3, T4, InnerAppDatabaseS3ConfigFactory> WithS3Config<T1, T2, T3, T4>(this CombinedResult<InnerAppDatabaseLogConfigFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAppDatabaseLogConfigFactory, T2, T3, T4, InnerAppDatabaseS3ConfigFactory> WithS3Config<T1, T2, T3, T4>(this CombinedResult<T1, InnerAppDatabaseLogConfigFactory, T2, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAppDatabaseLogConfigFactory, T3, T4, InnerAppDatabaseS3ConfigFactory> WithS3Config<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerAppDatabaseLogConfigFactory, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAppDatabaseLogConfigFactory, T4, InnerAppDatabaseS3ConfigFactory> WithS3Config<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerAppDatabaseLogConfigFactory, T4> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerAppDatabaseLogConfigFactory, InnerAppDatabaseS3ConfigFactory> WithS3Config<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerAppDatabaseLogConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T5, subFactoryAction).T2);
    public static CombinedResult<InnerAppDatabaseLogConfigFactory, T1, InnerAppDatabaseCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1>(this CombinedResult<InnerAppDatabaseLogConfigFactory, T1> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAppDatabaseLogConfigFactory, InnerAppDatabaseCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1>(this CombinedResult<T1, InnerAppDatabaseLogConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerAppDatabaseLogConfigFactory, T1, T2, InnerAppDatabaseCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2>(this CombinedResult<InnerAppDatabaseLogConfigFactory, T1, T2> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAppDatabaseLogConfigFactory, T2, InnerAppDatabaseCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2>(this CombinedResult<T1, InnerAppDatabaseLogConfigFactory, T2> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAppDatabaseLogConfigFactory, InnerAppDatabaseCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2>(this CombinedResult<T1, T2, InnerAppDatabaseLogConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerAppDatabaseLogConfigFactory, T1, T2, T3, InnerAppDatabaseCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2, T3>(this CombinedResult<InnerAppDatabaseLogConfigFactory, T1, T2, T3> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAppDatabaseLogConfigFactory, T2, T3, InnerAppDatabaseCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2, T3>(this CombinedResult<T1, InnerAppDatabaseLogConfigFactory, T2, T3> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAppDatabaseLogConfigFactory, T3, InnerAppDatabaseCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2, T3>(this CombinedResult<T1, T2, InnerAppDatabaseLogConfigFactory, T3> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAppDatabaseLogConfigFactory, InnerAppDatabaseCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerAppDatabaseLogConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerAppDatabaseLogConfigFactory, T1, T2, T3, T4, InnerAppDatabaseCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2, T3, T4>(this CombinedResult<InnerAppDatabaseLogConfigFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAppDatabaseLogConfigFactory, T2, T3, T4, InnerAppDatabaseCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2, T3, T4>(this CombinedResult<T1, InnerAppDatabaseLogConfigFactory, T2, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAppDatabaseLogConfigFactory, T3, T4, InnerAppDatabaseCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerAppDatabaseLogConfigFactory, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAppDatabaseLogConfigFactory, T4, InnerAppDatabaseCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerAppDatabaseLogConfigFactory, T4> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerAppDatabaseLogConfigFactory, InnerAppDatabaseCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerAppDatabaseLogConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T5, subFactoryAction).T2);
}
