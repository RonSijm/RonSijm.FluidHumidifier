// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.NetworkFirewall;

public class InnerFirewallPolicyRoute53ResolvedIPValidationFactory(Action<Humidifier.NetworkFirewall.FirewallPolicyTypes.Route53ResolvedIPValidation> factoryAction = null) : SubResourceFactory<Humidifier.NetworkFirewall.FirewallPolicyTypes.Route53ResolvedIPValidation>
{

    protected override Humidifier.NetworkFirewall.FirewallPolicyTypes.Route53ResolvedIPValidation Create()
    {
        var route53ResolvedIPValidationResult = CreateRoute53ResolvedIPValidation();
        factoryAction?.Invoke(route53ResolvedIPValidationResult);

        return route53ResolvedIPValidationResult;
    }

    private Humidifier.NetworkFirewall.FirewallPolicyTypes.Route53ResolvedIPValidation CreateRoute53ResolvedIPValidation()
    {
        var route53ResolvedIPValidationResult = new Humidifier.NetworkFirewall.FirewallPolicyTypes.Route53ResolvedIPValidation();

        return route53ResolvedIPValidationResult;
    }

} // End Of Class

public static class InnerFirewallPolicyRoute53ResolvedIPValidationFactoryExtensions
{
}
