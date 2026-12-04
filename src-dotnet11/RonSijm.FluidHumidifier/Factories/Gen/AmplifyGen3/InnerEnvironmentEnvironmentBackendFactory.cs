// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AmplifyGen3;

public class InnerEnvironmentEnvironmentBackendFactory(Action<Humidifier.AmplifyGen3.EnvironmentTypes.EnvironmentBackend> factoryAction = null) : SubResourceFactory<Humidifier.AmplifyGen3.EnvironmentTypes.EnvironmentBackend>
{

    internal InnerEnvironmentDatabaseConfigFactory DatabaseFactory { get; set; }

    internal InnerEnvironmentDatabaseLogConfigFactory DatabaseLogConfigFactory { get; set; }

    protected override Humidifier.AmplifyGen3.EnvironmentTypes.EnvironmentBackend Create()
    {
        var environmentBackendResult = CreateEnvironmentBackend();
        factoryAction?.Invoke(environmentBackendResult);

        return environmentBackendResult;
    }

    private Humidifier.AmplifyGen3.EnvironmentTypes.EnvironmentBackend CreateEnvironmentBackend()
    {
        var environmentBackendResult = new Humidifier.AmplifyGen3.EnvironmentTypes.EnvironmentBackend();

        return environmentBackendResult;
    }
    public override void CreateChildren(Humidifier.AmplifyGen3.EnvironmentTypes.EnvironmentBackend result)
    {
        base.CreateChildren(result);

        result.Database ??= DatabaseFactory?.Build();
        result.DatabaseLogConfig ??= DatabaseLogConfigFactory?.Build();
    }

} // End Of Class

public static class InnerEnvironmentEnvironmentBackendFactoryExtensions
{
    public static CombinedResult<InnerEnvironmentEnvironmentBackendFactory, InnerEnvironmentDatabaseConfigFactory> WithDatabase(this InnerEnvironmentEnvironmentBackendFactory parentFactory, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseConfig> subFactoryAction = null)
    {
        parentFactory.DatabaseFactory = new InnerEnvironmentDatabaseConfigFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.DatabaseFactory);
    }

    public static CombinedResult<InnerEnvironmentEnvironmentBackendFactory, InnerEnvironmentDatabaseLogConfigFactory> WithDatabaseLogConfig(this InnerEnvironmentEnvironmentBackendFactory parentFactory, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseLogConfig> subFactoryAction = null)
    {
        parentFactory.DatabaseLogConfigFactory = new InnerEnvironmentDatabaseLogConfigFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.DatabaseLogConfigFactory);
    }

    public static CombinedResult<InnerEnvironmentEnvironmentBackendFactory, T1, InnerEnvironmentDatabaseConfigFactory> WithDatabase<T1>(this CombinedResult<InnerEnvironmentEnvironmentBackendFactory, T1> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseConfig> subFactoryAction = null) => new (combinedResult, combinedResult, WithDatabase(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerEnvironmentEnvironmentBackendFactory, InnerEnvironmentDatabaseConfigFactory> WithDatabase<T1>(this CombinedResult<T1, InnerEnvironmentEnvironmentBackendFactory> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseConfig> subFactoryAction = null) => new (combinedResult, combinedResult, WithDatabase(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerEnvironmentEnvironmentBackendFactory, T1, T2, InnerEnvironmentDatabaseConfigFactory> WithDatabase<T1, T2>(this CombinedResult<InnerEnvironmentEnvironmentBackendFactory, T1, T2> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithDatabase(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerEnvironmentEnvironmentBackendFactory, T2, InnerEnvironmentDatabaseConfigFactory> WithDatabase<T1, T2>(this CombinedResult<T1, InnerEnvironmentEnvironmentBackendFactory, T2> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithDatabase(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerEnvironmentEnvironmentBackendFactory, InnerEnvironmentDatabaseConfigFactory> WithDatabase<T1, T2>(this CombinedResult<T1, T2, InnerEnvironmentEnvironmentBackendFactory> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithDatabase(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerEnvironmentEnvironmentBackendFactory, T1, T2, T3, InnerEnvironmentDatabaseConfigFactory> WithDatabase<T1, T2, T3>(this CombinedResult<InnerEnvironmentEnvironmentBackendFactory, T1, T2, T3> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithDatabase(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerEnvironmentEnvironmentBackendFactory, T2, T3, InnerEnvironmentDatabaseConfigFactory> WithDatabase<T1, T2, T3>(this CombinedResult<T1, InnerEnvironmentEnvironmentBackendFactory, T2, T3> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithDatabase(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerEnvironmentEnvironmentBackendFactory, T3, InnerEnvironmentDatabaseConfigFactory> WithDatabase<T1, T2, T3>(this CombinedResult<T1, T2, InnerEnvironmentEnvironmentBackendFactory, T3> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithDatabase(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerEnvironmentEnvironmentBackendFactory, InnerEnvironmentDatabaseConfigFactory> WithDatabase<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerEnvironmentEnvironmentBackendFactory> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithDatabase(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerEnvironmentEnvironmentBackendFactory, T1, T2, T3, T4, InnerEnvironmentDatabaseConfigFactory> WithDatabase<T1, T2, T3, T4>(this CombinedResult<InnerEnvironmentEnvironmentBackendFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDatabase(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerEnvironmentEnvironmentBackendFactory, T2, T3, T4, InnerEnvironmentDatabaseConfigFactory> WithDatabase<T1, T2, T3, T4>(this CombinedResult<T1, InnerEnvironmentEnvironmentBackendFactory, T2, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDatabase(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerEnvironmentEnvironmentBackendFactory, T3, T4, InnerEnvironmentDatabaseConfigFactory> WithDatabase<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerEnvironmentEnvironmentBackendFactory, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDatabase(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerEnvironmentEnvironmentBackendFactory, T4, InnerEnvironmentDatabaseConfigFactory> WithDatabase<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerEnvironmentEnvironmentBackendFactory, T4> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDatabase(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerEnvironmentEnvironmentBackendFactory, InnerEnvironmentDatabaseConfigFactory> WithDatabase<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerEnvironmentEnvironmentBackendFactory> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDatabase(combinedResult.T5, subFactoryAction).T2);
    public static CombinedResult<InnerEnvironmentEnvironmentBackendFactory, T1, InnerEnvironmentDatabaseLogConfigFactory> WithDatabaseLogConfig<T1>(this CombinedResult<InnerEnvironmentEnvironmentBackendFactory, T1> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseLogConfig> subFactoryAction = null) => new (combinedResult, combinedResult, WithDatabaseLogConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerEnvironmentEnvironmentBackendFactory, InnerEnvironmentDatabaseLogConfigFactory> WithDatabaseLogConfig<T1>(this CombinedResult<T1, InnerEnvironmentEnvironmentBackendFactory> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseLogConfig> subFactoryAction = null) => new (combinedResult, combinedResult, WithDatabaseLogConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerEnvironmentEnvironmentBackendFactory, T1, T2, InnerEnvironmentDatabaseLogConfigFactory> WithDatabaseLogConfig<T1, T2>(this CombinedResult<InnerEnvironmentEnvironmentBackendFactory, T1, T2> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseLogConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithDatabaseLogConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerEnvironmentEnvironmentBackendFactory, T2, InnerEnvironmentDatabaseLogConfigFactory> WithDatabaseLogConfig<T1, T2>(this CombinedResult<T1, InnerEnvironmentEnvironmentBackendFactory, T2> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseLogConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithDatabaseLogConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerEnvironmentEnvironmentBackendFactory, InnerEnvironmentDatabaseLogConfigFactory> WithDatabaseLogConfig<T1, T2>(this CombinedResult<T1, T2, InnerEnvironmentEnvironmentBackendFactory> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseLogConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithDatabaseLogConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerEnvironmentEnvironmentBackendFactory, T1, T2, T3, InnerEnvironmentDatabaseLogConfigFactory> WithDatabaseLogConfig<T1, T2, T3>(this CombinedResult<InnerEnvironmentEnvironmentBackendFactory, T1, T2, T3> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseLogConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithDatabaseLogConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerEnvironmentEnvironmentBackendFactory, T2, T3, InnerEnvironmentDatabaseLogConfigFactory> WithDatabaseLogConfig<T1, T2, T3>(this CombinedResult<T1, InnerEnvironmentEnvironmentBackendFactory, T2, T3> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseLogConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithDatabaseLogConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerEnvironmentEnvironmentBackendFactory, T3, InnerEnvironmentDatabaseLogConfigFactory> WithDatabaseLogConfig<T1, T2, T3>(this CombinedResult<T1, T2, InnerEnvironmentEnvironmentBackendFactory, T3> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseLogConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithDatabaseLogConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerEnvironmentEnvironmentBackendFactory, InnerEnvironmentDatabaseLogConfigFactory> WithDatabaseLogConfig<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerEnvironmentEnvironmentBackendFactory> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseLogConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithDatabaseLogConfig(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerEnvironmentEnvironmentBackendFactory, T1, T2, T3, T4, InnerEnvironmentDatabaseLogConfigFactory> WithDatabaseLogConfig<T1, T2, T3, T4>(this CombinedResult<InnerEnvironmentEnvironmentBackendFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseLogConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDatabaseLogConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerEnvironmentEnvironmentBackendFactory, T2, T3, T4, InnerEnvironmentDatabaseLogConfigFactory> WithDatabaseLogConfig<T1, T2, T3, T4>(this CombinedResult<T1, InnerEnvironmentEnvironmentBackendFactory, T2, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseLogConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDatabaseLogConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerEnvironmentEnvironmentBackendFactory, T3, T4, InnerEnvironmentDatabaseLogConfigFactory> WithDatabaseLogConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerEnvironmentEnvironmentBackendFactory, T3, T4> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseLogConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDatabaseLogConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerEnvironmentEnvironmentBackendFactory, T4, InnerEnvironmentDatabaseLogConfigFactory> WithDatabaseLogConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerEnvironmentEnvironmentBackendFactory, T4> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseLogConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDatabaseLogConfig(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerEnvironmentEnvironmentBackendFactory, InnerEnvironmentDatabaseLogConfigFactory> WithDatabaseLogConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerEnvironmentEnvironmentBackendFactory> combinedResult, Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseLogConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithDatabaseLogConfig(combinedResult.T5, subFactoryAction).T2);
}
