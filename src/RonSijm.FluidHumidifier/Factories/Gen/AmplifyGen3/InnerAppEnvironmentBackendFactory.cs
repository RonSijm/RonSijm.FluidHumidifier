// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AmplifyGen3;

public class InnerAppEnvironmentBackendFactory(Action<Humidifier.AmplifyGen3.AppTypes.EnvironmentBackend> factoryAction = null) : SubResourceFactory<Humidifier.AmplifyGen3.AppTypes.EnvironmentBackend>
{

    internal InnerAppDatabaseConfigFactory DatabaseFactory { get; set; }

    internal InnerAppDatabaseLogConfigFactory DatabaseLogConfigFactory { get; set; }

    protected override Humidifier.AmplifyGen3.AppTypes.EnvironmentBackend Create()
    {
        var environmentBackendResult = CreateEnvironmentBackend();
        factoryAction?.Invoke(environmentBackendResult);

        return environmentBackendResult;
    }

    private Humidifier.AmplifyGen3.AppTypes.EnvironmentBackend CreateEnvironmentBackend()
    {
        var environmentBackendResult = new Humidifier.AmplifyGen3.AppTypes.EnvironmentBackend();

        return environmentBackendResult;
    }
    public override void CreateChildren(Humidifier.AmplifyGen3.AppTypes.EnvironmentBackend result)
    {
        base.CreateChildren(result);

        result.Database ??= DatabaseFactory?.Build();
        result.DatabaseLogConfig ??= DatabaseLogConfigFactory?.Build();
    }

} // End Of Class

public static class InnerAppEnvironmentBackendFactoryExtensions
{
    public static CombinedResult<InnerAppEnvironmentBackendFactory, InnerAppDatabaseConfigFactory> WithDatabase(this InnerAppEnvironmentBackendFactory parentFactory, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseConfig> subFactoryAction = null)
    {
        parentFactory.DatabaseFactory = new InnerAppDatabaseConfigFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.DatabaseFactory);
    }

    public static CombinedResult<InnerAppEnvironmentBackendFactory, InnerAppDatabaseLogConfigFactory> WithDatabaseLogConfig(this InnerAppEnvironmentBackendFactory parentFactory, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseLogConfig> subFactoryAction = null)
    {
        parentFactory.DatabaseLogConfigFactory = new InnerAppDatabaseLogConfigFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.DatabaseLogConfigFactory);
    }

    public static CombinedResult<InnerAppEnvironmentBackendFactory, T1, InnerAppDatabaseConfigFactory> WithDatabase<T1>(this CombinedResult<InnerAppEnvironmentBackendFactory, T1> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseConfig> subFactoryAction = null) => new (combinedResult, combinedResult, WithDatabase(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAppEnvironmentBackendFactory, InnerAppDatabaseConfigFactory> WithDatabase<T1>(this CombinedResult<T1, InnerAppEnvironmentBackendFactory> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseConfig> subFactoryAction = null) => new (combinedResult, combinedResult, WithDatabase(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerAppEnvironmentBackendFactory, T1, T2, InnerAppDatabaseConfigFactory> WithDatabase<T1, T2>(this CombinedResult<InnerAppEnvironmentBackendFactory, T1, T2> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithDatabase(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAppEnvironmentBackendFactory, T2, InnerAppDatabaseConfigFactory> WithDatabase<T1, T2>(this CombinedResult<T1, InnerAppEnvironmentBackendFactory, T2> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithDatabase(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAppEnvironmentBackendFactory, InnerAppDatabaseConfigFactory> WithDatabase<T1, T2>(this CombinedResult<T1, T2, InnerAppEnvironmentBackendFactory> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithDatabase(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerAppEnvironmentBackendFactory, T1, T2, T3, InnerAppDatabaseConfigFactory> WithDatabase<T1, T2, T3>(this CombinedResult<InnerAppEnvironmentBackendFactory, T1, T2, T3> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithDatabase(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAppEnvironmentBackendFactory, T2, T3, InnerAppDatabaseConfigFactory> WithDatabase<T1, T2, T3>(this CombinedResult<T1, InnerAppEnvironmentBackendFactory, T2, T3> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithDatabase(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAppEnvironmentBackendFactory, T3, InnerAppDatabaseConfigFactory> WithDatabase<T1, T2, T3>(this CombinedResult<T1, T2, InnerAppEnvironmentBackendFactory, T3> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithDatabase(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAppEnvironmentBackendFactory, InnerAppDatabaseConfigFactory> WithDatabase<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerAppEnvironmentBackendFactory> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithDatabase(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerAppEnvironmentBackendFactory, T1, T2, T3, T4, InnerAppDatabaseConfigFactory> WithDatabase<T1, T2, T3, T4>(this CombinedResult<InnerAppEnvironmentBackendFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDatabase(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAppEnvironmentBackendFactory, T2, T3, T4, InnerAppDatabaseConfigFactory> WithDatabase<T1, T2, T3, T4>(this CombinedResult<T1, InnerAppEnvironmentBackendFactory, T2, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDatabase(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAppEnvironmentBackendFactory, T3, T4, InnerAppDatabaseConfigFactory> WithDatabase<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerAppEnvironmentBackendFactory, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDatabase(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAppEnvironmentBackendFactory, T4, InnerAppDatabaseConfigFactory> WithDatabase<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerAppEnvironmentBackendFactory, T4> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDatabase(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerAppEnvironmentBackendFactory, InnerAppDatabaseConfigFactory> WithDatabase<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerAppEnvironmentBackendFactory> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDatabase(combinedResult.T5, subFactoryAction).T2);
    public static CombinedResult<InnerAppEnvironmentBackendFactory, T1, InnerAppDatabaseLogConfigFactory> WithDatabaseLogConfig<T1>(this CombinedResult<InnerAppEnvironmentBackendFactory, T1> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseLogConfig> subFactoryAction = null) => new (combinedResult, combinedResult, WithDatabaseLogConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAppEnvironmentBackendFactory, InnerAppDatabaseLogConfigFactory> WithDatabaseLogConfig<T1>(this CombinedResult<T1, InnerAppEnvironmentBackendFactory> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseLogConfig> subFactoryAction = null) => new (combinedResult, combinedResult, WithDatabaseLogConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerAppEnvironmentBackendFactory, T1, T2, InnerAppDatabaseLogConfigFactory> WithDatabaseLogConfig<T1, T2>(this CombinedResult<InnerAppEnvironmentBackendFactory, T1, T2> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseLogConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithDatabaseLogConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAppEnvironmentBackendFactory, T2, InnerAppDatabaseLogConfigFactory> WithDatabaseLogConfig<T1, T2>(this CombinedResult<T1, InnerAppEnvironmentBackendFactory, T2> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseLogConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithDatabaseLogConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAppEnvironmentBackendFactory, InnerAppDatabaseLogConfigFactory> WithDatabaseLogConfig<T1, T2>(this CombinedResult<T1, T2, InnerAppEnvironmentBackendFactory> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseLogConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithDatabaseLogConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerAppEnvironmentBackendFactory, T1, T2, T3, InnerAppDatabaseLogConfigFactory> WithDatabaseLogConfig<T1, T2, T3>(this CombinedResult<InnerAppEnvironmentBackendFactory, T1, T2, T3> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseLogConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithDatabaseLogConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAppEnvironmentBackendFactory, T2, T3, InnerAppDatabaseLogConfigFactory> WithDatabaseLogConfig<T1, T2, T3>(this CombinedResult<T1, InnerAppEnvironmentBackendFactory, T2, T3> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseLogConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithDatabaseLogConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAppEnvironmentBackendFactory, T3, InnerAppDatabaseLogConfigFactory> WithDatabaseLogConfig<T1, T2, T3>(this CombinedResult<T1, T2, InnerAppEnvironmentBackendFactory, T3> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseLogConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithDatabaseLogConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAppEnvironmentBackendFactory, InnerAppDatabaseLogConfigFactory> WithDatabaseLogConfig<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerAppEnvironmentBackendFactory> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseLogConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithDatabaseLogConfig(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerAppEnvironmentBackendFactory, T1, T2, T3, T4, InnerAppDatabaseLogConfigFactory> WithDatabaseLogConfig<T1, T2, T3, T4>(this CombinedResult<InnerAppEnvironmentBackendFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseLogConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDatabaseLogConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAppEnvironmentBackendFactory, T2, T3, T4, InnerAppDatabaseLogConfigFactory> WithDatabaseLogConfig<T1, T2, T3, T4>(this CombinedResult<T1, InnerAppEnvironmentBackendFactory, T2, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseLogConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDatabaseLogConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAppEnvironmentBackendFactory, T3, T4, InnerAppDatabaseLogConfigFactory> WithDatabaseLogConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerAppEnvironmentBackendFactory, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseLogConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDatabaseLogConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAppEnvironmentBackendFactory, T4, InnerAppDatabaseLogConfigFactory> WithDatabaseLogConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerAppEnvironmentBackendFactory, T4> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseLogConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDatabaseLogConfig(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerAppEnvironmentBackendFactory, InnerAppDatabaseLogConfigFactory> WithDatabaseLogConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerAppEnvironmentBackendFactory> combinedResult, Action<Humidifier.AmplifyGen3.AppTypes.DatabaseLogConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDatabaseLogConfig(combinedResult.T5, subFactoryAction).T2);
}
