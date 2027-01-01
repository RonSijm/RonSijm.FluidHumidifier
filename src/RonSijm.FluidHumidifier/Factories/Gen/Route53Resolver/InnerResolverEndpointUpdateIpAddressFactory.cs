// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Route53Resolver;

public class InnerResolverEndpointUpdateIpAddressFactory(Action<Humidifier.Route53Resolver.ResolverEndpointTypes.UpdateIpAddress> factoryAction = null) : SubResourceFactory<Humidifier.Route53Resolver.ResolverEndpointTypes.UpdateIpAddress>
{

    protected override Humidifier.Route53Resolver.ResolverEndpointTypes.UpdateIpAddress Create()
    {
        var updateIpAddressResult = CreateUpdateIpAddress();
        factoryAction?.Invoke(updateIpAddressResult);

        return updateIpAddressResult;
    }

    private Humidifier.Route53Resolver.ResolverEndpointTypes.UpdateIpAddress CreateUpdateIpAddress()
    {
        var updateIpAddressResult = new Humidifier.Route53Resolver.ResolverEndpointTypes.UpdateIpAddress();

        return updateIpAddressResult;
    }

} // End Of Class

public static class InnerResolverEndpointUpdateIpAddressFactoryExtensions
{
}
