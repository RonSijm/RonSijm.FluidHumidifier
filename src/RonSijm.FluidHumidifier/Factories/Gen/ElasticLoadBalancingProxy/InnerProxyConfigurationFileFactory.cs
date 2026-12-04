// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ElasticLoadBalancingProxy;

public class InnerProxyConfigurationFileFactory(Action<Humidifier.ElasticLoadBalancingProxy.ProxyTypes.ConfigurationFile> factoryAction = null) : SubResourceFactory<Humidifier.ElasticLoadBalancingProxy.ProxyTypes.ConfigurationFile>
{

    protected override Humidifier.ElasticLoadBalancingProxy.ProxyTypes.ConfigurationFile Create()
    {
        var configurationFileResult = CreateConfigurationFile();
        factoryAction?.Invoke(configurationFileResult);

        return configurationFileResult;
    }

    private Humidifier.ElasticLoadBalancingProxy.ProxyTypes.ConfigurationFile CreateConfigurationFile()
    {
        var configurationFileResult = new Humidifier.ElasticLoadBalancingProxy.ProxyTypes.ConfigurationFile();

        return configurationFileResult;
    }

} // End Of Class

public static class InnerProxyConfigurationFileFactoryExtensions
{
}
