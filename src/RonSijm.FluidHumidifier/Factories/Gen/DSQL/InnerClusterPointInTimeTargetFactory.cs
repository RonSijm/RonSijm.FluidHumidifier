// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.DSQL;

public class InnerClusterPointInTimeTargetFactory(Action<Humidifier.DSQL.ClusterTypes.PointInTimeTarget> factoryAction = null) : SubResourceFactory<Humidifier.DSQL.ClusterTypes.PointInTimeTarget>
{

    internal InnerClusterTimespecFactory TimespecFactory { get; set; }

    protected override Humidifier.DSQL.ClusterTypes.PointInTimeTarget Create()
    {
        var pointInTimeTargetResult = CreatePointInTimeTarget();
        factoryAction?.Invoke(pointInTimeTargetResult);

        return pointInTimeTargetResult;
    }

    private Humidifier.DSQL.ClusterTypes.PointInTimeTarget CreatePointInTimeTarget()
    {
        var pointInTimeTargetResult = new Humidifier.DSQL.ClusterTypes.PointInTimeTarget();

        return pointInTimeTargetResult;
    }
    public override void CreateChildren(Humidifier.DSQL.ClusterTypes.PointInTimeTarget result)
    {
        base.CreateChildren(result);

        result.Timespec ??= TimespecFactory?.Build();
    }

} // End Of Class

public static class InnerClusterPointInTimeTargetFactoryExtensions
{
    public static CombinedResult<InnerClusterPointInTimeTargetFactory, InnerClusterTimespecFactory> WithTimespec(this InnerClusterPointInTimeTargetFactory parentFactory, Action<Humidifier.DSQL.ClusterTypes.Timespec> subFactoryAction = null)
    {
        parentFactory.TimespecFactory = new InnerClusterTimespecFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.TimespecFactory);
    }

    public static CombinedResult<InnerClusterPointInTimeTargetFactory, T1, InnerClusterTimespecFactory> WithTimespec<T1>(this CombinedResult<InnerClusterPointInTimeTargetFactory, T1> combinedResult, Action<Humidifier.DSQL.ClusterTypes.Timespec> subFactoryAction = null) => new (combinedResult, combinedResult, WithTimespec(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerClusterPointInTimeTargetFactory, InnerClusterTimespecFactory> WithTimespec<T1>(this CombinedResult<T1, InnerClusterPointInTimeTargetFactory> combinedResult, Action<Humidifier.DSQL.ClusterTypes.Timespec> subFactoryAction = null) => new (combinedResult, combinedResult, WithTimespec(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerClusterPointInTimeTargetFactory, T1, T2, InnerClusterTimespecFactory> WithTimespec<T1, T2>(this CombinedResult<InnerClusterPointInTimeTargetFactory, T1, T2> combinedResult, Action<Humidifier.DSQL.ClusterTypes.Timespec> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTimespec(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerClusterPointInTimeTargetFactory, T2, InnerClusterTimespecFactory> WithTimespec<T1, T2>(this CombinedResult<T1, InnerClusterPointInTimeTargetFactory, T2> combinedResult, Action<Humidifier.DSQL.ClusterTypes.Timespec> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTimespec(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerClusterPointInTimeTargetFactory, InnerClusterTimespecFactory> WithTimespec<T1, T2>(this CombinedResult<T1, T2, InnerClusterPointInTimeTargetFactory> combinedResult, Action<Humidifier.DSQL.ClusterTypes.Timespec> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTimespec(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerClusterPointInTimeTargetFactory, T1, T2, T3, InnerClusterTimespecFactory> WithTimespec<T1, T2, T3>(this CombinedResult<InnerClusterPointInTimeTargetFactory, T1, T2, T3> combinedResult, Action<Humidifier.DSQL.ClusterTypes.Timespec> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTimespec(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerClusterPointInTimeTargetFactory, T2, T3, InnerClusterTimespecFactory> WithTimespec<T1, T2, T3>(this CombinedResult<T1, InnerClusterPointInTimeTargetFactory, T2, T3> combinedResult, Action<Humidifier.DSQL.ClusterTypes.Timespec> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTimespec(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerClusterPointInTimeTargetFactory, T3, InnerClusterTimespecFactory> WithTimespec<T1, T2, T3>(this CombinedResult<T1, T2, InnerClusterPointInTimeTargetFactory, T3> combinedResult, Action<Humidifier.DSQL.ClusterTypes.Timespec> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTimespec(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerClusterPointInTimeTargetFactory, InnerClusterTimespecFactory> WithTimespec<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerClusterPointInTimeTargetFactory> combinedResult, Action<Humidifier.DSQL.ClusterTypes.Timespec> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTimespec(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerClusterPointInTimeTargetFactory, T1, T2, T3, T4, InnerClusterTimespecFactory> WithTimespec<T1, T2, T3, T4>(this CombinedResult<InnerClusterPointInTimeTargetFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.DSQL.ClusterTypes.Timespec> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTimespec(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerClusterPointInTimeTargetFactory, T2, T3, T4, InnerClusterTimespecFactory> WithTimespec<T1, T2, T3, T4>(this CombinedResult<T1, InnerClusterPointInTimeTargetFactory, T2, T3, T4> combinedResult, Action<Humidifier.DSQL.ClusterTypes.Timespec> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTimespec(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerClusterPointInTimeTargetFactory, T3, T4, InnerClusterTimespecFactory> WithTimespec<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerClusterPointInTimeTargetFactory, T3, T4> combinedResult, Action<Humidifier.DSQL.ClusterTypes.Timespec> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTimespec(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerClusterPointInTimeTargetFactory, T4, InnerClusterTimespecFactory> WithTimespec<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerClusterPointInTimeTargetFactory, T4> combinedResult, Action<Humidifier.DSQL.ClusterTypes.Timespec> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTimespec(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerClusterPointInTimeTargetFactory, InnerClusterTimespecFactory> WithTimespec<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerClusterPointInTimeTargetFactory> combinedResult, Action<Humidifier.DSQL.ClusterTypes.Timespec> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTimespec(combinedResult.T5, subFactoryAction).T2);
}
