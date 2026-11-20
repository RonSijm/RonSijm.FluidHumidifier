// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.NetworkFlowMonitor;

public class InnerPerformanceMonitorPerformanceMonitorTargetFactory(Action<Humidifier.NetworkFlowMonitor.PerformanceMonitorTypes.PerformanceMonitorTarget> factoryAction = null) : SubResourceFactory<Humidifier.NetworkFlowMonitor.PerformanceMonitorTypes.PerformanceMonitorTarget>
{

    protected override Humidifier.NetworkFlowMonitor.PerformanceMonitorTypes.PerformanceMonitorTarget Create()
    {
        var performanceMonitorTargetResult = CreatePerformanceMonitorTarget();
        factoryAction?.Invoke(performanceMonitorTargetResult);

        return performanceMonitorTargetResult;
    }

    private Humidifier.NetworkFlowMonitor.PerformanceMonitorTypes.PerformanceMonitorTarget CreatePerformanceMonitorTarget()
    {
        var performanceMonitorTargetResult = new Humidifier.NetworkFlowMonitor.PerformanceMonitorTypes.PerformanceMonitorTarget();

        return performanceMonitorTargetResult;
    }

} // End Of Class

public static class InnerPerformanceMonitorPerformanceMonitorTargetFactoryExtensions
{
}
