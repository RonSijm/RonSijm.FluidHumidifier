// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Connect;

public class InnerAnalyticsDashboardTimeRangeFactory(Action<Humidifier.Connect.AnalyticsDashboardTypes.TimeRange> factoryAction = null) : SubResourceFactory<Humidifier.Connect.AnalyticsDashboardTypes.TimeRange>
{

    protected override Humidifier.Connect.AnalyticsDashboardTypes.TimeRange Create()
    {
        var timeRangeResult = CreateTimeRange();
        factoryAction?.Invoke(timeRangeResult);

        return timeRangeResult;
    }

    private Humidifier.Connect.AnalyticsDashboardTypes.TimeRange CreateTimeRange()
    {
        var timeRangeResult = new Humidifier.Connect.AnalyticsDashboardTypes.TimeRange();

        return timeRangeResult;
    }

} // End Of Class

public static class InnerAnalyticsDashboardTimeRangeFactoryExtensions
{
}
