// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Timestream;

public class InnerInfluxDBClusterDeploymentConfigurationFactory(Action<Humidifier.Timestream.InfluxDBClusterTypes.DeploymentConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.Timestream.InfluxDBClusterTypes.DeploymentConfiguration>
{

    internal InnerInfluxDBClusterInfluxDBv3EnterpriseDeploymentConfigurationFactory InfluxDBv3EnterpriseFactory { get; set; }

    protected override Humidifier.Timestream.InfluxDBClusterTypes.DeploymentConfiguration Create()
    {
        var deploymentConfigurationResult = CreateDeploymentConfiguration();
        factoryAction?.Invoke(deploymentConfigurationResult);

        return deploymentConfigurationResult;
    }

    private Humidifier.Timestream.InfluxDBClusterTypes.DeploymentConfiguration CreateDeploymentConfiguration()
    {
        var deploymentConfigurationResult = new Humidifier.Timestream.InfluxDBClusterTypes.DeploymentConfiguration();

        return deploymentConfigurationResult;
    }
    public override void CreateChildren(Humidifier.Timestream.InfluxDBClusterTypes.DeploymentConfiguration result)
    {
        base.CreateChildren(result);

        result.InfluxDBv3Enterprise ??= InfluxDBv3EnterpriseFactory?.Build();
    }

} // End Of Class

public static class InnerInfluxDBClusterDeploymentConfigurationFactoryExtensions
{
    public static CombinedResult<InnerInfluxDBClusterDeploymentConfigurationFactory, InnerInfluxDBClusterInfluxDBv3EnterpriseDeploymentConfigurationFactory> WithInfluxDBv3Enterprise(this InnerInfluxDBClusterDeploymentConfigurationFactory parentFactory, Action<Humidifier.Timestream.InfluxDBClusterTypes.InfluxDBv3EnterpriseDeploymentConfiguration> subFactoryAction = null)
    {
        parentFactory.InfluxDBv3EnterpriseFactory = new InnerInfluxDBClusterInfluxDBv3EnterpriseDeploymentConfigurationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.InfluxDBv3EnterpriseFactory);
    }

    public static CombinedResult<InnerInfluxDBClusterDeploymentConfigurationFactory, T1, InnerInfluxDBClusterInfluxDBv3EnterpriseDeploymentConfigurationFactory> WithInfluxDBv3Enterprise<T1>(this CombinedResult<InnerInfluxDBClusterDeploymentConfigurationFactory, T1> combinedResult, Action<Humidifier.Timestream.InfluxDBClusterTypes.InfluxDBv3EnterpriseDeploymentConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithInfluxDBv3Enterprise(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerInfluxDBClusterDeploymentConfigurationFactory, InnerInfluxDBClusterInfluxDBv3EnterpriseDeploymentConfigurationFactory> WithInfluxDBv3Enterprise<T1>(this CombinedResult<T1, InnerInfluxDBClusterDeploymentConfigurationFactory> combinedResult, Action<Humidifier.Timestream.InfluxDBClusterTypes.InfluxDBv3EnterpriseDeploymentConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithInfluxDBv3Enterprise(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerInfluxDBClusterDeploymentConfigurationFactory, T1, T2, InnerInfluxDBClusterInfluxDBv3EnterpriseDeploymentConfigurationFactory> WithInfluxDBv3Enterprise<T1, T2>(this CombinedResult<InnerInfluxDBClusterDeploymentConfigurationFactory, T1, T2> combinedResult, Action<Humidifier.Timestream.InfluxDBClusterTypes.InfluxDBv3EnterpriseDeploymentConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithInfluxDBv3Enterprise(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerInfluxDBClusterDeploymentConfigurationFactory, T2, InnerInfluxDBClusterInfluxDBv3EnterpriseDeploymentConfigurationFactory> WithInfluxDBv3Enterprise<T1, T2>(this CombinedResult<T1, InnerInfluxDBClusterDeploymentConfigurationFactory, T2> combinedResult, Action<Humidifier.Timestream.InfluxDBClusterTypes.InfluxDBv3EnterpriseDeploymentConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithInfluxDBv3Enterprise(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerInfluxDBClusterDeploymentConfigurationFactory, InnerInfluxDBClusterInfluxDBv3EnterpriseDeploymentConfigurationFactory> WithInfluxDBv3Enterprise<T1, T2>(this CombinedResult<T1, T2, InnerInfluxDBClusterDeploymentConfigurationFactory> combinedResult, Action<Humidifier.Timestream.InfluxDBClusterTypes.InfluxDBv3EnterpriseDeploymentConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithInfluxDBv3Enterprise(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerInfluxDBClusterDeploymentConfigurationFactory, T1, T2, T3, InnerInfluxDBClusterInfluxDBv3EnterpriseDeploymentConfigurationFactory> WithInfluxDBv3Enterprise<T1, T2, T3>(this CombinedResult<InnerInfluxDBClusterDeploymentConfigurationFactory, T1, T2, T3> combinedResult, Action<Humidifier.Timestream.InfluxDBClusterTypes.InfluxDBv3EnterpriseDeploymentConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithInfluxDBv3Enterprise(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerInfluxDBClusterDeploymentConfigurationFactory, T2, T3, InnerInfluxDBClusterInfluxDBv3EnterpriseDeploymentConfigurationFactory> WithInfluxDBv3Enterprise<T1, T2, T3>(this CombinedResult<T1, InnerInfluxDBClusterDeploymentConfigurationFactory, T2, T3> combinedResult, Action<Humidifier.Timestream.InfluxDBClusterTypes.InfluxDBv3EnterpriseDeploymentConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithInfluxDBv3Enterprise(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerInfluxDBClusterDeploymentConfigurationFactory, T3, InnerInfluxDBClusterInfluxDBv3EnterpriseDeploymentConfigurationFactory> WithInfluxDBv3Enterprise<T1, T2, T3>(this CombinedResult<T1, T2, InnerInfluxDBClusterDeploymentConfigurationFactory, T3> combinedResult, Action<Humidifier.Timestream.InfluxDBClusterTypes.InfluxDBv3EnterpriseDeploymentConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithInfluxDBv3Enterprise(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerInfluxDBClusterDeploymentConfigurationFactory, InnerInfluxDBClusterInfluxDBv3EnterpriseDeploymentConfigurationFactory> WithInfluxDBv3Enterprise<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerInfluxDBClusterDeploymentConfigurationFactory> combinedResult, Action<Humidifier.Timestream.InfluxDBClusterTypes.InfluxDBv3EnterpriseDeploymentConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithInfluxDBv3Enterprise(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerInfluxDBClusterDeploymentConfigurationFactory, T1, T2, T3, T4, InnerInfluxDBClusterInfluxDBv3EnterpriseDeploymentConfigurationFactory> WithInfluxDBv3Enterprise<T1, T2, T3, T4>(this CombinedResult<InnerInfluxDBClusterDeploymentConfigurationFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.Timestream.InfluxDBClusterTypes.InfluxDBv3EnterpriseDeploymentConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithInfluxDBv3Enterprise(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerInfluxDBClusterDeploymentConfigurationFactory, T2, T3, T4, InnerInfluxDBClusterInfluxDBv3EnterpriseDeploymentConfigurationFactory> WithInfluxDBv3Enterprise<T1, T2, T3, T4>(this CombinedResult<T1, InnerInfluxDBClusterDeploymentConfigurationFactory, T2, T3, T4> combinedResult, Action<Humidifier.Timestream.InfluxDBClusterTypes.InfluxDBv3EnterpriseDeploymentConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithInfluxDBv3Enterprise(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerInfluxDBClusterDeploymentConfigurationFactory, T3, T4, InnerInfluxDBClusterInfluxDBv3EnterpriseDeploymentConfigurationFactory> WithInfluxDBv3Enterprise<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerInfluxDBClusterDeploymentConfigurationFactory, T3, T4> combinedResult, Action<Humidifier.Timestream.InfluxDBClusterTypes.InfluxDBv3EnterpriseDeploymentConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithInfluxDBv3Enterprise(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerInfluxDBClusterDeploymentConfigurationFactory, T4, InnerInfluxDBClusterInfluxDBv3EnterpriseDeploymentConfigurationFactory> WithInfluxDBv3Enterprise<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerInfluxDBClusterDeploymentConfigurationFactory, T4> combinedResult, Action<Humidifier.Timestream.InfluxDBClusterTypes.InfluxDBv3EnterpriseDeploymentConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithInfluxDBv3Enterprise(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerInfluxDBClusterDeploymentConfigurationFactory, InnerInfluxDBClusterInfluxDBv3EnterpriseDeploymentConfigurationFactory> WithInfluxDBv3Enterprise<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerInfluxDBClusterDeploymentConfigurationFactory> combinedResult, Action<Humidifier.Timestream.InfluxDBClusterTypes.InfluxDBv3EnterpriseDeploymentConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithInfluxDBv3Enterprise(combinedResult.T5, subFactoryAction).T2);
}
