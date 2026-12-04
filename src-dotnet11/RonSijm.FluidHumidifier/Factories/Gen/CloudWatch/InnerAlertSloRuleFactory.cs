// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CloudWatch;

public class InnerAlertSloRuleFactory(Action<Humidifier.CloudWatch.AlertTypes.SloRule> factoryAction = null) : SubResourceFactory<Humidifier.CloudWatch.AlertTypes.SloRule>
{

    internal InnerAlertSloAlertConditionFactory ConditionFactory { get; set; }

    internal InnerAlertSloEvaluationFactory EvaluationFactory { get; set; }

    internal InnerAlertNoDataFactory NoDataFactory { get; set; }

    protected override Humidifier.CloudWatch.AlertTypes.SloRule Create()
    {
        var sloRuleResult = CreateSloRule();
        factoryAction?.Invoke(sloRuleResult);

        return sloRuleResult;
    }

    private Humidifier.CloudWatch.AlertTypes.SloRule CreateSloRule()
    {
        var sloRuleResult = new Humidifier.CloudWatch.AlertTypes.SloRule();

        return sloRuleResult;
    }
    public override void CreateChildren(Humidifier.CloudWatch.AlertTypes.SloRule result)
    {
        base.CreateChildren(result);

        result.Condition ??= ConditionFactory?.Build();
        result.Evaluation ??= EvaluationFactory?.Build();
        result.NoData ??= NoDataFactory?.Build();
    }

} // End Of Class

public static class InnerAlertSloRuleFactoryExtensions
{
    public static CombinedResult<InnerAlertSloRuleFactory, InnerAlertSloAlertConditionFactory> WithCondition(this InnerAlertSloRuleFactory parentFactory, Action<Humidifier.CloudWatch.AlertTypes.SloAlertCondition> subFactoryAction = null)
    {
        parentFactory.ConditionFactory = new InnerAlertSloAlertConditionFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.ConditionFactory);
    }

    public static CombinedResult<InnerAlertSloRuleFactory, InnerAlertSloEvaluationFactory> WithEvaluation(this InnerAlertSloRuleFactory parentFactory, Action<Humidifier.CloudWatch.AlertTypes.SloEvaluation> subFactoryAction = null)
    {
        parentFactory.EvaluationFactory = new InnerAlertSloEvaluationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.EvaluationFactory);
    }

    public static CombinedResult<InnerAlertSloRuleFactory, InnerAlertNoDataFactory> WithNoData(this InnerAlertSloRuleFactory parentFactory, Action<Humidifier.CloudWatch.AlertTypes.NoData> subFactoryAction = null)
    {
        parentFactory.NoDataFactory = new InnerAlertNoDataFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.NoDataFactory);
    }

    public static CombinedResult<InnerAlertSloRuleFactory, T1, InnerAlertSloAlertConditionFactory> WithCondition<T1>(this CombinedResult<InnerAlertSloRuleFactory, T1> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloAlertCondition> subFactoryAction = null) => new (combinedResult, combinedResult, WithCondition(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAlertSloRuleFactory, InnerAlertSloAlertConditionFactory> WithCondition<T1>(this CombinedResult<T1, InnerAlertSloRuleFactory> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloAlertCondition> subFactoryAction = null) => new (combinedResult, combinedResult, WithCondition(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerAlertSloRuleFactory, T1, T2, InnerAlertSloAlertConditionFactory> WithCondition<T1, T2>(this CombinedResult<InnerAlertSloRuleFactory, T1, T2> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloAlertCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCondition(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAlertSloRuleFactory, T2, InnerAlertSloAlertConditionFactory> WithCondition<T1, T2>(this CombinedResult<T1, InnerAlertSloRuleFactory, T2> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloAlertCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCondition(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAlertSloRuleFactory, InnerAlertSloAlertConditionFactory> WithCondition<T1, T2>(this CombinedResult<T1, T2, InnerAlertSloRuleFactory> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloAlertCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCondition(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerAlertSloRuleFactory, T1, T2, T3, InnerAlertSloAlertConditionFactory> WithCondition<T1, T2, T3>(this CombinedResult<InnerAlertSloRuleFactory, T1, T2, T3> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloAlertCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCondition(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAlertSloRuleFactory, T2, T3, InnerAlertSloAlertConditionFactory> WithCondition<T1, T2, T3>(this CombinedResult<T1, InnerAlertSloRuleFactory, T2, T3> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloAlertCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCondition(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAlertSloRuleFactory, T3, InnerAlertSloAlertConditionFactory> WithCondition<T1, T2, T3>(this CombinedResult<T1, T2, InnerAlertSloRuleFactory, T3> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloAlertCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCondition(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAlertSloRuleFactory, InnerAlertSloAlertConditionFactory> WithCondition<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerAlertSloRuleFactory> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloAlertCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCondition(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerAlertSloRuleFactory, T1, T2, T3, T4, InnerAlertSloAlertConditionFactory> WithCondition<T1, T2, T3, T4>(this CombinedResult<InnerAlertSloRuleFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloAlertCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCondition(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAlertSloRuleFactory, T2, T3, T4, InnerAlertSloAlertConditionFactory> WithCondition<T1, T2, T3, T4>(this CombinedResult<T1, InnerAlertSloRuleFactory, T2, T3, T4> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloAlertCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCondition(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAlertSloRuleFactory, T3, T4, InnerAlertSloAlertConditionFactory> WithCondition<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerAlertSloRuleFactory, T3, T4> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloAlertCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCondition(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAlertSloRuleFactory, T4, InnerAlertSloAlertConditionFactory> WithCondition<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerAlertSloRuleFactory, T4> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloAlertCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCondition(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerAlertSloRuleFactory, InnerAlertSloAlertConditionFactory> WithCondition<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerAlertSloRuleFactory> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloAlertCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCondition(combinedResult.T5, subFactoryAction).T2);
    public static CombinedResult<InnerAlertSloRuleFactory, T1, InnerAlertSloEvaluationFactory> WithEvaluation<T1>(this CombinedResult<InnerAlertSloRuleFactory, T1> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloEvaluation> subFactoryAction = null) => new (combinedResult, combinedResult, WithEvaluation(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAlertSloRuleFactory, InnerAlertSloEvaluationFactory> WithEvaluation<T1>(this CombinedResult<T1, InnerAlertSloRuleFactory> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloEvaluation> subFactoryAction = null) => new (combinedResult, combinedResult, WithEvaluation(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerAlertSloRuleFactory, T1, T2, InnerAlertSloEvaluationFactory> WithEvaluation<T1, T2>(this CombinedResult<InnerAlertSloRuleFactory, T1, T2> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloEvaluation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithEvaluation(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAlertSloRuleFactory, T2, InnerAlertSloEvaluationFactory> WithEvaluation<T1, T2>(this CombinedResult<T1, InnerAlertSloRuleFactory, T2> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloEvaluation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithEvaluation(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAlertSloRuleFactory, InnerAlertSloEvaluationFactory> WithEvaluation<T1, T2>(this CombinedResult<T1, T2, InnerAlertSloRuleFactory> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloEvaluation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithEvaluation(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerAlertSloRuleFactory, T1, T2, T3, InnerAlertSloEvaluationFactory> WithEvaluation<T1, T2, T3>(this CombinedResult<InnerAlertSloRuleFactory, T1, T2, T3> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloEvaluation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithEvaluation(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAlertSloRuleFactory, T2, T3, InnerAlertSloEvaluationFactory> WithEvaluation<T1, T2, T3>(this CombinedResult<T1, InnerAlertSloRuleFactory, T2, T3> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloEvaluation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithEvaluation(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAlertSloRuleFactory, T3, InnerAlertSloEvaluationFactory> WithEvaluation<T1, T2, T3>(this CombinedResult<T1, T2, InnerAlertSloRuleFactory, T3> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloEvaluation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithEvaluation(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAlertSloRuleFactory, InnerAlertSloEvaluationFactory> WithEvaluation<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerAlertSloRuleFactory> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloEvaluation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithEvaluation(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerAlertSloRuleFactory, T1, T2, T3, T4, InnerAlertSloEvaluationFactory> WithEvaluation<T1, T2, T3, T4>(this CombinedResult<InnerAlertSloRuleFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloEvaluation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithEvaluation(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAlertSloRuleFactory, T2, T3, T4, InnerAlertSloEvaluationFactory> WithEvaluation<T1, T2, T3, T4>(this CombinedResult<T1, InnerAlertSloRuleFactory, T2, T3, T4> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloEvaluation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithEvaluation(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAlertSloRuleFactory, T3, T4, InnerAlertSloEvaluationFactory> WithEvaluation<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerAlertSloRuleFactory, T3, T4> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloEvaluation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithEvaluation(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAlertSloRuleFactory, T4, InnerAlertSloEvaluationFactory> WithEvaluation<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerAlertSloRuleFactory, T4> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloEvaluation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithEvaluation(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerAlertSloRuleFactory, InnerAlertSloEvaluationFactory> WithEvaluation<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerAlertSloRuleFactory> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloEvaluation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithEvaluation(combinedResult.T5, subFactoryAction).T2);
    public static CombinedResult<InnerAlertSloRuleFactory, T1, InnerAlertNoDataFactory> WithNoData<T1>(this CombinedResult<InnerAlertSloRuleFactory, T1> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.NoData> subFactoryAction = null) => new (combinedResult, combinedResult, WithNoData(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAlertSloRuleFactory, InnerAlertNoDataFactory> WithNoData<T1>(this CombinedResult<T1, InnerAlertSloRuleFactory> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.NoData> subFactoryAction = null) => new (combinedResult, combinedResult, WithNoData(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerAlertSloRuleFactory, T1, T2, InnerAlertNoDataFactory> WithNoData<T1, T2>(this CombinedResult<InnerAlertSloRuleFactory, T1, T2> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.NoData> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithNoData(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAlertSloRuleFactory, T2, InnerAlertNoDataFactory> WithNoData<T1, T2>(this CombinedResult<T1, InnerAlertSloRuleFactory, T2> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.NoData> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithNoData(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAlertSloRuleFactory, InnerAlertNoDataFactory> WithNoData<T1, T2>(this CombinedResult<T1, T2, InnerAlertSloRuleFactory> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.NoData> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithNoData(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerAlertSloRuleFactory, T1, T2, T3, InnerAlertNoDataFactory> WithNoData<T1, T2, T3>(this CombinedResult<InnerAlertSloRuleFactory, T1, T2, T3> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.NoData> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithNoData(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAlertSloRuleFactory, T2, T3, InnerAlertNoDataFactory> WithNoData<T1, T2, T3>(this CombinedResult<T1, InnerAlertSloRuleFactory, T2, T3> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.NoData> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithNoData(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAlertSloRuleFactory, T3, InnerAlertNoDataFactory> WithNoData<T1, T2, T3>(this CombinedResult<T1, T2, InnerAlertSloRuleFactory, T3> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.NoData> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithNoData(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAlertSloRuleFactory, InnerAlertNoDataFactory> WithNoData<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerAlertSloRuleFactory> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.NoData> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithNoData(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerAlertSloRuleFactory, T1, T2, T3, T4, InnerAlertNoDataFactory> WithNoData<T1, T2, T3, T4>(this CombinedResult<InnerAlertSloRuleFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.NoData> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNoData(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAlertSloRuleFactory, T2, T3, T4, InnerAlertNoDataFactory> WithNoData<T1, T2, T3, T4>(this CombinedResult<T1, InnerAlertSloRuleFactory, T2, T3, T4> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.NoData> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNoData(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAlertSloRuleFactory, T3, T4, InnerAlertNoDataFactory> WithNoData<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerAlertSloRuleFactory, T3, T4> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.NoData> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNoData(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAlertSloRuleFactory, T4, InnerAlertNoDataFactory> WithNoData<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerAlertSloRuleFactory, T4> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.NoData> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNoData(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerAlertSloRuleFactory, InnerAlertNoDataFactory> WithNoData<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerAlertSloRuleFactory> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.NoData> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNoData(combinedResult.T5, subFactoryAction).T2);
}
