// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.BedrockAgentCore;

public class InnerGatewayTargetSvidCredentialProviderFactory(Action<Humidifier.BedrockAgentCore.GatewayTargetTypes.SvidCredentialProvider> factoryAction = null) : SubResourceFactory<Humidifier.BedrockAgentCore.GatewayTargetTypes.SvidCredentialProvider>
{

    protected override Humidifier.BedrockAgentCore.GatewayTargetTypes.SvidCredentialProvider Create()
    {
        var svidCredentialProviderResult = CreateSvidCredentialProvider();
        factoryAction?.Invoke(svidCredentialProviderResult);

        return svidCredentialProviderResult;
    }

    private Humidifier.BedrockAgentCore.GatewayTargetTypes.SvidCredentialProvider CreateSvidCredentialProvider()
    {
        var svidCredentialProviderResult = new Humidifier.BedrockAgentCore.GatewayTargetTypes.SvidCredentialProvider();

        return svidCredentialProviderResult;
    }

} // End Of Class

public static class InnerGatewayTargetSvidCredentialProviderFactoryExtensions
{
}
