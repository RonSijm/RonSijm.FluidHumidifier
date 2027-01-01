// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Connect;

public class InnerAnalyticsDashboardDataSegmentFilterCriteriaFactory(Action<Humidifier.Connect.AnalyticsDashboardTypes.DataSegmentFilterCriteria> factoryAction = null) : SubResourceFactory<Humidifier.Connect.AnalyticsDashboardTypes.DataSegmentFilterCriteria>
{

    internal InnerAnalyticsDashboardStringConditionFactory StringConditionFactory { get; set; }

    protected override Humidifier.Connect.AnalyticsDashboardTypes.DataSegmentFilterCriteria Create()
    {
        var dataSegmentFilterCriteriaResult = CreateDataSegmentFilterCriteria();
        factoryAction?.Invoke(dataSegmentFilterCriteriaResult);

        return dataSegmentFilterCriteriaResult;
    }

    private Humidifier.Connect.AnalyticsDashboardTypes.DataSegmentFilterCriteria CreateDataSegmentFilterCriteria()
    {
        var dataSegmentFilterCriteriaResult = new Humidifier.Connect.AnalyticsDashboardTypes.DataSegmentFilterCriteria();

        return dataSegmentFilterCriteriaResult;
    }
    public override void CreateChildren(Humidifier.Connect.AnalyticsDashboardTypes.DataSegmentFilterCriteria result)
    {
        base.CreateChildren(result);

        result.StringCondition ??= StringConditionFactory?.Build();
    }

} // End Of Class

public static class InnerAnalyticsDashboardDataSegmentFilterCriteriaFactoryExtensions
{
    public static CombinedResult<InnerAnalyticsDashboardDataSegmentFilterCriteriaFactory, InnerAnalyticsDashboardStringConditionFactory> WithStringCondition(this InnerAnalyticsDashboardDataSegmentFilterCriteriaFactory parentFactory, Action<Humidifier.Connect.AnalyticsDashboardTypes.StringCondition> subFactoryAction = null)
    {
        parentFactory.StringConditionFactory = new InnerAnalyticsDashboardStringConditionFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.StringConditionFactory);
    }

    public static CombinedResult<InnerAnalyticsDashboardDataSegmentFilterCriteriaFactory, T1, InnerAnalyticsDashboardStringConditionFactory> WithStringCondition<T1>(this CombinedResult<InnerAnalyticsDashboardDataSegmentFilterCriteriaFactory, T1> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.StringCondition> subFactoryAction = null) => new (combinedResult, combinedResult, WithStringCondition(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAnalyticsDashboardDataSegmentFilterCriteriaFactory, InnerAnalyticsDashboardStringConditionFactory> WithStringCondition<T1>(this CombinedResult<T1, InnerAnalyticsDashboardDataSegmentFilterCriteriaFactory> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.StringCondition> subFactoryAction = null) => new (combinedResult, combinedResult, WithStringCondition(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerAnalyticsDashboardDataSegmentFilterCriteriaFactory, T1, T2, InnerAnalyticsDashboardStringConditionFactory> WithStringCondition<T1, T2>(this CombinedResult<InnerAnalyticsDashboardDataSegmentFilterCriteriaFactory, T1, T2> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.StringCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithStringCondition(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAnalyticsDashboardDataSegmentFilterCriteriaFactory, T2, InnerAnalyticsDashboardStringConditionFactory> WithStringCondition<T1, T2>(this CombinedResult<T1, InnerAnalyticsDashboardDataSegmentFilterCriteriaFactory, T2> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.StringCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithStringCondition(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAnalyticsDashboardDataSegmentFilterCriteriaFactory, InnerAnalyticsDashboardStringConditionFactory> WithStringCondition<T1, T2>(this CombinedResult<T1, T2, InnerAnalyticsDashboardDataSegmentFilterCriteriaFactory> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.StringCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithStringCondition(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerAnalyticsDashboardDataSegmentFilterCriteriaFactory, T1, T2, T3, InnerAnalyticsDashboardStringConditionFactory> WithStringCondition<T1, T2, T3>(this CombinedResult<InnerAnalyticsDashboardDataSegmentFilterCriteriaFactory, T1, T2, T3> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.StringCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithStringCondition(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAnalyticsDashboardDataSegmentFilterCriteriaFactory, T2, T3, InnerAnalyticsDashboardStringConditionFactory> WithStringCondition<T1, T2, T3>(this CombinedResult<T1, InnerAnalyticsDashboardDataSegmentFilterCriteriaFactory, T2, T3> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.StringCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithStringCondition(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAnalyticsDashboardDataSegmentFilterCriteriaFactory, T3, InnerAnalyticsDashboardStringConditionFactory> WithStringCondition<T1, T2, T3>(this CombinedResult<T1, T2, InnerAnalyticsDashboardDataSegmentFilterCriteriaFactory, T3> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.StringCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithStringCondition(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAnalyticsDashboardDataSegmentFilterCriteriaFactory, InnerAnalyticsDashboardStringConditionFactory> WithStringCondition<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerAnalyticsDashboardDataSegmentFilterCriteriaFactory> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.StringCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithStringCondition(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerAnalyticsDashboardDataSegmentFilterCriteriaFactory, T1, T2, T3, T4, InnerAnalyticsDashboardStringConditionFactory> WithStringCondition<T1, T2, T3, T4>(this CombinedResult<InnerAnalyticsDashboardDataSegmentFilterCriteriaFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.StringCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithStringCondition(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAnalyticsDashboardDataSegmentFilterCriteriaFactory, T2, T3, T4, InnerAnalyticsDashboardStringConditionFactory> WithStringCondition<T1, T2, T3, T4>(this CombinedResult<T1, InnerAnalyticsDashboardDataSegmentFilterCriteriaFactory, T2, T3, T4> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.StringCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithStringCondition(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAnalyticsDashboardDataSegmentFilterCriteriaFactory, T3, T4, InnerAnalyticsDashboardStringConditionFactory> WithStringCondition<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerAnalyticsDashboardDataSegmentFilterCriteriaFactory, T3, T4> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.StringCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithStringCondition(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAnalyticsDashboardDataSegmentFilterCriteriaFactory, T4, InnerAnalyticsDashboardStringConditionFactory> WithStringCondition<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerAnalyticsDashboardDataSegmentFilterCriteriaFactory, T4> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.StringCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithStringCondition(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerAnalyticsDashboardDataSegmentFilterCriteriaFactory, InnerAnalyticsDashboardStringConditionFactory> WithStringCondition<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerAnalyticsDashboardDataSegmentFilterCriteriaFactory> combinedResult, Action<Humidifier.Connect.AnalyticsDashboardTypes.StringCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithStringCondition(combinedResult.T5, subFactoryAction).T2);
}
