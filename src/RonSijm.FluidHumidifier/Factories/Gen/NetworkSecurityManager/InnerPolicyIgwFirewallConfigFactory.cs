// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.NetworkSecurityManager;

public class InnerPolicyIgwFirewallConfigFactory(Action<Humidifier.NetworkSecurityManager.PolicyTypes.IgwFirewallConfig> factoryAction = null) : SubResourceFactory<Humidifier.NetworkSecurityManager.PolicyTypes.IgwFirewallConfig>
{

    protected override Humidifier.NetworkSecurityManager.PolicyTypes.IgwFirewallConfig Create()
    {
        var igwFirewallConfigResult = CreateIgwFirewallConfig();
        factoryAction?.Invoke(igwFirewallConfigResult);

        return igwFirewallConfigResult;
    }

    private Humidifier.NetworkSecurityManager.PolicyTypes.IgwFirewallConfig CreateIgwFirewallConfig()
    {
        var igwFirewallConfigResult = new Humidifier.NetworkSecurityManager.PolicyTypes.IgwFirewallConfig();

        return igwFirewallConfigResult;
    }

} // End Of Class

public static class InnerPolicyIgwFirewallConfigFactoryExtensions
{
}
