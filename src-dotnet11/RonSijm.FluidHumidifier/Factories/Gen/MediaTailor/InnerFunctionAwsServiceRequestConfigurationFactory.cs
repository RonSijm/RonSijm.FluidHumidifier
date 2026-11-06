// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.MediaTailor;

public class InnerFunctionAwsServiceRequestConfigurationFactory(Action<Humidifier.MediaTailor.FunctionTypes.AwsServiceRequestConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.MediaTailor.FunctionTypes.AwsServiceRequestConfiguration>
{

    internal InnerFunctionHttpRequestCacheConfigurationFactory CacheFactory { get; set; }

    protected override Humidifier.MediaTailor.FunctionTypes.AwsServiceRequestConfiguration Create()
    {
        var awsServiceRequestConfigurationResult = CreateAwsServiceRequestConfiguration();
        factoryAction?.Invoke(awsServiceRequestConfigurationResult);

        return awsServiceRequestConfigurationResult;
    }

    private Humidifier.MediaTailor.FunctionTypes.AwsServiceRequestConfiguration CreateAwsServiceRequestConfiguration()
    {
        var awsServiceRequestConfigurationResult = new Humidifier.MediaTailor.FunctionTypes.AwsServiceRequestConfiguration();

        return awsServiceRequestConfigurationResult;
    }
    public override void CreateChildren(Humidifier.MediaTailor.FunctionTypes.AwsServiceRequestConfiguration result)
    {
        base.CreateChildren(result);

        result.Cache ??= CacheFactory?.Build();
    }

} // End Of Class

public static class InnerFunctionAwsServiceRequestConfigurationFactoryExtensions
{
    public static CombinedResult<InnerFunctionAwsServiceRequestConfigurationFactory, InnerFunctionHttpRequestCacheConfigurationFactory> WithCache(this InnerFunctionAwsServiceRequestConfigurationFactory parentFactory, Action<Humidifier.MediaTailor.FunctionTypes.HttpRequestCacheConfiguration> subFactoryAction = null)
    {
        parentFactory.CacheFactory = new InnerFunctionHttpRequestCacheConfigurationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.CacheFactory);
    }

    public static CombinedResult<InnerFunctionAwsServiceRequestConfigurationFactory, T1, InnerFunctionHttpRequestCacheConfigurationFactory> WithCache<T1>(this CombinedResult<InnerFunctionAwsServiceRequestConfigurationFactory, T1> combinedResult, Action<Humidifier.MediaTailor.FunctionTypes.HttpRequestCacheConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithCache(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerFunctionAwsServiceRequestConfigurationFactory, InnerFunctionHttpRequestCacheConfigurationFactory> WithCache<T1>(this CombinedResult<T1, InnerFunctionAwsServiceRequestConfigurationFactory> combinedResult, Action<Humidifier.MediaTailor.FunctionTypes.HttpRequestCacheConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithCache(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerFunctionAwsServiceRequestConfigurationFactory, T1, T2, InnerFunctionHttpRequestCacheConfigurationFactory> WithCache<T1, T2>(this CombinedResult<InnerFunctionAwsServiceRequestConfigurationFactory, T1, T2> combinedResult, Action<Humidifier.MediaTailor.FunctionTypes.HttpRequestCacheConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCache(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerFunctionAwsServiceRequestConfigurationFactory, T2, InnerFunctionHttpRequestCacheConfigurationFactory> WithCache<T1, T2>(this CombinedResult<T1, InnerFunctionAwsServiceRequestConfigurationFactory, T2> combinedResult, Action<Humidifier.MediaTailor.FunctionTypes.HttpRequestCacheConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCache(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerFunctionAwsServiceRequestConfigurationFactory, InnerFunctionHttpRequestCacheConfigurationFactory> WithCache<T1, T2>(this CombinedResult<T1, T2, InnerFunctionAwsServiceRequestConfigurationFactory> combinedResult, Action<Humidifier.MediaTailor.FunctionTypes.HttpRequestCacheConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCache(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerFunctionAwsServiceRequestConfigurationFactory, T1, T2, T3, InnerFunctionHttpRequestCacheConfigurationFactory> WithCache<T1, T2, T3>(this CombinedResult<InnerFunctionAwsServiceRequestConfigurationFactory, T1, T2, T3> combinedResult, Action<Humidifier.MediaTailor.FunctionTypes.HttpRequestCacheConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCache(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerFunctionAwsServiceRequestConfigurationFactory, T2, T3, InnerFunctionHttpRequestCacheConfigurationFactory> WithCache<T1, T2, T3>(this CombinedResult<T1, InnerFunctionAwsServiceRequestConfigurationFactory, T2, T3> combinedResult, Action<Humidifier.MediaTailor.FunctionTypes.HttpRequestCacheConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCache(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerFunctionAwsServiceRequestConfigurationFactory, T3, InnerFunctionHttpRequestCacheConfigurationFactory> WithCache<T1, T2, T3>(this CombinedResult<T1, T2, InnerFunctionAwsServiceRequestConfigurationFactory, T3> combinedResult, Action<Humidifier.MediaTailor.FunctionTypes.HttpRequestCacheConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCache(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerFunctionAwsServiceRequestConfigurationFactory, InnerFunctionHttpRequestCacheConfigurationFactory> WithCache<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerFunctionAwsServiceRequestConfigurationFactory> combinedResult, Action<Humidifier.MediaTailor.FunctionTypes.HttpRequestCacheConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCache(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerFunctionAwsServiceRequestConfigurationFactory, T1, T2, T3, T4, InnerFunctionHttpRequestCacheConfigurationFactory> WithCache<T1, T2, T3, T4>(this CombinedResult<InnerFunctionAwsServiceRequestConfigurationFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.MediaTailor.FunctionTypes.HttpRequestCacheConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCache(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerFunctionAwsServiceRequestConfigurationFactory, T2, T3, T4, InnerFunctionHttpRequestCacheConfigurationFactory> WithCache<T1, T2, T3, T4>(this CombinedResult<T1, InnerFunctionAwsServiceRequestConfigurationFactory, T2, T3, T4> combinedResult, Action<Humidifier.MediaTailor.FunctionTypes.HttpRequestCacheConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCache(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerFunctionAwsServiceRequestConfigurationFactory, T3, T4, InnerFunctionHttpRequestCacheConfigurationFactory> WithCache<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerFunctionAwsServiceRequestConfigurationFactory, T3, T4> combinedResult, Action<Humidifier.MediaTailor.FunctionTypes.HttpRequestCacheConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCache(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerFunctionAwsServiceRequestConfigurationFactory, T4, InnerFunctionHttpRequestCacheConfigurationFactory> WithCache<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerFunctionAwsServiceRequestConfigurationFactory, T4> combinedResult, Action<Humidifier.MediaTailor.FunctionTypes.HttpRequestCacheConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCache(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerFunctionAwsServiceRequestConfigurationFactory, InnerFunctionHttpRequestCacheConfigurationFactory> WithCache<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerFunctionAwsServiceRequestConfigurationFactory> combinedResult, Action<Humidifier.MediaTailor.FunctionTypes.HttpRequestCacheConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCache(combinedResult.T5, subFactoryAction).T2);
}
