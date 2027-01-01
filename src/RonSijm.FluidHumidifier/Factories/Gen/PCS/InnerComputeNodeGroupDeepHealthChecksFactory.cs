// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.PCS;

public class InnerComputeNodeGroupDeepHealthChecksFactory(Action<Humidifier.PCS.ComputeNodeGroupTypes.DeepHealthChecks> factoryAction = null) : SubResourceFactory<Humidifier.PCS.ComputeNodeGroupTypes.DeepHealthChecks>
{

    internal InnerComputeNodeGroupDeepHealthCheckOnStartFactory OnStartFactory { get; set; }

    protected override Humidifier.PCS.ComputeNodeGroupTypes.DeepHealthChecks Create()
    {
        var deepHealthChecksResult = CreateDeepHealthChecks();
        factoryAction?.Invoke(deepHealthChecksResult);

        return deepHealthChecksResult;
    }

    private Humidifier.PCS.ComputeNodeGroupTypes.DeepHealthChecks CreateDeepHealthChecks()
    {
        var deepHealthChecksResult = new Humidifier.PCS.ComputeNodeGroupTypes.DeepHealthChecks();

        return deepHealthChecksResult;
    }
    public override void CreateChildren(Humidifier.PCS.ComputeNodeGroupTypes.DeepHealthChecks result)
    {
        base.CreateChildren(result);

        result.OnStart ??= OnStartFactory?.Build();
    }

} // End Of Class

public static class InnerComputeNodeGroupDeepHealthChecksFactoryExtensions
{
    public static CombinedResult<InnerComputeNodeGroupDeepHealthChecksFactory, InnerComputeNodeGroupDeepHealthCheckOnStartFactory> WithOnStart(this InnerComputeNodeGroupDeepHealthChecksFactory parentFactory, Action<Humidifier.PCS.ComputeNodeGroupTypes.DeepHealthCheckOnStart> subFactoryAction = null)
    {
        parentFactory.OnStartFactory = new InnerComputeNodeGroupDeepHealthCheckOnStartFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.OnStartFactory);
    }

    public static CombinedResult<InnerComputeNodeGroupDeepHealthChecksFactory, T1, InnerComputeNodeGroupDeepHealthCheckOnStartFactory> WithOnStart<T1>(this CombinedResult<InnerComputeNodeGroupDeepHealthChecksFactory, T1> combinedResult, Action<Humidifier.PCS.ComputeNodeGroupTypes.DeepHealthCheckOnStart> subFactoryAction = null) => new (combinedResult, combinedResult, WithOnStart(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerComputeNodeGroupDeepHealthChecksFactory, InnerComputeNodeGroupDeepHealthCheckOnStartFactory> WithOnStart<T1>(this CombinedResult<T1, InnerComputeNodeGroupDeepHealthChecksFactory> combinedResult, Action<Humidifier.PCS.ComputeNodeGroupTypes.DeepHealthCheckOnStart> subFactoryAction = null) => new (combinedResult, combinedResult, WithOnStart(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerComputeNodeGroupDeepHealthChecksFactory, T1, T2, InnerComputeNodeGroupDeepHealthCheckOnStartFactory> WithOnStart<T1, T2>(this CombinedResult<InnerComputeNodeGroupDeepHealthChecksFactory, T1, T2> combinedResult, Action<Humidifier.PCS.ComputeNodeGroupTypes.DeepHealthCheckOnStart> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithOnStart(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerComputeNodeGroupDeepHealthChecksFactory, T2, InnerComputeNodeGroupDeepHealthCheckOnStartFactory> WithOnStart<T1, T2>(this CombinedResult<T1, InnerComputeNodeGroupDeepHealthChecksFactory, T2> combinedResult, Action<Humidifier.PCS.ComputeNodeGroupTypes.DeepHealthCheckOnStart> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithOnStart(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerComputeNodeGroupDeepHealthChecksFactory, InnerComputeNodeGroupDeepHealthCheckOnStartFactory> WithOnStart<T1, T2>(this CombinedResult<T1, T2, InnerComputeNodeGroupDeepHealthChecksFactory> combinedResult, Action<Humidifier.PCS.ComputeNodeGroupTypes.DeepHealthCheckOnStart> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithOnStart(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerComputeNodeGroupDeepHealthChecksFactory, T1, T2, T3, InnerComputeNodeGroupDeepHealthCheckOnStartFactory> WithOnStart<T1, T2, T3>(this CombinedResult<InnerComputeNodeGroupDeepHealthChecksFactory, T1, T2, T3> combinedResult, Action<Humidifier.PCS.ComputeNodeGroupTypes.DeepHealthCheckOnStart> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithOnStart(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerComputeNodeGroupDeepHealthChecksFactory, T2, T3, InnerComputeNodeGroupDeepHealthCheckOnStartFactory> WithOnStart<T1, T2, T3>(this CombinedResult<T1, InnerComputeNodeGroupDeepHealthChecksFactory, T2, T3> combinedResult, Action<Humidifier.PCS.ComputeNodeGroupTypes.DeepHealthCheckOnStart> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithOnStart(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerComputeNodeGroupDeepHealthChecksFactory, T3, InnerComputeNodeGroupDeepHealthCheckOnStartFactory> WithOnStart<T1, T2, T3>(this CombinedResult<T1, T2, InnerComputeNodeGroupDeepHealthChecksFactory, T3> combinedResult, Action<Humidifier.PCS.ComputeNodeGroupTypes.DeepHealthCheckOnStart> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithOnStart(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerComputeNodeGroupDeepHealthChecksFactory, InnerComputeNodeGroupDeepHealthCheckOnStartFactory> WithOnStart<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerComputeNodeGroupDeepHealthChecksFactory> combinedResult, Action<Humidifier.PCS.ComputeNodeGroupTypes.DeepHealthCheckOnStart> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithOnStart(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerComputeNodeGroupDeepHealthChecksFactory, T1, T2, T3, T4, InnerComputeNodeGroupDeepHealthCheckOnStartFactory> WithOnStart<T1, T2, T3, T4>(this CombinedResult<InnerComputeNodeGroupDeepHealthChecksFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.PCS.ComputeNodeGroupTypes.DeepHealthCheckOnStart> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithOnStart(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerComputeNodeGroupDeepHealthChecksFactory, T2, T3, T4, InnerComputeNodeGroupDeepHealthCheckOnStartFactory> WithOnStart<T1, T2, T3, T4>(this CombinedResult<T1, InnerComputeNodeGroupDeepHealthChecksFactory, T2, T3, T4> combinedResult, Action<Humidifier.PCS.ComputeNodeGroupTypes.DeepHealthCheckOnStart> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithOnStart(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerComputeNodeGroupDeepHealthChecksFactory, T3, T4, InnerComputeNodeGroupDeepHealthCheckOnStartFactory> WithOnStart<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerComputeNodeGroupDeepHealthChecksFactory, T3, T4> combinedResult, Action<Humidifier.PCS.ComputeNodeGroupTypes.DeepHealthCheckOnStart> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithOnStart(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerComputeNodeGroupDeepHealthChecksFactory, T4, InnerComputeNodeGroupDeepHealthCheckOnStartFactory> WithOnStart<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerComputeNodeGroupDeepHealthChecksFactory, T4> combinedResult, Action<Humidifier.PCS.ComputeNodeGroupTypes.DeepHealthCheckOnStart> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithOnStart(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerComputeNodeGroupDeepHealthChecksFactory, InnerComputeNodeGroupDeepHealthCheckOnStartFactory> WithOnStart<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerComputeNodeGroupDeepHealthChecksFactory> combinedResult, Action<Humidifier.PCS.ComputeNodeGroupTypes.DeepHealthCheckOnStart> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithOnStart(combinedResult.T5, subFactoryAction).T2);
}
