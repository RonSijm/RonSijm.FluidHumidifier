// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.NetworkManager;

public class InnerSiteToSiteVpnAttachmentNatRuleFactory(Action<Humidifier.NetworkManager.SiteToSiteVpnAttachmentTypes.NatRule> factoryAction = null) : SubResourceFactory<Humidifier.NetworkManager.SiteToSiteVpnAttachmentTypes.NatRule>
{

    protected override Humidifier.NetworkManager.SiteToSiteVpnAttachmentTypes.NatRule Create()
    {
        var natRuleResult = CreateNatRule();
        factoryAction?.Invoke(natRuleResult);

        return natRuleResult;
    }

    private Humidifier.NetworkManager.SiteToSiteVpnAttachmentTypes.NatRule CreateNatRule()
    {
        var natRuleResult = new Humidifier.NetworkManager.SiteToSiteVpnAttachmentTypes.NatRule();

        return natRuleResult;
    }

} // End Of Class

public static class InnerSiteToSiteVpnAttachmentNatRuleFactoryExtensions
{
}
