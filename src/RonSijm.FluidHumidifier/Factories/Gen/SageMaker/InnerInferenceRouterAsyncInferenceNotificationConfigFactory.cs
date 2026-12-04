// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.SageMaker;

public class InnerInferenceRouterAsyncInferenceNotificationConfigFactory(Action<Humidifier.SageMaker.InferenceRouterTypes.AsyncInferenceNotificationConfig> factoryAction = null) : SubResourceFactory<Humidifier.SageMaker.InferenceRouterTypes.AsyncInferenceNotificationConfig>
{

    protected override Humidifier.SageMaker.InferenceRouterTypes.AsyncInferenceNotificationConfig Create()
    {
        var asyncInferenceNotificationConfigResult = CreateAsyncInferenceNotificationConfig();
        factoryAction?.Invoke(asyncInferenceNotificationConfigResult);

        return asyncInferenceNotificationConfigResult;
    }

    private Humidifier.SageMaker.InferenceRouterTypes.AsyncInferenceNotificationConfig CreateAsyncInferenceNotificationConfig()
    {
        var asyncInferenceNotificationConfigResult = new Humidifier.SageMaker.InferenceRouterTypes.AsyncInferenceNotificationConfig();

        return asyncInferenceNotificationConfigResult;
    }

} // End Of Class

public static class InnerInferenceRouterAsyncInferenceNotificationConfigFactoryExtensions
{
}
