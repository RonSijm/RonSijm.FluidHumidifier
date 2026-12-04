// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.BedrockAgentCore;

public class InnerGatewayResponseStreamingConfigurationFactory(Action<Humidifier.BedrockAgentCore.GatewayTypes.ResponseStreamingConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.BedrockAgentCore.GatewayTypes.ResponseStreamingConfiguration>
{

    protected override Humidifier.BedrockAgentCore.GatewayTypes.ResponseStreamingConfiguration Create()
    {
        var responseStreamingConfigurationResult = CreateResponseStreamingConfiguration();
        factoryAction?.Invoke(responseStreamingConfigurationResult);

        return responseStreamingConfigurationResult;
    }

    private Humidifier.BedrockAgentCore.GatewayTypes.ResponseStreamingConfiguration CreateResponseStreamingConfiguration()
    {
        var responseStreamingConfigurationResult = new Humidifier.BedrockAgentCore.GatewayTypes.ResponseStreamingConfiguration();

        return responseStreamingConfigurationResult;
    }

} // End Of Class

public static class InnerGatewayResponseStreamingConfigurationFactoryExtensions
{
}
