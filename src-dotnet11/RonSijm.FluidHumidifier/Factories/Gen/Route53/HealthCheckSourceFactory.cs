// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Route53;

public class HealthCheckSourceFactory(string resourceName = null, Action<Humidifier.Route53.HealthCheckSource> factoryAction = null) : ResourceFactory<Humidifier.Route53.HealthCheckSource>(resourceName)
{

    internal InnerHealthCheckSourceHealthCheckSourceConfigFactory HealthCheckSourceConfigFactory { get; set; }

    protected override Humidifier.Route53.HealthCheckSource Create()
    {
        var healthCheckSourceResult = CreateHealthCheckSource();
        factoryAction?.Invoke(healthCheckSourceResult);

        return healthCheckSourceResult;
    }

    private Humidifier.Route53.HealthCheckSource CreateHealthCheckSource()
    {
        var healthCheckSourceResult = new Humidifier.Route53.HealthCheckSource
        {
            GivenName = InputResourceName,
        };

        return healthCheckSourceResult;
    }
    public override void CreateChildren(Humidifier.Route53.HealthCheckSource result)
    {
        base.CreateChildren(result);

        result.HealthCheckSourceConfig ??= HealthCheckSourceConfigFactory?.Build();
    }

} // End Of Class

public static class HealthCheckSourceFactoryExtensions
{
    public static CombinedResult<HealthCheckSourceFactory, InnerHealthCheckSourceHealthCheckSourceConfigFactory> WithHealthCheckSourceConfig(this HealthCheckSourceFactory parentFactory, Action<Humidifier.Route53.HealthCheckSourceTypes.HealthCheckSourceConfig> subFactoryAction = null)
    {
        parentFactory.HealthCheckSourceConfigFactory = new InnerHealthCheckSourceHealthCheckSourceConfigFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.HealthCheckSourceConfigFactory);
    }

    public static CombinedResult<HealthCheckSourceFactory, T1, InnerHealthCheckSourceHealthCheckSourceConfigFactory> WithHealthCheckSourceConfig<T1>(this CombinedResult<HealthCheckSourceFactory, T1> combinedResult, Action<Humidifier.Route53.HealthCheckSourceTypes.HealthCheckSourceConfig> subFactoryAction = null) => new (combinedResult, combinedResult, WithHealthCheckSourceConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, HealthCheckSourceFactory, InnerHealthCheckSourceHealthCheckSourceConfigFactory> WithHealthCheckSourceConfig<T1>(this CombinedResult<T1, HealthCheckSourceFactory> combinedResult, Action<Humidifier.Route53.HealthCheckSourceTypes.HealthCheckSourceConfig> subFactoryAction = null) => new (combinedResult, combinedResult, WithHealthCheckSourceConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<HealthCheckSourceFactory, T1, T2, InnerHealthCheckSourceHealthCheckSourceConfigFactory> WithHealthCheckSourceConfig<T1, T2>(this CombinedResult<HealthCheckSourceFactory, T1, T2> combinedResult, Action<Humidifier.Route53.HealthCheckSourceTypes.HealthCheckSourceConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithHealthCheckSourceConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, HealthCheckSourceFactory, T2, InnerHealthCheckSourceHealthCheckSourceConfigFactory> WithHealthCheckSourceConfig<T1, T2>(this CombinedResult<T1, HealthCheckSourceFactory, T2> combinedResult, Action<Humidifier.Route53.HealthCheckSourceTypes.HealthCheckSourceConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithHealthCheckSourceConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, HealthCheckSourceFactory, InnerHealthCheckSourceHealthCheckSourceConfigFactory> WithHealthCheckSourceConfig<T1, T2>(this CombinedResult<T1, T2, HealthCheckSourceFactory> combinedResult, Action<Humidifier.Route53.HealthCheckSourceTypes.HealthCheckSourceConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithHealthCheckSourceConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<HealthCheckSourceFactory, T1, T2, T3, InnerHealthCheckSourceHealthCheckSourceConfigFactory> WithHealthCheckSourceConfig<T1, T2, T3>(this CombinedResult<HealthCheckSourceFactory, T1, T2, T3> combinedResult, Action<Humidifier.Route53.HealthCheckSourceTypes.HealthCheckSourceConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithHealthCheckSourceConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, HealthCheckSourceFactory, T2, T3, InnerHealthCheckSourceHealthCheckSourceConfigFactory> WithHealthCheckSourceConfig<T1, T2, T3>(this CombinedResult<T1, HealthCheckSourceFactory, T2, T3> combinedResult, Action<Humidifier.Route53.HealthCheckSourceTypes.HealthCheckSourceConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithHealthCheckSourceConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, HealthCheckSourceFactory, T3, InnerHealthCheckSourceHealthCheckSourceConfigFactory> WithHealthCheckSourceConfig<T1, T2, T3>(this CombinedResult<T1, T2, HealthCheckSourceFactory, T3> combinedResult, Action<Humidifier.Route53.HealthCheckSourceTypes.HealthCheckSourceConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithHealthCheckSourceConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, HealthCheckSourceFactory, InnerHealthCheckSourceHealthCheckSourceConfigFactory> WithHealthCheckSourceConfig<T1, T2, T3>(this CombinedResult<T1, T2, T3, HealthCheckSourceFactory> combinedResult, Action<Humidifier.Route53.HealthCheckSourceTypes.HealthCheckSourceConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithHealthCheckSourceConfig(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<HealthCheckSourceFactory, T1, T2, T3, T4, InnerHealthCheckSourceHealthCheckSourceConfigFactory> WithHealthCheckSourceConfig<T1, T2, T3, T4>(this CombinedResult<HealthCheckSourceFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.Route53.HealthCheckSourceTypes.HealthCheckSourceConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithHealthCheckSourceConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, HealthCheckSourceFactory, T2, T3, T4, InnerHealthCheckSourceHealthCheckSourceConfigFactory> WithHealthCheckSourceConfig<T1, T2, T3, T4>(this CombinedResult<T1, HealthCheckSourceFactory, T2, T3, T4> combinedResult, Action<Humidifier.Route53.HealthCheckSourceTypes.HealthCheckSourceConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithHealthCheckSourceConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, HealthCheckSourceFactory, T3, T4, InnerHealthCheckSourceHealthCheckSourceConfigFactory> WithHealthCheckSourceConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, HealthCheckSourceFactory, T3, T4> combinedResult, Action<Humidifier.Route53.HealthCheckSourceTypes.HealthCheckSourceConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithHealthCheckSourceConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, HealthCheckSourceFactory, T4, InnerHealthCheckSourceHealthCheckSourceConfigFactory> WithHealthCheckSourceConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, HealthCheckSourceFactory, T4> combinedResult, Action<Humidifier.Route53.HealthCheckSourceTypes.HealthCheckSourceConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithHealthCheckSourceConfig(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, HealthCheckSourceFactory, InnerHealthCheckSourceHealthCheckSourceConfigFactory> WithHealthCheckSourceConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, HealthCheckSourceFactory> combinedResult, Action<Humidifier.Route53.HealthCheckSourceTypes.HealthCheckSourceConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithHealthCheckSourceConfig(combinedResult.T5, subFactoryAction).T2);
}
