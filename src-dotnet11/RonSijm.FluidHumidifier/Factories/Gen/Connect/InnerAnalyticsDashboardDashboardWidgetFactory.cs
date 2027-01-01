// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Connect;

public class InnerAnalyticsDashboardDashboardWidgetFactory(Action<Humidifier.Connect.AnalyticsDashboardTypes.DashboardWidget> factoryAction = null) : SubResourceFactory<Humidifier.Connect.AnalyticsDashboardTypes.DashboardWidget>
{

    internal InnerAnalyticsDashboardMetricConfigurationFactory MetricConfigurationFactory { get; set; }

    protected override Humidifier.Connect.AnalyticsDashboardTypes.DashboardWidget Create()
    {
        var dashboardWidgetResult = CreateDashboardWidget();
        factoryAction?.Invoke(dashboardWidgetResult);

        return dashboardWidgetResult;
    }

    private Humidifier.Connect.AnalyticsDashboardTypes.DashboardWidget CreateDashboardWidget()
    {
        var dashboardWidgetResult = new Humidifier.Connect.AnalyticsDashboardTypes.DashboardWidget();

        return dashboardWidgetResult;
    }
    public override void CreateChildren(Humidifier.Connect.AnalyticsDashboardTypes.DashboardWidget result)
    {
        base.CreateChildren(result);

        result.MetricConfiguration ??= MetricConfigurationFactory?.Build();
    }

} // End Of Class

public static class InnerAnalyticsDashboardDashboardWidgetFactoryExtensions
{
    public static CombinedResult<InnerAnalyticsDashboardDashboardWidgetFactory, InnerAnalyticsDashboardMetricConfigurationFactory> WithMetricConfiguration(this InnerAnalyticsDashboardDashboardWidgetFactory parentFactory, Action<Humidifier.Connect.AnalyticsDashboardTypes.MetricConfiguration> subFactoryAction = null)
    {
        parentFactory.MetricConfigurationFactory = new InnerAnalyticsDashboardMetricConfigurationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.MetricConfigurationFactory);
    }

    public static CombinedResult<InnerAnalyticsDashboardDashboardWidgetFactory, T1, InnerAnalyticsDashboardMetricConfigurationFactory> WithMetricConfiguration<T1>(this CombinedResult<InnerAnalyticsDashboardDashboardWidgetFactory, T1> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.MetricConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithMetricConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAnalyticsDashboardDashboardWidgetFactory, InnerAnalyticsDashboardMetricConfigurationFactory> WithMetricConfiguration<T1>(this CombinedResult<T1, InnerAnalyticsDashboardDashboardWidgetFactory> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.MetricConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithMetricConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerAnalyticsDashboardDashboardWidgetFactory, T1, T2, InnerAnalyticsDashboardMetricConfigurationFactory> WithMetricConfiguration<T1, T2>(this CombinedResult<InnerAnalyticsDashboardDashboardWidgetFactory, T1, T2> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.MetricConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithMetricConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAnalyticsDashboardDashboardWidgetFactory, T2, InnerAnalyticsDashboardMetricConfigurationFactory> WithMetricConfiguration<T1, T2>(this CombinedResult<T1, InnerAnalyticsDashboardDashboardWidgetFactory, T2> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.MetricConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithMetricConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAnalyticsDashboardDashboardWidgetFactory, InnerAnalyticsDashboardMetricConfigurationFactory> WithMetricConfiguration<T1, T2>(this CombinedResult<T1, T2, InnerAnalyticsDashboardDashboardWidgetFactory> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.MetricConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithMetricConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerAnalyticsDashboardDashboardWidgetFactory, T1, T2, T3, InnerAnalyticsDashboardMetricConfigurationFactory> WithMetricConfiguration<T1, T2, T3>(this CombinedResult<InnerAnalyticsDashboardDashboardWidgetFactory, T1, T2, T3> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.MetricConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithMetricConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAnalyticsDashboardDashboardWidgetFactory, T2, T3, InnerAnalyticsDashboardMetricConfigurationFactory> WithMetricConfiguration<T1, T2, T3>(this CombinedResult<T1, InnerAnalyticsDashboardDashboardWidgetFactory, T2, T3> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.MetricConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithMetricConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAnalyticsDashboardDashboardWidgetFactory, T3, InnerAnalyticsDashboardMetricConfigurationFactory> WithMetricConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, InnerAnalyticsDashboardDashboardWidgetFactory, T3> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.MetricConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithMetricConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAnalyticsDashboardDashboardWidgetFactory, InnerAnalyticsDashboardMetricConfigurationFactory> WithMetricConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerAnalyticsDashboardDashboardWidgetFactory> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.MetricConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithMetricConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerAnalyticsDashboardDashboardWidgetFactory, T1, T2, T3, T4, InnerAnalyticsDashboardMetricConfigurationFactory> WithMetricConfiguration<T1, T2, T3, T4>(this CombinedResult<InnerAnalyticsDashboardDashboardWidgetFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.MetricConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithMetricConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAnalyticsDashboardDashboardWidgetFactory, T2, T3, T4, InnerAnalyticsDashboardMetricConfigurationFactory> WithMetricConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, InnerAnalyticsDashboardDashboardWidgetFactory, T2, T3, T4> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.MetricConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithMetricConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAnalyticsDashboardDashboardWidgetFactory, T3, T4, InnerAnalyticsDashboardMetricConfigurationFactory> WithMetricConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerAnalyticsDashboardDashboardWidgetFactory, T3, T4> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.MetricConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithMetricConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAnalyticsDashboardDashboardWidgetFactory, T4, InnerAnalyticsDashboardMetricConfigurationFactory> WithMetricConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerAnalyticsDashboardDashboardWidgetFactory, T4> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.MetricConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithMetricConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerAnalyticsDashboardDashboardWidgetFactory, InnerAnalyticsDashboardMetricConfigurationFactory> WithMetricConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerAnalyticsDashboardDashboardWidgetFactory> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.MetricConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithMetricConfiguration(combinedResult.T5, subFactoryAction).T2);
}
