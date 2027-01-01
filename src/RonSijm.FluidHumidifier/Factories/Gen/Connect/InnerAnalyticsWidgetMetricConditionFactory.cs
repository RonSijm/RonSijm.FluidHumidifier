// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Connect;

public class InnerAnalyticsWidgetMetricConditionFactory(Action<Humidifier.Connect.AnalyticsWidgetTypes.MetricCondition> factoryAction = null) : SubResourceFactory<Humidifier.Connect.AnalyticsWidgetTypes.MetricCondition>
{

    protected override Humidifier.Connect.AnalyticsWidgetTypes.MetricCondition Create()
    {
        var metricConditionResult = CreateMetricCondition();
        factoryAction?.Invoke(metricConditionResult);

        return metricConditionResult;
    }

    private Humidifier.Connect.AnalyticsWidgetTypes.MetricCondition CreateMetricCondition()
    {
        var metricConditionResult = new Humidifier.Connect.AnalyticsWidgetTypes.MetricCondition();

        return metricConditionResult;
    }

} // End Of Class

public static class InnerAnalyticsWidgetMetricConditionFactoryExtensions
{
}
