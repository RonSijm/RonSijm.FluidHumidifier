// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CloudWatch;

public class InnerAlertRuleFactory(Action<Humidifier.CloudWatch.AlertTypes.Rule> factoryAction = null) : SubResourceFactory<Humidifier.CloudWatch.AlertTypes.Rule>
{

    internal InnerAlertSloRuleFactory SloRuleFactory { get; set; }

    internal InnerAlertTelemetryRuleFactory TelemetryRuleFactory { get; set; }

    protected override Humidifier.CloudWatch.AlertTypes.Rule Create()
    {
        var ruleResult = CreateRule();
        factoryAction?.Invoke(ruleResult);

        return ruleResult;
    }

    private Humidifier.CloudWatch.AlertTypes.Rule CreateRule()
    {
        var ruleResult = new Humidifier.CloudWatch.AlertTypes.Rule();

        return ruleResult;
    }
    public override void CreateChildren(Humidifier.CloudWatch.AlertTypes.Rule result)
    {
        base.CreateChildren(result);

        result.SloRule ??= SloRuleFactory?.Build();
        result.TelemetryRule ??= TelemetryRuleFactory?.Build();
    }

} // End Of Class

public static class InnerAlertRuleFactoryExtensions
{
    public static CombinedResult<InnerAlertRuleFactory, InnerAlertSloRuleFactory> WithSloRule(this InnerAlertRuleFactory parentFactory, Action<Humidifier.CloudWatch.AlertTypes.SloRule> subFactoryAction = null)
    {
        parentFactory.SloRuleFactory = new InnerAlertSloRuleFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.SloRuleFactory);
    }

    public static CombinedResult<InnerAlertRuleFactory, InnerAlertTelemetryRuleFactory> WithTelemetryRule(this InnerAlertRuleFactory parentFactory, Action<Humidifier.CloudWatch.AlertTypes.TelemetryRule> subFactoryAction = null)
    {
        parentFactory.TelemetryRuleFactory = new InnerAlertTelemetryRuleFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.TelemetryRuleFactory);
    }

    public static CombinedResult<InnerAlertRuleFactory, T1, InnerAlertSloRuleFactory> WithSloRule<T1>(this CombinedResult<InnerAlertRuleFactory, T1> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloRule> subFactoryAction = null) => new (combinedResult, combinedResult, WithSloRule(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAlertRuleFactory, InnerAlertSloRuleFactory> WithSloRule<T1>(this CombinedResult<T1, InnerAlertRuleFactory> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloRule> subFactoryAction = null) => new (combinedResult, combinedResult, WithSloRule(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerAlertRuleFactory, T1, T2, InnerAlertSloRuleFactory> WithSloRule<T1, T2>(this CombinedResult<InnerAlertRuleFactory, T1, T2> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithSloRule(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAlertRuleFactory, T2, InnerAlertSloRuleFactory> WithSloRule<T1, T2>(this CombinedResult<T1, InnerAlertRuleFactory, T2> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithSloRule(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAlertRuleFactory, InnerAlertSloRuleFactory> WithSloRule<T1, T2>(this CombinedResult<T1, T2, InnerAlertRuleFactory> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithSloRule(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerAlertRuleFactory, T1, T2, T3, InnerAlertSloRuleFactory> WithSloRule<T1, T2, T3>(this CombinedResult<InnerAlertRuleFactory, T1, T2, T3> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSloRule(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAlertRuleFactory, T2, T3, InnerAlertSloRuleFactory> WithSloRule<T1, T2, T3>(this CombinedResult<T1, InnerAlertRuleFactory, T2, T3> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSloRule(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAlertRuleFactory, T3, InnerAlertSloRuleFactory> WithSloRule<T1, T2, T3>(this CombinedResult<T1, T2, InnerAlertRuleFactory, T3> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSloRule(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAlertRuleFactory, InnerAlertSloRuleFactory> WithSloRule<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerAlertRuleFactory> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSloRule(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerAlertRuleFactory, T1, T2, T3, T4, InnerAlertSloRuleFactory> WithSloRule<T1, T2, T3, T4>(this CombinedResult<InnerAlertRuleFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSloRule(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAlertRuleFactory, T2, T3, T4, InnerAlertSloRuleFactory> WithSloRule<T1, T2, T3, T4>(this CombinedResult<T1, InnerAlertRuleFactory, T2, T3, T4> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSloRule(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAlertRuleFactory, T3, T4, InnerAlertSloRuleFactory> WithSloRule<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerAlertRuleFactory, T3, T4> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSloRule(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAlertRuleFactory, T4, InnerAlertSloRuleFactory> WithSloRule<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerAlertRuleFactory, T4> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSloRule(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerAlertRuleFactory, InnerAlertSloRuleFactory> WithSloRule<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerAlertRuleFactory> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.SloRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSloRule(combinedResult.T5, subFactoryAction).T2);
    public static CombinedResult<InnerAlertRuleFactory, T1, InnerAlertTelemetryRuleFactory> WithTelemetryRule<T1>(this CombinedResult<InnerAlertRuleFactory, T1> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.TelemetryRule> subFactoryAction = null) => new (combinedResult, combinedResult, WithTelemetryRule(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAlertRuleFactory, InnerAlertTelemetryRuleFactory> WithTelemetryRule<T1>(this CombinedResult<T1, InnerAlertRuleFactory> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.TelemetryRule> subFactoryAction = null) => new (combinedResult, combinedResult, WithTelemetryRule(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerAlertRuleFactory, T1, T2, InnerAlertTelemetryRuleFactory> WithTelemetryRule<T1, T2>(this CombinedResult<InnerAlertRuleFactory, T1, T2> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.TelemetryRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTelemetryRule(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAlertRuleFactory, T2, InnerAlertTelemetryRuleFactory> WithTelemetryRule<T1, T2>(this CombinedResult<T1, InnerAlertRuleFactory, T2> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.TelemetryRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTelemetryRule(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAlertRuleFactory, InnerAlertTelemetryRuleFactory> WithTelemetryRule<T1, T2>(this CombinedResult<T1, T2, InnerAlertRuleFactory> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.TelemetryRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTelemetryRule(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerAlertRuleFactory, T1, T2, T3, InnerAlertTelemetryRuleFactory> WithTelemetryRule<T1, T2, T3>(this CombinedResult<InnerAlertRuleFactory, T1, T2, T3> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.TelemetryRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTelemetryRule(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAlertRuleFactory, T2, T3, InnerAlertTelemetryRuleFactory> WithTelemetryRule<T1, T2, T3>(this CombinedResult<T1, InnerAlertRuleFactory, T2, T3> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.TelemetryRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTelemetryRule(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAlertRuleFactory, T3, InnerAlertTelemetryRuleFactory> WithTelemetryRule<T1, T2, T3>(this CombinedResult<T1, T2, InnerAlertRuleFactory, T3> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.TelemetryRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTelemetryRule(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAlertRuleFactory, InnerAlertTelemetryRuleFactory> WithTelemetryRule<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerAlertRuleFactory> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.TelemetryRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTelemetryRule(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerAlertRuleFactory, T1, T2, T3, T4, InnerAlertTelemetryRuleFactory> WithTelemetryRule<T1, T2, T3, T4>(this CombinedResult<InnerAlertRuleFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.TelemetryRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTelemetryRule(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAlertRuleFactory, T2, T3, T4, InnerAlertTelemetryRuleFactory> WithTelemetryRule<T1, T2, T3, T4>(this CombinedResult<T1, InnerAlertRuleFactory, T2, T3, T4> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.TelemetryRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTelemetryRule(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAlertRuleFactory, T3, T4, InnerAlertTelemetryRuleFactory> WithTelemetryRule<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerAlertRuleFactory, T3, T4> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.TelemetryRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTelemetryRule(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAlertRuleFactory, T4, InnerAlertTelemetryRuleFactory> WithTelemetryRule<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerAlertRuleFactory, T4> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.TelemetryRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTelemetryRule(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerAlertRuleFactory, InnerAlertTelemetryRuleFactory> WithTelemetryRule<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerAlertRuleFactory> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.TelemetryRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTelemetryRule(combinedResult.T5, subFactoryAction).T2);
}
