// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.BedrockAgentCore;

public class InnerRuntimeLifecycleHookActionFactory(Action<Humidifier.BedrockAgentCore.RuntimeTypes.LifecycleHookAction> factoryAction = null) : SubResourceFactory<Humidifier.BedrockAgentCore.RuntimeTypes.LifecycleHookAction>
{

    internal InnerRuntimeHttpPostLifecycleHookActionFactory HttpPostFactory { get; set; }

    protected override Humidifier.BedrockAgentCore.RuntimeTypes.LifecycleHookAction Create()
    {
        var lifecycleHookActionResult = CreateLifecycleHookAction();
        factoryAction?.Invoke(lifecycleHookActionResult);

        return lifecycleHookActionResult;
    }

    private Humidifier.BedrockAgentCore.RuntimeTypes.LifecycleHookAction CreateLifecycleHookAction()
    {
        var lifecycleHookActionResult = new Humidifier.BedrockAgentCore.RuntimeTypes.LifecycleHookAction();

        return lifecycleHookActionResult;
    }
    public override void CreateChildren(Humidifier.BedrockAgentCore.RuntimeTypes.LifecycleHookAction result)
    {
        base.CreateChildren(result);

        result.HttpPost ??= HttpPostFactory?.Build();
    }

} // End Of Class

public static class InnerRuntimeLifecycleHookActionFactoryExtensions
{
    public static CombinedResult<InnerRuntimeLifecycleHookActionFactory, InnerRuntimeHttpPostLifecycleHookActionFactory> WithHttpPost(this InnerRuntimeLifecycleHookActionFactory parentFactory, Action<Humidifier.BedrockAgentCore.RuntimeTypes.HttpPostLifecycleHookAction> subFactoryAction = null)
    {
        parentFactory.HttpPostFactory = new InnerRuntimeHttpPostLifecycleHookActionFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.HttpPostFactory);
    }

    public static CombinedResult<InnerRuntimeLifecycleHookActionFactory, T1, InnerRuntimeHttpPostLifecycleHookActionFactory> WithHttpPost<T1>(this CombinedResult<InnerRuntimeLifecycleHookActionFactory, T1> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.HttpPostLifecycleHookAction> subFactoryAction = null) => new (combinedResult, combinedResult, WithHttpPost(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerRuntimeLifecycleHookActionFactory, InnerRuntimeHttpPostLifecycleHookActionFactory> WithHttpPost<T1>(this CombinedResult<T1, InnerRuntimeLifecycleHookActionFactory> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.HttpPostLifecycleHookAction> subFactoryAction = null) => new (combinedResult, combinedResult, WithHttpPost(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerRuntimeLifecycleHookActionFactory, T1, T2, InnerRuntimeHttpPostLifecycleHookActionFactory> WithHttpPost<T1, T2>(this CombinedResult<InnerRuntimeLifecycleHookActionFactory, T1, T2> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.HttpPostLifecycleHookAction> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithHttpPost(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerRuntimeLifecycleHookActionFactory, T2, InnerRuntimeHttpPostLifecycleHookActionFactory> WithHttpPost<T1, T2>(this CombinedResult<T1, InnerRuntimeLifecycleHookActionFactory, T2> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.HttpPostLifecycleHookAction> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithHttpPost(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerRuntimeLifecycleHookActionFactory, InnerRuntimeHttpPostLifecycleHookActionFactory> WithHttpPost<T1, T2>(this CombinedResult<T1, T2, InnerRuntimeLifecycleHookActionFactory> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.HttpPostLifecycleHookAction> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithHttpPost(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerRuntimeLifecycleHookActionFactory, T1, T2, T3, InnerRuntimeHttpPostLifecycleHookActionFactory> WithHttpPost<T1, T2, T3>(this CombinedResult<InnerRuntimeLifecycleHookActionFactory, T1, T2, T3> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.HttpPostLifecycleHookAction> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithHttpPost(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerRuntimeLifecycleHookActionFactory, T2, T3, InnerRuntimeHttpPostLifecycleHookActionFactory> WithHttpPost<T1, T2, T3>(this CombinedResult<T1, InnerRuntimeLifecycleHookActionFactory, T2, T3> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.HttpPostLifecycleHookAction> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithHttpPost(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerRuntimeLifecycleHookActionFactory, T3, InnerRuntimeHttpPostLifecycleHookActionFactory> WithHttpPost<T1, T2, T3>(this CombinedResult<T1, T2, InnerRuntimeLifecycleHookActionFactory, T3> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.HttpPostLifecycleHookAction> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithHttpPost(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerRuntimeLifecycleHookActionFactory, InnerRuntimeHttpPostLifecycleHookActionFactory> WithHttpPost<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerRuntimeLifecycleHookActionFactory> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.HttpPostLifecycleHookAction> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithHttpPost(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerRuntimeLifecycleHookActionFactory, T1, T2, T3, T4, InnerRuntimeHttpPostLifecycleHookActionFactory> WithHttpPost<T1, T2, T3, T4>(this CombinedResult<InnerRuntimeLifecycleHookActionFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.HttpPostLifecycleHookAction> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithHttpPost(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerRuntimeLifecycleHookActionFactory, T2, T3, T4, InnerRuntimeHttpPostLifecycleHookActionFactory> WithHttpPost<T1, T2, T3, T4>(this CombinedResult<T1, InnerRuntimeLifecycleHookActionFactory, T2, T3, T4> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.HttpPostLifecycleHookAction> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithHttpPost(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerRuntimeLifecycleHookActionFactory, T3, T4, InnerRuntimeHttpPostLifecycleHookActionFactory> WithHttpPost<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerRuntimeLifecycleHookActionFactory, T3, T4> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.HttpPostLifecycleHookAction> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithHttpPost(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerRuntimeLifecycleHookActionFactory, T4, InnerRuntimeHttpPostLifecycleHookActionFactory> WithHttpPost<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerRuntimeLifecycleHookActionFactory, T4> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.HttpPostLifecycleHookAction> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithHttpPost(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerRuntimeLifecycleHookActionFactory, InnerRuntimeHttpPostLifecycleHookActionFactory> WithHttpPost<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerRuntimeLifecycleHookActionFactory> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.HttpPostLifecycleHookAction> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithHttpPost(combinedResult.T5, subFactoryAction).T2);
}
