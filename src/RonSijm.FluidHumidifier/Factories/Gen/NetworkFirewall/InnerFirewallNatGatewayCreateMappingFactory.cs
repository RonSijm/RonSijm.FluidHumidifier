// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.NetworkFirewall;

public class InnerFirewallNatGatewayCreateMappingFactory(Action<Humidifier.NetworkFirewall.FirewallTypes.NatGatewayCreateMapping> factoryAction = null) : SubResourceFactory<Humidifier.NetworkFirewall.FirewallTypes.NatGatewayCreateMapping>
{

    protected override Humidifier.NetworkFirewall.FirewallTypes.NatGatewayCreateMapping Create()
    {
        var natGatewayCreateMappingResult = CreateNatGatewayCreateMapping();
        factoryAction?.Invoke(natGatewayCreateMappingResult);

        return natGatewayCreateMappingResult;
    }

    private Humidifier.NetworkFirewall.FirewallTypes.NatGatewayCreateMapping CreateNatGatewayCreateMapping()
    {
        var natGatewayCreateMappingResult = new Humidifier.NetworkFirewall.FirewallTypes.NatGatewayCreateMapping();

        return natGatewayCreateMappingResult;
    }

} // End Of Class

public static class InnerFirewallNatGatewayCreateMappingFactoryExtensions
{
}
