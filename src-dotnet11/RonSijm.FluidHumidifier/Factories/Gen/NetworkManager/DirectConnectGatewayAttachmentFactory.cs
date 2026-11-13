// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.NetworkManager;

public class DirectConnectGatewayAttachmentFactory(string resourceName = null, Action<Humidifier.NetworkManager.DirectConnectGatewayAttachment> factoryAction = null) : ResourceFactory<Humidifier.NetworkManager.DirectConnectGatewayAttachment>(resourceName)
{

    internal List<InnerDirectConnectGatewayAttachmentNatRuleFactory> NatGatewayRulesFactories { get; set; } = [];

    protected override Humidifier.NetworkManager.DirectConnectGatewayAttachment Create()
    {
        var directConnectGatewayAttachmentResult = CreateDirectConnectGatewayAttachment();
        factoryAction?.Invoke(directConnectGatewayAttachmentResult);

        return directConnectGatewayAttachmentResult;
    }

    private Humidifier.NetworkManager.DirectConnectGatewayAttachment CreateDirectConnectGatewayAttachment()
    {
        var directConnectGatewayAttachmentResult = new Humidifier.NetworkManager.DirectConnectGatewayAttachment
        {
            GivenName = InputResourceName,
        };

        return directConnectGatewayAttachmentResult;
    }
    public override void CreateChildren(Humidifier.NetworkManager.DirectConnectGatewayAttachment result)
    {
        base.CreateChildren(result);

        result.NatGatewayRules = NatGatewayRulesFactories.Any() ? NatGatewayRulesFactories.Select(x => x.Build()).ToList() : null;
    }

} // End Of Class

public static class DirectConnectGatewayAttachmentFactoryExtensions
{
    public static CombinedResult<DirectConnectGatewayAttachmentFactory, InnerDirectConnectGatewayAttachmentNatRuleFactory> WithNatGatewayRules(this DirectConnectGatewayAttachmentFactory parentFactory, Action<Humidifier.NetworkManager.DirectConnectGatewayAttachmentTypes.NatRule> subFactoryAction = null)
    {
        var factory = new InnerDirectConnectGatewayAttachmentNatRuleFactory(subFactoryAction);
        parentFactory.NatGatewayRulesFactories.Add(factory);
        return CombinedResultFactory.Create(parentFactory, factory);
    }
    public static CombinedResult<DirectConnectGatewayAttachmentFactory, T1, InnerDirectConnectGatewayAttachmentNatRuleFactory> WithNatGatewayRules<T1>(this CombinedResult<DirectConnectGatewayAttachmentFactory, T1> combinedResult, Action<Humidifier.NetworkManager.DirectConnectGatewayAttachmentTypes.NatRule> subFactoryAction = null) => new (combinedResult, combinedResult, WithNatGatewayRules(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, DirectConnectGatewayAttachmentFactory, InnerDirectConnectGatewayAttachmentNatRuleFactory> WithNatGatewayRules<T1>(this CombinedResult<T1, DirectConnectGatewayAttachmentFactory> combinedResult, Action<Humidifier.NetworkManager.DirectConnectGatewayAttachmentTypes.NatRule> subFactoryAction = null) => new (combinedResult, combinedResult, WithNatGatewayRules(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<DirectConnectGatewayAttachmentFactory, T1, T2, InnerDirectConnectGatewayAttachmentNatRuleFactory> WithNatGatewayRules<T1, T2>(this CombinedResult<DirectConnectGatewayAttachmentFactory, T1, T2> combinedResult, Action<Humidifier.NetworkManager.DirectConnectGatewayAttachmentTypes.NatRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithNatGatewayRules(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, DirectConnectGatewayAttachmentFactory, T2, InnerDirectConnectGatewayAttachmentNatRuleFactory> WithNatGatewayRules<T1, T2>(this CombinedResult<T1, DirectConnectGatewayAttachmentFactory, T2> combinedResult, Action<Humidifier.NetworkManager.DirectConnectGatewayAttachmentTypes.NatRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithNatGatewayRules(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, DirectConnectGatewayAttachmentFactory, InnerDirectConnectGatewayAttachmentNatRuleFactory> WithNatGatewayRules<T1, T2>(this CombinedResult<T1, T2, DirectConnectGatewayAttachmentFactory> combinedResult, Action<Humidifier.NetworkManager.DirectConnectGatewayAttachmentTypes.NatRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithNatGatewayRules(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<DirectConnectGatewayAttachmentFactory, T1, T2, T3, InnerDirectConnectGatewayAttachmentNatRuleFactory> WithNatGatewayRules<T1, T2, T3>(this CombinedResult<DirectConnectGatewayAttachmentFactory, T1, T2, T3> combinedResult, Action<Humidifier.NetworkManager.DirectConnectGatewayAttachmentTypes.NatRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithNatGatewayRules(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, DirectConnectGatewayAttachmentFactory, T2, T3, InnerDirectConnectGatewayAttachmentNatRuleFactory> WithNatGatewayRules<T1, T2, T3>(this CombinedResult<T1, DirectConnectGatewayAttachmentFactory, T2, T3> combinedResult, Action<Humidifier.NetworkManager.DirectConnectGatewayAttachmentTypes.NatRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithNatGatewayRules(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, DirectConnectGatewayAttachmentFactory, T3, InnerDirectConnectGatewayAttachmentNatRuleFactory> WithNatGatewayRules<T1, T2, T3>(this CombinedResult<T1, T2, DirectConnectGatewayAttachmentFactory, T3> combinedResult, Action<Humidifier.NetworkManager.DirectConnectGatewayAttachmentTypes.NatRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithNatGatewayRules(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, DirectConnectGatewayAttachmentFactory, InnerDirectConnectGatewayAttachmentNatRuleFactory> WithNatGatewayRules<T1, T2, T3>(this CombinedResult<T1, T2, T3, DirectConnectGatewayAttachmentFactory> combinedResult, Action<Humidifier.NetworkManager.DirectConnectGatewayAttachmentTypes.NatRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithNatGatewayRules(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<DirectConnectGatewayAttachmentFactory, T1, T2, T3, T4, InnerDirectConnectGatewayAttachmentNatRuleFactory> WithNatGatewayRules<T1, T2, T3, T4>(this CombinedResult<DirectConnectGatewayAttachmentFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.NetworkManager.DirectConnectGatewayAttachmentTypes.NatRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNatGatewayRules(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, DirectConnectGatewayAttachmentFactory, T2, T3, T4, InnerDirectConnectGatewayAttachmentNatRuleFactory> WithNatGatewayRules<T1, T2, T3, T4>(this CombinedResult<T1, DirectConnectGatewayAttachmentFactory, T2, T3, T4> combinedResult, Action<Humidifier.NetworkManager.DirectConnectGatewayAttachmentTypes.NatRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNatGatewayRules(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, DirectConnectGatewayAttachmentFactory, T3, T4, InnerDirectConnectGatewayAttachmentNatRuleFactory> WithNatGatewayRules<T1, T2, T3, T4>(this CombinedResult<T1, T2, DirectConnectGatewayAttachmentFactory, T3, T4> combinedResult, Action<Humidifier.NetworkManager.DirectConnectGatewayAttachmentTypes.NatRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNatGatewayRules(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, DirectConnectGatewayAttachmentFactory, T4, InnerDirectConnectGatewayAttachmentNatRuleFactory> WithNatGatewayRules<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, DirectConnectGatewayAttachmentFactory, T4> combinedResult, Action<Humidifier.NetworkManager.DirectConnectGatewayAttachmentTypes.NatRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNatGatewayRules(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, DirectConnectGatewayAttachmentFactory, InnerDirectConnectGatewayAttachmentNatRuleFactory> WithNatGatewayRules<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, DirectConnectGatewayAttachmentFactory> combinedResult, Action<Humidifier.NetworkManager.DirectConnectGatewayAttachmentTypes.NatRule> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithNatGatewayRules(combinedResult.T5, subFactoryAction).T2);
}
