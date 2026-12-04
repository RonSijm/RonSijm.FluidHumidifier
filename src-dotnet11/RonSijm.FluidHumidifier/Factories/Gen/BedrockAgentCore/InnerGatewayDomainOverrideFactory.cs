// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.BedrockAgentCore;

public class InnerGatewayDomainOverrideFactory(Action<Humidifier.BedrockAgentCore.GatewayTypes.DomainOverride> factoryAction = null) : SubResourceFactory<Humidifier.BedrockAgentCore.GatewayTypes.DomainOverride>
{

    protected override Humidifier.BedrockAgentCore.GatewayTypes.DomainOverride Create()
    {
        var domainOverrideResult = CreateDomainOverride();
        factoryAction?.Invoke(domainOverrideResult);

        return domainOverrideResult;
    }

    private Humidifier.BedrockAgentCore.GatewayTypes.DomainOverride CreateDomainOverride()
    {
        var domainOverrideResult = new Humidifier.BedrockAgentCore.GatewayTypes.DomainOverride();

        return domainOverrideResult;
    }

} // End Of Class

public static class InnerGatewayDomainOverrideFactoryExtensions
{
}
