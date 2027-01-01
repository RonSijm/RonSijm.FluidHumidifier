// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Connect;

public class AnalyticsWidgetFactory(string resourceName = null, Action<Humidifier.Connect.AnalyticsWidget> factoryAction = null) : ResourceFactory<Humidifier.Connect.AnalyticsWidget>(resourceName)
{

    internal InnerAnalyticsWidgetMetricConfigurationFactory MetricConfigurationFactory { get; set; }

    protected override Humidifier.Connect.AnalyticsWidget Create()
    {
        var analyticsWidgetResult = CreateAnalyticsWidget();
        factoryAction?.Invoke(analyticsWidgetResult);

        return analyticsWidgetResult;
    }

    private Humidifier.Connect.AnalyticsWidget CreateAnalyticsWidget()
    {
        var analyticsWidgetResult = new Humidifier.Connect.AnalyticsWidget
        {
            GivenName = InputResourceName,
        };

        return analyticsWidgetResult;
    }
    public override void CreateChildren(Humidifier.Connect.AnalyticsWidget result)
    {
        base.CreateChildren(result);

        result.MetricConfiguration ??= MetricConfigurationFactory?.Build();
    }

} // End Of Class

public static class AnalyticsWidgetFactoryExtensions
{
    public static CombinedResult<AnalyticsWidgetFactory, InnerAnalyticsWidgetMetricConfigurationFactory> WithMetricConfiguration(this AnalyticsWidgetFactory parentFactory, Action<Humidifier.Connect.AnalyticsWidgetTypes.MetricConfiguration> subFactoryAction = null)
    {
        parentFactory.MetricConfigurationFactory = new InnerAnalyticsWidgetMetricConfigurationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.MetricConfigurationFactory);
    }

    public static CombinedResult<AnalyticsWidgetFactory, T1, InnerAnalyticsWidgetMetricConfigurationFactory> WithMetricConfiguration<T1>(this CombinedResult<AnalyticsWidgetFactory, T1> combinedResult, Action<Humidifier.Connect.AnalyticsWidgetTypes.MetricConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithMetricConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, AnalyticsWidgetFactory, InnerAnalyticsWidgetMetricConfigurationFactory> WithMetricConfiguration<T1>(this CombinedResult<T1, AnalyticsWidgetFactory> combinedResult, Action<Humidifier.Connect.AnalyticsWidgetTypes.MetricConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithMetricConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<AnalyticsWidgetFactory, T1, T2, InnerAnalyticsWidgetMetricConfigurationFactory> WithMetricConfiguration<T1, T2>(this CombinedResult<AnalyticsWidgetFactory, T1, T2> combinedResult, Action<Humidifier.Connect.AnalyticsWidgetTypes.MetricConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithMetricConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, AnalyticsWidgetFactory, T2, InnerAnalyticsWidgetMetricConfigurationFactory> WithMetricConfiguration<T1, T2>(this CombinedResult<T1, AnalyticsWidgetFactory, T2> combinedResult, Action<Humidifier.Connect.AnalyticsWidgetTypes.MetricConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithMetricConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, AnalyticsWidgetFactory, InnerAnalyticsWidgetMetricConfigurationFactory> WithMetricConfiguration<T1, T2>(this CombinedResult<T1, T2, AnalyticsWidgetFactory> combinedResult, Action<Humidifier.Connect.AnalyticsWidgetTypes.MetricConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithMetricConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<AnalyticsWidgetFactory, T1, T2, T3, InnerAnalyticsWidgetMetricConfigurationFactory> WithMetricConfiguration<T1, T2, T3>(this CombinedResult<AnalyticsWidgetFactory, T1, T2, T3> combinedResult, Action<Humidifier.Connect.AnalyticsWidgetTypes.MetricConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithMetricConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, AnalyticsWidgetFactory, T2, T3, InnerAnalyticsWidgetMetricConfigurationFactory> WithMetricConfiguration<T1, T2, T3>(this CombinedResult<T1, AnalyticsWidgetFactory, T2, T3> combinedResult, Action<Humidifier.Connect.AnalyticsWidgetTypes.MetricConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithMetricConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, AnalyticsWidgetFactory, T3, InnerAnalyticsWidgetMetricConfigurationFactory> WithMetricConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, AnalyticsWidgetFactory, T3> combinedResult, Action<Humidifier.Connect.AnalyticsWidgetTypes.MetricConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithMetricConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, AnalyticsWidgetFactory, InnerAnalyticsWidgetMetricConfigurationFactory> WithMetricConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, T3, AnalyticsWidgetFactory> combinedResult, Action<Humidifier.Connect.AnalyticsWidgetTypes.MetricConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithMetricConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<AnalyticsWidgetFactory, T1, T2, T3, T4, InnerAnalyticsWidgetMetricConfigurationFactory> WithMetricConfiguration<T1, T2, T3, T4>(this CombinedResult<AnalyticsWidgetFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.Connect.AnalyticsWidgetTypes.MetricConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithMetricConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, AnalyticsWidgetFactory, T2, T3, T4, InnerAnalyticsWidgetMetricConfigurationFactory> WithMetricConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, AnalyticsWidgetFactory, T2, T3, T4> combinedResult, Action<Humidifier.Connect.AnalyticsWidgetTypes.MetricConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithMetricConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, AnalyticsWidgetFactory, T3, T4, InnerAnalyticsWidgetMetricConfigurationFactory> WithMetricConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, AnalyticsWidgetFactory, T3, T4> combinedResult, Action<Humidifier.Connect.AnalyticsWidgetTypes.MetricConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithMetricConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, AnalyticsWidgetFactory, T4, InnerAnalyticsWidgetMetricConfigurationFactory> WithMetricConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, AnalyticsWidgetFactory, T4> combinedResult, Action<Humidifier.Connect.AnalyticsWidgetTypes.MetricConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithMetricConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, AnalyticsWidgetFactory, InnerAnalyticsWidgetMetricConfigurationFactory> WithMetricConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, AnalyticsWidgetFactory> combinedResult, Action<Humidifier.Connect.AnalyticsWidgetTypes.MetricConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithMetricConfiguration(combinedResult.T5, subFactoryAction).T2);
}
