// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.NetworkManager;

public class SseConnectFactory(string resourceName = null, Action<Humidifier.NetworkManager.SseConnect> factoryAction = null) : ResourceFactory<Humidifier.NetworkManager.SseConnect>(resourceName)
{

    internal List<InnerSseConnectSseRegionFactory> SseRegionsFactories { get; set; } = [];

    protected override Humidifier.NetworkManager.SseConnect Create()
    {
        var sseConnectResult = CreateSseConnect();
        factoryAction?.Invoke(sseConnectResult);

        return sseConnectResult;
    }

    private Humidifier.NetworkManager.SseConnect CreateSseConnect()
    {
        var sseConnectResult = new Humidifier.NetworkManager.SseConnect
        {
            GivenName = InputResourceName,
        };

        return sseConnectResult;
    }
    public override void CreateChildren(Humidifier.NetworkManager.SseConnect result)
    {
        base.CreateChildren(result);

        result.SseRegions = SseRegionsFactories.Any() ? SseRegionsFactories.Select(x => x.Build()).ToList() : null;
    }

} // End Of Class

public static class SseConnectFactoryExtensions
{
    public static CombinedResult<SseConnectFactory, InnerSseConnectSseRegionFactory> WithSseRegions(this SseConnectFactory parentFactory, Action<Humidifier.NetworkManager.SseConnectTypes.SseRegion> subFactoryAction = null)
    {
        var factory = new InnerSseConnectSseRegionFactory(subFactoryAction);
        parentFactory.SseRegionsFactories.Add(factory);
        return CombinedResultFactory.Create(parentFactory, factory);
    }
    public static CombinedResult<SseConnectFactory, T1, InnerSseConnectSseRegionFactory> WithSseRegions<T1>(this CombinedResult<SseConnectFactory, T1> combinedResult, Action<Humidifier.NetworkManager.SseConnectTypes.SseRegion> subFactoryAction = null) => new (combinedResult, combinedResult, WithSseRegions(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, SseConnectFactory, InnerSseConnectSseRegionFactory> WithSseRegions<T1>(this CombinedResult<T1, SseConnectFactory> combinedResult, Action<Humidifier.NetworkManager.SseConnectTypes.SseRegion> subFactoryAction = null) => new (combinedResult, combinedResult, WithSseRegions(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<SseConnectFactory, T1, T2, InnerSseConnectSseRegionFactory> WithSseRegions<T1, T2>(this CombinedResult<SseConnectFactory, T1, T2> combinedResult, Action<Humidifier.NetworkManager.SseConnectTypes.SseRegion> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithSseRegions(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, SseConnectFactory, T2, InnerSseConnectSseRegionFactory> WithSseRegions<T1, T2>(this CombinedResult<T1, SseConnectFactory, T2> combinedResult, Action<Humidifier.NetworkManager.SseConnectTypes.SseRegion> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithSseRegions(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, SseConnectFactory, InnerSseConnectSseRegionFactory> WithSseRegions<T1, T2>(this CombinedResult<T1, T2, SseConnectFactory> combinedResult, Action<Humidifier.NetworkManager.SseConnectTypes.SseRegion> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithSseRegions(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<SseConnectFactory, T1, T2, T3, InnerSseConnectSseRegionFactory> WithSseRegions<T1, T2, T3>(this CombinedResult<SseConnectFactory, T1, T2, T3> combinedResult, Action<Humidifier.NetworkManager.SseConnectTypes.SseRegion> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSseRegions(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, SseConnectFactory, T2, T3, InnerSseConnectSseRegionFactory> WithSseRegions<T1, T2, T3>(this CombinedResult<T1, SseConnectFactory, T2, T3> combinedResult, Action<Humidifier.NetworkManager.SseConnectTypes.SseRegion> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSseRegions(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, SseConnectFactory, T3, InnerSseConnectSseRegionFactory> WithSseRegions<T1, T2, T3>(this CombinedResult<T1, T2, SseConnectFactory, T3> combinedResult, Action<Humidifier.NetworkManager.SseConnectTypes.SseRegion> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSseRegions(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, SseConnectFactory, InnerSseConnectSseRegionFactory> WithSseRegions<T1, T2, T3>(this CombinedResult<T1, T2, T3, SseConnectFactory> combinedResult, Action<Humidifier.NetworkManager.SseConnectTypes.SseRegion> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSseRegions(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<SseConnectFactory, T1, T2, T3, T4, InnerSseConnectSseRegionFactory> WithSseRegions<T1, T2, T3, T4>(this CombinedResult<SseConnectFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.NetworkManager.SseConnectTypes.SseRegion> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSseRegions(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, SseConnectFactory, T2, T3, T4, InnerSseConnectSseRegionFactory> WithSseRegions<T1, T2, T3, T4>(this CombinedResult<T1, SseConnectFactory, T2, T3, T4> combinedResult, Action<Humidifier.NetworkManager.SseConnectTypes.SseRegion> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSseRegions(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, SseConnectFactory, T3, T4, InnerSseConnectSseRegionFactory> WithSseRegions<T1, T2, T3, T4>(this CombinedResult<T1, T2, SseConnectFactory, T3, T4> combinedResult, Action<Humidifier.NetworkManager.SseConnectTypes.SseRegion> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSseRegions(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, SseConnectFactory, T4, InnerSseConnectSseRegionFactory> WithSseRegions<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, SseConnectFactory, T4> combinedResult, Action<Humidifier.NetworkManager.SseConnectTypes.SseRegion> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSseRegions(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, SseConnectFactory, InnerSseConnectSseRegionFactory> WithSseRegions<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, SseConnectFactory> combinedResult, Action<Humidifier.NetworkManager.SseConnectTypes.SseRegion> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSseRegions(combinedResult.T5, subFactoryAction).T2);
}
