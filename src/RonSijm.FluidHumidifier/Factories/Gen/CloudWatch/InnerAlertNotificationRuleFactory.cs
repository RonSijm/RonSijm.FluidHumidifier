// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CloudWatch;

public class InnerAlertNotificationRuleFactory(Action<Humidifier.CloudWatch.AlertTypes.NotificationRule> factoryAction = null) : SubResourceFactory<Humidifier.CloudWatch.AlertTypes.NotificationRule>
{

    internal InnerAlertTargetFactory TargetFactory { get; set; }

    internal InnerAlertTriggerFactory TriggerFactory { get; set; }

    protected override Humidifier.CloudWatch.AlertTypes.NotificationRule Create()
    {
        var notificationRuleResult = CreateNotificationRule();
        factoryAction?.Invoke(notificationRuleResult);

        return notificationRuleResult;
    }

    private Humidifier.CloudWatch.AlertTypes.NotificationRule CreateNotificationRule()
    {
        var notificationRuleResult = new Humidifier.CloudWatch.AlertTypes.NotificationRule();

        return notificationRuleResult;
    }
    public override void CreateChildren(Humidifier.CloudWatch.AlertTypes.NotificationRule result)
    {
        base.CreateChildren(result);

        result.Target ??= TargetFactory?.Build();
        result.Trigger ??= TriggerFactory?.Build();
    }

} // End Of Class

public static class InnerAlertNotificationRuleFactoryExtensions
{
    public static CombinedResult<InnerAlertNotificationRuleFactory, InnerAlertTargetFactory> WithTarget(this InnerAlertNotificationRuleFactory parentFactory, Action<Humidifier.CloudWatch.AlertTypes.Target> subFactoryAction = null)
    {
        parentFactory.TargetFactory = new InnerAlertTargetFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.TargetFactory);
    }

    public static CombinedResult<InnerAlertNotificationRuleFactory, InnerAlertTriggerFactory> WithTrigger(this InnerAlertNotificationRuleFactory parentFactory, Action<Humidifier.CloudWatch.AlertTypes.Trigger> subFactoryAction = null)
    {
        parentFactory.TriggerFactory = new InnerAlertTriggerFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.TriggerFactory);
    }

    public static CombinedResult<InnerAlertNotificationRuleFactory, T1, InnerAlertTargetFactory> WithTarget<T1>(this CombinedResult<InnerAlertNotificationRuleFactory, T1> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.Target> subFactoryAction = null) => new (combinedResult, combinedResult, WithTarget(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAlertNotificationRuleFactory, InnerAlertTargetFactory> WithTarget<T1>(this CombinedResult<T1, InnerAlertNotificationRuleFactory> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.Target> subFactoryAction = null) => new (combinedResult, combinedResult, WithTarget(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerAlertNotificationRuleFactory, T1, T2, InnerAlertTargetFactory> WithTarget<T1, T2>(this CombinedResult<InnerAlertNotificationRuleFactory, T1, T2> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.Target> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTarget(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAlertNotificationRuleFactory, T2, InnerAlertTargetFactory> WithTarget<T1, T2>(this CombinedResult<T1, InnerAlertNotificationRuleFactory, T2> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.Target> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTarget(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAlertNotificationRuleFactory, InnerAlertTargetFactory> WithTarget<T1, T2>(this CombinedResult<T1, T2, InnerAlertNotificationRuleFactory> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.Target> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTarget(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerAlertNotificationRuleFactory, T1, T2, T3, InnerAlertTargetFactory> WithTarget<T1, T2, T3>(this CombinedResult<InnerAlertNotificationRuleFactory, T1, T2, T3> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.Target> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTarget(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAlertNotificationRuleFactory, T2, T3, InnerAlertTargetFactory> WithTarget<T1, T2, T3>(this CombinedResult<T1, InnerAlertNotificationRuleFactory, T2, T3> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.Target> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTarget(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAlertNotificationRuleFactory, T3, InnerAlertTargetFactory> WithTarget<T1, T2, T3>(this CombinedResult<T1, T2, InnerAlertNotificationRuleFactory, T3> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.Target> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTarget(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAlertNotificationRuleFactory, InnerAlertTargetFactory> WithTarget<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerAlertNotificationRuleFactory> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.Target> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTarget(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerAlertNotificationRuleFactory, T1, T2, T3, T4, InnerAlertTargetFactory> WithTarget<T1, T2, T3, T4>(this CombinedResult<InnerAlertNotificationRuleFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.Target> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTarget(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAlertNotificationRuleFactory, T2, T3, T4, InnerAlertTargetFactory> WithTarget<T1, T2, T3, T4>(this CombinedResult<T1, InnerAlertNotificationRuleFactory, T2, T3, T4> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.Target> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTarget(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAlertNotificationRuleFactory, T3, T4, InnerAlertTargetFactory> WithTarget<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerAlertNotificationRuleFactory, T3, T4> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.Target> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTarget(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAlertNotificationRuleFactory, T4, InnerAlertTargetFactory> WithTarget<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerAlertNotificationRuleFactory, T4> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.Target> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTarget(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerAlertNotificationRuleFactory, InnerAlertTargetFactory> WithTarget<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerAlertNotificationRuleFactory> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.Target> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTarget(combinedResult.T5, subFactoryAction).T2);
    public static CombinedResult<InnerAlertNotificationRuleFactory, T1, InnerAlertTriggerFactory> WithTrigger<T1>(this CombinedResult<InnerAlertNotificationRuleFactory, T1> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.Trigger> subFactoryAction = null) => new (combinedResult, combinedResult, WithTrigger(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAlertNotificationRuleFactory, InnerAlertTriggerFactory> WithTrigger<T1>(this CombinedResult<T1, InnerAlertNotificationRuleFactory> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.Trigger> subFactoryAction = null) => new (combinedResult, combinedResult, WithTrigger(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerAlertNotificationRuleFactory, T1, T2, InnerAlertTriggerFactory> WithTrigger<T1, T2>(this CombinedResult<InnerAlertNotificationRuleFactory, T1, T2> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.Trigger> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTrigger(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAlertNotificationRuleFactory, T2, InnerAlertTriggerFactory> WithTrigger<T1, T2>(this CombinedResult<T1, InnerAlertNotificationRuleFactory, T2> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.Trigger> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTrigger(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAlertNotificationRuleFactory, InnerAlertTriggerFactory> WithTrigger<T1, T2>(this CombinedResult<T1, T2, InnerAlertNotificationRuleFactory> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.Trigger> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTrigger(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerAlertNotificationRuleFactory, T1, T2, T3, InnerAlertTriggerFactory> WithTrigger<T1, T2, T3>(this CombinedResult<InnerAlertNotificationRuleFactory, T1, T2, T3> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.Trigger> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTrigger(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAlertNotificationRuleFactory, T2, T3, InnerAlertTriggerFactory> WithTrigger<T1, T2, T3>(this CombinedResult<T1, InnerAlertNotificationRuleFactory, T2, T3> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.Trigger> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTrigger(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAlertNotificationRuleFactory, T3, InnerAlertTriggerFactory> WithTrigger<T1, T2, T3>(this CombinedResult<T1, T2, InnerAlertNotificationRuleFactory, T3> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.Trigger> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTrigger(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAlertNotificationRuleFactory, InnerAlertTriggerFactory> WithTrigger<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerAlertNotificationRuleFactory> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.Trigger> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTrigger(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerAlertNotificationRuleFactory, T1, T2, T3, T4, InnerAlertTriggerFactory> WithTrigger<T1, T2, T3, T4>(this CombinedResult<InnerAlertNotificationRuleFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.Trigger> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTrigger(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAlertNotificationRuleFactory, T2, T3, T4, InnerAlertTriggerFactory> WithTrigger<T1, T2, T3, T4>(this CombinedResult<T1, InnerAlertNotificationRuleFactory, T2, T3, T4> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.Trigger> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTrigger(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAlertNotificationRuleFactory, T3, T4, InnerAlertTriggerFactory> WithTrigger<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerAlertNotificationRuleFactory, T3, T4> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.Trigger> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTrigger(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAlertNotificationRuleFactory, T4, InnerAlertTriggerFactory> WithTrigger<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerAlertNotificationRuleFactory, T4> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.Trigger> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTrigger(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerAlertNotificationRuleFactory, InnerAlertTriggerFactory> WithTrigger<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerAlertNotificationRuleFactory> combinedResult, Action<Humidifier.CloudWatch.AlertTypes.Trigger> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTrigger(combinedResult.T5, subFactoryAction).T2);
}
