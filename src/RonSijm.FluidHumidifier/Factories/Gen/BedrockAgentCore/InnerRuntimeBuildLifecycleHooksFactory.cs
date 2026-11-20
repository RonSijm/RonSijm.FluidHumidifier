// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.BedrockAgentCore;

public class InnerRuntimeBuildLifecycleHooksFactory(Action<Humidifier.BedrockAgentCore.RuntimeTypes.BuildLifecycleHooks> factoryAction = null) : SubResourceFactory<Humidifier.BedrockAgentCore.RuntimeTypes.BuildLifecycleHooks>
{

    internal InnerRuntimeLifecycleHookFactory WarmupFactory { get; set; }

    protected override Humidifier.BedrockAgentCore.RuntimeTypes.BuildLifecycleHooks Create()
    {
        var buildLifecycleHooksResult = CreateBuildLifecycleHooks();
        factoryAction?.Invoke(buildLifecycleHooksResult);

        return buildLifecycleHooksResult;
    }

    private Humidifier.BedrockAgentCore.RuntimeTypes.BuildLifecycleHooks CreateBuildLifecycleHooks()
    {
        var buildLifecycleHooksResult = new Humidifier.BedrockAgentCore.RuntimeTypes.BuildLifecycleHooks();

        return buildLifecycleHooksResult;
    }
    public override void CreateChildren(Humidifier.BedrockAgentCore.RuntimeTypes.BuildLifecycleHooks result)
    {
        base.CreateChildren(result);

        result.Warmup ??= WarmupFactory?.Build();
    }

} // End Of Class

public static class InnerRuntimeBuildLifecycleHooksFactoryExtensions
{
    public static CombinedResult<InnerRuntimeBuildLifecycleHooksFactory, InnerRuntimeLifecycleHookFactory> WithWarmup(this InnerRuntimeBuildLifecycleHooksFactory parentFactory, Action<Humidifier.BedrockAgentCore.RuntimeTypes.LifecycleHook> subFactoryAction = null)
    {
        parentFactory.WarmupFactory = new InnerRuntimeLifecycleHookFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.WarmupFactory);
    }

    public static CombinedResult<InnerRuntimeBuildLifecycleHooksFactory, T1, InnerRuntimeLifecycleHookFactory> WithWarmup<T1>(this CombinedResult<InnerRuntimeBuildLifecycleHooksFactory, T1> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.LifecycleHook> subFactoryAction = null) => new (combinedResult, combinedResult, WithWarmup(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerRuntimeBuildLifecycleHooksFactory, InnerRuntimeLifecycleHookFactory> WithWarmup<T1>(this CombinedResult<T1, InnerRuntimeBuildLifecycleHooksFactory> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.LifecycleHook> subFactoryAction = null) => new (combinedResult, combinedResult, WithWarmup(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerRuntimeBuildLifecycleHooksFactory, T1, T2, InnerRuntimeLifecycleHookFactory> WithWarmup<T1, T2>(this CombinedResult<InnerRuntimeBuildLifecycleHooksFactory, T1, T2> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.LifecycleHook> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithWarmup(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerRuntimeBuildLifecycleHooksFactory, T2, InnerRuntimeLifecycleHookFactory> WithWarmup<T1, T2>(this CombinedResult<T1, InnerRuntimeBuildLifecycleHooksFactory, T2> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.LifecycleHook> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithWarmup(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerRuntimeBuildLifecycleHooksFactory, InnerRuntimeLifecycleHookFactory> WithWarmup<T1, T2>(this CombinedResult<T1, T2, InnerRuntimeBuildLifecycleHooksFactory> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.LifecycleHook> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithWarmup(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerRuntimeBuildLifecycleHooksFactory, T1, T2, T3, InnerRuntimeLifecycleHookFactory> WithWarmup<T1, T2, T3>(this CombinedResult<InnerRuntimeBuildLifecycleHooksFactory, T1, T2, T3> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.LifecycleHook> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithWarmup(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerRuntimeBuildLifecycleHooksFactory, T2, T3, InnerRuntimeLifecycleHookFactory> WithWarmup<T1, T2, T3>(this CombinedResult<T1, InnerRuntimeBuildLifecycleHooksFactory, T2, T3> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.LifecycleHook> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithWarmup(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerRuntimeBuildLifecycleHooksFactory, T3, InnerRuntimeLifecycleHookFactory> WithWarmup<T1, T2, T3>(this CombinedResult<T1, T2, InnerRuntimeBuildLifecycleHooksFactory, T3> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.LifecycleHook> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithWarmup(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerRuntimeBuildLifecycleHooksFactory, InnerRuntimeLifecycleHookFactory> WithWarmup<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerRuntimeBuildLifecycleHooksFactory> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.LifecycleHook> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithWarmup(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerRuntimeBuildLifecycleHooksFactory, T1, T2, T3, T4, InnerRuntimeLifecycleHookFactory> WithWarmup<T1, T2, T3, T4>(this CombinedResult<InnerRuntimeBuildLifecycleHooksFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.LifecycleHook> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithWarmup(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerRuntimeBuildLifecycleHooksFactory, T2, T3, T4, InnerRuntimeLifecycleHookFactory> WithWarmup<T1, T2, T3, T4>(this CombinedResult<T1, InnerRuntimeBuildLifecycleHooksFactory, T2, T3, T4> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.LifecycleHook> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithWarmup(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerRuntimeBuildLifecycleHooksFactory, T3, T4, InnerRuntimeLifecycleHookFactory> WithWarmup<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerRuntimeBuildLifecycleHooksFactory, T3, T4> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.LifecycleHook> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithWarmup(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerRuntimeBuildLifecycleHooksFactory, T4, InnerRuntimeLifecycleHookFactory> WithWarmup<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerRuntimeBuildLifecycleHooksFactory, T4> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.LifecycleHook> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithWarmup(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerRuntimeBuildLifecycleHooksFactory, InnerRuntimeLifecycleHookFactory> WithWarmup<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerRuntimeBuildLifecycleHooksFactory> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.LifecycleHook> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithWarmup(combinedResult.T5, subFactoryAction).T2);
}
