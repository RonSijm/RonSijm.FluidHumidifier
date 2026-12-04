// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.SageMaker;

public class InferenceRouterFactory(string resourceName = null, Action<Humidifier.SageMaker.InferenceRouter> factoryAction = null) : ResourceFactory<Humidifier.SageMaker.InferenceRouter>(resourceName)
{

    internal List<InnerInferenceRouterRoutingTargetFactory> RoutingTargetsFactories { get; set; } = [];

    protected override Humidifier.SageMaker.InferenceRouter Create()
    {
        var inferenceRouterResult = CreateInferenceRouter();
        factoryAction?.Invoke(inferenceRouterResult);

        return inferenceRouterResult;
    }

    private Humidifier.SageMaker.InferenceRouter CreateInferenceRouter()
    {
        var inferenceRouterResult = new Humidifier.SageMaker.InferenceRouter
        {
            GivenName = InputResourceName,
        };

        return inferenceRouterResult;
    }
    public override void CreateChildren(Humidifier.SageMaker.InferenceRouter result)
    {
        base.CreateChildren(result);

        result.RoutingTargets = RoutingTargetsFactories.Any() ? RoutingTargetsFactories.Select(x => x.Build()).ToList() : null;
    }

} // End Of Class

public static class InferenceRouterFactoryExtensions
{
    public static CombinedResult<InferenceRouterFactory, InnerInferenceRouterRoutingTargetFactory> WithRoutingTargets(this InferenceRouterFactory parentFactory, Action<Humidifier.SageMaker.InferenceRouterTypes.RoutingTarget> subFactoryAction = null)
    {
        var factory = new InnerInferenceRouterRoutingTargetFactory(subFactoryAction);
        parentFactory.RoutingTargetsFactories.Add(factory);
        return CombinedResultFactory.Create(parentFactory, factory);
    }
    public static CombinedResult<InferenceRouterFactory, T1, InnerInferenceRouterRoutingTargetFactory> WithRoutingTargets<T1>(this CombinedResult<InferenceRouterFactory, T1> combinedResult, Action<Humidifier.SageMaker.InferenceRouterTypes.RoutingTarget> subFactoryAction = null) => new (combinedResult, combinedResult, WithRoutingTargets(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InferenceRouterFactory, InnerInferenceRouterRoutingTargetFactory> WithRoutingTargets<T1>(this CombinedResult<T1, InferenceRouterFactory> combinedResult, Action<Humidifier.SageMaker.InferenceRouterTypes.RoutingTarget> subFactoryAction = null) => new (combinedResult, combinedResult, WithRoutingTargets(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InferenceRouterFactory, T1, T2, InnerInferenceRouterRoutingTargetFactory> WithRoutingTargets<T1, T2>(this CombinedResult<InferenceRouterFactory, T1, T2> combinedResult, Action<Humidifier.SageMaker.InferenceRouterTypes.RoutingTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithRoutingTargets(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InferenceRouterFactory, T2, InnerInferenceRouterRoutingTargetFactory> WithRoutingTargets<T1, T2>(this CombinedResult<T1, InferenceRouterFactory, T2> combinedResult, Action<Humidifier.SageMaker.InferenceRouterTypes.RoutingTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithRoutingTargets(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InferenceRouterFactory, InnerInferenceRouterRoutingTargetFactory> WithRoutingTargets<T1, T2>(this CombinedResult<T1, T2, InferenceRouterFactory> combinedResult, Action<Humidifier.SageMaker.InferenceRouterTypes.RoutingTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithRoutingTargets(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InferenceRouterFactory, T1, T2, T3, InnerInferenceRouterRoutingTargetFactory> WithRoutingTargets<T1, T2, T3>(this CombinedResult<InferenceRouterFactory, T1, T2, T3> combinedResult, Action<Humidifier.SageMaker.InferenceRouterTypes.RoutingTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithRoutingTargets(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InferenceRouterFactory, T2, T3, InnerInferenceRouterRoutingTargetFactory> WithRoutingTargets<T1, T2, T3>(this CombinedResult<T1, InferenceRouterFactory, T2, T3> combinedResult, Action<Humidifier.SageMaker.InferenceRouterTypes.RoutingTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithRoutingTargets(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InferenceRouterFactory, T3, InnerInferenceRouterRoutingTargetFactory> WithRoutingTargets<T1, T2, T3>(this CombinedResult<T1, T2, InferenceRouterFactory, T3> combinedResult, Action<Humidifier.SageMaker.InferenceRouterTypes.RoutingTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithRoutingTargets(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InferenceRouterFactory, InnerInferenceRouterRoutingTargetFactory> WithRoutingTargets<T1, T2, T3>(this CombinedResult<T1, T2, T3, InferenceRouterFactory> combinedResult, Action<Humidifier.SageMaker.InferenceRouterTypes.RoutingTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithRoutingTargets(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InferenceRouterFactory, T1, T2, T3, T4, InnerInferenceRouterRoutingTargetFactory> WithRoutingTargets<T1, T2, T3, T4>(this CombinedResult<InferenceRouterFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.SageMaker.InferenceRouterTypes.RoutingTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithRoutingTargets(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InferenceRouterFactory, T2, T3, T4, InnerInferenceRouterRoutingTargetFactory> WithRoutingTargets<T1, T2, T3, T4>(this CombinedResult<T1, InferenceRouterFactory, T2, T3, T4> combinedResult, Action<Humidifier.SageMaker.InferenceRouterTypes.RoutingTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithRoutingTargets(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InferenceRouterFactory, T3, T4, InnerInferenceRouterRoutingTargetFactory> WithRoutingTargets<T1, T2, T3, T4>(this CombinedResult<T1, T2, InferenceRouterFactory, T3, T4> combinedResult, Action<Humidifier.SageMaker.InferenceRouterTypes.RoutingTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithRoutingTargets(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InferenceRouterFactory, T4, InnerInferenceRouterRoutingTargetFactory> WithRoutingTargets<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InferenceRouterFactory, T4> combinedResult, Action<Humidifier.SageMaker.InferenceRouterTypes.RoutingTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithRoutingTargets(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InferenceRouterFactory, InnerInferenceRouterRoutingTargetFactory> WithRoutingTargets<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InferenceRouterFactory> combinedResult, Action<Humidifier.SageMaker.InferenceRouterTypes.RoutingTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithRoutingTargets(combinedResult.T5, subFactoryAction).T2);
}
