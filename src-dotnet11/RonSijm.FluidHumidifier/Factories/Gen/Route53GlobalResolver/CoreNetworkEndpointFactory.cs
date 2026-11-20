// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Route53GlobalResolver;

public class CoreNetworkEndpointFactory(string resourceName = null, Action<Humidifier.Route53GlobalResolver.CoreNetworkEndpoint> factoryAction = null) : ResourceFactory<Humidifier.Route53GlobalResolver.CoreNetworkEndpoint>(resourceName)
{

    internal List<InnerCoreNetworkEndpointIpAddressFactory> IpAddressesFactories { get; set; } = [];

    protected override Humidifier.Route53GlobalResolver.CoreNetworkEndpoint Create()
    {
        var coreNetworkEndpointResult = CreateCoreNetworkEndpoint();
        factoryAction?.Invoke(coreNetworkEndpointResult);

        return coreNetworkEndpointResult;
    }

    private Humidifier.Route53GlobalResolver.CoreNetworkEndpoint CreateCoreNetworkEndpoint()
    {
        var coreNetworkEndpointResult = new Humidifier.Route53GlobalResolver.CoreNetworkEndpoint
        {
            GivenName = InputResourceName,
        };

        return coreNetworkEndpointResult;
    }
    public override void CreateChildren(Humidifier.Route53GlobalResolver.CoreNetworkEndpoint result)
    {
        base.CreateChildren(result);

        result.IpAddresses = IpAddressesFactories.Any() ? IpAddressesFactories.Select(x => x.Build()).ToList() : null;
    }

} // End Of Class

public static class CoreNetworkEndpointFactoryExtensions
{
    public static CombinedResult<CoreNetworkEndpointFactory, InnerCoreNetworkEndpointIpAddressFactory> WithIpAddresses(this CoreNetworkEndpointFactory parentFactory, Action<Humidifier.Route53GlobalResolver.CoreNetworkEndpointTypes.IpAddress> subFactoryAction = null)
    {
        var factory = new InnerCoreNetworkEndpointIpAddressFactory(subFactoryAction);
        parentFactory.IpAddressesFactories.Add(factory);
        return CombinedResultFactory.Create(parentFactory, factory);
    }
    public static CombinedResult<CoreNetworkEndpointFactory, T1, InnerCoreNetworkEndpointIpAddressFactory> WithIpAddresses<T1>(this CombinedResult<CoreNetworkEndpointFactory, T1> combinedResult, Action<Humidifier.Route53GlobalResolver.CoreNetworkEndpointTypes.IpAddress> subFactoryAction = null) => new (combinedResult, combinedResult, WithIpAddresses(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, CoreNetworkEndpointFactory, InnerCoreNetworkEndpointIpAddressFactory> WithIpAddresses<T1>(this CombinedResult<T1, CoreNetworkEndpointFactory> combinedResult, Action<Humidifier.Route53GlobalResolver.CoreNetworkEndpointTypes.IpAddress> subFactoryAction = null) => new (combinedResult, combinedResult, WithIpAddresses(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<CoreNetworkEndpointFactory, T1, T2, InnerCoreNetworkEndpointIpAddressFactory> WithIpAddresses<T1, T2>(this CombinedResult<CoreNetworkEndpointFactory, T1, T2> combinedResult, Action<Humidifier.Route53GlobalResolver.CoreNetworkEndpointTypes.IpAddress> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithIpAddresses(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, CoreNetworkEndpointFactory, T2, InnerCoreNetworkEndpointIpAddressFactory> WithIpAddresses<T1, T2>(this CombinedResult<T1, CoreNetworkEndpointFactory, T2> combinedResult, Action<Humidifier.Route53GlobalResolver.CoreNetworkEndpointTypes.IpAddress> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithIpAddresses(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, CoreNetworkEndpointFactory, InnerCoreNetworkEndpointIpAddressFactory> WithIpAddresses<T1, T2>(this CombinedResult<T1, T2, CoreNetworkEndpointFactory> combinedResult, Action<Humidifier.Route53GlobalResolver.CoreNetworkEndpointTypes.IpAddress> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithIpAddresses(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<CoreNetworkEndpointFactory, T1, T2, T3, InnerCoreNetworkEndpointIpAddressFactory> WithIpAddresses<T1, T2, T3>(this CombinedResult<CoreNetworkEndpointFactory, T1, T2, T3> combinedResult, Action<Humidifier.Route53GlobalResolver.CoreNetworkEndpointTypes.IpAddress> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithIpAddresses(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, CoreNetworkEndpointFactory, T2, T3, InnerCoreNetworkEndpointIpAddressFactory> WithIpAddresses<T1, T2, T3>(this CombinedResult<T1, CoreNetworkEndpointFactory, T2, T3> combinedResult, Action<Humidifier.Route53GlobalResolver.CoreNetworkEndpointTypes.IpAddress> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithIpAddresses(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, CoreNetworkEndpointFactory, T3, InnerCoreNetworkEndpointIpAddressFactory> WithIpAddresses<T1, T2, T3>(this CombinedResult<T1, T2, CoreNetworkEndpointFactory, T3> combinedResult, Action<Humidifier.Route53GlobalResolver.CoreNetworkEndpointTypes.IpAddress> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithIpAddresses(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, CoreNetworkEndpointFactory, InnerCoreNetworkEndpointIpAddressFactory> WithIpAddresses<T1, T2, T3>(this CombinedResult<T1, T2, T3, CoreNetworkEndpointFactory> combinedResult, Action<Humidifier.Route53GlobalResolver.CoreNetworkEndpointTypes.IpAddress> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithIpAddresses(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<CoreNetworkEndpointFactory, T1, T2, T3, T4, InnerCoreNetworkEndpointIpAddressFactory> WithIpAddresses<T1, T2, T3, T4>(this CombinedResult<CoreNetworkEndpointFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.Route53GlobalResolver.CoreNetworkEndpointTypes.IpAddress> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithIpAddresses(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, CoreNetworkEndpointFactory, T2, T3, T4, InnerCoreNetworkEndpointIpAddressFactory> WithIpAddresses<T1, T2, T3, T4>(this CombinedResult<T1, CoreNetworkEndpointFactory, T2, T3, T4> combinedResult, Action<Humidifier.Route53GlobalResolver.CoreNetworkEndpointTypes.IpAddress> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithIpAddresses(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, CoreNetworkEndpointFactory, T3, T4, InnerCoreNetworkEndpointIpAddressFactory> WithIpAddresses<T1, T2, T3, T4>(this CombinedResult<T1, T2, CoreNetworkEndpointFactory, T3, T4> combinedResult, Action<Humidifier.Route53GlobalResolver.CoreNetworkEndpointTypes.IpAddress> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithIpAddresses(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, CoreNetworkEndpointFactory, T4, InnerCoreNetworkEndpointIpAddressFactory> WithIpAddresses<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, CoreNetworkEndpointFactory, T4> combinedResult, Action<Humidifier.Route53GlobalResolver.CoreNetworkEndpointTypes.IpAddress> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithIpAddresses(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, CoreNetworkEndpointFactory, InnerCoreNetworkEndpointIpAddressFactory> WithIpAddresses<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, CoreNetworkEndpointFactory> combinedResult, Action<Humidifier.Route53GlobalResolver.CoreNetworkEndpointTypes.IpAddress> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithIpAddresses(combinedResult.T5, subFactoryAction).T2);
}
