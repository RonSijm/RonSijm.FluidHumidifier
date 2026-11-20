// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.BedrockAgentCore;

public class InnerRuntimeResourceConfigurationFactory(Action<Humidifier.BedrockAgentCore.RuntimeTypes.ResourceConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.BedrockAgentCore.RuntimeTypes.ResourceConfiguration>
{

    protected override Humidifier.BedrockAgentCore.RuntimeTypes.ResourceConfiguration Create()
    {
        var resourceConfigurationResult = CreateResourceConfiguration();
        factoryAction?.Invoke(resourceConfigurationResult);

        return resourceConfigurationResult;
    }

    private Humidifier.BedrockAgentCore.RuntimeTypes.ResourceConfiguration CreateResourceConfiguration()
    {
        var resourceConfigurationResult = new Humidifier.BedrockAgentCore.RuntimeTypes.ResourceConfiguration();

        return resourceConfigurationResult;
    }

} // End Of Class

public static class InnerRuntimeResourceConfigurationFactoryExtensions
{
}
