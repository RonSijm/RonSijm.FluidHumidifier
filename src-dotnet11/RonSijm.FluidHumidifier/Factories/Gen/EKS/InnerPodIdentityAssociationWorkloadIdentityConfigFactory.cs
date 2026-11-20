// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.EKS;

public class InnerPodIdentityAssociationWorkloadIdentityConfigFactory(Action<Humidifier.EKS.PodIdentityAssociationTypes.WorkloadIdentityConfig> factoryAction = null) : SubResourceFactory<Humidifier.EKS.PodIdentityAssociationTypes.WorkloadIdentityConfig>
{

    protected override Humidifier.EKS.PodIdentityAssociationTypes.WorkloadIdentityConfig Create()
    {
        var workloadIdentityConfigResult = CreateWorkloadIdentityConfig();
        factoryAction?.Invoke(workloadIdentityConfigResult);

        return workloadIdentityConfigResult;
    }

    private Humidifier.EKS.PodIdentityAssociationTypes.WorkloadIdentityConfig CreateWorkloadIdentityConfig()
    {
        var workloadIdentityConfigResult = new Humidifier.EKS.PodIdentityAssociationTypes.WorkloadIdentityConfig();

        return workloadIdentityConfigResult;
    }

} // End Of Class

public static class InnerPodIdentityAssociationWorkloadIdentityConfigFactoryExtensions
{
}
