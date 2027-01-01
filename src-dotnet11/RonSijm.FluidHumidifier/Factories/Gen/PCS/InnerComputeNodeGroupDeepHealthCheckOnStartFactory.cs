// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.PCS;

public class InnerComputeNodeGroupDeepHealthCheckOnStartFactory(Action<Humidifier.PCS.ComputeNodeGroupTypes.DeepHealthCheckOnStart> factoryAction = null) : SubResourceFactory<Humidifier.PCS.ComputeNodeGroupTypes.DeepHealthCheckOnStart>
{

    protected override Humidifier.PCS.ComputeNodeGroupTypes.DeepHealthCheckOnStart Create()
    {
        var deepHealthCheckOnStartResult = CreateDeepHealthCheckOnStart();
        factoryAction?.Invoke(deepHealthCheckOnStartResult);

        return deepHealthCheckOnStartResult;
    }

    private Humidifier.PCS.ComputeNodeGroupTypes.DeepHealthCheckOnStart CreateDeepHealthCheckOnStart()
    {
        var deepHealthCheckOnStartResult = new Humidifier.PCS.ComputeNodeGroupTypes.DeepHealthCheckOnStart();

        return deepHealthCheckOnStartResult;
    }

} // End Of Class

public static class InnerComputeNodeGroupDeepHealthCheckOnStartFactoryExtensions
{
}
