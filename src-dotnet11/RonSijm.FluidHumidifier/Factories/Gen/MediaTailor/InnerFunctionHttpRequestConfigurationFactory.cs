// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.MediaTailor;

public class InnerFunctionHttpRequestConfigurationFactory(Action<Humidifier.MediaTailor.FunctionTypes.HttpRequestConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.MediaTailor.FunctionTypes.HttpRequestConfiguration>
{

    internal InnerFunctionHttpRequestCacheConfigurationFactory CacheFactory { get; set; }

    protected override Humidifier.MediaTailor.FunctionTypes.HttpRequestConfiguration Create()
    {
        var httpRequestConfigurationResult = CreateHttpRequestConfiguration();
        factoryAction?.Invoke(httpRequestConfigurationResult);

        return httpRequestConfigurationResult;
    }

    private Humidifier.MediaTailor.FunctionTypes.HttpRequestConfiguration CreateHttpRequestConfiguration()
    {
        var httpRequestConfigurationResult = new Humidifier.MediaTailor.FunctionTypes.HttpRequestConfiguration();

        return httpRequestConfigurationResult;
    }
    public override void CreateChildren(Humidifier.MediaTailor.FunctionTypes.HttpRequestConfiguration result)
    {
        base.CreateChildren(result);

        result.Cache ??= CacheFactory?.Build();
    }

} // End Of Class

public static class InnerFunctionHttpRequestConfigurationFactoryExtensions
{
    public static CombinedResult<InnerFunctionHttpRequestConfigurationFactory, InnerFunctionHttpRequestCacheConfigurationFactory> WithCache(this InnerFunctionHttpRequestConfigurationFactory parentFactory, Action<Humidifier.MediaTailor.FunctionTypes.HttpRequestCacheConfiguration> subFactoryAction = null)
    {
        parentFactory.CacheFactory = new InnerFunctionHttpRequestCacheConfigurationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.CacheFactory);
    }

    public static CombinedResult<InnerFunctionHttpRequestConfigurationFactory, T1, InnerFunctionHttpRequestCacheConfigurationFactory> WithCache<T1>(this CombinedResult<InnerFunctionHttpRequestConfigurationFactory, T1> combinedResult, Action<Humidifier.MediaTailor.FunctionTypes.HttpRequestCacheConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithCache(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerFunctionHttpRequestConfigurationFactory, InnerFunctionHttpRequestCacheConfigurationFactory> WithCache<T1>(this CombinedResult<T1, InnerFunctionHttpRequestConfigurationFactory> combinedResult, Action<Humidifier.MediaTailor.FunctionTypes.HttpRequestCacheConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithCache(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerFunctionHttpRequestConfigurationFactory, T1, T2, InnerFunctionHttpRequestCacheConfigurationFactory> WithCache<T1, T2>(this CombinedResult<InnerFunctionHttpRequestConfigurationFactory, T1, T2> combinedResult, Action<Humidifier.MediaTailor.FunctionTypes.HttpRequestCacheConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCache(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerFunctionHttpRequestConfigurationFactory, T2, InnerFunctionHttpRequestCacheConfigurationFactory> WithCache<T1, T2>(this CombinedResult<T1, InnerFunctionHttpRequestConfigurationFactory, T2> combinedResult, Action<Humidifier.MediaTailor.FunctionTypes.HttpRequestCacheConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCache(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerFunctionHttpRequestConfigurationFactory, InnerFunctionHttpRequestCacheConfigurationFactory> WithCache<T1, T2>(this CombinedResult<T1, T2, InnerFunctionHttpRequestConfigurationFactory> combinedResult, Action<Humidifier.MediaTailor.FunctionTypes.HttpRequestCacheConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCache(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerFunctionHttpRequestConfigurationFactory, T1, T2, T3, InnerFunctionHttpRequestCacheConfigurationFactory> WithCache<T1, T2, T3>(this CombinedResult<InnerFunctionHttpRequestConfigurationFactory, T1, T2, T3> combinedResult, Action<Humidifier.MediaTailor.FunctionTypes.HttpRequestCacheConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCache(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerFunctionHttpRequestConfigurationFactory, T2, T3, InnerFunctionHttpRequestCacheConfigurationFactory> WithCache<T1, T2, T3>(this CombinedResult<T1, InnerFunctionHttpRequestConfigurationFactory, T2, T3> combinedResult, Action<Humidifier.MediaTailor.FunctionTypes.HttpRequestCacheConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCache(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerFunctionHttpRequestConfigurationFactory, T3, InnerFunctionHttpRequestCacheConfigurationFactory> WithCache<T1, T2, T3>(this CombinedResult<T1, T2, InnerFunctionHttpRequestConfigurationFactory, T3> combinedResult, Action<Humidifier.MediaTailor.FunctionTypes.HttpRequestCacheConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCache(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerFunctionHttpRequestConfigurationFactory, InnerFunctionHttpRequestCacheConfigurationFactory> WithCache<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerFunctionHttpRequestConfigurationFactory> combinedResult, Action<Humidifier.MediaTailor.FunctionTypes.HttpRequestCacheConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCache(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerFunctionHttpRequestConfigurationFactory, T1, T2, T3, T4, InnerFunctionHttpRequestCacheConfigurationFactory> WithCache<T1, T2, T3, T4>(this CombinedResult<InnerFunctionHttpRequestConfigurationFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.MediaTailor.FunctionTypes.HttpRequestCacheConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCache(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerFunctionHttpRequestConfigurationFactory, T2, T3, T4, InnerFunctionHttpRequestCacheConfigurationFactory> WithCache<T1, T2, T3, T4>(this CombinedResult<T1, InnerFunctionHttpRequestConfigurationFactory, T2, T3, T4> combinedResult, Action<Humidifier.MediaTailor.FunctionTypes.HttpRequestCacheConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCache(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerFunctionHttpRequestConfigurationFactory, T3, T4, InnerFunctionHttpRequestCacheConfigurationFactory> WithCache<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerFunctionHttpRequestConfigurationFactory, T3, T4> combinedResult, Action<Humidifier.MediaTailor.FunctionTypes.HttpRequestCacheConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCache(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerFunctionHttpRequestConfigurationFactory, T4, InnerFunctionHttpRequestCacheConfigurationFactory> WithCache<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerFunctionHttpRequestConfigurationFactory, T4> combinedResult, Action<Humidifier.MediaTailor.FunctionTypes.HttpRequestCacheConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCache(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerFunctionHttpRequestConfigurationFactory, InnerFunctionHttpRequestCacheConfigurationFactory> WithCache<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerFunctionHttpRequestConfigurationFactory> combinedResult, Action<Humidifier.MediaTailor.FunctionTypes.HttpRequestCacheConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCache(combinedResult.T5, subFactoryAction).T2);
}
