// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.SSM;

public class InnerCloudConnectorGcpConfigurationFactory(Action<Humidifier.SSM.CloudConnectorTypes.GcpConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.SSM.CloudConnectorTypes.GcpConfiguration>
{

    internal InnerCloudConnectorGcpConfigurationTargetsFactory TargetsFactory { get; set; }

    protected override Humidifier.SSM.CloudConnectorTypes.GcpConfiguration Create()
    {
        var gcpConfigurationResult = CreateGcpConfiguration();
        factoryAction?.Invoke(gcpConfigurationResult);

        return gcpConfigurationResult;
    }

    private Humidifier.SSM.CloudConnectorTypes.GcpConfiguration CreateGcpConfiguration()
    {
        var gcpConfigurationResult = new Humidifier.SSM.CloudConnectorTypes.GcpConfiguration();

        return gcpConfigurationResult;
    }
    public override void CreateChildren(Humidifier.SSM.CloudConnectorTypes.GcpConfiguration result)
    {
        base.CreateChildren(result);

        result.Targets ??= TargetsFactory?.Build();
    }

} // End Of Class

public static class InnerCloudConnectorGcpConfigurationFactoryExtensions
{
    public static CombinedResult<InnerCloudConnectorGcpConfigurationFactory, InnerCloudConnectorGcpConfigurationTargetsFactory> WithTargets(this InnerCloudConnectorGcpConfigurationFactory parentFactory, Action<Humidifier.SSM.CloudConnectorTypes.GcpConfigurationTargets> subFactoryAction = null)
    {
        parentFactory.TargetsFactory = new InnerCloudConnectorGcpConfigurationTargetsFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.TargetsFactory);
    }

    public static CombinedResult<InnerCloudConnectorGcpConfigurationFactory, T1, InnerCloudConnectorGcpConfigurationTargetsFactory> WithTargets<T1>(this CombinedResult<InnerCloudConnectorGcpConfigurationFactory, T1> combinedResult, Action<Humidifier.SSM.CloudConnectorTypes.GcpConfigurationTargets> subFactoryAction = null) => new (combinedResult, combinedResult, WithTargets(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCloudConnectorGcpConfigurationFactory, InnerCloudConnectorGcpConfigurationTargetsFactory> WithTargets<T1>(this CombinedResult<T1, InnerCloudConnectorGcpConfigurationFactory> combinedResult, Action<Humidifier.SSM.CloudConnectorTypes.GcpConfigurationTargets> subFactoryAction = null) => new (combinedResult, combinedResult, WithTargets(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerCloudConnectorGcpConfigurationFactory, T1, T2, InnerCloudConnectorGcpConfigurationTargetsFactory> WithTargets<T1, T2>(this CombinedResult<InnerCloudConnectorGcpConfigurationFactory, T1, T2> combinedResult, Action<Humidifier.SSM.CloudConnectorTypes.GcpConfigurationTargets> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTargets(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCloudConnectorGcpConfigurationFactory, T2, InnerCloudConnectorGcpConfigurationTargetsFactory> WithTargets<T1, T2>(this CombinedResult<T1, InnerCloudConnectorGcpConfigurationFactory, T2> combinedResult, Action<Humidifier.SSM.CloudConnectorTypes.GcpConfigurationTargets> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTargets(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCloudConnectorGcpConfigurationFactory, InnerCloudConnectorGcpConfigurationTargetsFactory> WithTargets<T1, T2>(this CombinedResult<T1, T2, InnerCloudConnectorGcpConfigurationFactory> combinedResult, Action<Humidifier.SSM.CloudConnectorTypes.GcpConfigurationTargets> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTargets(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerCloudConnectorGcpConfigurationFactory, T1, T2, T3, InnerCloudConnectorGcpConfigurationTargetsFactory> WithTargets<T1, T2, T3>(this CombinedResult<InnerCloudConnectorGcpConfigurationFactory, T1, T2, T3> combinedResult, Action<Humidifier.SSM.CloudConnectorTypes.GcpConfigurationTargets> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTargets(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCloudConnectorGcpConfigurationFactory, T2, T3, InnerCloudConnectorGcpConfigurationTargetsFactory> WithTargets<T1, T2, T3>(this CombinedResult<T1, InnerCloudConnectorGcpConfigurationFactory, T2, T3> combinedResult, Action<Humidifier.SSM.CloudConnectorTypes.GcpConfigurationTargets> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTargets(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCloudConnectorGcpConfigurationFactory, T3, InnerCloudConnectorGcpConfigurationTargetsFactory> WithTargets<T1, T2, T3>(this CombinedResult<T1, T2, InnerCloudConnectorGcpConfigurationFactory, T3> combinedResult, Action<Humidifier.SSM.CloudConnectorTypes.GcpConfigurationTargets> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTargets(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerCloudConnectorGcpConfigurationFactory, InnerCloudConnectorGcpConfigurationTargetsFactory> WithTargets<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerCloudConnectorGcpConfigurationFactory> combinedResult, Action<Humidifier.SSM.CloudConnectorTypes.GcpConfigurationTargets> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTargets(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerCloudConnectorGcpConfigurationFactory, T1, T2, T3, T4, InnerCloudConnectorGcpConfigurationTargetsFactory> WithTargets<T1, T2, T3, T4>(this CombinedResult<InnerCloudConnectorGcpConfigurationFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.SSM.CloudConnectorTypes.GcpConfigurationTargets> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTargets(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCloudConnectorGcpConfigurationFactory, T2, T3, T4, InnerCloudConnectorGcpConfigurationTargetsFactory> WithTargets<T1, T2, T3, T4>(this CombinedResult<T1, InnerCloudConnectorGcpConfigurationFactory, T2, T3, T4> combinedResult, Action<Humidifier.SSM.CloudConnectorTypes.GcpConfigurationTargets> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTargets(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCloudConnectorGcpConfigurationFactory, T3, T4, InnerCloudConnectorGcpConfigurationTargetsFactory> WithTargets<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerCloudConnectorGcpConfigurationFactory, T3, T4> combinedResult, Action<Humidifier.SSM.CloudConnectorTypes.GcpConfigurationTargets> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTargets(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerCloudConnectorGcpConfigurationFactory, T4, InnerCloudConnectorGcpConfigurationTargetsFactory> WithTargets<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerCloudConnectorGcpConfigurationFactory, T4> combinedResult, Action<Humidifier.SSM.CloudConnectorTypes.GcpConfigurationTargets> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTargets(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerCloudConnectorGcpConfigurationFactory, InnerCloudConnectorGcpConfigurationTargetsFactory> WithTargets<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerCloudConnectorGcpConfigurationFactory> combinedResult, Action<Humidifier.SSM.CloudConnectorTypes.GcpConfigurationTargets> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTargets(combinedResult.T5, subFactoryAction).T2);
}
