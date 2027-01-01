// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Connect;

public class InnerAnalyticsDashboardMetricConditionFactory(Action<Humidifier.Connect.AnalyticsDashboardTypes.MetricCondition> factoryAction = null) : SubResourceFactory<Humidifier.Connect.AnalyticsDashboardTypes.MetricCondition>
{

    protected override Humidifier.Connect.AnalyticsDashboardTypes.MetricCondition Create()
    {
        var metricConditionResult = CreateMetricCondition();
        factoryAction?.Invoke(metricConditionResult);

        return metricConditionResult;
    }

    private Humidifier.Connect.AnalyticsDashboardTypes.MetricCondition CreateMetricCondition()
    {
        var metricConditionResult = new Humidifier.Connect.AnalyticsDashboardTypes.MetricCondition();

        return metricConditionResult;
    }

} // End Of Class

public static class InnerAnalyticsDashboardMetricConditionFactoryExtensions
{
}
