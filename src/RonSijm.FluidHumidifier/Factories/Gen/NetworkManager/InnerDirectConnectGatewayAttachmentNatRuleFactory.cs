// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.NetworkManager;

public class InnerDirectConnectGatewayAttachmentNatRuleFactory(Action<Humidifier.NetworkManager.DirectConnectGatewayAttachmentTypes.NatRule> factoryAction = null) : SubResourceFactory<Humidifier.NetworkManager.DirectConnectGatewayAttachmentTypes.NatRule>
{

    protected override Humidifier.NetworkManager.DirectConnectGatewayAttachmentTypes.NatRule Create()
    {
        var natRuleResult = CreateNatRule();
        factoryAction?.Invoke(natRuleResult);

        return natRuleResult;
    }

    private Humidifier.NetworkManager.DirectConnectGatewayAttachmentTypes.NatRule CreateNatRule()
    {
        var natRuleResult = new Humidifier.NetworkManager.DirectConnectGatewayAttachmentTypes.NatRule();

        return natRuleResult;
    }

} // End Of Class

public static class InnerDirectConnectGatewayAttachmentNatRuleFactoryExtensions
{
}
