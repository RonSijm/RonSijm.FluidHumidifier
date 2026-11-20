// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Lambda;

public class RuntimeAliasFactory(string resourceName = null, Action<Humidifier.Lambda.RuntimeAlias> factoryAction = null) : ResourceFactory<Humidifier.Lambda.RuntimeAlias>(resourceName)
{

    internal InnerRuntimeAliasReleaseLifecycleFactory ReleaseLifecycleFactory { get; set; }

    protected override Humidifier.Lambda.RuntimeAlias Create()
    {
        var runtimeAliasResult = CreateRuntimeAlias();
        factoryAction?.Invoke(runtimeAliasResult);

        return runtimeAliasResult;
    }

    private Humidifier.Lambda.RuntimeAlias CreateRuntimeAlias()
    {
        var runtimeAliasResult = new Humidifier.Lambda.RuntimeAlias
        {
            GivenName = InputResourceName,
        };

        return runtimeAliasResult;
    }
    public override void CreateChildren(Humidifier.Lambda.RuntimeAlias result)
    {
        base.CreateChildren(result);

        result.ReleaseLifecycle ??= ReleaseLifecycleFactory?.Build();
    }

} // End Of Class

public static class RuntimeAliasFactoryExtensions
{
    public static CombinedResult<RuntimeAliasFactory, InnerRuntimeAliasReleaseLifecycleFactory> WithReleaseLifecycle(this RuntimeAliasFactory parentFactory, Action<Humidifier.Lambda.RuntimeAliasTypes.ReleaseLifecycle> subFactoryAction = null)
    {
        parentFactory.ReleaseLifecycleFactory = new InnerRuntimeAliasReleaseLifecycleFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.ReleaseLifecycleFactory);
    }

    public static CombinedResult<RuntimeAliasFactory, T1, InnerRuntimeAliasReleaseLifecycleFactory> WithReleaseLifecycle<T1>(this CombinedResult<RuntimeAliasFactory, T1> combinedResult, Action<Humidifier.Lambda.RuntimeAliasTypes.ReleaseLifecycle> subFactoryAction = null) => new (combinedResult, combinedResult, WithReleaseLifecycle(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, RuntimeAliasFactory, InnerRuntimeAliasReleaseLifecycleFactory> WithReleaseLifecycle<T1>(this CombinedResult<T1, RuntimeAliasFactory> combinedResult, Action<Humidifier.Lambda.RuntimeAliasTypes.ReleaseLifecycle> subFactoryAction = null) => new (combinedResult, combinedResult, WithReleaseLifecycle(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<RuntimeAliasFactory, T1, T2, InnerRuntimeAliasReleaseLifecycleFactory> WithReleaseLifecycle<T1, T2>(this CombinedResult<RuntimeAliasFactory, T1, T2> combinedResult, Action<Humidifier.Lambda.RuntimeAliasTypes.ReleaseLifecycle> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithReleaseLifecycle(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, RuntimeAliasFactory, T2, InnerRuntimeAliasReleaseLifecycleFactory> WithReleaseLifecycle<T1, T2>(this CombinedResult<T1, RuntimeAliasFactory, T2> combinedResult, Action<Humidifier.Lambda.RuntimeAliasTypes.ReleaseLifecycle> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithReleaseLifecycle(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, RuntimeAliasFactory, InnerRuntimeAliasReleaseLifecycleFactory> WithReleaseLifecycle<T1, T2>(this CombinedResult<T1, T2, RuntimeAliasFactory> combinedResult, Action<Humidifier.Lambda.RuntimeAliasTypes.ReleaseLifecycle> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithReleaseLifecycle(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<RuntimeAliasFactory, T1, T2, T3, InnerRuntimeAliasReleaseLifecycleFactory> WithReleaseLifecycle<T1, T2, T3>(this CombinedResult<RuntimeAliasFactory, T1, T2, T3> combinedResult, Action<Humidifier.Lambda.RuntimeAliasTypes.ReleaseLifecycle> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithReleaseLifecycle(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, RuntimeAliasFactory, T2, T3, InnerRuntimeAliasReleaseLifecycleFactory> WithReleaseLifecycle<T1, T2, T3>(this CombinedResult<T1, RuntimeAliasFactory, T2, T3> combinedResult, Action<Humidifier.Lambda.RuntimeAliasTypes.ReleaseLifecycle> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithReleaseLifecycle(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, RuntimeAliasFactory, T3, InnerRuntimeAliasReleaseLifecycleFactory> WithReleaseLifecycle<T1, T2, T3>(this CombinedResult<T1, T2, RuntimeAliasFactory, T3> combinedResult, Action<Humidifier.Lambda.RuntimeAliasTypes.ReleaseLifecycle> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithReleaseLifecycle(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, RuntimeAliasFactory, InnerRuntimeAliasReleaseLifecycleFactory> WithReleaseLifecycle<T1, T2, T3>(this CombinedResult<T1, T2, T3, RuntimeAliasFactory> combinedResult, Action<Humidifier.Lambda.RuntimeAliasTypes.ReleaseLifecycle> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithReleaseLifecycle(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<RuntimeAliasFactory, T1, T2, T3, T4, InnerRuntimeAliasReleaseLifecycleFactory> WithReleaseLifecycle<T1, T2, T3, T4>(this CombinedResult<RuntimeAliasFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.Lambda.RuntimeAliasTypes.ReleaseLifecycle> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithReleaseLifecycle(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, RuntimeAliasFactory, T2, T3, T4, InnerRuntimeAliasReleaseLifecycleFactory> WithReleaseLifecycle<T1, T2, T3, T4>(this CombinedResult<T1, RuntimeAliasFactory, T2, T3, T4> combinedResult, Action<Humidifier.Lambda.RuntimeAliasTypes.ReleaseLifecycle> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithReleaseLifecycle(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, RuntimeAliasFactory, T3, T4, InnerRuntimeAliasReleaseLifecycleFactory> WithReleaseLifecycle<T1, T2, T3, T4>(this CombinedResult<T1, T2, RuntimeAliasFactory, T3, T4> combinedResult, Action<Humidifier.Lambda.RuntimeAliasTypes.ReleaseLifecycle> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithReleaseLifecycle(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, RuntimeAliasFactory, T4, InnerRuntimeAliasReleaseLifecycleFactory> WithReleaseLifecycle<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, RuntimeAliasFactory, T4> combinedResult, Action<Humidifier.Lambda.RuntimeAliasTypes.ReleaseLifecycle> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithReleaseLifecycle(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, RuntimeAliasFactory, InnerRuntimeAliasReleaseLifecycleFactory> WithReleaseLifecycle<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, RuntimeAliasFactory> combinedResult, Action<Humidifier.Lambda.RuntimeAliasTypes.ReleaseLifecycle> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithReleaseLifecycle(combinedResult.T5, subFactoryAction).T2);
}
