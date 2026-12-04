// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.SageMaker;

public class InnerInferenceRouterAsyncInferenceOutputConfigFactory(Action<Humidifier.SageMaker.InferenceRouterTypes.AsyncInferenceOutputConfig> factoryAction = null) : SubResourceFactory<Humidifier.SageMaker.InferenceRouterTypes.AsyncInferenceOutputConfig>
{

    internal InnerInferenceRouterAsyncInferenceNotificationConfigFactory NotificationConfigFactory { get; set; }

    protected override Humidifier.SageMaker.InferenceRouterTypes.AsyncInferenceOutputConfig Create()
    {
        var asyncInferenceOutputConfigResult = CreateAsyncInferenceOutputConfig();
        factoryAction?.Invoke(asyncInferenceOutputConfigResult);

        return asyncInferenceOutputConfigResult;
    }

    private Humidifier.SageMaker.InferenceRouterTypes.AsyncInferenceOutputConfig CreateAsyncInferenceOutputConfig()
    {
        var asyncInferenceOutputConfigResult = new Humidifier.SageMaker.InferenceRouterTypes.AsyncInferenceOutputConfig();

        return asyncInferenceOutputConfigResult;
    }
    public override void CreateChildren(Humidifier.SageMaker.InferenceRouterTypes.AsyncInferenceOutputConfig result)
    {
        base.CreateChildren(result);

        result.NotificationConfig ??= NotificationConfigFactory?.Build();
    }

} // End Of Class

public static class InnerInferenceRouterAsyncInferenceOutputConfigFactoryExtensions
{
    public static CombinedResult<InnerInferenceRouterAsyncInferenceOutputConfigFactory, InnerInferenceRouterAsyncInferenceNotificationConfigFactory> WithNotificationConfig(this InnerInferenceRouterAsyncInferenceOutputConfigFactory parentFactory, Action<Humidifier.SageMaker.InferenceRouterTypes.AsyncInferenceNotificationConfig> subFactoryAction = null)
    {
        parentFactory.NotificationConfigFactory = new InnerInferenceRouterAsyncInferenceNotificationConfigFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.NotificationConfigFactory);
    }

    public static CombinedResult<InnerInferenceRouterAsyncInferenceOutputConfigFactory, T1, InnerInferenceRouterAsyncInferenceNotificationConfigFactory> WithNotificationConfig<T1>(this CombinedResult<InnerInferenceRouterAsyncInferenceOutputConfigFactory, T1> combinedResult, Action<Humidifier.SageMaker.InferenceRouterTypes.AsyncInferenceNotificationConfig> subFactoryAction = null) => new (combinedResult, combinedResult, WithNotificationConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerInferenceRouterAsyncInferenceOutputConfigFactory, InnerInferenceRouterAsyncInferenceNotificationConfigFactory> WithNotificationConfig<T1>(this CombinedResult<T1, InnerInferenceRouterAsyncInferenceOutputConfigFactory> combinedResult, Action<Humidifier.SageMaker.InferenceRouterTypes.AsyncInferenceNotificationConfig> subFactoryAction = null) => new (combinedResult, combinedResult, WithNotificationConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerInferenceRouterAsyncInferenceOutputConfigFactory, T1, T2, InnerInferenceRouterAsyncInferenceNotificationConfigFactory> WithNotificationConfig<T1, T2>(this CombinedResult<InnerInferenceRouterAsyncInferenceOutputConfigFactory, T1, T2> combinedResult, Action<Humidifier.SageMaker.InferenceRouterTypes.AsyncInferenceNotificationConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithNotificationConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerInferenceRouterAsyncInferenceOutputConfigFactory, T2, InnerInferenceRouterAsyncInferenceNotificationConfigFactory> WithNotificationConfig<T1, T2>(this CombinedResult<T1, InnerInferenceRouterAsyncInferenceOutputConfigFactory, T2> combinedResult, Action<Humidifier.SageMaker.InferenceRouterTypes.AsyncInferenceNotificationConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithNotificationConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerInferenceRouterAsyncInferenceOutputConfigFactory, InnerInferenceRouterAsyncInferenceNotificationConfigFactory> WithNotificationConfig<T1, T2>(this CombinedResult<T1, T2, InnerInferenceRouterAsyncInferenceOutputConfigFactory> combinedResult, Action<Humidifier.SageMaker.InferenceRouterTypes.AsyncInferenceNotificationConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithNotificationConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerInferenceRouterAsyncInferenceOutputConfigFactory, T1, T2, T3, InnerInferenceRouterAsyncInferenceNotificationConfigFactory> WithNotificationConfig<T1, T2, T3>(this CombinedResult<InnerInferenceRouterAsyncInferenceOutputConfigFactory, T1, T2, T3> combinedResult, Action<Humidifier.SageMaker.InferenceRouterTypes.AsyncInferenceNotificationConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithNotificationConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerInferenceRouterAsyncInferenceOutputConfigFactory, T2, T3, InnerInferenceRouterAsyncInferenceNotificationConfigFactory> WithNotificationConfig<T1, T2, T3>(this CombinedResult<T1, InnerInferenceRouterAsyncInferenceOutputConfigFactory, T2, T3> combinedResult, Action<Humidifier.SageMaker.InferenceRouterTypes.AsyncInferenceNotificationConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithNotificationConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerInferenceRouterAsyncInferenceOutputConfigFactory, T3, InnerInferenceRouterAsyncInferenceNotificationConfigFactory> WithNotificationConfig<T1, T2, T3>(this CombinedResult<T1, T2, InnerInferenceRouterAsyncInferenceOutputConfigFactory, T3> combinedResult, Action<Humidifier.SageMaker.InferenceRouterTypes.AsyncInferenceNotificationConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithNotificationConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerInferenceRouterAsyncInferenceOutputConfigFactory, InnerInferenceRouterAsyncInferenceNotificationConfigFactory> WithNotificationConfig<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerInferenceRouterAsyncInferenceOutputConfigFactory> combinedResult, Action<Humidifier.SageMaker.InferenceRouterTypes.AsyncInferenceNotificationConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithNotificationConfig(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerInferenceRouterAsyncInferenceOutputConfigFactory, T1, T2, T3, T4, InnerInferenceRouterAsyncInferenceNotificationConfigFactory> WithNotificationConfig<T1, T2, T3, T4>(this CombinedResult<InnerInferenceRouterAsyncInferenceOutputConfigFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.SageMaker.InferenceRouterTypes.AsyncInferenceNotificationConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNotificationConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerInferenceRouterAsyncInferenceOutputConfigFactory, T2, T3, T4, InnerInferenceRouterAsyncInferenceNotificationConfigFactory> WithNotificationConfig<T1, T2, T3, T4>(this CombinedResult<T1, InnerInferenceRouterAsyncInferenceOutputConfigFactory, T2, T3, T4> combinedResult, Action<Humidifier.SageMaker.InferenceRouterTypes.AsyncInferenceNotificationConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNotificationConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerInferenceRouterAsyncInferenceOutputConfigFactory, T3, T4, InnerInferenceRouterAsyncInferenceNotificationConfigFactory> WithNotificationConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerInferenceRouterAsyncInferenceOutputConfigFactory, T3, T4> combinedResult, Action<Humidifier.SageMaker.InferenceRouterTypes.AsyncInferenceNotificationConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNotificationConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerInferenceRouterAsyncInferenceOutputConfigFactory, T4, InnerInferenceRouterAsyncInferenceNotificationConfigFactory> WithNotificationConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerInferenceRouterAsyncInferenceOutputConfigFactory, T4> combinedResult, Action<Humidifier.SageMaker.InferenceRouterTypes.AsyncInferenceNotificationConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNotificationConfig(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerInferenceRouterAsyncInferenceOutputConfigFactory, InnerInferenceRouterAsyncInferenceNotificationConfigFactory> WithNotificationConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerInferenceRouterAsyncInferenceOutputConfigFactory> combinedResult, Action<Humidifier.SageMaker.InferenceRouterTypes.AsyncInferenceNotificationConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNotificationConfig(combinedResult.T5, subFactoryAction).T2);
}
