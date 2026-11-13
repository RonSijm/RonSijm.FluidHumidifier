// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CloudWatch;

public class AlertFactory(string resourceName = null, Action<Humidifier.CloudWatch.Alert> factoryAction = null) : ResourceFactory<Humidifier.CloudWatch.Alert>(resourceName)
{

    internal List<InnerAlertNotificationRuleFactory> NotificationRulesFactories { get; set; } = [];

    internal InnerAlertRuleFactory RuleFactory { get; set; }

    protected override Humidifier.CloudWatch.Alert Create()
    {
        var alertResult = CreateAlert();
        factoryAction?.Invoke(alertResult);

        return alertResult;
    }

    private Humidifier.CloudWatch.Alert CreateAlert()
    {
        var alertResult = new Humidifier.CloudWatch.Alert
        {
            GivenName = InputResourceName,
        };

        return alertResult;
    }
    public override void CreateChildren(Humidifier.CloudWatch.Alert result)
    {
        base.CreateChildren(result);

        result.NotificationRules = NotificationRulesFactories.Any() ? NotificationRulesFactories.Select(x => x.Build()).ToList() : null;
        result.Rule ??= RuleFactory?.Build();
    }

} // End Of Class

public static class AlertFactoryExtensions
{
    public static CombinedResult<AlertFactory, InnerAlertNotificationRuleFactory> WithNotificationRules(this AlertFactory parentFactory, Action<Humidifier.CloudWatch.AlertTypes.NotificationRule> subFactoryAction = null)
    {
        var factory = new InnerAlertNotificationRuleFactory(subFactoryAction);
        parentFactory.NotificationRulesFactories.Add(factory);
        return CombinedResultFactory.Create(parentFactory, factory);
    }
    public static CombinedResult<AlertFactory, InnerAlertRuleFactory> WithRule(this AlertFactory parentFactory, Action<Humidifier.CloudWatch.AlertTypes.Rule> subFactoryAction = null)
    {
        parentFactory.RuleFactory = new InnerAlertRuleFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.RuleFactory);
    }

    public static CombinedResult<AlertFactory, T1, InnerAlertNotificationRuleFactory> WithNotificationRules<T1>(this CombinedResult<AlertFactory, T1> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.NotificationRule> subFactoryAction = null) => new (combinedResult, combinedResult, WithNotificationRules(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, AlertFactory, InnerAlertNotificationRuleFactory> WithNotificationRules<T1>(this CombinedResult<T1, AlertFactory> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.NotificationRule> subFactoryAction = null) => new (combinedResult, combinedResult, WithNotificationRules(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<AlertFactory, T1, T2, InnerAlertNotificationRuleFactory> WithNotificationRules<T1, T2>(this CombinedResult<AlertFactory, T1, T2> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.NotificationRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithNotificationRules(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, AlertFactory, T2, InnerAlertNotificationRuleFactory> WithNotificationRules<T1, T2>(this CombinedResult<T1, AlertFactory, T2> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.NotificationRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithNotificationRules(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, AlertFactory, InnerAlertNotificationRuleFactory> WithNotificationRules<T1, T2>(this CombinedResult<T1, T2, AlertFactory> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.NotificationRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithNotificationRules(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<AlertFactory, T1, T2, T3, InnerAlertNotificationRuleFactory> WithNotificationRules<T1, T2, T3>(this CombinedResult<AlertFactory, T1, T2, T3> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.NotificationRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithNotificationRules(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, AlertFactory, T2, T3, InnerAlertNotificationRuleFactory> WithNotificationRules<T1, T2, T3>(this CombinedResult<T1, AlertFactory, T2, T3> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.NotificationRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithNotificationRules(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, AlertFactory, T3, InnerAlertNotificationRuleFactory> WithNotificationRules<T1, T2, T3>(this CombinedResult<T1, T2, AlertFactory, T3> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.NotificationRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithNotificationRules(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, AlertFactory, InnerAlertNotificationRuleFactory> WithNotificationRules<T1, T2, T3>(this CombinedResult<T1, T2, T3, AlertFactory> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.NotificationRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithNotificationRules(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<AlertFactory, T1, T2, T3, T4, InnerAlertNotificationRuleFactory> WithNotificationRules<T1, T2, T3, T4>(this CombinedResult<AlertFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.NotificationRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNotificationRules(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, AlertFactory, T2, T3, T4, InnerAlertNotificationRuleFactory> WithNotificationRules<T1, T2, T3, T4>(this CombinedResult<T1, AlertFactory, T2, T3, T4> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.NotificationRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNotificationRules(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, AlertFactory, T3, T4, InnerAlertNotificationRuleFactory> WithNotificationRules<T1, T2, T3, T4>(this CombinedResult<T1, T2, AlertFactory, T3, T4> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.NotificationRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNotificationRules(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, AlertFactory, T4, InnerAlertNotificationRuleFactory> WithNotificationRules<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, AlertFactory, T4> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.NotificationRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNotificationRules(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, AlertFactory, InnerAlertNotificationRuleFactory> WithNotificationRules<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, AlertFactory> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.NotificationRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNotificationRules(combinedResult.T5, subFactoryAction).T2);
    public static CombinedResult<AlertFactory, T1, InnerAlertRuleFactory> WithRule<T1>(this CombinedResult<AlertFactory, T1> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.Rule> subFactoryAction = null) => new (combinedResult, combinedResult, WithRule(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, AlertFactory, InnerAlertRuleFactory> WithRule<T1>(this CombinedResult<T1, AlertFactory> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.Rule> subFactoryAction = null) => new (combinedResult, combinedResult, WithRule(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<AlertFactory, T1, T2, InnerAlertRuleFactory> WithRule<T1, T2>(this CombinedResult<AlertFactory, T1, T2> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.Rule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithRule(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, AlertFactory, T2, InnerAlertRuleFactory> WithRule<T1, T2>(this CombinedResult<T1, AlertFactory, T2> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.Rule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithRule(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, AlertFactory, InnerAlertRuleFactory> WithRule<T1, T2>(this CombinedResult<T1, T2, AlertFactory> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.Rule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithRule(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<AlertFactory, T1, T2, T3, InnerAlertRuleFactory> WithRule<T1, T2, T3>(this CombinedResult<AlertFactory, T1, T2, T3> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.Rule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithRule(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, AlertFactory, T2, T3, InnerAlertRuleFactory> WithRule<T1, T2, T3>(this CombinedResult<T1, AlertFactory, T2, T3> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.Rule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithRule(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, AlertFactory, T3, InnerAlertRuleFactory> WithRule<T1, T2, T3>(this CombinedResult<T1, T2, AlertFactory, T3> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.Rule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithRule(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, AlertFactory, InnerAlertRuleFactory> WithRule<T1, T2, T3>(this CombinedResult<T1, T2, T3, AlertFactory> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.Rule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithRule(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<AlertFactory, T1, T2, T3, T4, InnerAlertRuleFactory> WithRule<T1, T2, T3, T4>(this CombinedResult<AlertFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.Rule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithRule(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, AlertFactory, T2, T3, T4, InnerAlertRuleFactory> WithRule<T1, T2, T3, T4>(this CombinedResult<T1, AlertFactory, T2, T3, T4> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.Rule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithRule(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, AlertFactory, T3, T4, InnerAlertRuleFactory> WithRule<T1, T2, T3, T4>(this CombinedResult<T1, T2, AlertFactory, T3, T4> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.Rule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithRule(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, AlertFactory, T4, InnerAlertRuleFactory> WithRule<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, AlertFactory, T4> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.Rule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithRule(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, AlertFactory, InnerAlertRuleFactory> WithRule<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, AlertFactory> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.Rule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithRule(combinedResult.T5, subFactoryAction).T2);
}
