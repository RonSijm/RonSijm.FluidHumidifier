// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.DSQL;

public class InnerClusterPointInTimeSourceFactory(Action<Humidifier.DSQL.ClusterTypes.PointInTimeSource> factoryAction = null) : SubResourceFactory<Humidifier.DSQL.ClusterTypes.PointInTimeSource>
{

    internal InnerClusterPointInTimeTargetFactory TargetFactory { get; set; }

    protected override Humidifier.DSQL.ClusterTypes.PointInTimeSource Create()
    {
        var pointInTimeSourceResult = CreatePointInTimeSource();
        factoryAction?.Invoke(pointInTimeSourceResult);

        return pointInTimeSourceResult;
    }

    private Humidifier.DSQL.ClusterTypes.PointInTimeSource CreatePointInTimeSource()
    {
        var pointInTimeSourceResult = new Humidifier.DSQL.ClusterTypes.PointInTimeSource();

        return pointInTimeSourceResult;
    }
    public override void CreateChildren(Humidifier.DSQL.ClusterTypes.PointInTimeSource result)
    {
        base.CreateChildren(result);

        result.Target ??= TargetFactory?.Build();
    }

} // End Of Class

public static class InnerClusterPointInTimeSourceFactoryExtensions
{
    public static CombinedResult<InnerClusterPointInTimeSourceFactory, InnerClusterPointInTimeTargetFactory> WithTarget(this InnerClusterPointInTimeSourceFactory parentFactory, Action<Humidifier.DSQL.ClusterTypes.PointInTimeTarget> subFactoryAction = null)
    {
        parentFactory.TargetFactory = new InnerClusterPointInTimeTargetFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.TargetFactory);
    }

    public static CombinedResult<InnerClusterPointInTimeSourceFactory, T1, InnerClusterPointInTimeTargetFactory> WithTarget<T1>(this CombinedResult<InnerClusterPointInTimeSourceFactory, T1> combinedResult, Action<Humidifier.DSQL.ClusterTypes.PointInTimeTarget> subFactoryAction = null) => new (combinedResult, combinedResult, WithTarget(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerClusterPointInTimeSourceFactory, InnerClusterPointInTimeTargetFactory> WithTarget<T1>(this CombinedResult<T1, InnerClusterPointInTimeSourceFactory> combinedResult, Action<Humidifier.DSQL.ClusterTypes.PointInTimeTarget> subFactoryAction = null) => new (combinedResult, combinedResult, WithTarget(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerClusterPointInTimeSourceFactory, T1, T2, InnerClusterPointInTimeTargetFactory> WithTarget<T1, T2>(this CombinedResult<InnerClusterPointInTimeSourceFactory, T1, T2> combinedResult, Action<Humidifier.DSQL.ClusterTypes.PointInTimeTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTarget(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerClusterPointInTimeSourceFactory, T2, InnerClusterPointInTimeTargetFactory> WithTarget<T1, T2>(this CombinedResult<T1, InnerClusterPointInTimeSourceFactory, T2> combinedResult, Action<Humidifier.DSQL.ClusterTypes.PointInTimeTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTarget(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerClusterPointInTimeSourceFactory, InnerClusterPointInTimeTargetFactory> WithTarget<T1, T2>(this CombinedResult<T1, T2, InnerClusterPointInTimeSourceFactory> combinedResult, Action<Humidifier.DSQL.ClusterTypes.PointInTimeTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTarget(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerClusterPointInTimeSourceFactory, T1, T2, T3, InnerClusterPointInTimeTargetFactory> WithTarget<T1, T2, T3>(this CombinedResult<InnerClusterPointInTimeSourceFactory, T1, T2, T3> combinedResult, Action<Humidifier.DSQL.ClusterTypes.PointInTimeTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTarget(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerClusterPointInTimeSourceFactory, T2, T3, InnerClusterPointInTimeTargetFactory> WithTarget<T1, T2, T3>(this CombinedResult<T1, InnerClusterPointInTimeSourceFactory, T2, T3> combinedResult, Action<Humidifier.DSQL.ClusterTypes.PointInTimeTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTarget(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerClusterPointInTimeSourceFactory, T3, InnerClusterPointInTimeTargetFactory> WithTarget<T1, T2, T3>(this CombinedResult<T1, T2, InnerClusterPointInTimeSourceFactory, T3> combinedResult, Action<Humidifier.DSQL.ClusterTypes.PointInTimeTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTarget(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerClusterPointInTimeSourceFactory, InnerClusterPointInTimeTargetFactory> WithTarget<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerClusterPointInTimeSourceFactory> combinedResult, Action<Humidifier.DSQL.ClusterTypes.PointInTimeTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTarget(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerClusterPointInTimeSourceFactory, T1, T2, T3, T4, InnerClusterPointInTimeTargetFactory> WithTarget<T1, T2, T3, T4>(this CombinedResult<InnerClusterPointInTimeSourceFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.DSQL.ClusterTypes.PointInTimeTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTarget(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerClusterPointInTimeSourceFactory, T2, T3, T4, InnerClusterPointInTimeTargetFactory> WithTarget<T1, T2, T3, T4>(this CombinedResult<T1, InnerClusterPointInTimeSourceFactory, T2, T3, T4> combinedResult, Action<Humidifier.DSQL.ClusterTypes.PointInTimeTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTarget(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerClusterPointInTimeSourceFactory, T3, T4, InnerClusterPointInTimeTargetFactory> WithTarget<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerClusterPointInTimeSourceFactory, T3, T4> combinedResult, Action<Humidifier.DSQL.ClusterTypes.PointInTimeTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTarget(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerClusterPointInTimeSourceFactory, T4, InnerClusterPointInTimeTargetFactory> WithTarget<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerClusterPointInTimeSourceFactory, T4> combinedResult, Action<Humidifier.DSQL.ClusterTypes.PointInTimeTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTarget(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerClusterPointInTimeSourceFactory, InnerClusterPointInTimeTargetFactory> WithTarget<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerClusterPointInTimeSourceFactory> combinedResult, Action<Humidifier.DSQL.ClusterTypes.PointInTimeTarget> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTarget(combinedResult.T5, subFactoryAction).T2);
}
