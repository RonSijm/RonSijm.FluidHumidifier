// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.FSx;

public class SnapmirrorPolicyFactory(string resourceName = null, Action<Humidifier.FSx.SnapmirrorPolicy> factoryAction = null) : ResourceFactory<Humidifier.FSx.SnapmirrorPolicy>(resourceName)
{

    internal List<InnerSnapmirrorPolicyRetentionRuleFactory> RetentionRulesFactories { get; set; } = [];

    protected override Humidifier.FSx.SnapmirrorPolicy Create()
    {
        var snapmirrorPolicyResult = CreateSnapmirrorPolicy();
        factoryAction?.Invoke(snapmirrorPolicyResult);

        return snapmirrorPolicyResult;
    }

    private Humidifier.FSx.SnapmirrorPolicy CreateSnapmirrorPolicy()
    {
        var snapmirrorPolicyResult = new Humidifier.FSx.SnapmirrorPolicy
        {
            GivenName = InputResourceName,
        };

        return snapmirrorPolicyResult;
    }
    public override void CreateChildren(Humidifier.FSx.SnapmirrorPolicy result)
    {
        base.CreateChildren(result);

        result.RetentionRules = RetentionRulesFactories.Any() ? RetentionRulesFactories.Select(x => x.Build()).ToList() : null;
    }

} // End Of Class

public static class SnapmirrorPolicyFactoryExtensions
{
    public static CombinedResult<SnapmirrorPolicyFactory, InnerSnapmirrorPolicyRetentionRuleFactory> WithRetentionRules(this SnapmirrorPolicyFactory parentFactory, Action<Humidifier.FSx.SnapmirrorPolicyTypes.RetentionRule> subFactoryAction = null)
    {
        var factory = new InnerSnapmirrorPolicyRetentionRuleFactory(subFactoryAction);
        parentFactory.RetentionRulesFactories.Add(factory);
        return CombinedResultFactory.Create(parentFactory, factory);
    }
    public static CombinedResult<SnapmirrorPolicyFactory, T1, InnerSnapmirrorPolicyRetentionRuleFactory> WithRetentionRules<T1>(this CombinedResult<SnapmirrorPolicyFactory, T1> combinedResult, Action<Humidifier.FSx.SnapmirrorPolicyTypes.RetentionRule> subFactoryAction = null) => new (combinedResult, combinedResult, WithRetentionRules(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, SnapmirrorPolicyFactory, InnerSnapmirrorPolicyRetentionRuleFactory> WithRetentionRules<T1>(this CombinedResult<T1, SnapmirrorPolicyFactory> combinedResult, Action<Humidifier.FSx.SnapmirrorPolicyTypes.RetentionRule> subFactoryAction = null) => new (combinedResult, combinedResult, WithRetentionRules(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<SnapmirrorPolicyFactory, T1, T2, InnerSnapmirrorPolicyRetentionRuleFactory> WithRetentionRules<T1, T2>(this CombinedResult<SnapmirrorPolicyFactory, T1, T2> combinedResult, Action<Humidifier.FSx.SnapmirrorPolicyTypes.RetentionRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithRetentionRules(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, SnapmirrorPolicyFactory, T2, InnerSnapmirrorPolicyRetentionRuleFactory> WithRetentionRules<T1, T2>(this CombinedResult<T1, SnapmirrorPolicyFactory, T2> combinedResult, Action<Humidifier.FSx.SnapmirrorPolicyTypes.RetentionRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithRetentionRules(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, SnapmirrorPolicyFactory, InnerSnapmirrorPolicyRetentionRuleFactory> WithRetentionRules<T1, T2>(this CombinedResult<T1, T2, SnapmirrorPolicyFactory> combinedResult, Action<Humidifier.FSx.SnapmirrorPolicyTypes.RetentionRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithRetentionRules(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<SnapmirrorPolicyFactory, T1, T2, T3, InnerSnapmirrorPolicyRetentionRuleFactory> WithRetentionRules<T1, T2, T3>(this CombinedResult<SnapmirrorPolicyFactory, T1, T2, T3> combinedResult, Action<Humidifier.FSx.SnapmirrorPolicyTypes.RetentionRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithRetentionRules(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, SnapmirrorPolicyFactory, T2, T3, InnerSnapmirrorPolicyRetentionRuleFactory> WithRetentionRules<T1, T2, T3>(this CombinedResult<T1, SnapmirrorPolicyFactory, T2, T3> combinedResult, Action<Humidifier.FSx.SnapmirrorPolicyTypes.RetentionRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithRetentionRules(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, SnapmirrorPolicyFactory, T3, InnerSnapmirrorPolicyRetentionRuleFactory> WithRetentionRules<T1, T2, T3>(this CombinedResult<T1, T2, SnapmirrorPolicyFactory, T3> combinedResult, Action<Humidifier.FSx.SnapmirrorPolicyTypes.RetentionRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithRetentionRules(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, SnapmirrorPolicyFactory, InnerSnapmirrorPolicyRetentionRuleFactory> WithRetentionRules<T1, T2, T3>(this CombinedResult<T1, T2, T3, SnapmirrorPolicyFactory> combinedResult, Action<Humidifier.FSx.SnapmirrorPolicyTypes.RetentionRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithRetentionRules(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<SnapmirrorPolicyFactory, T1, T2, T3, T4, InnerSnapmirrorPolicyRetentionRuleFactory> WithRetentionRules<T1, T2, T3, T4>(this CombinedResult<SnapmirrorPolicyFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.FSx.SnapmirrorPolicyTypes.RetentionRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithRetentionRules(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, SnapmirrorPolicyFactory, T2, T3, T4, InnerSnapmirrorPolicyRetentionRuleFactory> WithRetentionRules<T1, T2, T3, T4>(this CombinedResult<T1, SnapmirrorPolicyFactory, T2, T3, T4> combinedResult, Action<Humidifier.FSx.SnapmirrorPolicyTypes.RetentionRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithRetentionRules(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, SnapmirrorPolicyFactory, T3, T4, InnerSnapmirrorPolicyRetentionRuleFactory> WithRetentionRules<T1, T2, T3, T4>(this CombinedResult<T1, T2, SnapmirrorPolicyFactory, T3, T4> combinedResult, Action<Humidifier.FSx.SnapmirrorPolicyTypes.RetentionRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithRetentionRules(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, SnapmirrorPolicyFactory, T4, InnerSnapmirrorPolicyRetentionRuleFactory> WithRetentionRules<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, SnapmirrorPolicyFactory, T4> combinedResult, Action<Humidifier.FSx.SnapmirrorPolicyTypes.RetentionRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithRetentionRules(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, SnapmirrorPolicyFactory, InnerSnapmirrorPolicyRetentionRuleFactory> WithRetentionRules<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, SnapmirrorPolicyFactory> combinedResult, Action<Humidifier.FSx.SnapmirrorPolicyTypes.RetentionRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithRetentionRules(combinedResult.T5, subFactoryAction).T2);
}
