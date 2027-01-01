// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.PCS;

public class InnerComputeNodeGroupHealthMonitoringFactory(Action<Humidifier.PCS.ComputeNodeGroupTypes.HealthMonitoring> factoryAction = null) : SubResourceFactory<Humidifier.PCS.ComputeNodeGroupTypes.HealthMonitoring>
{

    protected override Humidifier.PCS.ComputeNodeGroupTypes.HealthMonitoring Create()
    {
        var healthMonitoringResult = CreateHealthMonitoring();
        factoryAction?.Invoke(healthMonitoringResult);

        return healthMonitoringResult;
    }

    private Humidifier.PCS.ComputeNodeGroupTypes.HealthMonitoring CreateHealthMonitoring()
    {
        var healthMonitoringResult = new Humidifier.PCS.ComputeNodeGroupTypes.HealthMonitoring();

        return healthMonitoringResult;
    }

} // End Of Class

public static class InnerComputeNodeGroupHealthMonitoringFactoryExtensions
{
}
