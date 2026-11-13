// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.NetworkManager;

public class InnerConnectAttachmentNatRuleFactory(Action<Humidifier.NetworkManager.ConnectAttachmentTypes.NatRule> factoryAction = null) : SubResourceFactory<Humidifier.NetworkManager.ConnectAttachmentTypes.NatRule>
{

    protected override Humidifier.NetworkManager.ConnectAttachmentTypes.NatRule Create()
    {
        var natRuleResult = CreateNatRule();
        factoryAction?.Invoke(natRuleResult);

        return natRuleResult;
    }

    private Humidifier.NetworkManager.ConnectAttachmentTypes.NatRule CreateNatRule()
    {
        var natRuleResult = new Humidifier.NetworkManager.ConnectAttachmentTypes.NatRule();

        return natRuleResult;
    }

} // End Of Class

public static class InnerConnectAttachmentNatRuleFactoryExtensions
{
}
