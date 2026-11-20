// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.NetworkFlowMonitor;

public class PerformanceMonitorFactory(string resourceName = null, Action<Humidifier.NetworkFlowMonitor.PerformanceMonitor> factoryAction = null) : ResourceFactory<Humidifier.NetworkFlowMonitor.PerformanceMonitor>(resourceName)
{

    internal List<InnerPerformanceMonitorPerformanceMonitorTargetFactory> TargetsFactories { get; set; } = [];

    protected override Humidifier.NetworkFlowMonitor.PerformanceMonitor Create()
    {
        var performanceMonitorResult = CreatePerformanceMonitor();
        factoryAction?.Invoke(performanceMonitorResult);

        return performanceMonitorResult;
    }

    private Humidifier.NetworkFlowMonitor.PerformanceMonitor CreatePerformanceMonitor()
    {
        var performanceMonitorResult = new Humidifier.NetworkFlowMonitor.PerformanceMonitor
        {
            GivenName = InputResourceName,
        };

        return performanceMonitorResult;
    }
    public override void CreateChildren(Humidifier.NetworkFlowMonitor.PerformanceMonitor result)
    {
        base.CreateChildren(result);

        result.Targets = TargetsFactories.Any() ? TargetsFactories.Select(x => x.Build()).ToList() : null;
    }

} // End Of Class

public static class PerformanceMonitorFactoryExtensions
{
    public static CombinedResult<PerformanceMonitorFactory, InnerPerformanceMonitorPerformanceMonitorTargetFactory> WithTargets(this PerformanceMonitorFactory parentFactory, Action<Humidifier.NetworkFlowMonitor.PerformanceMonitorTypes.PerformanceMonitorTarget> subFactoryAction = null)
    {
        var factory = new InnerPerformanceMonitorPerformanceMonitorTargetFactory(subFactoryAction);
        parentFactory.TargetsFactories.Add(factory);
        return CombinedResultFactory.Create(parentFactory, factory);
    }
    public static CombinedResult<PerformanceMonitorFactory, T1, InnerPerformanceMonitorPerformanceMonitorTargetFactory> WithTargets<T1>(this CombinedResult<PerformanceMonitorFactory, T1> combinedResult, Action<Humidifier.NetworkFlowMonitor.PerformanceMonitorTypes.PerformanceMonitorTarget> subFactoryAction = null) => new (combinedResult, combinedResult, WithTargets(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, PerformanceMonitorFactory, InnerPerformanceMonitorPerformanceMonitorTargetFactory> WithTargets<T1>(this CombinedResult<T1, PerformanceMonitorFactory> combinedResult, Action<Humidifier.NetworkFlowMonitor.PerformanceMonitorTypes.PerformanceMonitorTarget> subFactoryAction = null) => new (combinedResult, combinedResult, WithTargets(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<PerformanceMonitorFactory, T1, T2, InnerPerformanceMonitorPerformanceMonitorTargetFactory> WithTargets<T1, T2>(this CombinedResult<PerformanceMonitorFactory, T1, T2> combinedResult, Action<Humidifier.NetworkFlowMonitor.PerformanceMonitorTypes.PerformanceMonitorTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTargets(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, PerformanceMonitorFactory, T2, InnerPerformanceMonitorPerformanceMonitorTargetFactory> WithTargets<T1, T2>(this CombinedResult<T1, PerformanceMonitorFactory, T2> combinedResult, Action<Humidifier.NetworkFlowMonitor.PerformanceMonitorTypes.PerformanceMonitorTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTargets(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, PerformanceMonitorFactory, InnerPerformanceMonitorPerformanceMonitorTargetFactory> WithTargets<T1, T2>(this CombinedResult<T1, T2, PerformanceMonitorFactory> combinedResult, Action<Humidifier.NetworkFlowMonitor.PerformanceMonitorTypes.PerformanceMonitorTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTargets(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<PerformanceMonitorFactory, T1, T2, T3, InnerPerformanceMonitorPerformanceMonitorTargetFactory> WithTargets<T1, T2, T3>(this CombinedResult<PerformanceMonitorFactory, T1, T2, T3> combinedResult, Action<Humidifier.NetworkFlowMonitor.PerformanceMonitorTypes.PerformanceMonitorTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTargets(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, PerformanceMonitorFactory, T2, T3, InnerPerformanceMonitorPerformanceMonitorTargetFactory> WithTargets<T1, T2, T3>(this CombinedResult<T1, PerformanceMonitorFactory, T2, T3> combinedResult, Action<Humidifier.NetworkFlowMonitor.PerformanceMonitorTypes.PerformanceMonitorTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTargets(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, PerformanceMonitorFactory, T3, InnerPerformanceMonitorPerformanceMonitorTargetFactory> WithTargets<T1, T2, T3>(this CombinedResult<T1, T2, PerformanceMonitorFactory, T3> combinedResult, Action<Humidifier.NetworkFlowMonitor.PerformanceMonitorTypes.PerformanceMonitorTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTargets(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, PerformanceMonitorFactory, InnerPerformanceMonitorPerformanceMonitorTargetFactory> WithTargets<T1, T2, T3>(this CombinedResult<T1, T2, T3, PerformanceMonitorFactory> combinedResult, Action<Humidifier.NetworkFlowMonitor.PerformanceMonitorTypes.PerformanceMonitorTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTargets(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<PerformanceMonitorFactory, T1, T2, T3, T4, InnerPerformanceMonitorPerformanceMonitorTargetFactory> WithTargets<T1, T2, T3, T4>(this CombinedResult<PerformanceMonitorFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.NetworkFlowMonitor.PerformanceMonitorTypes.PerformanceMonitorTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTargets(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, PerformanceMonitorFactory, T2, T3, T4, InnerPerformanceMonitorPerformanceMonitorTargetFactory> WithTargets<T1, T2, T3, T4>(this CombinedResult<T1, PerformanceMonitorFactory, T2, T3, T4> combinedResult, Action<Humidifier.NetworkFlowMonitor.PerformanceMonitorTypes.PerformanceMonitorTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTargets(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, PerformanceMonitorFactory, T3, T4, InnerPerformanceMonitorPerformanceMonitorTargetFactory> WithTargets<T1, T2, T3, T4>(this CombinedResult<T1, T2, PerformanceMonitorFactory, T3, T4> combinedResult, Action<Humidifier.NetworkFlowMonitor.PerformanceMonitorTypes.PerformanceMonitorTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTargets(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, PerformanceMonitorFactory, T4, InnerPerformanceMonitorPerformanceMonitorTargetFactory> WithTargets<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, PerformanceMonitorFactory, T4> combinedResult, Action<Humidifier.NetworkFlowMonitor.PerformanceMonitorTypes.PerformanceMonitorTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTargets(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, PerformanceMonitorFactory, InnerPerformanceMonitorPerformanceMonitorTargetFactory> WithTargets<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, PerformanceMonitorFactory> combinedResult, Action<Humidifier.NetworkFlowMonitor.PerformanceMonitorTypes.PerformanceMonitorTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTargets(combinedResult.T5, subFactoryAction).T2);
}
