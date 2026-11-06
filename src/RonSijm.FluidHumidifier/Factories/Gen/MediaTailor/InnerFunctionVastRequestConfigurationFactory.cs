// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.MediaTailor;

public class InnerFunctionVastRequestConfigurationFactory(Action<Humidifier.MediaTailor.FunctionTypes.VastRequestConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.MediaTailor.FunctionTypes.VastRequestConfiguration>
{

    internal InnerFunctionHttpRequestCacheConfigurationFactory CacheFactory { get; set; }

    protected override Humidifier.MediaTailor.FunctionTypes.VastRequestConfiguration Create()
    {
        var vastRequestConfigurationResult = CreateVastRequestConfiguration();
        factoryAction?.Invoke(vastRequestConfigurationResult);

        return vastRequestConfigurationResult;
    }

    private Humidifier.MediaTailor.FunctionTypes.VastRequestConfiguration CreateVastRequestConfiguration()
    {
        var vastRequestConfigurationResult = new Humidifier.MediaTailor.FunctionTypes.VastRequestConfiguration();

        return vastRequestConfigurationResult;
    }
    public override void CreateChildren(Humidifier.MediaTailor.FunctionTypes.VastRequestConfiguration result)
    {
        base.CreateChildren(result);

        result.Cache ??= CacheFactory?.Build();
    }

} // End Of Class

public static class InnerFunctionVastRequestConfigurationFactoryExtensions
{
    public static CombinedResult<InnerFunctionVastRequestConfigurationFactory, InnerFunctionHttpRequestCacheConfigurationFactory> WithCache(this InnerFunctionVastRequestConfigurationFactory parentFactory, Action<Humidifier.MediaTailor.FunctionTypes.HttpRequestCacheConfiguration> subFactoryAction = null)
    {
        parentFactory.CacheFactory = new InnerFunctionHttpRequestCacheConfigurationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.CacheFactory);
    }

    public static CombinedResult<InnerFunctionVastRequestConfigurationFactory, T1, InnerFunctionHttpRequestCacheConfigurationFactory> WithCache<T1>(this CombinedResult<InnerFunctionVastRequestConfigurationFactory, T1> combinedResult, Action<Humidifier.MediaTailor.FunctionTypes.HttpRequestCacheConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithCache(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerFunctionVastRequestConfigurationFactory, InnerFunctionHttpRequestCacheConfigurationFactory> WithCache<T1>(this CombinedResult<T1, InnerFunctionVastRequestConfigurationFactory> combinedResult, Action<Humidifier.MediaTailor.FunctionTypes.HttpRequestCacheConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithCache(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerFunctionVastRequestConfigurationFactory, T1, T2, InnerFunctionHttpRequestCacheConfigurationFactory> WithCache<T1, T2>(this CombinedResult<InnerFunctionVastRequestConfigurationFactory, T1, T2> combinedResult, Action<Humidifier.MediaTailor.FunctionTypes.HttpRequestCacheConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCache(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerFunctionVastRequestConfigurationFactory, T2, InnerFunctionHttpRequestCacheConfigurationFactory> WithCache<T1, T2>(this CombinedResult<T1, InnerFunctionVastRequestConfigurationFactory, T2> combinedResult, Action<Humidifier.MediaTailor.FunctionTypes.HttpRequestCacheConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCache(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerFunctionVastRequestConfigurationFactory, InnerFunctionHttpRequestCacheConfigurationFactory> WithCache<T1, T2>(this CombinedResult<T1, T2, InnerFunctionVastRequestConfigurationFactory> combinedResult, Action<Humidifier.MediaTailor.FunctionTypes.HttpRequestCacheConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCache(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerFunctionVastRequestConfigurationFactory, T1, T2, T3, InnerFunctionHttpRequestCacheConfigurationFactory> WithCache<T1, T2, T3>(this CombinedResult<InnerFunctionVastRequestConfigurationFactory, T1, T2, T3> combinedResult, Action<Humidifier.MediaTailor.FunctionTypes.HttpRequestCacheConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCache(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerFunctionVastRequestConfigurationFactory, T2, T3, InnerFunctionHttpRequestCacheConfigurationFactory> WithCache<T1, T2, T3>(this CombinedResult<T1, InnerFunctionVastRequestConfigurationFactory, T2, T3> combinedResult, Action<Humidifier.MediaTailor.FunctionTypes.HttpRequestCacheConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCache(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerFunctionVastRequestConfigurationFactory, T3, InnerFunctionHttpRequestCacheConfigurationFactory> WithCache<T1, T2, T3>(this CombinedResult<T1, T2, InnerFunctionVastRequestConfigurationFactory, T3> combinedResult, Action<Humidifier.MediaTailor.FunctionTypes.HttpRequestCacheConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCache(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerFunctionVastRequestConfigurationFactory, InnerFunctionHttpRequestCacheConfigurationFactory> WithCache<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerFunctionVastRequestConfigurationFactory> combinedResult, Action<Humidifier.MediaTailor.FunctionTypes.HttpRequestCacheConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCache(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerFunctionVastRequestConfigurationFactory, T1, T2, T3, T4, InnerFunctionHttpRequestCacheConfigurationFactory> WithCache<T1, T2, T3, T4>(this CombinedResult<InnerFunctionVastRequestConfigurationFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.MediaTailor.FunctionTypes.HttpRequestCacheConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCache(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerFunctionVastRequestConfigurationFactory, T2, T3, T4, InnerFunctionHttpRequestCacheConfigurationFactory> WithCache<T1, T2, T3, T4>(this CombinedResult<T1, InnerFunctionVastRequestConfigurationFactory, T2, T3, T4> combinedResult, Action<Humidifier.MediaTailor.FunctionTypes.HttpRequestCacheConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCache(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerFunctionVastRequestConfigurationFactory, T3, T4, InnerFunctionHttpRequestCacheConfigurationFactory> WithCache<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerFunctionVastRequestConfigurationFactory, T3, T4> combinedResult, Action<Humidifier.MediaTailor.FunctionTypes.HttpRequestCacheConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCache(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerFunctionVastRequestConfigurationFactory, T4, InnerFunctionHttpRequestCacheConfigurationFactory> WithCache<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerFunctionVastRequestConfigurationFactory, T4> combinedResult, Action<Humidifier.MediaTailor.FunctionTypes.HttpRequestCacheConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCache(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerFunctionVastRequestConfigurationFactory, InnerFunctionHttpRequestCacheConfigurationFactory> WithCache<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerFunctionVastRequestConfigurationFactory> combinedResult, Action<Humidifier.MediaTailor.FunctionTypes.HttpRequestCacheConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCache(combinedResult.T5, subFactoryAction).T2);
}
