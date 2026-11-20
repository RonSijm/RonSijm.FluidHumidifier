// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Lambda;

public class InnerNetworkConnectorElasticIpConfigurationFactory(Action<Humidifier.Lambda.NetworkConnectorTypes.ElasticIpConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.Lambda.NetworkConnectorTypes.ElasticIpConfiguration>
{

    protected override Humidifier.Lambda.NetworkConnectorTypes.ElasticIpConfiguration Create()
    {
        var elasticIpConfigurationResult = CreateElasticIpConfiguration();
        factoryAction?.Invoke(elasticIpConfigurationResult);

        return elasticIpConfigurationResult;
    }

    private Humidifier.Lambda.NetworkConnectorTypes.ElasticIpConfiguration CreateElasticIpConfiguration()
    {
        var elasticIpConfigurationResult = new Humidifier.Lambda.NetworkConnectorTypes.ElasticIpConfiguration();

        return elasticIpConfigurationResult;
    }

} // End Of Class

public static class InnerNetworkConnectorElasticIpConfigurationFactoryExtensions
{
}
