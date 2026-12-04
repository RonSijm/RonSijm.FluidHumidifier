// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ElasticLoadBalancingProxy;

public class InnerProxyConfigurationArchiveFactory(Action<Humidifier.ElasticLoadBalancingProxy.ProxyTypes.ConfigurationArchive> factoryAction = null) : SubResourceFactory<Humidifier.ElasticLoadBalancingProxy.ProxyTypes.ConfigurationArchive>
{

    protected override Humidifier.ElasticLoadBalancingProxy.ProxyTypes.ConfigurationArchive Create()
    {
        var configurationArchiveResult = CreateConfigurationArchive();
        factoryAction?.Invoke(configurationArchiveResult);

        return configurationArchiveResult;
    }

    private Humidifier.ElasticLoadBalancingProxy.ProxyTypes.ConfigurationArchive CreateConfigurationArchive()
    {
        var configurationArchiveResult = new Humidifier.ElasticLoadBalancingProxy.ProxyTypes.ConfigurationArchive();

        return configurationArchiveResult;
    }

} // End Of Class

public static class InnerProxyConfigurationArchiveFactoryExtensions
{
}
