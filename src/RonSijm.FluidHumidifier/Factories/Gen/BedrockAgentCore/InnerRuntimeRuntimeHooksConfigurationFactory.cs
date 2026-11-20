// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.BedrockAgentCore;

public class InnerRuntimeRuntimeHooksConfigurationFactory(Action<Humidifier.BedrockAgentCore.RuntimeTypes.RuntimeHooksConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.BedrockAgentCore.RuntimeTypes.RuntimeHooksConfiguration>
{

    internal InnerRuntimeBuildLifecycleHooksFactory BuildFactory { get; set; }

    protected override Humidifier.BedrockAgentCore.RuntimeTypes.RuntimeHooksConfiguration Create()
    {
        var runtimeHooksConfigurationResult = CreateRuntimeHooksConfiguration();
        factoryAction?.Invoke(runtimeHooksConfigurationResult);

        return runtimeHooksConfigurationResult;
    }

    private Humidifier.BedrockAgentCore.RuntimeTypes.RuntimeHooksConfiguration CreateRuntimeHooksConfiguration()
    {
        var runtimeHooksConfigurationResult = new Humidifier.BedrockAgentCore.RuntimeTypes.RuntimeHooksConfiguration();

        return runtimeHooksConfigurationResult;
    }
    public override void CreateChildren(Humidifier.BedrockAgentCore.RuntimeTypes.RuntimeHooksConfiguration result)
    {
        base.CreateChildren(result);

        result.Build ??= BuildFactory?.Build();
    }

} // End Of Class

public static class InnerRuntimeRuntimeHooksConfigurationFactoryExtensions
{
    public static CombinedResult<InnerRuntimeRuntimeHooksConfigurationFactory, InnerRuntimeBuildLifecycleHooksFactory> WithBuild(this InnerRuntimeRuntimeHooksConfigurationFactory parentFactory, Action<Humidifier.BedrockAgentCore.RuntimeTypes.BuildLifecycleHooks> subFactoryAction = null)
    {
        parentFactory.BuildFactory = new InnerRuntimeBuildLifecycleHooksFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.BuildFactory);
    }

    public static CombinedResult<InnerRuntimeRuntimeHooksConfigurationFactory, T1, InnerRuntimeBuildLifecycleHooksFactory> WithBuild<T1>(this CombinedResult<InnerRuntimeRuntimeHooksConfigurationFactory, T1> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.BuildLifecycleHooks> subFactoryAction = null) => new (combinedResult, combinedResult, WithBuild(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerRuntimeRuntimeHooksConfigurationFactory, InnerRuntimeBuildLifecycleHooksFactory> WithBuild<T1>(this CombinedResult<T1, InnerRuntimeRuntimeHooksConfigurationFactory> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.BuildLifecycleHooks> subFactoryAction = null) => new (combinedResult, combinedResult, WithBuild(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerRuntimeRuntimeHooksConfigurationFactory, T1, T2, InnerRuntimeBuildLifecycleHooksFactory> WithBuild<T1, T2>(this CombinedResult<InnerRuntimeRuntimeHooksConfigurationFactory, T1, T2> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.BuildLifecycleHooks> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithBuild(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerRuntimeRuntimeHooksConfigurationFactory, T2, InnerRuntimeBuildLifecycleHooksFactory> WithBuild<T1, T2>(this CombinedResult<T1, InnerRuntimeRuntimeHooksConfigurationFactory, T2> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.BuildLifecycleHooks> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithBuild(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerRuntimeRuntimeHooksConfigurationFactory, InnerRuntimeBuildLifecycleHooksFactory> WithBuild<T1, T2>(this CombinedResult<T1, T2, InnerRuntimeRuntimeHooksConfigurationFactory> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.BuildLifecycleHooks> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithBuild(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerRuntimeRuntimeHooksConfigurationFactory, T1, T2, T3, InnerRuntimeBuildLifecycleHooksFactory> WithBuild<T1, T2, T3>(this CombinedResult<InnerRuntimeRuntimeHooksConfigurationFactory, T1, T2, T3> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.BuildLifecycleHooks> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithBuild(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerRuntimeRuntimeHooksConfigurationFactory, T2, T3, InnerRuntimeBuildLifecycleHooksFactory> WithBuild<T1, T2, T3>(this CombinedResult<T1, InnerRuntimeRuntimeHooksConfigurationFactory, T2, T3> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.BuildLifecycleHooks> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithBuild(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerRuntimeRuntimeHooksConfigurationFactory, T3, InnerRuntimeBuildLifecycleHooksFactory> WithBuild<T1, T2, T3>(this CombinedResult<T1, T2, InnerRuntimeRuntimeHooksConfigurationFactory, T3> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.BuildLifecycleHooks> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithBuild(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerRuntimeRuntimeHooksConfigurationFactory, InnerRuntimeBuildLifecycleHooksFactory> WithBuild<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerRuntimeRuntimeHooksConfigurationFactory> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.BuildLifecycleHooks> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithBuild(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerRuntimeRuntimeHooksConfigurationFactory, T1, T2, T3, T4, InnerRuntimeBuildLifecycleHooksFactory> WithBuild<T1, T2, T3, T4>(this CombinedResult<InnerRuntimeRuntimeHooksConfigurationFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.BuildLifecycleHooks> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithBuild(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerRuntimeRuntimeHooksConfigurationFactory, T2, T3, T4, InnerRuntimeBuildLifecycleHooksFactory> WithBuild<T1, T2, T3, T4>(this CombinedResult<T1, InnerRuntimeRuntimeHooksConfigurationFactory, T2, T3, T4> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.BuildLifecycleHooks> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithBuild(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerRuntimeRuntimeHooksConfigurationFactory, T3, T4, InnerRuntimeBuildLifecycleHooksFactory> WithBuild<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerRuntimeRuntimeHooksConfigurationFactory, T3, T4> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.BuildLifecycleHooks> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithBuild(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerRuntimeRuntimeHooksConfigurationFactory, T4, InnerRuntimeBuildLifecycleHooksFactory> WithBuild<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerRuntimeRuntimeHooksConfigurationFactory, T4> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.BuildLifecycleHooks> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithBuild(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerRuntimeRuntimeHooksConfigurationFactory, InnerRuntimeBuildLifecycleHooksFactory> WithBuild<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerRuntimeRuntimeHooksConfigurationFactory> combinedResult, Action<Humidifier.BedrockAgentCore.RuntimeTypes.BuildLifecycleHooks> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithBuild(combinedResult.T5, subFactoryAction).T2);
}
