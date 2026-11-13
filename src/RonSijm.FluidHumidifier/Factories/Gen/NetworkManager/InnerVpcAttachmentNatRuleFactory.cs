// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.NetworkManager;

public class InnerVpcAttachmentNatRuleFactory(Action<Humidifier.NetworkManager.VpcAttachmentTypes.NatRule> factoryAction = null) : SubResourceFactory<Humidifier.NetworkManager.VpcAttachmentTypes.NatRule>
{

    protected override Humidifier.NetworkManager.VpcAttachmentTypes.NatRule Create()
    {
        var natRuleResult = CreateNatRule();
        factoryAction?.Invoke(natRuleResult);

        return natRuleResult;
    }

    private Humidifier.NetworkManager.VpcAttachmentTypes.NatRule CreateNatRule()
    {
        var natRuleResult = new Humidifier.NetworkManager.VpcAttachmentTypes.NatRule();

        return natRuleResult;
    }

} // End Of Class

public static class InnerVpcAttachmentNatRuleFactoryExtensions
{
}
