// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AmplifyGen3;

public class InnerEnvironmentDatabaseLogConfigFactory(Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseLogConfig> factoryAction = null) : SubResourceFactory<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseLogConfig>
{

    internal InnerEnvironmentDatabaseS3ConfigFactory S3ConfigFactory { get; set; }

    internal InnerEnvironmentDatabaseCloudWatchLogsConfigFactory CloudWatchLogsConfigFactory { get; set; }

    protected override Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseLogConfig Create()
    {
        var databaseLogConfigResult = CreateDatabaseLogConfig();
        factoryAction?.Invoke(databaseLogConfigResult);

        return databaseLogConfigResult;
    }

    private Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseLogConfig CreateDatabaseLogConfig()
    {
        var databaseLogConfigResult = new Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseLogConfig();

        return databaseLogConfigResult;
    }
    public override void CreateChildren(Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseLogConfig result)
    {
        base.CreateChildren(result);

        result.S3Config ??= S3ConfigFactory?.Build();
        result.CloudWatchLogsConfig ??= CloudWatchLogsConfigFactory?.Build();
    }

} // End Of Class

public static class InnerEnvironmentDatabaseLogConfigFactoryExtensions
{
    public static CombinedResult<InnerEnvironmentDatabaseLogConfigFactory, InnerEnvironmentDatabaseS3ConfigFactory> WithS3Config(this InnerEnvironmentDatabaseLogConfigFactory parentFactory, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseS3Config> subFactoryAction = null)
    {
        parentFactory.S3ConfigFactory = new InnerEnvironmentDatabaseS3ConfigFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.S3ConfigFactory);
    }

    public static CombinedResult<InnerEnvironmentDatabaseLogConfigFactory, InnerEnvironmentDatabaseCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig(this InnerEnvironmentDatabaseLogConfigFactory parentFactory, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseCloudWatchLogsConfig> subFactoryAction = null)
    {
        parentFactory.CloudWatchLogsConfigFactory = new InnerEnvironmentDatabaseCloudWatchLogsConfigFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.CloudWatchLogsConfigFactory);
    }

    public static CombinedResult<InnerEnvironmentDatabaseLogConfigFactory, T1, InnerEnvironmentDatabaseS3ConfigFactory> WithS3Config<T1>(this CombinedResult<InnerEnvironmentDatabaseLogConfigFactory, T1> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, WithS3Config(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerEnvironmentDatabaseLogConfigFactory, InnerEnvironmentDatabaseS3ConfigFactory> WithS3Config<T1>(this CombinedResult<T1, InnerEnvironmentDatabaseLogConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, WithS3Config(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerEnvironmentDatabaseLogConfigFactory, T1, T2, InnerEnvironmentDatabaseS3ConfigFactory> WithS3Config<T1, T2>(this CombinedResult<InnerEnvironmentDatabaseLogConfigFactory, T1, T2> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerEnvironmentDatabaseLogConfigFactory, T2, InnerEnvironmentDatabaseS3ConfigFactory> WithS3Config<T1, T2>(this CombinedResult<T1, InnerEnvironmentDatabaseLogConfigFactory, T2> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerEnvironmentDatabaseLogConfigFactory, InnerEnvironmentDatabaseS3ConfigFactory> WithS3Config<T1, T2>(this CombinedResult<T1, T2, InnerEnvironmentDatabaseLogConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerEnvironmentDatabaseLogConfigFactory, T1, T2, T3, InnerEnvironmentDatabaseS3ConfigFactory> WithS3Config<T1, T2, T3>(this CombinedResult<InnerEnvironmentDatabaseLogConfigFactory, T1, T2, T3> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerEnvironmentDatabaseLogConfigFactory, T2, T3, InnerEnvironmentDatabaseS3ConfigFactory> WithS3Config<T1, T2, T3>(this CombinedResult<T1, InnerEnvironmentDatabaseLogConfigFactory, T2, T3> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerEnvironmentDatabaseLogConfigFactory, T3, InnerEnvironmentDatabaseS3ConfigFactory> WithS3Config<T1, T2, T3>(this CombinedResult<T1, T2, InnerEnvironmentDatabaseLogConfigFactory, T3> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerEnvironmentDatabaseLogConfigFactory, InnerEnvironmentDatabaseS3ConfigFactory> WithS3Config<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerEnvironmentDatabaseLogConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerEnvironmentDatabaseLogConfigFactory, T1, T2, T3, T4, InnerEnvironmentDatabaseS3ConfigFactory> WithS3Config<T1, T2, T3, T4>(this CombinedResult<InnerEnvironmentDatabaseLogConfigFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerEnvironmentDatabaseLogConfigFactory, T2, T3, T4, InnerEnvironmentDatabaseS3ConfigFactory> WithS3Config<T1, T2, T3, T4>(this CombinedResult<T1, InnerEnvironmentDatabaseLogConfigFactory, T2, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerEnvironmentDatabaseLogConfigFactory, T3, T4, InnerEnvironmentDatabaseS3ConfigFactory> WithS3Config<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerEnvironmentDatabaseLogConfigFactory, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerEnvironmentDatabaseLogConfigFactory, T4, InnerEnvironmentDatabaseS3ConfigFactory> WithS3Config<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerEnvironmentDatabaseLogConfigFactory, T4> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerEnvironmentDatabaseLogConfigFactory, InnerEnvironmentDatabaseS3ConfigFactory> WithS3Config<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerEnvironmentDatabaseLogConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseS3Config> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithS3Config(combinedResult.T5, subFactoryAction).T2);
    public static CombinedResult<InnerEnvironmentDatabaseLogConfigFactory, T1, InnerEnvironmentDatabaseCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1>(this CombinedResult<InnerEnvironmentDatabaseLogConfigFactory, T1> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerEnvironmentDatabaseLogConfigFactory, InnerEnvironmentDatabaseCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1>(this CombinedResult<T1, InnerEnvironmentDatabaseLogConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerEnvironmentDatabaseLogConfigFactory, T1, T2, InnerEnvironmentDatabaseCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2>(this CombinedResult<InnerEnvironmentDatabaseLogConfigFactory, T1, T2> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerEnvironmentDatabaseLogConfigFactory, T2, InnerEnvironmentDatabaseCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2>(this CombinedResult<T1, InnerEnvironmentDatabaseLogConfigFactory, T2> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerEnvironmentDatabaseLogConfigFactory, InnerEnvironmentDatabaseCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2>(this CombinedResult<T1, T2, InnerEnvironmentDatabaseLogConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerEnvironmentDatabaseLogConfigFactory, T1, T2, T3, InnerEnvironmentDatabaseCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2, T3>(this CombinedResult<InnerEnvironmentDatabaseLogConfigFactory, T1, T2, T3> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerEnvironmentDatabaseLogConfigFactory, T2, T3, InnerEnvironmentDatabaseCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2, T3>(this CombinedResult<T1, InnerEnvironmentDatabaseLogConfigFactory, T2, T3> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerEnvironmentDatabaseLogConfigFactory, T3, InnerEnvironmentDatabaseCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2, T3>(this CombinedResult<T1, T2, InnerEnvironmentDatabaseLogConfigFactory, T3> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerEnvironmentDatabaseLogConfigFactory, InnerEnvironmentDatabaseCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerEnvironmentDatabaseLogConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerEnvironmentDatabaseLogConfigFactory, T1, T2, T3, T4, InnerEnvironmentDatabaseCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2, T3, T4>(this CombinedResult<InnerEnvironmentDatabaseLogConfigFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerEnvironmentDatabaseLogConfigFactory, T2, T3, T4, InnerEnvironmentDatabaseCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2, T3, T4>(this CombinedResult<T1, InnerEnvironmentDatabaseLogConfigFactory, T2, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerEnvironmentDatabaseLogConfigFactory, T3, T4, InnerEnvironmentDatabaseCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerEnvironmentDatabaseLogConfigFactory, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerEnvironmentDatabaseLogConfigFactory, T4, InnerEnvironmentDatabaseCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerEnvironmentDatabaseLogConfigFactory, T4> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerEnvironmentDatabaseLogConfigFactory, InnerEnvironmentDatabaseCloudWatchLogsConfigFactory> WithCloudWatchLogsConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerEnvironmentDatabaseLogConfigFactory> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseCloudWatchLogsConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCloudWatchLogsConfig(combinedResult.T5, subFactoryAction).T2);
}
