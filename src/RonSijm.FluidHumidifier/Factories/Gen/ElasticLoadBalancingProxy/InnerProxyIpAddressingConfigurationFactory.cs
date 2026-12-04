// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ElasticLoadBalancingProxy;

public class InnerProxyIpAddressingConfigurationFactory(Action<Humidifier.ElasticLoadBalancingProxy.ProxyTypes.IpAddressingConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.ElasticLoadBalancingProxy.ProxyTypes.IpAddressingConfiguration>
{

    protected override Humidifier.ElasticLoadBalancingProxy.ProxyTypes.IpAddressingConfiguration Create()
    {
        var ipAddressingConfigurationResult = CreateIpAddressingConfiguration();
        factoryAction?.Invoke(ipAddressingConfigurationResult);

        return ipAddressingConfigurationResult;
    }

    private Humidifier.ElasticLoadBalancingProxy.ProxyTypes.IpAddressingConfiguration CreateIpAddressingConfiguration()
    {
        var ipAddressingConfigurationResult = new Humidifier.ElasticLoadBalancingProxy.ProxyTypes.IpAddressingConfiguration();

        return ipAddressingConfigurationResult;
    }

} // End Of Class

public static class InnerProxyIpAddressingConfigurationFactoryExtensions
{
}
