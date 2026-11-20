// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.BedrockAgentCore;

public class InnerRuntimeLifecycleHookFactory(Action<Humidifier.BedrockAgentCore.RuntimeTypes.LifecycleHook> factoryAction = null) : SubResourceFactory<Humidifier.BedrockAgentCore.RuntimeTypes.LifecycleHook>
{

    internal InnerRuntimeLifecycleHookActionFactory ActionFactory { get; set; }

    protected override Humidifier.BedrockAgentCore.RuntimeTypes.LifecycleHook Create()
    {
        var lifecycleHookResult = CreateLifecycleHook();
        factoryAction?.Invoke(lifecycleHookResult);

        return lifecycleHookResult;
    }

    private Humidifier.BedrockAgentCore.RuntimeTypes.LifecycleHook CreateLifecycleHook()
    {
        var lifecycleHookResult = new Humidifier.BedrockAgentCore.RuntimeTypes.LifecycleHook();

        return lifecycleHookResult;
    }
    public override void CreateChildren(Humidifier.BedrockAgentCore.RuntimeTypes.LifecycleHook result)
    {
        base.CreateChildren(result);

        result.Action ??= ActionFactory?.Build();
    }

} // End Of Class

public static class InnerRuntimeLifecycleHookFactoryExtensions
{
    public static CombinedResult<InnerRuntimeLifecycleHookFactory, InnerRuntimeLifecycleHookActionFactory> WithAction(this InnerRuntimeLifecycleHookFactory parentFactory, Action<Humidifier.BedrockAgentCore.RuntimeTypes.LifecycleHookAction> subFactoryAction = null)
    {
        parentFactory.ActionFactory = new InnerRuntimeLifecycleHookActionFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.ActionFactory);
    }

    public static CombinedResult<InnerRuntimeLifecycleHookFactory, T1, InnerRuntimeLifecycleHookActionFactory> WithAction<T1>(this CombinedResult<InnerRuntimeLifecycleHookFactory, T1> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.LifecycleHookAction> subFactoryAction = null) => new (combinedResult, combinedResult, WithAction(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerRuntimeLifecycleHookFactory, InnerRuntimeLifecycleHookActionFactory> WithAction<T1>(this CombinedResult<T1, InnerRuntimeLifecycleHookFactory> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.LifecycleHookAction> subFactoryAction = null) => new (combinedResult, combinedResult, WithAction(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerRuntimeLifecycleHookFactory, T1, T2, InnerRuntimeLifecycleHookActionFactory> WithAction<T1, T2>(this CombinedResult<InnerRuntimeLifecycleHookFactory, T1, T2> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.LifecycleHookAction> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAction(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerRuntimeLifecycleHookFactory, T2, InnerRuntimeLifecycleHookActionFactory> WithAction<T1, T2>(this CombinedResult<T1, InnerRuntimeLifecycleHookFactory, T2> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.LifecycleHookAction> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAction(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerRuntimeLifecycleHookFactory, InnerRuntimeLifecycleHookActionFactory> WithAction<T1, T2>(this CombinedResult<T1, T2, InnerRuntimeLifecycleHookFactory> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.LifecycleHookAction> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAction(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerRuntimeLifecycleHookFactory, T1, T2, T3, InnerRuntimeLifecycleHookActionFactory> WithAction<T1, T2, T3>(this CombinedResult<InnerRuntimeLifecycleHookFactory, T1, T2, T3> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.LifecycleHookAction> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAction(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerRuntimeLifecycleHookFactory, T2, T3, InnerRuntimeLifecycleHookActionFactory> WithAction<T1, T2, T3>(this CombinedResult<T1, InnerRuntimeLifecycleHookFactory, T2, T3> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.LifecycleHookAction> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAction(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerRuntimeLifecycleHookFactory, T3, InnerRuntimeLifecycleHookActionFactory> WithAction<T1, T2, T3>(this CombinedResult<T1, T2, InnerRuntimeLifecycleHookFactory, T3> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.LifecycleHookAction> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAction(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerRuntimeLifecycleHookFactory, InnerRuntimeLifecycleHookActionFactory> WithAction<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerRuntimeLifecycleHookFactory> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.LifecycleHookAction> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAction(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerRuntimeLifecycleHookFactory, T1, T2, T3, T4, InnerRuntimeLifecycleHookActionFactory> WithAction<T1, T2, T3, T4>(this CombinedResult<InnerRuntimeLifecycleHookFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.LifecycleHookAction> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAction(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerRuntimeLifecycleHookFactory, T2, T3, T4, InnerRuntimeLifecycleHookActionFactory> WithAction<T1, T2, T3, T4>(this CombinedResult<T1, InnerRuntimeLifecycleHookFactory, T2, T3, T4> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.LifecycleHookAction> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAction(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerRuntimeLifecycleHookFactory, T3, T4, InnerRuntimeLifecycleHookActionFactory> WithAction<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerRuntimeLifecycleHookFactory, T3, T4> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.LifecycleHookAction> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAction(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerRuntimeLifecycleHookFactory, T4, InnerRuntimeLifecycleHookActionFactory> WithAction<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerRuntimeLifecycleHookFactory, T4> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.LifecycleHookAction> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAction(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerRuntimeLifecycleHookFactory, InnerRuntimeLifecycleHookActionFactory> WithAction<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerRuntimeLifecycleHookFactory> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.LifecycleHookAction> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAction(combinedResult.T5, subFactoryAction).T2);
}
