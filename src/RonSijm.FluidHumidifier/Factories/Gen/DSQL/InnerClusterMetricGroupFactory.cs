// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.DSQL;

public class InnerClusterMetricGroupFactory(Action<Humidifier.DSQL.ClusterTypes.MetricGroup> factoryAction = null) : SubResourceFactory<Humidifier.DSQL.ClusterTypes.MetricGroup>
{

    protected override Humidifier.DSQL.ClusterTypes.MetricGroup Create()
    {
        var metricGroupResult = CreateMetricGroup();
        factoryAction?.Invoke(metricGroupResult);

        return metricGroupResult;
    }

    private Humidifier.DSQL.ClusterTypes.MetricGroup CreateMetricGroup()
    {
        var metricGroupResult = new Humidifier.DSQL.ClusterTypes.MetricGroup();

        return metricGroupResult;
    }

} // End Of Class

public static class InnerClusterMetricGroupFactoryExtensions
{
}
