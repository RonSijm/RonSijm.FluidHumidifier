// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Connect;

public class InnerAnalyticsWidgetMetricConfigurationFactory(Action<Humidifier.Connect.AnalyticsWidgetTypes.MetricConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.Connect.AnalyticsWidgetTypes.MetricConfiguration>
{

    internal InnerAnalyticsWidgetFilterCriteriaFactory FiltersFactory { get; set; }

    internal InnerAnalyticsWidgetSortOrderFactory SortOrderFactory { get; set; }

    protected override Humidifier.Connect.AnalyticsWidgetTypes.MetricConfiguration Create()
    {
        var metricConfigurationResult = CreateMetricConfiguration();
        factoryAction?.Invoke(metricConfigurationResult);

        return metricConfigurationResult;
    }

    private Humidifier.Connect.AnalyticsWidgetTypes.MetricConfiguration CreateMetricConfiguration()
    {
        var metricConfigurationResult = new Humidifier.Connect.AnalyticsWidgetTypes.MetricConfiguration();

        return metricConfigurationResult;
    }
    public override void CreateChildren(Humidifier.Connect.AnalyticsWidgetTypes.MetricConfiguration result)
    {
        base.CreateChildren(result);

        result.Filters ??= FiltersFactory?.Build();
        result.SortOrder ??= SortOrderFactory?.Build();
    }

} // End Of Class

public static class InnerAnalyticsWidgetMetricConfigurationFactoryExtensions
{
    public static CombinedResult<InnerAnalyticsWidgetMetricConfigurationFactory, InnerAnalyticsWidgetFilterCriteriaFactory> WithFilters(this InnerAnalyticsWidgetMetricConfigurationFactory parentFactory, Action<Humidifier.Connect.AnalyticsWidgetTypes.FilterCriteria> subFactoryAction = null)
    {
        parentFactory.FiltersFactory = new InnerAnalyticsWidgetFilterCriteriaFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.FiltersFactory);
    }

    public static CombinedResult<InnerAnalyticsWidgetMetricConfigurationFactory, InnerAnalyticsWidgetSortOrderFactory> WithSortOrder(this InnerAnalyticsWidgetMetricConfigurationFactory parentFactory, Action<Humidifier.Connect.AnalyticsWidgetTypes.SortOrder> subFactoryAction = null)
    {
        parentFactory.SortOrderFactory = new InnerAnalyticsWidgetSortOrderFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.SortOrderFactory);
    }

    public static CombinedResult<InnerAnalyticsWidgetMetricConfigurationFactory, T1, InnerAnalyticsWidgetFilterCriteriaFactory> WithFilters<T1>(this CombinedResult<InnerAnalyticsWidgetMetricConfigurationFactory, T1> combinedResult, Action<Humidifier.Connect.AnalyticsWidgetTypes.FilterCriteria> subFactoryAction = null) => new (combinedResult, combinedResult, WithFilters(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAnalyticsWidgetMetricConfigurationFactory, InnerAnalyticsWidgetFilterCriteriaFactory> WithFilters<T1>(this CombinedResult<T1, InnerAnalyticsWidgetMetricConfigurationFactory> combinedResult, Action<Humidifier.Connect.AnalyticsWidgetTypes.FilterCriteria> subFactoryAction = null) => new (combinedResult, combinedResult, WithFilters(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerAnalyticsWidgetMetricConfigurationFactory, T1, T2, InnerAnalyticsWidgetFilterCriteriaFactory> WithFilters<T1, T2>(this CombinedResult<InnerAnalyticsWidgetMetricConfigurationFactory, T1, T2> combinedResult, Action<Humidifier.Connect.AnalyticsWidgetTypes.FilterCriteria> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithFilters(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAnalyticsWidgetMetricConfigurationFactory, T2, InnerAnalyticsWidgetFilterCriteriaFactory> WithFilters<T1, T2>(this CombinedResult<T1, InnerAnalyticsWidgetMetricConfigurationFactory, T2> combinedResult, Action<Humidifier.Connect.AnalyticsWidgetTypes.FilterCriteria> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithFilters(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAnalyticsWidgetMetricConfigurationFactory, InnerAnalyticsWidgetFilterCriteriaFactory> WithFilters<T1, T2>(this CombinedResult<T1, T2, InnerAnalyticsWidgetMetricConfigurationFactory> combinedResult, Action<Humidifier.Connect.AnalyticsWidgetTypes.FilterCriteria> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithFilters(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerAnalyticsWidgetMetricConfigurationFactory, T1, T2, T3, InnerAnalyticsWidgetFilterCriteriaFactory> WithFilters<T1, T2, T3>(this CombinedResult<InnerAnalyticsWidgetMetricConfigurationFactory, T1, T2, T3> combinedResult, Action<Humidifier.Connect.AnalyticsWidgetTypes.FilterCriteria> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithFilters(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAnalyticsWidgetMetricConfigurationFactory, T2, T3, InnerAnalyticsWidgetFilterCriteriaFactory> WithFilters<T1, T2, T3>(this CombinedResult<T1, InnerAnalyticsWidgetMetricConfigurationFactory, T2, T3> combinedResult, Action<Humidifier.Connect.AnalyticsWidgetTypes.FilterCriteria> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithFilters(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAnalyticsWidgetMetricConfigurationFactory, T3, InnerAnalyticsWidgetFilterCriteriaFactory> WithFilters<T1, T2, T3>(this CombinedResult<T1, T2, InnerAnalyticsWidgetMetricConfigurationFactory, T3> combinedResult, Action<Humidifier.Connect.AnalyticsWidgetTypes.FilterCriteria> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithFilters(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAnalyticsWidgetMetricConfigurationFactory, InnerAnalyticsWidgetFilterCriteriaFactory> WithFilters<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerAnalyticsWidgetMetricConfigurationFactory> combinedResult, Action<Humidifier.Connect.AnalyticsWidgetTypes.FilterCriteria> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithFilters(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerAnalyticsWidgetMetricConfigurationFactory, T1, T2, T3, T4, InnerAnalyticsWidgetFilterCriteriaFactory> WithFilters<T1, T2, T3, T4>(this CombinedResult<InnerAnalyticsWidgetMetricConfigurationFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.Connect.AnalyticsWidgetTypes.FilterCriteria> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithFilters(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAnalyticsWidgetMetricConfigurationFactory, T2, T3, T4, InnerAnalyticsWidgetFilterCriteriaFactory> WithFilters<T1, T2, T3, T4>(this CombinedResult<T1, InnerAnalyticsWidgetMetricConfigurationFactory, T2, T3, T4> combinedResult, Action<Humidifier.Connect.AnalyticsWidgetTypes.FilterCriteria> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithFilters(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAnalyticsWidgetMetricConfigurationFactory, T3, T4, InnerAnalyticsWidgetFilterCriteriaFactory> WithFilters<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerAnalyticsWidgetMetricConfigurationFactory, T3, T4> combinedResult, Action<Humidifier.Connect.AnalyticsWidgetTypes.FilterCriteria> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithFilters(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAnalyticsWidgetMetricConfigurationFactory, T4, InnerAnalyticsWidgetFilterCriteriaFactory> WithFilters<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerAnalyticsWidgetMetricConfigurationFactory, T4> combinedResult, Action<Humidifier.Connect.AnalyticsWidgetTypes.FilterCriteria> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithFilters(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerAnalyticsWidgetMetricConfigurationFactory, InnerAnalyticsWidgetFilterCriteriaFactory> WithFilters<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerAnalyticsWidgetMetricConfigurationFactory> combinedResult, Action<Humidifier.Connect.AnalyticsWidgetTypes.FilterCriteria> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithFilters(combinedResult.T5, subFactoryAction).T2);
    public static CombinedResult<InnerAnalyticsWidgetMetricConfigurationFactory, T1, InnerAnalyticsWidgetSortOrderFactory> WithSortOrder<T1>(this CombinedResult<InnerAnalyticsWidgetMetricConfigurationFactory, T1> combinedResult, Action<Humidifier.Connect.AnalyticsWidgetTypes.SortOrder> subFactoryAction = null) => new (combinedResult, combinedResult, WithSortOrder(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAnalyticsWidgetMetricConfigurationFactory, InnerAnalyticsWidgetSortOrderFactory> WithSortOrder<T1>(this CombinedResult<T1, InnerAnalyticsWidgetMetricConfigurationFactory> combinedResult, Action<Humidifier.Connect.AnalyticsWidgetTypes.SortOrder> subFactoryAction = null) => new (combinedResult, combinedResult, WithSortOrder(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerAnalyticsWidgetMetricConfigurationFactory, T1, T2, InnerAnalyticsWidgetSortOrderFactory> WithSortOrder<T1, T2>(this CombinedResult<InnerAnalyticsWidgetMetricConfigurationFactory, T1, T2> combinedResult, Action<Humidifier.Connect.AnalyticsWidgetTypes.SortOrder> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithSortOrder(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAnalyticsWidgetMetricConfigurationFactory, T2, InnerAnalyticsWidgetSortOrderFactory> WithSortOrder<T1, T2>(this CombinedResult<T1, InnerAnalyticsWidgetMetricConfigurationFactory, T2> combinedResult, Action<Humidifier.Connect.AnalyticsWidgetTypes.SortOrder> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithSortOrder(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAnalyticsWidgetMetricConfigurationFactory, InnerAnalyticsWidgetSortOrderFactory> WithSortOrder<T1, T2>(this CombinedResult<T1, T2, InnerAnalyticsWidgetMetricConfigurationFactory> combinedResult, Action<Humidifier.Connect.AnalyticsWidgetTypes.SortOrder> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithSortOrder(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerAnalyticsWidgetMetricConfigurationFactory, T1, T2, T3, InnerAnalyticsWidgetSortOrderFactory> WithSortOrder<T1, T2, T3>(this CombinedResult<InnerAnalyticsWidgetMetricConfigurationFactory, T1, T2, T3> combinedResult, Action<Humidifier.Connect.AnalyticsWidgetTypes.SortOrder> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSortOrder(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAnalyticsWidgetMetricConfigurationFactory, T2, T3, InnerAnalyticsWidgetSortOrderFactory> WithSortOrder<T1, T2, T3>(this CombinedResult<T1, InnerAnalyticsWidgetMetricConfigurationFactory, T2, T3> combinedResult, Action<Humidifier.Connect.AnalyticsWidgetTypes.SortOrder> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSortOrder(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAnalyticsWidgetMetricConfigurationFactory, T3, InnerAnalyticsWidgetSortOrderFactory> WithSortOrder<T1, T2, T3>(this CombinedResult<T1, T2, InnerAnalyticsWidgetMetricConfigurationFactory, T3> combinedResult, Action<Humidifier.Connect.AnalyticsWidgetTypes.SortOrder> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSortOrder(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAnalyticsWidgetMetricConfigurationFactory, InnerAnalyticsWidgetSortOrderFactory> WithSortOrder<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerAnalyticsWidgetMetricConfigurationFactory> combinedResult, Action<Humidifier.Connect.AnalyticsWidgetTypes.SortOrder> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSortOrder(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerAnalyticsWidgetMetricConfigurationFactory, T1, T2, T3, T4, InnerAnalyticsWidgetSortOrderFactory> WithSortOrder<T1, T2, T3, T4>(this CombinedResult<InnerAnalyticsWidgetMetricConfigurationFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.Connect.AnalyticsWidgetTypes.SortOrder> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSortOrder(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAnalyticsWidgetMetricConfigurationFactory, T2, T3, T4, InnerAnalyticsWidgetSortOrderFactory> WithSortOrder<T1, T2, T3, T4>(this CombinedResult<T1, InnerAnalyticsWidgetMetricConfigurationFactory, T2, T3, T4> combinedResult, Action<Humidifier.Connect.AnalyticsWidgetTypes.SortOrder> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSortOrder(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAnalyticsWidgetMetricConfigurationFactory, T3, T4, InnerAnalyticsWidgetSortOrderFactory> WithSortOrder<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerAnalyticsWidgetMetricConfigurationFactory, T3, T4> combinedResult, Action<Humidifier.Connect.AnalyticsWidgetTypes.SortOrder> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSortOrder(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAnalyticsWidgetMetricConfigurationFactory, T4, InnerAnalyticsWidgetSortOrderFactory> WithSortOrder<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerAnalyticsWidgetMetricConfigurationFactory, T4> combinedResult, Action<Humidifier.Connect.AnalyticsWidgetTypes.SortOrder> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSortOrder(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerAnalyticsWidgetMetricConfigurationFactory, InnerAnalyticsWidgetSortOrderFactory> WithSortOrder<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerAnalyticsWidgetMetricConfigurationFactory> combinedResult, Action<Humidifier.Connect.AnalyticsWidgetTypes.SortOrder> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSortOrder(combinedResult.T5, subFactoryAction).T2);
}
