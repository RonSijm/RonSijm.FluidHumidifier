// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.SageMaker;

public class InnerClusterDrainPolicyFactory(Action<Humidifier.SageMaker.ClusterTypes.DrainPolicy> factoryAction = null) : SubResourceFactory<Humidifier.SageMaker.ClusterTypes.DrainPolicy>
{

    protected override Humidifier.SageMaker.ClusterTypes.DrainPolicy Create()
    {
        var drainPolicyResult = CreateDrainPolicy();
        factoryAction?.Invoke(drainPolicyResult);

        return drainPolicyResult;
    }

    private Humidifier.SageMaker.ClusterTypes.DrainPolicy CreateDrainPolicy()
    {
        var drainPolicyResult = new Humidifier.SageMaker.ClusterTypes.DrainPolicy();

        return drainPolicyResult;
    }

} // End Of Class

public static class InnerClusterDrainPolicyFactoryExtensions
{
}
