// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CloudWatch;

public class InnerExperimentTargetDefinitionFactory(Action<Humidifier.CloudWatch.ExperimentTypes.TargetDefinition> factoryAction = null) : SubResourceFactory<Humidifier.CloudWatch.ExperimentTypes.TargetDefinition>
{

    internal InnerExperimentHttpsEndpointDefinitionFactory HttpsEndpointFactory { get; set; }

    internal InnerExperimentAgentCoreRuntimeDefinitionFactory AgentCoreRuntimeFactory { get; set; }

    protected override Humidifier.CloudWatch.ExperimentTypes.TargetDefinition Create()
    {
        var targetDefinitionResult = CreateTargetDefinition();
        factoryAction?.Invoke(targetDefinitionResult);

        return targetDefinitionResult;
    }

    private Humidifier.CloudWatch.ExperimentTypes.TargetDefinition CreateTargetDefinition()
    {
        var targetDefinitionResult = new Humidifier.CloudWatch.ExperimentTypes.TargetDefinition();

        return targetDefinitionResult;
    }
    public override void CreateChildren(Humidifier.CloudWatch.ExperimentTypes.TargetDefinition result)
    {
        base.CreateChildren(result);

        result.HttpsEndpoint ??= HttpsEndpointFactory?.Build();
        result.AgentCoreRuntime ??= AgentCoreRuntimeFactory?.Build();
    }

} // End Of Class

public static class InnerExperimentTargetDefinitionFactoryExtensions
{
    public static CombinedResult<InnerExperimentTargetDefinitionFactory, InnerExperimentHttpsEndpointDefinitionFactory> WithHttpsEndpoint(this InnerExperimentTargetDefinitionFactory parentFactory, Action<Humidifier.CloudWatch.ExperimentTypes.HttpsEndpointDefinition> subFactoryAction = null)
    {
        parentFactory.HttpsEndpointFactory = new InnerExperimentHttpsEndpointDefinitionFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.HttpsEndpointFactory);
    }

    public static CombinedResult<InnerExperimentTargetDefinitionFactory, InnerExperimentAgentCoreRuntimeDefinitionFactory> WithAgentCoreRuntime(this InnerExperimentTargetDefinitionFactory parentFactory, Action<Humidifier.CloudWatch.ExperimentTypes.AgentCoreRuntimeDefinition> subFactoryAction = null)
    {
        parentFactory.AgentCoreRuntimeFactory = new InnerExperimentAgentCoreRuntimeDefinitionFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.AgentCoreRuntimeFactory);
    }

    public static CombinedResult<InnerExperimentTargetDefinitionFactory, T1, InnerExperimentHttpsEndpointDefinitionFactory> WithHttpsEndpoint<T1>(this CombinedResult<InnerExperimentTargetDefinitionFactory, T1> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.HttpsEndpointDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, WithHttpsEndpoint(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerExperimentTargetDefinitionFactory, InnerExperimentHttpsEndpointDefinitionFactory> WithHttpsEndpoint<T1>(this CombinedResult<T1, InnerExperimentTargetDefinitionFactory> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.HttpsEndpointDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, WithHttpsEndpoint(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerExperimentTargetDefinitionFactory, T1, T2, InnerExperimentHttpsEndpointDefinitionFactory> WithHttpsEndpoint<T1, T2>(this CombinedResult<InnerExperimentTargetDefinitionFactory, T1, T2> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.HttpsEndpointDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithHttpsEndpoint(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerExperimentTargetDefinitionFactory, T2, InnerExperimentHttpsEndpointDefinitionFactory> WithHttpsEndpoint<T1, T2>(this CombinedResult<T1, InnerExperimentTargetDefinitionFactory, T2> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.HttpsEndpointDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithHttpsEndpoint(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerExperimentTargetDefinitionFactory, InnerExperimentHttpsEndpointDefinitionFactory> WithHttpsEndpoint<T1, T2>(this CombinedResult<T1, T2, InnerExperimentTargetDefinitionFactory> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.HttpsEndpointDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithHttpsEndpoint(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerExperimentTargetDefinitionFactory, T1, T2, T3, InnerExperimentHttpsEndpointDefinitionFactory> WithHttpsEndpoint<T1, T2, T3>(this CombinedResult<InnerExperimentTargetDefinitionFactory, T1, T2, T3> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.HttpsEndpointDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithHttpsEndpoint(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerExperimentTargetDefinitionFactory, T2, T3, InnerExperimentHttpsEndpointDefinitionFactory> WithHttpsEndpoint<T1, T2, T3>(this CombinedResult<T1, InnerExperimentTargetDefinitionFactory, T2, T3> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.HttpsEndpointDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithHttpsEndpoint(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerExperimentTargetDefinitionFactory, T3, InnerExperimentHttpsEndpointDefinitionFactory> WithHttpsEndpoint<T1, T2, T3>(this CombinedResult<T1, T2, InnerExperimentTargetDefinitionFactory, T3> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.HttpsEndpointDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithHttpsEndpoint(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerExperimentTargetDefinitionFactory, InnerExperimentHttpsEndpointDefinitionFactory> WithHttpsEndpoint<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerExperimentTargetDefinitionFactory> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.HttpsEndpointDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithHttpsEndpoint(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerExperimentTargetDefinitionFactory, T1, T2, T3, T4, InnerExperimentHttpsEndpointDefinitionFactory> WithHttpsEndpoint<T1, T2, T3, T4>(this CombinedResult<InnerExperimentTargetDefinitionFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.HttpsEndpointDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithHttpsEndpoint(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerExperimentTargetDefinitionFactory, T2, T3, T4, InnerExperimentHttpsEndpointDefinitionFactory> WithHttpsEndpoint<T1, T2, T3, T4>(this CombinedResult<T1, InnerExperimentTargetDefinitionFactory, T2, T3, T4> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.HttpsEndpointDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithHttpsEndpoint(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerExperimentTargetDefinitionFactory, T3, T4, InnerExperimentHttpsEndpointDefinitionFactory> WithHttpsEndpoint<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerExperimentTargetDefinitionFactory, T3, T4> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.HttpsEndpointDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithHttpsEndpoint(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerExperimentTargetDefinitionFactory, T4, InnerExperimentHttpsEndpointDefinitionFactory> WithHttpsEndpoint<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerExperimentTargetDefinitionFactory, T4> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.HttpsEndpointDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithHttpsEndpoint(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerExperimentTargetDefinitionFactory, InnerExperimentHttpsEndpointDefinitionFactory> WithHttpsEndpoint<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerExperimentTargetDefinitionFactory> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.HttpsEndpointDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithHttpsEndpoint(combinedResult.T5, subFactoryAction).T2);
    public static CombinedResult<InnerExperimentTargetDefinitionFactory, T1, InnerExperimentAgentCoreRuntimeDefinitionFactory> WithAgentCoreRuntime<T1>(this CombinedResult<InnerExperimentTargetDefinitionFactory, T1> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.AgentCoreRuntimeDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, WithAgentCoreRuntime(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerExperimentTargetDefinitionFactory, InnerExperimentAgentCoreRuntimeDefinitionFactory> WithAgentCoreRuntime<T1>(this CombinedResult<T1, InnerExperimentTargetDefinitionFactory> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.AgentCoreRuntimeDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, WithAgentCoreRuntime(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerExperimentTargetDefinitionFactory, T1, T2, InnerExperimentAgentCoreRuntimeDefinitionFactory> WithAgentCoreRuntime<T1, T2>(this CombinedResult<InnerExperimentTargetDefinitionFactory, T1, T2> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.AgentCoreRuntimeDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAgentCoreRuntime(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerExperimentTargetDefinitionFactory, T2, InnerExperimentAgentCoreRuntimeDefinitionFactory> WithAgentCoreRuntime<T1, T2>(this CombinedResult<T1, InnerExperimentTargetDefinitionFactory, T2> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.AgentCoreRuntimeDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAgentCoreRuntime(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerExperimentTargetDefinitionFactory, InnerExperimentAgentCoreRuntimeDefinitionFactory> WithAgentCoreRuntime<T1, T2>(this CombinedResult<T1, T2, InnerExperimentTargetDefinitionFactory> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.AgentCoreRuntimeDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAgentCoreRuntime(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerExperimentTargetDefinitionFactory, T1, T2, T3, InnerExperimentAgentCoreRuntimeDefinitionFactory> WithAgentCoreRuntime<T1, T2, T3>(this CombinedResult<InnerExperimentTargetDefinitionFactory, T1, T2, T3> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.AgentCoreRuntimeDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAgentCoreRuntime(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerExperimentTargetDefinitionFactory, T2, T3, InnerExperimentAgentCoreRuntimeDefinitionFactory> WithAgentCoreRuntime<T1, T2, T3>(this CombinedResult<T1, InnerExperimentTargetDefinitionFactory, T2, T3> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.AgentCoreRuntimeDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAgentCoreRuntime(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerExperimentTargetDefinitionFactory, T3, InnerExperimentAgentCoreRuntimeDefinitionFactory> WithAgentCoreRuntime<T1, T2, T3>(this CombinedResult<T1, T2, InnerExperimentTargetDefinitionFactory, T3> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.AgentCoreRuntimeDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAgentCoreRuntime(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerExperimentTargetDefinitionFactory, InnerExperimentAgentCoreRuntimeDefinitionFactory> WithAgentCoreRuntime<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerExperimentTargetDefinitionFactory> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.AgentCoreRuntimeDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAgentCoreRuntime(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerExperimentTargetDefinitionFactory, T1, T2, T3, T4, InnerExperimentAgentCoreRuntimeDefinitionFactory> WithAgentCoreRuntime<T1, T2, T3, T4>(this CombinedResult<InnerExperimentTargetDefinitionFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.AgentCoreRuntimeDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAgentCoreRuntime(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerExperimentTargetDefinitionFactory, T2, T3, T4, InnerExperimentAgentCoreRuntimeDefinitionFactory> WithAgentCoreRuntime<T1, T2, T3, T4>(this CombinedResult<T1, InnerExperimentTargetDefinitionFactory, T2, T3, T4> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.AgentCoreRuntimeDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAgentCoreRuntime(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerExperimentTargetDefinitionFactory, T3, T4, InnerExperimentAgentCoreRuntimeDefinitionFactory> WithAgentCoreRuntime<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerExperimentTargetDefinitionFactory, T3, T4> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.AgentCoreRuntimeDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAgentCoreRuntime(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerExperimentTargetDefinitionFactory, T4, InnerExperimentAgentCoreRuntimeDefinitionFactory> WithAgentCoreRuntime<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerExperimentTargetDefinitionFactory, T4> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.AgentCoreRuntimeDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAgentCoreRuntime(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerExperimentTargetDefinitionFactory, InnerExperimentAgentCoreRuntimeDefinitionFactory> WithAgentCoreRuntime<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerExperimentTargetDefinitionFactory> combinedResult, Action<Humidifier.CloudWatch.ExperimentTypes.AgentCoreRuntimeDefinition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAgentCoreRuntime(combinedResult.T5, subFactoryAction).T2);
}
