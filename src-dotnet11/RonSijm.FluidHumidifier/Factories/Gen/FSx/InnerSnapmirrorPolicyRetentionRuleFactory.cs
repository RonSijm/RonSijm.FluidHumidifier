// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.FSx;

public class InnerSnapmirrorPolicyRetentionRuleFactory(Action<Humidifier.FSx.SnapmirrorPolicyTypes.RetentionRule> factoryAction = null) : SubResourceFactory<Humidifier.FSx.SnapmirrorPolicyTypes.RetentionRule>
{

    protected override Humidifier.FSx.SnapmirrorPolicyTypes.RetentionRule Create()
    {
        var retentionRuleResult = CreateRetentionRule();
        factoryAction?.Invoke(retentionRuleResult);

        return retentionRuleResult;
    }

    private Humidifier.FSx.SnapmirrorPolicyTypes.RetentionRule CreateRetentionRule()
    {
        var retentionRuleResult = new Humidifier.FSx.SnapmirrorPolicyTypes.RetentionRule();

        return retentionRuleResult;
    }

} // End Of Class

public static class InnerSnapmirrorPolicyRetentionRuleFactoryExtensions
{
}
