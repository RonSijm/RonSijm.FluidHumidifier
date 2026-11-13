// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.NetworkManager;

public class SiteToSiteVpnAttachmentFactory(string resourceName = null, Action<Humidifier.NetworkManager.SiteToSiteVpnAttachment> factoryAction = null) : ResourceFactory<Humidifier.NetworkManager.SiteToSiteVpnAttachment>(resourceName)
{

    internal List<InnerSiteToSiteVpnAttachmentNatRuleFactory> NatGatewayRulesFactories { get; set; } = [];

    protected override Humidifier.NetworkManager.SiteToSiteVpnAttachment Create()
    {
        var siteToSiteVpnAttachmentResult = CreateSiteToSiteVpnAttachment();
        factoryAction?.Invoke(siteToSiteVpnAttachmentResult);

        return siteToSiteVpnAttachmentResult;
    }

    private Humidifier.NetworkManager.SiteToSiteVpnAttachment CreateSiteToSiteVpnAttachment()
    {
        var siteToSiteVpnAttachmentResult = new Humidifier.NetworkManager.SiteToSiteVpnAttachment
        {
            GivenName = InputResourceName,
        };

        return siteToSiteVpnAttachmentResult;
    }
    public override void CreateChildren(Humidifier.NetworkManager.SiteToSiteVpnAttachment result)
    {
        base.CreateChildren(result);

        result.NatGatewayRules = NatGatewayRulesFactories.Any() ? NatGatewayRulesFactories.Select(x => x.Build()).ToList() : null;
    }

} // End Of Class

public static class SiteToSiteVpnAttachmentFactoryExtensions
{
    public static CombinedResult<SiteToSiteVpnAttachmentFactory, InnerSiteToSiteVpnAttachmentNatRuleFactory> WithNatGatewayRules(this SiteToSiteVpnAttachmentFactory parentFactory, Action<Humidifier.NetworkManager.SiteToSiteVpnAttachmentTypes.NatRule> subFactoryAction = null)
    {
        var factory = new InnerSiteToSiteVpnAttachmentNatRuleFactory(subFactoryAction);
        parentFactory.NatGatewayRulesFactories.Add(factory);
        return CombinedResultFactory.Create(parentFactory, factory);
    }
    public static CombinedResult<SiteToSiteVpnAttachmentFactory, T1, InnerSiteToSiteVpnAttachmentNatRuleFactory> WithNatGatewayRules<T1>(this CombinedResult<SiteToSiteVpnAttachmentFactory, T1> combinedResult, Action<Humidifier.NetworkManager.SiteToSiteVpnAttachmentTypes.NatRule> subFactoryAction = null) => new (combinedResult, combinedResult, WithNatGatewayRules(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, SiteToSiteVpnAttachmentFactory, InnerSiteToSiteVpnAttachmentNatRuleFactory> WithNatGatewayRules<T1>(this CombinedResult<T1, SiteToSiteVpnAttachmentFactory> combinedResult, Action<Humidifier.NetworkManager.SiteToSiteVpnAttachmentTypes.NatRule> subFactoryAction = null) => new (combinedResult, combinedResult, WithNatGatewayRules(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<SiteToSiteVpnAttachmentFactory, T1, T2, InnerSiteToSiteVpnAttachmentNatRuleFactory> WithNatGatewayRules<T1, T2>(this CombinedResult<SiteToSiteVpnAttachmentFactory, T1, T2> combinedResult, Action<Humidifier.NetworkManager.SiteToSiteVpnAttachmentTypes.NatRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithNatGatewayRules(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, SiteToSiteVpnAttachmentFactory, T2, InnerSiteToSiteVpnAttachmentNatRuleFactory> WithNatGatewayRules<T1, T2>(this CombinedResult<T1, SiteToSiteVpnAttachmentFactory, T2> combinedResult, Action<Humidifier.NetworkManager.SiteToSiteVpnAttachmentTypes.NatRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithNatGatewayRules(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, SiteToSiteVpnAttachmentFactory, InnerSiteToSiteVpnAttachmentNatRuleFactory> WithNatGatewayRules<T1, T2>(this CombinedResult<T1, T2, SiteToSiteVpnAttachmentFactory> combinedResult, Action<Humidifier.NetworkManager.SiteToSiteVpnAttachmentTypes.NatRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithNatGatewayRules(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<SiteToSiteVpnAttachmentFactory, T1, T2, T3, InnerSiteToSiteVpnAttachmentNatRuleFactory> WithNatGatewayRules<T1, T2, T3>(this CombinedResult<SiteToSiteVpnAttachmentFactory, T1, T2, T3> combinedResult, Action<Humidifier.NetworkManager.SiteToSiteVpnAttachmentTypes.NatRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithNatGatewayRules(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, SiteToSiteVpnAttachmentFactory, T2, T3, InnerSiteToSiteVpnAttachmentNatRuleFactory> WithNatGatewayRules<T1, T2, T3>(this CombinedResult<T1, SiteToSiteVpnAttachmentFactory, T2, T3> combinedResult, Action<Humidifier.NetworkManager.SiteToSiteVpnAttachmentTypes.NatRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithNatGatewayRules(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, SiteToSiteVpnAttachmentFactory, T3, InnerSiteToSiteVpnAttachmentNatRuleFactory> WithNatGatewayRules<T1, T2, T3>(this CombinedResult<T1, T2, SiteToSiteVpnAttachmentFactory, T3> combinedResult, Action<Humidifier.NetworkManager.SiteToSiteVpnAttachmentTypes.NatRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithNatGatewayRules(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, SiteToSiteVpnAttachmentFactory, InnerSiteToSiteVpnAttachmentNatRuleFactory> WithNatGatewayRules<T1, T2, T3>(this CombinedResult<T1, T2, T3, SiteToSiteVpnAttachmentFactory> combinedResult, Action<Humidifier.NetworkManager.SiteToSiteVpnAttachmentTypes.NatRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithNatGatewayRules(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<SiteToSiteVpnAttachmentFactory, T1, T2, T3, T4, InnerSiteToSiteVpnAttachmentNatRuleFactory> WithNatGatewayRules<T1, T2, T3, T4>(this CombinedResult<SiteToSiteVpnAttachmentFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.NetworkManager.SiteToSiteVpnAttachmentTypes.NatRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNatGatewayRules(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, SiteToSiteVpnAttachmentFactory, T2, T3, T4, InnerSiteToSiteVpnAttachmentNatRuleFactory> WithNatGatewayRules<T1, T2, T3, T4>(this CombinedResult<T1, SiteToSiteVpnAttachmentFactory, T2, T3, T4> combinedResult, Action<Humidifier.NetworkManager.SiteToSiteVpnAttachmentTypes.NatRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNatGatewayRules(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, SiteToSiteVpnAttachmentFactory, T3, T4, InnerSiteToSiteVpnAttachmentNatRuleFactory> WithNatGatewayRules<T1, T2, T3, T4>(this CombinedResult<T1, T2, SiteToSiteVpnAttachmentFactory, T3, T4> combinedResult, Action<Humidifier.NetworkManager.SiteToSiteVpnAttachmentTypes.NatRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNatGatewayRules(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, SiteToSiteVpnAttachmentFactory, T4, InnerSiteToSiteVpnAttachmentNatRuleFactory> WithNatGatewayRules<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, SiteToSiteVpnAttachmentFactory, T4> combinedResult, Action<Humidifier.NetworkManager.SiteToSiteVpnAttachmentTypes.NatRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNatGatewayRules(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, SiteToSiteVpnAttachmentFactory, InnerSiteToSiteVpnAttachmentNatRuleFactory> WithNatGatewayRules<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, SiteToSiteVpnAttachmentFactory> combinedResult, Action<Humidifier.NetworkManager.SiteToSiteVpnAttachmentTypes.NatRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNatGatewayRules(combinedResult.T5, subFactoryAction).T2);
}
