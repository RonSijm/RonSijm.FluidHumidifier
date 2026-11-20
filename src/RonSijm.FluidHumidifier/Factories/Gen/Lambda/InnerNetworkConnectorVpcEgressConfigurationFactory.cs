// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Lambda;

public class InnerNetworkConnectorVpcEgressConfigurationFactory(Action<Humidifier.Lambda.NetworkConnectorTypes.VpcEgressConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.Lambda.NetworkConnectorTypes.VpcEgressConfiguration>
{

    internal InnerNetworkConnectorElasticIpConfigurationFactory ElasticIpConfigurationFactory { get; set; }

    protected override Humidifier.Lambda.NetworkConnectorTypes.VpcEgressConfiguration Create()
    {
        var vpcEgressConfigurationResult = CreateVpcEgressConfiguration();
        factoryAction?.Invoke(vpcEgressConfigurationResult);

        return vpcEgressConfigurationResult;
    }

    private Humidifier.Lambda.NetworkConnectorTypes.VpcEgressConfiguration CreateVpcEgressConfiguration()
    {
        var vpcEgressConfigurationResult = new Humidifier.Lambda.NetworkConnectorTypes.VpcEgressConfiguration();

        return vpcEgressConfigurationResult;
    }
    public override void CreateChildren(Humidifier.Lambda.NetworkConnectorTypes.VpcEgressConfiguration result)
    {
        base.CreateChildren(result);

        result.ElasticIpConfiguration ??= ElasticIpConfigurationFactory?.Build();
    }

} // End Of Class

public static class InnerNetworkConnectorVpcEgressConfigurationFactoryExtensions
{
    public static CombinedResult<InnerNetworkConnectorVpcEgressConfigurationFactory, InnerNetworkConnectorElasticIpConfigurationFactory> WithElasticIpConfiguration(this InnerNetworkConnectorVpcEgressConfigurationFactory parentFactory, Action<Humidifier.Lambda.NetworkConnectorTypes.ElasticIpConfiguration> subFactoryAction = null)
    {
        parentFactory.ElasticIpConfigurationFactory = new InnerNetworkConnectorElasticIpConfigurationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.ElasticIpConfigurationFactory);
    }

    public static CombinedResult<InnerNetworkConnectorVpcEgressConfigurationFactory, T1, InnerNetworkConnectorElasticIpConfigurationFactory> WithElasticIpConfiguration<T1>(this CombinedResult<InnerNetworkConnectorVpcEgressConfigurationFactory, T1> combinedResult, Action<Humidifier.Lambda.NetworkConnectorTypes.ElasticIpConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithElasticIpConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerNetworkConnectorVpcEgressConfigurationFactory, InnerNetworkConnectorElasticIpConfigurationFactory> WithElasticIpConfiguration<T1>(this CombinedResult<T1, InnerNetworkConnectorVpcEgressConfigurationFactory> combinedResult, Action<Humidifier.Lambda.NetworkConnectorTypes.ElasticIpConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithElasticIpConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerNetworkConnectorVpcEgressConfigurationFactory, T1, T2, InnerNetworkConnectorElasticIpConfigurationFactory> WithElasticIpConfiguration<T1, T2>(this CombinedResult<InnerNetworkConnectorVpcEgressConfigurationFactory, T1, T2> combinedResult, Action<Humidifier.Lambda.NetworkConnectorTypes.ElasticIpConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithElasticIpConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerNetworkConnectorVpcEgressConfigurationFactory, T2, InnerNetworkConnectorElasticIpConfigurationFactory> WithElasticIpConfiguration<T1, T2>(this CombinedResult<T1, InnerNetworkConnectorVpcEgressConfigurationFactory, T2> combinedResult, Action<Humidifier.Lambda.NetworkConnectorTypes.ElasticIpConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithElasticIpConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerNetworkConnectorVpcEgressConfigurationFactory, InnerNetworkConnectorElasticIpConfigurationFactory> WithElasticIpConfiguration<T1, T2>(this CombinedResult<T1, T2, InnerNetworkConnectorVpcEgressConfigurationFactory> combinedResult, Action<Humidifier.Lambda.NetworkConnectorTypes.ElasticIpConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithElasticIpConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerNetworkConnectorVpcEgressConfigurationFactory, T1, T2, T3, InnerNetworkConnectorElasticIpConfigurationFactory> WithElasticIpConfiguration<T1, T2, T3>(this CombinedResult<InnerNetworkConnectorVpcEgressConfigurationFactory, T1, T2, T3> combinedResult, Action<Humidifier.Lambda.NetworkConnectorTypes.ElasticIpConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithElasticIpConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerNetworkConnectorVpcEgressConfigurationFactory, T2, T3, InnerNetworkConnectorElasticIpConfigurationFactory> WithElasticIpConfiguration<T1, T2, T3>(this CombinedResult<T1, InnerNetworkConnectorVpcEgressConfigurationFactory, T2, T3> combinedResult, Action<Humidifier.Lambda.NetworkConnectorTypes.ElasticIpConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithElasticIpConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerNetworkConnectorVpcEgressConfigurationFactory, T3, InnerNetworkConnectorElasticIpConfigurationFactory> WithElasticIpConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, InnerNetworkConnectorVpcEgressConfigurationFactory, T3> combinedResult, Action<Humidifier.Lambda.NetworkConnectorTypes.ElasticIpConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithElasticIpConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerNetworkConnectorVpcEgressConfigurationFactory, InnerNetworkConnectorElasticIpConfigurationFactory> WithElasticIpConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerNetworkConnectorVpcEgressConfigurationFactory> combinedResult, Action<Humidifier.Lambda.NetworkConnectorTypes.ElasticIpConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithElasticIpConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerNetworkConnectorVpcEgressConfigurationFactory, T1, T2, T3, T4, InnerNetworkConnectorElasticIpConfigurationFactory> WithElasticIpConfiguration<T1, T2, T3, T4>(this CombinedResult<InnerNetworkConnectorVpcEgressConfigurationFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.Lambda.NetworkConnectorTypes.ElasticIpConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithElasticIpConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerNetworkConnectorVpcEgressConfigurationFactory, T2, T3, T4, InnerNetworkConnectorElasticIpConfigurationFactory> WithElasticIpConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, InnerNetworkConnectorVpcEgressConfigurationFactory, T2, T3, T4> combinedResult, Action<Humidifier.Lambda.NetworkConnectorTypes.ElasticIpConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithElasticIpConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerNetworkConnectorVpcEgressConfigurationFactory, T3, T4, InnerNetworkConnectorElasticIpConfigurationFactory> WithElasticIpConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerNetworkConnectorVpcEgressConfigurationFactory, T3, T4> combinedResult, Action<Humidifier.Lambda.NetworkConnectorTypes.ElasticIpConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithElasticIpConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerNetworkConnectorVpcEgressConfigurationFactory, T4, InnerNetworkConnectorElasticIpConfigurationFactory> WithElasticIpConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerNetworkConnectorVpcEgressConfigurationFactory, T4> combinedResult, Action<Humidifier.Lambda.NetworkConnectorTypes.ElasticIpConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithElasticIpConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerNetworkConnectorVpcEgressConfigurationFactory, InnerNetworkConnectorElasticIpConfigurationFactory> WithElasticIpConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerNetworkConnectorVpcEgressConfigurationFactory> combinedResult, Action<Humidifier.Lambda.NetworkConnectorTypes.ElasticIpConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithElasticIpConfiguration(combinedResult.T5, subFactoryAction).T2);
}
