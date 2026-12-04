// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.SageMaker;

public class InnerInferenceRouterAsyncInferenceClientConfigFactory(Action<Humidifier.SageMaker.InferenceRouterTypes.AsyncInferenceClientConfig> factoryAction = null) : SubResourceFactory<Humidifier.SageMaker.InferenceRouterTypes.AsyncInferenceClientConfig>
{

    protected override Humidifier.SageMaker.InferenceRouterTypes.AsyncInferenceClientConfig Create()
    {
        var asyncInferenceClientConfigResult = CreateAsyncInferenceClientConfig();
        factoryAction?.Invoke(asyncInferenceClientConfigResult);

        return asyncInferenceClientConfigResult;
    }

    private Humidifier.SageMaker.InferenceRouterTypes.AsyncInferenceClientConfig CreateAsyncInferenceClientConfig()
    {
        var asyncInferenceClientConfigResult = new Humidifier.SageMaker.InferenceRouterTypes.AsyncInferenceClientConfig();

        return asyncInferenceClientConfigResult;
    }

} // End Of Class

public static class InnerInferenceRouterAsyncInferenceClientConfigFactoryExtensions
{
}
