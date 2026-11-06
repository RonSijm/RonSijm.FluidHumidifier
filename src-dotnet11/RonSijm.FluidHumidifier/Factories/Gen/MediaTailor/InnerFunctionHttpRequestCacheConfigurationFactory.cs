// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.MediaTailor;

public class InnerFunctionHttpRequestCacheConfigurationFactory(Action<Humidifier.MediaTailor.FunctionTypes.HttpRequestCacheConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.MediaTailor.FunctionTypes.HttpRequestCacheConfiguration>
{

    protected override Humidifier.MediaTailor.FunctionTypes.HttpRequestCacheConfiguration Create()
    {
        var httpRequestCacheConfigurationResult = CreateHttpRequestCacheConfiguration();
        factoryAction?.Invoke(httpRequestCacheConfigurationResult);

        return httpRequestCacheConfigurationResult;
    }

    private Humidifier.MediaTailor.FunctionTypes.HttpRequestCacheConfiguration CreateHttpRequestCacheConfiguration()
    {
        var httpRequestCacheConfigurationResult = new Humidifier.MediaTailor.FunctionTypes.HttpRequestCacheConfiguration();

        return httpRequestCacheConfigurationResult;
    }

} // End Of Class

public static class InnerFunctionHttpRequestCacheConfigurationFactoryExtensions
{
}
