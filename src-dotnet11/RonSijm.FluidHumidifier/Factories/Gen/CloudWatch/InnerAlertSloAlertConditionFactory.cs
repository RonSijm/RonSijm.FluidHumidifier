// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CloudWatch;

public class InnerAlertSloAlertConditionFactory(Action<Humidifier.CloudWatch.AlertTypes.SloAlertCondition> factoryAction = null) : SubResourceFactory<Humidifier.CloudWatch.AlertTypes.SloAlertCondition>
{

    internal InnerAlertSloErrorBudgetConditionFactory ErrorBudgetFactory { get; set; }

    internal InnerAlertSloBurnRateConditionFactory BurnRateFactory { get; set; }

    protected override Humidifier.CloudWatch.AlertTypes.SloAlertCondition Create()
    {
        var sloAlertConditionResult = CreateSloAlertCondition();
        factoryAction?.Invoke(sloAlertConditionResult);

        return sloAlertConditionResult;
    }

    private Humidifier.CloudWatch.AlertTypes.SloAlertCondition CreateSloAlertCondition()
    {
        var sloAlertConditionResult = new Humidifier.CloudWatch.AlertTypes.SloAlertCondition();

        return sloAlertConditionResult;
    }
    public override void CreateChildren(Humidifier.CloudWatch.AlertTypes.SloAlertCondition result)
    {
        base.CreateChildren(result);

        result.ErrorBudget ??= ErrorBudgetFactory?.Build();
        result.BurnRate ??= BurnRateFactory?.Build();
    }

} // End Of Class

public static class InnerAlertSloAlertConditionFactoryExtensions
{
    public static CombinedResult<InnerAlertSloAlertConditionFactory, InnerAlertSloErrorBudgetConditionFactory> WithErrorBudget(this InnerAlertSloAlertConditionFactory parentFactory, Action<Humidifier.CloudWatch.AlertTypes.SloErrorBudgetCondition> subFactoryAction = null)
    {
        parentFactory.ErrorBudgetFactory = new InnerAlertSloErrorBudgetConditionFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.ErrorBudgetFactory);
    }

    public static CombinedResult<InnerAlertSloAlertConditionFactory, InnerAlertSloBurnRateConditionFactory> WithBurnRate(this InnerAlertSloAlertConditionFactory parentFactory, Action<Humidifier.CloudWatch.AlertTypes.SloBurnRateCondition> subFactoryAction = null)
    {
        parentFactory.BurnRateFactory = new InnerAlertSloBurnRateConditionFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.BurnRateFactory);
    }

    public static CombinedResult<InnerAlertSloAlertConditionFactory, T1, InnerAlertSloErrorBudgetConditionFactory> WithErrorBudget<T1>(this CombinedResult<InnerAlertSloAlertConditionFactory, T1> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloErrorBudgetCondition> subFactoryAction = null) => new (combinedResult, combinedResult, WithErrorBudget(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAlertSloAlertConditionFactory, InnerAlertSloErrorBudgetConditionFactory> WithErrorBudget<T1>(this CombinedResult<T1, InnerAlertSloAlertConditionFactory> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloErrorBudgetCondition> subFactoryAction = null) => new (combinedResult, combinedResult, WithErrorBudget(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerAlertSloAlertConditionFactory, T1, T2, InnerAlertSloErrorBudgetConditionFactory> WithErrorBudget<T1, T2>(this CombinedResult<InnerAlertSloAlertConditionFactory, T1, T2> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloErrorBudgetCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithErrorBudget(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAlertSloAlertConditionFactory, T2, InnerAlertSloErrorBudgetConditionFactory> WithErrorBudget<T1, T2>(this CombinedResult<T1, InnerAlertSloAlertConditionFactory, T2> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloErrorBudgetCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithErrorBudget(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAlertSloAlertConditionFactory, InnerAlertSloErrorBudgetConditionFactory> WithErrorBudget<T1, T2>(this CombinedResult<T1, T2, InnerAlertSloAlertConditionFactory> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloErrorBudgetCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithErrorBudget(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerAlertSloAlertConditionFactory, T1, T2, T3, InnerAlertSloErrorBudgetConditionFactory> WithErrorBudget<T1, T2, T3>(this CombinedResult<InnerAlertSloAlertConditionFactory, T1, T2, T3> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloErrorBudgetCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithErrorBudget(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAlertSloAlertConditionFactory, T2, T3, InnerAlertSloErrorBudgetConditionFactory> WithErrorBudget<T1, T2, T3>(this CombinedResult<T1, InnerAlertSloAlertConditionFactory, T2, T3> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloErrorBudgetCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithErrorBudget(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAlertSloAlertConditionFactory, T3, InnerAlertSloErrorBudgetConditionFactory> WithErrorBudget<T1, T2, T3>(this CombinedResult<T1, T2, InnerAlertSloAlertConditionFactory, T3> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloErrorBudgetCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithErrorBudget(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAlertSloAlertConditionFactory, InnerAlertSloErrorBudgetConditionFactory> WithErrorBudget<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerAlertSloAlertConditionFactory> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloErrorBudgetCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithErrorBudget(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerAlertSloAlertConditionFactory, T1, T2, T3, T4, InnerAlertSloErrorBudgetConditionFactory> WithErrorBudget<T1, T2, T3, T4>(this CombinedResult<InnerAlertSloAlertConditionFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloErrorBudgetCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithErrorBudget(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAlertSloAlertConditionFactory, T2, T3, T4, InnerAlertSloErrorBudgetConditionFactory> WithErrorBudget<T1, T2, T3, T4>(this CombinedResult<T1, InnerAlertSloAlertConditionFactory, T2, T3, T4> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloErrorBudgetCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithErrorBudget(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAlertSloAlertConditionFactory, T3, T4, InnerAlertSloErrorBudgetConditionFactory> WithErrorBudget<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerAlertSloAlertConditionFactory, T3, T4> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloErrorBudgetCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithErrorBudget(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAlertSloAlertConditionFactory, T4, InnerAlertSloErrorBudgetConditionFactory> WithErrorBudget<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerAlertSloAlertConditionFactory, T4> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloErrorBudgetCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithErrorBudget(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerAlertSloAlertConditionFactory, InnerAlertSloErrorBudgetConditionFactory> WithErrorBudget<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerAlertSloAlertConditionFactory> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloErrorBudgetCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithErrorBudget(combinedResult.T5, subFactoryAction).T2);
    public static CombinedResult<InnerAlertSloAlertConditionFactory, T1, InnerAlertSloBurnRateConditionFactory> WithBurnRate<T1>(this CombinedResult<InnerAlertSloAlertConditionFactory, T1> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloBurnRateCondition> subFactoryAction = null) => new (combinedResult, combinedResult, WithBurnRate(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAlertSloAlertConditionFactory, InnerAlertSloBurnRateConditionFactory> WithBurnRate<T1>(this CombinedResult<T1, InnerAlertSloAlertConditionFactory> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloBurnRateCondition> subFactoryAction = null) => new (combinedResult, combinedResult, WithBurnRate(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerAlertSloAlertConditionFactory, T1, T2, InnerAlertSloBurnRateConditionFactory> WithBurnRate<T1, T2>(this CombinedResult<InnerAlertSloAlertConditionFactory, T1, T2> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloBurnRateCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithBurnRate(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAlertSloAlertConditionFactory, T2, InnerAlertSloBurnRateConditionFactory> WithBurnRate<T1, T2>(this CombinedResult<T1, InnerAlertSloAlertConditionFactory, T2> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloBurnRateCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithBurnRate(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAlertSloAlertConditionFactory, InnerAlertSloBurnRateConditionFactory> WithBurnRate<T1, T2>(this CombinedResult<T1, T2, InnerAlertSloAlertConditionFactory> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloBurnRateCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithBurnRate(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerAlertSloAlertConditionFactory, T1, T2, T3, InnerAlertSloBurnRateConditionFactory> WithBurnRate<T1, T2, T3>(this CombinedResult<InnerAlertSloAlertConditionFactory, T1, T2, T3> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloBurnRateCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithBurnRate(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAlertSloAlertConditionFactory, T2, T3, InnerAlertSloBurnRateConditionFactory> WithBurnRate<T1, T2, T3>(this CombinedResult<T1, InnerAlertSloAlertConditionFactory, T2, T3> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloBurnRateCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithBurnRate(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAlertSloAlertConditionFactory, T3, InnerAlertSloBurnRateConditionFactory> WithBurnRate<T1, T2, T3>(this CombinedResult<T1, T2, InnerAlertSloAlertConditionFactory, T3> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloBurnRateCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithBurnRate(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAlertSloAlertConditionFactory, InnerAlertSloBurnRateConditionFactory> WithBurnRate<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerAlertSloAlertConditionFactory> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloBurnRateCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithBurnRate(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerAlertSloAlertConditionFactory, T1, T2, T3, T4, InnerAlertSloBurnRateConditionFactory> WithBurnRate<T1, T2, T3, T4>(this CombinedResult<InnerAlertSloAlertConditionFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloBurnRateCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithBurnRate(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAlertSloAlertConditionFactory, T2, T3, T4, InnerAlertSloBurnRateConditionFactory> WithBurnRate<T1, T2, T3, T4>(this CombinedResult<T1, InnerAlertSloAlertConditionFactory, T2, T3, T4> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloBurnRateCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithBurnRate(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAlertSloAlertConditionFactory, T3, T4, InnerAlertSloBurnRateConditionFactory> WithBurnRate<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerAlertSloAlertConditionFactory, T3, T4> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloBurnRateCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithBurnRate(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAlertSloAlertConditionFactory, T4, InnerAlertSloBurnRateConditionFactory> WithBurnRate<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerAlertSloAlertConditionFactory, T4> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloBurnRateCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithBurnRate(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerAlertSloAlertConditionFactory, InnerAlertSloBurnRateConditionFactory> WithBurnRate<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerAlertSloAlertConditionFactory> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloBurnRateCondition> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithBurnRate(combinedResult.T5, subFactoryAction).T2);
}
