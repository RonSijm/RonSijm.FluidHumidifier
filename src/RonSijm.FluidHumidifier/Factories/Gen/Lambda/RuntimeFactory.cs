// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Lambda;

public class RuntimeFactory(string resourceName = null, Action<Humidifier.Lambda.Runtime> factoryAction = null) : ResourceFactory<Humidifier.Lambda.Runtime>(resourceName)
{

    internal InnerRuntimeReleaseLifecycleFactory ReleaseLifecycleFactory { get; set; }

    protected override Humidifier.Lambda.Runtime Create()
    {
        var runtimeResult = CreateRuntime();
        factoryAction?.Invoke(runtimeResult);

        return runtimeResult;
    }

    private Humidifier.Lambda.Runtime CreateRuntime()
    {
        var runtimeResult = new Humidifier.Lambda.Runtime
        {
            GivenName = InputResourceName,
        };

        return runtimeResult;
    }
    public override void CreateChildren(Humidifier.Lambda.Runtime result)
    {
        base.CreateChildren(result);

        result.ReleaseLifecycle ??= ReleaseLifecycleFactory?.Build();
    }

} // End Of Class

public static class RuntimeFactoryExtensions
{
    public static CombinedResult<RuntimeFactory, InnerRuntimeReleaseLifecycleFactory> WithReleaseLifecycle(this RuntimeFactory parentFactory, Action<Humidifier.Lambda.RuntimeTypes.ReleaseLifecycle> subFactoryAction = null)
    {
        parentFactory.ReleaseLifecycleFactory = new InnerRuntimeReleaseLifecycleFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.ReleaseLifecycleFactory);
    }

    public static CombinedResult<RuntimeFactory, T1, InnerRuntimeReleaseLifecycleFactory> WithReleaseLifecycle<T1>(this CombinedResult<RuntimeFactory, T1> combinedResult, Action<Humidifier.Lambda.RuntimeTypes.ReleaseLifecycle> subFactoryAction = null) => new (combinedResult, combinedResult, WithReleaseLifecycle(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, RuntimeFactory, InnerRuntimeReleaseLifecycleFactory> WithReleaseLifecycle<T1>(this CombinedResult<T1, RuntimeFactory> combinedResult, Action<Humidifier.Lambda.RuntimeTypes.ReleaseLifecycle> subFactoryAction = null) => new (combinedResult, combinedResult, WithReleaseLifecycle(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<RuntimeFactory, T1, T2, InnerRuntimeReleaseLifecycleFactory> WithReleaseLifecycle<T1, T2>(this CombinedResult<RuntimeFactory, T1, T2> combinedResult, Action<Humidifier.Lambda.RuntimeTypes.ReleaseLifecycle> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithReleaseLifecycle(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, RuntimeFactory, T2, InnerRuntimeReleaseLifecycleFactory> WithReleaseLifecycle<T1, T2>(this CombinedResult<T1, RuntimeFactory, T2> combinedResult, Action<Humidifier.Lambda.RuntimeTypes.ReleaseLifecycle> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithReleaseLifecycle(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, RuntimeFactory, InnerRuntimeReleaseLifecycleFactory> WithReleaseLifecycle<T1, T2>(this CombinedResult<T1, T2, RuntimeFactory> combinedResult, Action<Humidifier.Lambda.RuntimeTypes.ReleaseLifecycle> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithReleaseLifecycle(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<RuntimeFactory, T1, T2, T3, InnerRuntimeReleaseLifecycleFactory> WithReleaseLifecycle<T1, T2, T3>(this CombinedResult<RuntimeFactory, T1, T2, T3> combinedResult, Action<Humidifier.Lambda.RuntimeTypes.ReleaseLifecycle> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithReleaseLifecycle(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, RuntimeFactory, T2, T3, InnerRuntimeReleaseLifecycleFactory> WithReleaseLifecycle<T1, T2, T3>(this CombinedResult<T1, RuntimeFactory, T2, T3> combinedResult, Action<Humidifier.Lambda.RuntimeTypes.ReleaseLifecycle> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithReleaseLifecycle(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, RuntimeFactory, T3, InnerRuntimeReleaseLifecycleFactory> WithReleaseLifecycle<T1, T2, T3>(this CombinedResult<T1, T2, RuntimeFactory, T3> combinedResult, Action<Humidifier.Lambda.RuntimeTypes.ReleaseLifecycle> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithReleaseLifecycle(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, RuntimeFactory, InnerRuntimeReleaseLifecycleFactory> WithReleaseLifecycle<T1, T2, T3>(this CombinedResult<T1, T2, T3, RuntimeFactory> combinedResult, Action<Humidifier.Lambda.RuntimeTypes.ReleaseLifecycle> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithReleaseLifecycle(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<RuntimeFactory, T1, T2, T3, T4, InnerRuntimeReleaseLifecycleFactory> WithReleaseLifecycle<T1, T2, T3, T4>(this CombinedResult<RuntimeFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.Lambda.RuntimeTypes.ReleaseLifecycle> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithReleaseLifecycle(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, RuntimeFactory, T2, T3, T4, InnerRuntimeReleaseLifecycleFactory> WithReleaseLifecycle<T1, T2, T3, T4>(this CombinedResult<T1, RuntimeFactory, T2, T3, T4> combinedResult, Action<Humidifier.Lambda.RuntimeTypes.ReleaseLifecycle> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithReleaseLifecycle(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, RuntimeFactory, T3, T4, InnerRuntimeReleaseLifecycleFactory> WithReleaseLifecycle<T1, T2, T3, T4>(this CombinedResult<T1, T2, RuntimeFactory, T3, T4> combinedResult, Action<Humidifier.Lambda.RuntimeTypes.ReleaseLifecycle> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithReleaseLifecycle(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, RuntimeFactory, T4, InnerRuntimeReleaseLifecycleFactory> WithReleaseLifecycle<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, RuntimeFactory, T4> combinedResult, Action<Humidifier.Lambda.RuntimeTypes.ReleaseLifecycle> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithReleaseLifecycle(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, RuntimeFactory, InnerRuntimeReleaseLifecycleFactory> WithReleaseLifecycle<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, RuntimeFactory> combinedResult, Action<Humidifier.Lambda.RuntimeTypes.ReleaseLifecycle> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithReleaseLifecycle(combinedResult.T5, subFactoryAction).T2);
}
