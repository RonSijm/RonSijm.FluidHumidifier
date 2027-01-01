// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.DSQL;

public class InnerClusterSourceFactory(Action<Humidifier.DSQL.ClusterTypes.Source> factoryAction = null) : SubResourceFactory<Humidifier.DSQL.ClusterTypes.Source>
{

    internal InnerClusterPointInTimeSourceFactory PointInTimeFactory { get; set; }

    protected override Humidifier.DSQL.ClusterTypes.Source Create()
    {
        var sourceResult = CreateSource();
        factoryAction?.Invoke(sourceResult);

        return sourceResult;
    }

    private Humidifier.DSQL.ClusterTypes.Source CreateSource()
    {
        var sourceResult = new Humidifier.DSQL.ClusterTypes.Source();

        return sourceResult;
    }
    public override void CreateChildren(Humidifier.DSQL.ClusterTypes.Source result)
    {
        base.CreateChildren(result);

        result.PointInTime ??= PointInTimeFactory?.Build();
    }

} // End Of Class

public static class InnerClusterSourceFactoryExtensions
{
    public static CombinedResult<InnerClusterSourceFactory, InnerClusterPointInTimeSourceFactory> WithPointInTime(this InnerClusterSourceFactory parentFactory, Action<Humidifier.DSQL.ClusterTypes.PointInTimeSource> subFactoryAction = null)
    {
        parentFactory.PointInTimeFactory = new InnerClusterPointInTimeSourceFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.PointInTimeFactory);
    }

    public static CombinedResult<InnerClusterSourceFactory, T1, InnerClusterPointInTimeSourceFactory> WithPointInTime<T1>(this CombinedResult<InnerClusterSourceFactory, T1> combinedResult, Action<Humidifier.DSQL.ClusterTypes.PointInTimeSource> subFactoryAction = null) => new (combinedResult, combinedResult, WithPointInTime(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerClusterSourceFactory, InnerClusterPointInTimeSourceFactory> WithPointInTime<T1>(this CombinedResult<T1, InnerClusterSourceFactory> combinedResult, Action<Humidifier.DSQL.ClusterTypes.PointInTimeSource> subFactoryAction = null) => new (combinedResult, combinedResult, WithPointInTime(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerClusterSourceFactory, T1, T2, InnerClusterPointInTimeSourceFactory> WithPointInTime<T1, T2>(this CombinedResult<InnerClusterSourceFactory, T1, T2> combinedResult, Action<Humidifier.DSQL.ClusterTypes.PointInTimeSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithPointInTime(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerClusterSourceFactory, T2, InnerClusterPointInTimeSourceFactory> WithPointInTime<T1, T2>(this CombinedResult<T1, InnerClusterSourceFactory, T2> combinedResult, Action<Humidifier.DSQL.ClusterTypes.PointInTimeSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithPointInTime(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerClusterSourceFactory, InnerClusterPointInTimeSourceFactory> WithPointInTime<T1, T2>(this CombinedResult<T1, T2, InnerClusterSourceFactory> combinedResult, Action<Humidifier.DSQL.ClusterTypes.PointInTimeSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithPointInTime(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerClusterSourceFactory, T1, T2, T3, InnerClusterPointInTimeSourceFactory> WithPointInTime<T1, T2, T3>(this CombinedResult<InnerClusterSourceFactory, T1, T2, T3> combinedResult, Action<Humidifier.DSQL.ClusterTypes.PointInTimeSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithPointInTime(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerClusterSourceFactory, T2, T3, InnerClusterPointInTimeSourceFactory> WithPointInTime<T1, T2, T3>(this CombinedResult<T1, InnerClusterSourceFactory, T2, T3> combinedResult, Action<Humidifier.DSQL.ClusterTypes.PointInTimeSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithPointInTime(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerClusterSourceFactory, T3, InnerClusterPointInTimeSourceFactory> WithPointInTime<T1, T2, T3>(this CombinedResult<T1, T2, InnerClusterSourceFactory, T3> combinedResult, Action<Humidifier.DSQL.ClusterTypes.PointInTimeSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithPointInTime(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerClusterSourceFactory, InnerClusterPointInTimeSourceFactory> WithPointInTime<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerClusterSourceFactory> combinedResult, Action<Humidifier.DSQL.ClusterTypes.PointInTimeSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithPointInTime(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerClusterSourceFactory, T1, T2, T3, T4, InnerClusterPointInTimeSourceFactory> WithPointInTime<T1, T2, T3, T4>(this CombinedResult<InnerClusterSourceFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.DSQL.ClusterTypes.PointInTimeSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPointInTime(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerClusterSourceFactory, T2, T3, T4, InnerClusterPointInTimeSourceFactory> WithPointInTime<T1, T2, T3, T4>(this CombinedResult<T1, InnerClusterSourceFactory, T2, T3, T4> combinedResult, Action<Humidifier.DSQL.ClusterTypes.PointInTimeSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPointInTime(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerClusterSourceFactory, T3, T4, InnerClusterPointInTimeSourceFactory> WithPointInTime<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerClusterSourceFactory, T3, T4> combinedResult, Action<Humidifier.DSQL.ClusterTypes.PointInTimeSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPointInTime(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerClusterSourceFactory, T4, InnerClusterPointInTimeSourceFactory> WithPointInTime<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerClusterSourceFactory, T4> combinedResult, Action<Humidifier.DSQL.ClusterTypes.PointInTimeSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPointInTime(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerClusterSourceFactory, InnerClusterPointInTimeSourceFactory> WithPointInTime<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerClusterSourceFactory> combinedResult, Action<Humidifier.DSQL.ClusterTypes.PointInTimeSource> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPointInTime(combinedResult.T5, subFactoryAction).T2);
}
