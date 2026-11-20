// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.EKS;

public class PodIdentityAssociationFactory(string resourceName = null, Action<Humidifier.EKS.PodIdentityAssociation> factoryAction = null) : ResourceFactory<Humidifier.EKS.PodIdentityAssociation>(resourceName)
{

    internal InnerPodIdentityAssociationWorkloadIdentityConfigFactory WorkloadIdentityConfigFactory { get; set; }

    protected override Humidifier.EKS.PodIdentityAssociation Create()
    {
        var podIdentityAssociationResult = CreatePodIdentityAssociation();
        factoryAction?.Invoke(podIdentityAssociationResult);

        return podIdentityAssociationResult;
    }

    private Humidifier.EKS.PodIdentityAssociation CreatePodIdentityAssociation()
    {
        var podIdentityAssociationResult = new Humidifier.EKS.PodIdentityAssociation
        {
            GivenName = InputResourceName,
        };

        return podIdentityAssociationResult;
    }
    public override void CreateChildren(Humidifier.EKS.PodIdentityAssociation result)
    {
        base.CreateChildren(result);

        result.WorkloadIdentityConfig ??= WorkloadIdentityConfigFactory?.Build();
    }

} // End Of Class

public static class PodIdentityAssociationFactoryExtensions
{
    public static CombinedResult<PodIdentityAssociationFactory, InnerPodIdentityAssociationWorkloadIdentityConfigFactory> WithWorkloadIdentityConfig(this PodIdentityAssociationFactory parentFactory, Action<Humidifier.EKS.PodIdentityAssociationTypes.WorkloadIdentityConfig> subFactoryAction = null)
    {
        parentFactory.WorkloadIdentityConfigFactory = new InnerPodIdentityAssociationWorkloadIdentityConfigFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.WorkloadIdentityConfigFactory);
    }

    public static CombinedResult<PodIdentityAssociationFactory, T1, InnerPodIdentityAssociationWorkloadIdentityConfigFactory> WithWorkloadIdentityConfig<T1>(this CombinedResult<PodIdentityAssociationFactory, T1> combinedResult, Action<Humidifier.EKS.PodIdentityAssociationTypes.WorkloadIdentityConfig> subFactoryAction = null) => new (combinedResult, combinedResult, WithWorkloadIdentityConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, PodIdentityAssociationFactory, InnerPodIdentityAssociationWorkloadIdentityConfigFactory> WithWorkloadIdentityConfig<T1>(this CombinedResult<T1, PodIdentityAssociationFactory> combinedResult, Action<Humidifier.EKS.PodIdentityAssociationTypes.WorkloadIdentityConfig> subFactoryAction = null) => new (combinedResult, combinedResult, WithWorkloadIdentityConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<PodIdentityAssociationFactory, T1, T2, InnerPodIdentityAssociationWorkloadIdentityConfigFactory> WithWorkloadIdentityConfig<T1, T2>(this CombinedResult<PodIdentityAssociationFactory, T1, T2> combinedResult, Action<Humidifier.EKS.PodIdentityAssociationTypes.WorkloadIdentityConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithWorkloadIdentityConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, PodIdentityAssociationFactory, T2, InnerPodIdentityAssociationWorkloadIdentityConfigFactory> WithWorkloadIdentityConfig<T1, T2>(this CombinedResult<T1, PodIdentityAssociationFactory, T2> combinedResult, Action<Humidifier.EKS.PodIdentityAssociationTypes.WorkloadIdentityConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithWorkloadIdentityConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, PodIdentityAssociationFactory, InnerPodIdentityAssociationWorkloadIdentityConfigFactory> WithWorkloadIdentityConfig<T1, T2>(this CombinedResult<T1, T2, PodIdentityAssociationFactory> combinedResult, Action<Humidifier.EKS.PodIdentityAssociationTypes.WorkloadIdentityConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithWorkloadIdentityConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<PodIdentityAssociationFactory, T1, T2, T3, InnerPodIdentityAssociationWorkloadIdentityConfigFactory> WithWorkloadIdentityConfig<T1, T2, T3>(this CombinedResult<PodIdentityAssociationFactory, T1, T2, T3> combinedResult, Action<Humidifier.EKS.PodIdentityAssociationTypes.WorkloadIdentityConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithWorkloadIdentityConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, PodIdentityAssociationFactory, T2, T3, InnerPodIdentityAssociationWorkloadIdentityConfigFactory> WithWorkloadIdentityConfig<T1, T2, T3>(this CombinedResult<T1, PodIdentityAssociationFactory, T2, T3> combinedResult, Action<Humidifier.EKS.PodIdentityAssociationTypes.WorkloadIdentityConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithWorkloadIdentityConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, PodIdentityAssociationFactory, T3, InnerPodIdentityAssociationWorkloadIdentityConfigFactory> WithWorkloadIdentityConfig<T1, T2, T3>(this CombinedResult<T1, T2, PodIdentityAssociationFactory, T3> combinedResult, Action<Humidifier.EKS.PodIdentityAssociationTypes.WorkloadIdentityConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithWorkloadIdentityConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, PodIdentityAssociationFactory, InnerPodIdentityAssociationWorkloadIdentityConfigFactory> WithWorkloadIdentityConfig<T1, T2, T3>(this CombinedResult<T1, T2, T3, PodIdentityAssociationFactory> combinedResult, Action<Humidifier.EKS.PodIdentityAssociationTypes.WorkloadIdentityConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithWorkloadIdentityConfig(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<PodIdentityAssociationFactory, T1, T2, T3, T4, InnerPodIdentityAssociationWorkloadIdentityConfigFactory> WithWorkloadIdentityConfig<T1, T2, T3, T4>(this CombinedResult<PodIdentityAssociationFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.EKS.PodIdentityAssociationTypes.WorkloadIdentityConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithWorkloadIdentityConfig(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, PodIdentityAssociationFactory, T2, T3, T4, InnerPodIdentityAssociationWorkloadIdentityConfigFactory> WithWorkloadIdentityConfig<T1, T2, T3, T4>(this CombinedResult<T1, PodIdentityAssociationFactory, T2, T3, T4> combinedResult, Action<Humidifier.EKS.PodIdentityAssociationTypes.WorkloadIdentityConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithWorkloadIdentityConfig(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, PodIdentityAssociationFactory, T3, T4, InnerPodIdentityAssociationWorkloadIdentityConfigFactory> WithWorkloadIdentityConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, PodIdentityAssociationFactory, T3, T4> combinedResult, Action<Humidifier.EKS.PodIdentityAssociationTypes.WorkloadIdentityConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithWorkloadIdentityConfig(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, PodIdentityAssociationFactory, T4, InnerPodIdentityAssociationWorkloadIdentityConfigFactory> WithWorkloadIdentityConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, PodIdentityAssociationFactory, T4> combinedResult, Action<Humidifier.EKS.PodIdentityAssociationTypes.WorkloadIdentityConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithWorkloadIdentityConfig(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, PodIdentityAssociationFactory, InnerPodIdentityAssociationWorkloadIdentityConfigFactory> WithWorkloadIdentityConfig<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, PodIdentityAssociationFactory> combinedResult, Action<Humidifier.EKS.PodIdentityAssociationTypes.WorkloadIdentityConfig> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithWorkloadIdentityConfig(combinedResult.T5, subFactoryAction).T2);
}
