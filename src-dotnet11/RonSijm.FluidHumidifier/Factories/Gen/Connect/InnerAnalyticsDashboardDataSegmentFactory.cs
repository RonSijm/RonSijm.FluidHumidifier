// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Connect;

public class InnerAnalyticsDashboardDataSegmentFactory(Action<Humidifier.Connect.AnalyticsDashboardTypes.DataSegment> factoryAction = null) : SubResourceFactory<Humidifier.Connect.AnalyticsDashboardTypes.DataSegment>
{

    internal InnerAnalyticsDashboardTimeRangeFactory TimeRangeFactory { get; set; }

    internal InnerAnalyticsDashboardDataSegmentFilterCriteriaFactory FiltersFactory { get; set; }

    protected override Humidifier.Connect.AnalyticsDashboardTypes.DataSegment Create()
    {
        var dataSegmentResult = CreateDataSegment();
        factoryAction?.Invoke(dataSegmentResult);

        return dataSegmentResult;
    }

    private Humidifier.Connect.AnalyticsDashboardTypes.DataSegment CreateDataSegment()
    {
        var dataSegmentResult = new Humidifier.Connect.AnalyticsDashboardTypes.DataSegment();

        return dataSegmentResult;
    }
    public override void CreateChildren(Humidifier.Connect.AnalyticsDashboardTypes.DataSegment result)
    {
        base.CreateChildren(result);

        result.TimeRange ??= TimeRangeFactory?.Build();
        result.Filters ??= FiltersFactory?.Build();
    }

} // End Of Class

public static class InnerAnalyticsDashboardDataSegmentFactoryExtensions
{
    public static CombinedResult<InnerAnalyticsDashboardDataSegmentFactory, InnerAnalyticsDashboardTimeRangeFactory> WithTimeRange(this InnerAnalyticsDashboardDataSegmentFactory parentFactory, Action<Humidifier.Connect.AnalyticsDashboardTypes.TimeRange> subFactoryAction = null)
    {
        parentFactory.TimeRangeFactory = new InnerAnalyticsDashboardTimeRangeFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.TimeRangeFactory);
    }

    public static CombinedResult<InnerAnalyticsDashboardDataSegmentFactory, InnerAnalyticsDashboardDataSegmentFilterCriteriaFactory> WithFilters(this InnerAnalyticsDashboardDataSegmentFactory parentFactory, Action<Humidifier.Connect.AnalyticsDashboardTypes.DataSegmentFilterCriteria> subFactoryAction = null)
    {
        parentFactory.FiltersFactory = new InnerAnalyticsDashboardDataSegmentFilterCriteriaFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.FiltersFactory);
    }

    public static CombinedResult<InnerAnalyticsDashboardDataSegmentFactory, T1, InnerAnalyticsDashboardTimeRangeFactory> WithTimeRange<T1>(this CombinedResult<InnerAnalyticsDashboardDataSegmentFactory, T1> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.TimeRange> subFactoryAction = null) => new (combinedResult, combinedResult, WithTimeRange(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAnalyticsDashboardDataSegmentFactory, InnerAnalyticsDashboardTimeRangeFactory> WithTimeRange<T1>(this CombinedResult<T1, InnerAnalyticsDashboardDataSegmentFactory> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.TimeRange> subFactoryAction = null) => new (combinedResult, combinedResult, WithTimeRange(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerAnalyticsDashboardDataSegmentFactory, T1, T2, InnerAnalyticsDashboardTimeRangeFactory> WithTimeRange<T1, T2>(this CombinedResult<InnerAnalyticsDashboardDataSegmentFactory, T1, T2> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.TimeRange> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTimeRange(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAnalyticsDashboardDataSegmentFactory, T2, InnerAnalyticsDashboardTimeRangeFactory> WithTimeRange<T1, T2>(this CombinedResult<T1, InnerAnalyticsDashboardDataSegmentFactory, T2> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.TimeRange> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTimeRange(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAnalyticsDashboardDataSegmentFactory, InnerAnalyticsDashboardTimeRangeFactory> WithTimeRange<T1, T2>(this CombinedResult<T1, T2, InnerAnalyticsDashboardDataSegmentFactory> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.TimeRange> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTimeRange(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerAnalyticsDashboardDataSegmentFactory, T1, T2, T3, InnerAnalyticsDashboardTimeRangeFactory> WithTimeRange<T1, T2, T3>(this CombinedResult<InnerAnalyticsDashboardDataSegmentFactory, T1, T2, T3> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.TimeRange> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTimeRange(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAnalyticsDashboardDataSegmentFactory, T2, T3, InnerAnalyticsDashboardTimeRangeFactory> WithTimeRange<T1, T2, T3>(this CombinedResult<T1, InnerAnalyticsDashboardDataSegmentFactory, T2, T3> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.TimeRange> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTimeRange(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAnalyticsDashboardDataSegmentFactory, T3, InnerAnalyticsDashboardTimeRangeFactory> WithTimeRange<T1, T2, T3>(this CombinedResult<T1, T2, InnerAnalyticsDashboardDataSegmentFactory, T3> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.TimeRange> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTimeRange(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAnalyticsDashboardDataSegmentFactory, InnerAnalyticsDashboardTimeRangeFactory> WithTimeRange<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerAnalyticsDashboardDataSegmentFactory> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.TimeRange> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTimeRange(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerAnalyticsDashboardDataSegmentFactory, T1, T2, T3, T4, InnerAnalyticsDashboardTimeRangeFactory> WithTimeRange<T1, T2, T3, T4>(this CombinedResult<InnerAnalyticsDashboardDataSegmentFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.TimeRange> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTimeRange(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAnalyticsDashboardDataSegmentFactory, T2, T3, T4, InnerAnalyticsDashboardTimeRangeFactory> WithTimeRange<T1, T2, T3, T4>(this CombinedResult<T1, InnerAnalyticsDashboardDataSegmentFactory, T2, T3, T4> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.TimeRange> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTimeRange(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAnalyticsDashboardDataSegmentFactory, T3, T4, InnerAnalyticsDashboardTimeRangeFactory> WithTimeRange<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerAnalyticsDashboardDataSegmentFactory, T3, T4> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.TimeRange> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTimeRange(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAnalyticsDashboardDataSegmentFactory, T4, InnerAnalyticsDashboardTimeRangeFactory> WithTimeRange<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerAnalyticsDashboardDataSegmentFactory, T4> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.TimeRange> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTimeRange(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerAnalyticsDashboardDataSegmentFactory, InnerAnalyticsDashboardTimeRangeFactory> WithTimeRange<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerAnalyticsDashboardDataSegmentFactory> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.TimeRange> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTimeRange(combinedResult.T5, subFactoryAction).T2);
    public static CombinedResult<InnerAnalyticsDashboardDataSegmentFactory, T1, InnerAnalyticsDashboardDataSegmentFilterCriteriaFactory> WithFilters<T1>(this CombinedResult<InnerAnalyticsDashboardDataSegmentFactory, T1> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.DataSegmentFilterCriteria> subFactoryAction = null) => new (combinedResult, combinedResult, WithFilters(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAnalyticsDashboardDataSegmentFactory, InnerAnalyticsDashboardDataSegmentFilterCriteriaFactory> WithFilters<T1>(this CombinedResult<T1, InnerAnalyticsDashboardDataSegmentFactory> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.DataSegmentFilterCriteria> subFactoryAction = null) => new (combinedResult, combinedResult, WithFilters(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerAnalyticsDashboardDataSegmentFactory, T1, T2, InnerAnalyticsDashboardDataSegmentFilterCriteriaFactory> WithFilters<T1, T2>(this CombinedResult<InnerAnalyticsDashboardDataSegmentFactory, T1, T2> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.DataSegmentFilterCriteria> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithFilters(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAnalyticsDashboardDataSegmentFactory, T2, InnerAnalyticsDashboardDataSegmentFilterCriteriaFactory> WithFilters<T1, T2>(this CombinedResult<T1, InnerAnalyticsDashboardDataSegmentFactory, T2> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.DataSegmentFilterCriteria> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithFilters(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAnalyticsDashboardDataSegmentFactory, InnerAnalyticsDashboardDataSegmentFilterCriteriaFactory> WithFilters<T1, T2>(this CombinedResult<T1, T2, InnerAnalyticsDashboardDataSegmentFactory> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.DataSegmentFilterCriteria> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithFilters(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerAnalyticsDashboardDataSegmentFactory, T1, T2, T3, InnerAnalyticsDashboardDataSegmentFilterCriteriaFactory> WithFilters<T1, T2, T3>(this CombinedResult<InnerAnalyticsDashboardDataSegmentFactory, T1, T2, T3> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.DataSegmentFilterCriteria> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithFilters(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAnalyticsDashboardDataSegmentFactory, T2, T3, InnerAnalyticsDashboardDataSegmentFilterCriteriaFactory> WithFilters<T1, T2, T3>(this CombinedResult<T1, InnerAnalyticsDashboardDataSegmentFactory, T2, T3> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.DataSegmentFilterCriteria> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithFilters(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAnalyticsDashboardDataSegmentFactory, T3, InnerAnalyticsDashboardDataSegmentFilterCriteriaFactory> WithFilters<T1, T2, T3>(this CombinedResult<T1, T2, InnerAnalyticsDashboardDataSegmentFactory, T3> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.DataSegmentFilterCriteria> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithFilters(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAnalyticsDashboardDataSegmentFactory, InnerAnalyticsDashboardDataSegmentFilterCriteriaFactory> WithFilters<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerAnalyticsDashboardDataSegmentFactory> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.DataSegmentFilterCriteria> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithFilters(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerAnalyticsDashboardDataSegmentFactory, T1, T2, T3, T4, InnerAnalyticsDashboardDataSegmentFilterCriteriaFactory> WithFilters<T1, T2, T3, T4>(this CombinedResult<InnerAnalyticsDashboardDataSegmentFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.DataSegmentFilterCriteria> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithFilters(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAnalyticsDashboardDataSegmentFactory, T2, T3, T4, InnerAnalyticsDashboardDataSegmentFilterCriteriaFactory> WithFilters<T1, T2, T3, T4>(this CombinedResult<T1, InnerAnalyticsDashboardDataSegmentFactory, T2, T3, T4> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.DataSegmentFilterCriteria> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithFilters(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAnalyticsDashboardDataSegmentFactory, T3, T4, InnerAnalyticsDashboardDataSegmentFilterCriteriaFactory> WithFilters<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerAnalyticsDashboardDataSegmentFactory, T3, T4> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.DataSegmentFilterCriteria> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithFilters(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAnalyticsDashboardDataSegmentFactory, T4, InnerAnalyticsDashboardDataSegmentFilterCriteriaFactory> WithFilters<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerAnalyticsDashboardDataSegmentFactory, T4> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.DataSegmentFilterCriteria> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithFilters(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerAnalyticsDashboardDataSegmentFactory, InnerAnalyticsDashboardDataSegmentFilterCriteriaFactory> WithFilters<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerAnalyticsDashboardDataSegmentFactory> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.DataSegmentFilterCriteria> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithFilters(combinedResult.T5, subFactoryAction).T2);
}
