// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Route53Resolver;

public class InnerFirewallRuleGroupAutoAllowlistConfigFactory(Action<Humidifier.Route53Resolver.FirewallRuleGroupTypes.AutoAllowlistConfig> factoryAction = null) : SubResourceFactory<Humidifier.Route53Resolver.FirewallRuleGroupTypes.AutoAllowlistConfig>
{

    protected override Humidifier.Route53Resolver.FirewallRuleGroupTypes.AutoAllowlistConfig Create()
    {
        var autoAllowlistConfigResult = CreateAutoAllowlistConfig();
        factoryAction?.Invoke(autoAllowlistConfigResult);

        return autoAllowlistConfigResult;
    }

    private Humidifier.Route53Resolver.FirewallRuleGroupTypes.AutoAllowlistConfig CreateAutoAllowlistConfig()
    {
        var autoAllowlistConfigResult = new Humidifier.Route53Resolver.FirewallRuleGroupTypes.AutoAllowlistConfig();

        return autoAllowlistConfigResult;
    }

} // End Of Class

public static class InnerFirewallRuleGroupAutoAllowlistConfigFactoryExtensions
{
}
