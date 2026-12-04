// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.SageMaker;

public class InnerInferenceRouterRoutingTargetFactory(Action<Humidifier.SageMaker.InferenceRouterTypes.RoutingTarget> factoryAction = null) : SubResourceFactory<Humidifier.SageMaker.InferenceRouterTypes.RoutingTarget>
{

    internal InnerInferenceRouterAsyncInferenceConfigFactory AsyncInferenceConfigFactory { get; set; }

    protected override Humidifier.SageMaker.InferenceRouterTypes.RoutingTarget Create()
    {
        var routingTargetResult = CreateRoutingTarget();
        factoryAction?.Invoke(routingTargetResult);

        return routingTargetResult;
    }

    private Humidifier.SageMaker.InferenceRouterTypes.RoutingTarget CreateRoutingTarget()
    {
        var routingTargetResult = new Humidifier.SageMaker.InferenceRouterTypes.RoutingTarget();

        return routingTargetResult;
    }
    public override void CreateChildren(Humidifier.SageMaker.InferenceRouterTypes.RoutingTarget result)
    {
        base.CreateChildren(result);

        result.AsyncInferenceConfig ??= AsyncInferenceConfigFactory?.Build();
    }

} // End Of Class

public static class InnerInferenceRouterRoutingTargetFactoryExtensions
{
    public static CombinedResult<InnerInferenceRouterRoutingTargetFactory, InnerInferenceRouterAsyncInferenceConfigFactory> WithAsyncInferenceConfig(this InnerInferenceRouterRoutingTargetFactory parentFactory, Action<Humidifier.SageMaker.InferenceRouterTypes.AsyncInferenceConfig> subFactoryAction = null)
    {
        parentFactory.AsyncInferenceConfigFactory = new InnerInferenceRouterAsyncInferenceConfigFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.AsyncInferenceConfigFactory);
    }

    public static CombinedResult<InnerInferenceRouterRoutingTargetFactory, T1, InnerInferenceRouterAsyncInferenceConfigFactory> WithAsyncInferenceConfig<T1>(this CombinedResult<InnerInferenceRouterRoutingTargetFactory, T1> combinedResult, Action<Humidifier.SageMaker.InferenceRouterTypes.AsyncInferenceConfig> subFactoryAction = null) => new (combinedResult, combinedResult, WithAsyncInferenceConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerInferenceRouterRoutingTargetFactory, InnerInferenceRouterAsyncInferenceConfigFactory> WithAsyncInferenceConfig<T1>(this CombinedResult<T1, InnerInferenceRouterRoutingTargetFactory> combinedResult, Action<Humidifier.SageMaker.InferenceRouterTypes.AsyncInferenceConfig> subFactoryAction = null) => new (combinedResult, combinedResult, WithAsyncInferenceConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerInferenceRouterRoutingTargetFactory, T1, T2, InnerInferenceRouterAsyncInferenceConfigFactory> WithAsyncInferenceConfig<T1, T2>(this CombinedResult<InnerInferenceRouterRoutingTargetFactory, T1, T2> combinedResult, Action<Humidifier.SageMaker.InferenceRouterTypes.AsyncInferenceConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAsyncInferenceConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerInferenceRouterRoutingTargetFactory, T2, InnerInferenceRouterAsyncInferenceConfigFactory> WithAsyncInferenceConfig<T1, T2>(this CombinedResult<T1, InnerInferenceRouterRoutingTargetFactory, T2> combinedResult, Action<Humidifier.SageMaker.InferenceRouterTypes.AsyncInferenceConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAsyncInferenceConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerInferenceRouterRoutingTargetFactory, InnerInferenceRouterAsyncInferenceConfigFactory> WithAsyncInferenceConfig<T1, T2>(this CombinedResult<T1, T2, InnerInferenceRouterRoutingTargetFactory> combinedResult, Action<Humidifier.SageMaker.InferenceRouterTypes.AsyncInferenceConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithAsyncInferenceConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerInferenceRouterRoutingTargetFactory, T1, T2, T3, InnerInferenceRouterAsyncInferenceConfigFactory> WithAsyncInferenceConfig<T1, T2, T3>(this CombinedResult<InnerInferenceRouterRoutingTargetFactory, T1, T2, T3> combinedResult, Action<Humidifier.SageMaker.InferenceRouterTypes.AsyncInferenceConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAsyncInferenceConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerInferenceRouterRoutingTargetFactory, T2, T3, InnerInferenceRouterAsyncInferenceConfigFactory> WithAsyncInferenceConfig<T1, T2, T3>(this CombinedResult<T1, InnerInferenceRouterRoutingTargetFactory, T2, T3> combinedResult, Action<Humidifier.SageMaker.InferenceRouterTypes.AsyncInferenceConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAsyncInferenceConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerInferenceRouterRoutingTargetFactory, T3, InnerInferenceRouterAsyncInferenceConfigFactory> WithAsyncInferenceConfig<T1, T2, T3>(this CombinedResult<T1, T2, InnerInferenceRouterRoutingTargetFactory, T3> combinedResult, Action<Humidifier.SageMaker.InferenceRouterTypes.AsyncInferenceConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAsyncInferenceConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerInferenceRouterRoutingTargetFactory, InnerInferenceRouterAsyncInferenceConfigFactory> WithAsyncInferenceConfig<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerInferenceRouterRoutingTargetFactory> combinedResult, Action<Humidifier.SageMaker.InferenceRouterTypes.AsyncInferenceConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithAsyncInferenceConfig(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerInferenceRouterRoutingTargetFactory, T1, T2, T3, T4, InnerInferenceRouterAsyncInferenceConfigFactory> WithAsyncInferenceConfig<T1, T2, T3, T4>(this CombinedResult<InnerInferenceRouterRoutingTargetFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.SageMaker.InferenceRouterTypes.AsyncInferenceConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAsyncInferenceConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerInferenceRouterRoutingTargetFactory, T2, T3, T4, InnerInferenceRouterAsyncInferenceConfigFactory> WithAsyncInferenceConfig<T1, T2, T3, T4>(this CombinedResult<T1, InnerInferenceRouterRoutingTargetFactory, T2, T3, T4> combinedResult, Action<Humidifier.SageMaker.InferenceRouterTypes.AsyncInferenceConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAsyncInferenceConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerInferenceRouterRoutingTargetFactory, T3, T4, InnerInferenceRouterAsyncInferenceConfigFactory> WithAsyncInferenceConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerInferenceRouterRoutingTargetFactory, T3, T4> combinedResult, Action<Humidifier.SageMaker.InferenceRouterTypes.AsyncInferenceConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAsyncInferenceConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerInferenceRouterRoutingTargetFactory, T4, InnerInferenceRouterAsyncInferenceConfigFactory> WithAsyncInferenceConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerInferenceRouterRoutingTargetFactory, T4> combinedResult, Action<Humidifier.SageMaker.InferenceRouterTypes.AsyncInferenceConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAsyncInferenceConfig(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerInferenceRouterRoutingTargetFactory, InnerInferenceRouterAsyncInferenceConfigFactory> WithAsyncInferenceConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerInferenceRouterRoutingTargetFactory> combinedResult, Action<Humidifier.SageMaker.InferenceRouterTypes.AsyncInferenceConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithAsyncInferenceConfig(combinedResult.T5, subFactoryAction).T2);
}
