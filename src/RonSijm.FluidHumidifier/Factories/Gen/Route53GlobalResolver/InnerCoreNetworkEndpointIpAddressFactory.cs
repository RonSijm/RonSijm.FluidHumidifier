// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Route53GlobalResolver;

public class InnerCoreNetworkEndpointIpAddressFactory(Action<Humidifier.Route53GlobalResolver.CoreNetworkEndpointTypes.IpAddress> factoryAction = null) : SubResourceFactory<Humidifier.Route53GlobalResolver.CoreNetworkEndpointTypes.IpAddress>
{

    protected override Humidifier.Route53GlobalResolver.CoreNetworkEndpointTypes.IpAddress Create()
    {
        var ipAddressResult = CreateIpAddress();
        factoryAction?.Invoke(ipAddressResult);

        return ipAddressResult;
    }

    private Humidifier.Route53GlobalResolver.CoreNetworkEndpointTypes.IpAddress CreateIpAddress()
    {
        var ipAddressResult = new Humidifier.Route53GlobalResolver.CoreNetworkEndpointTypes.IpAddress();

        return ipAddressResult;
    }

} // End Of Class

public static class InnerCoreNetworkEndpointIpAddressFactoryExtensions
{
}
