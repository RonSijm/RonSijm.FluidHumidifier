// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.BedrockAgentCore;

public class InnerEvaluatorPromptCachingConfigurationFactory(Action<Humidifier.BedrockAgentCore.EvaluatorTypes.PromptCachingConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.BedrockAgentCore.EvaluatorTypes.PromptCachingConfiguration>
{

    protected override Humidifier.BedrockAgentCore.EvaluatorTypes.PromptCachingConfiguration Create()
    {
        var promptCachingConfigurationResult = CreatePromptCachingConfiguration();
        factoryAction?.Invoke(promptCachingConfigurationResult);

        return promptCachingConfigurationResult;
    }

    private Humidifier.BedrockAgentCore.EvaluatorTypes.PromptCachingConfiguration CreatePromptCachingConfiguration()
    {
        var promptCachingConfigurationResult = new Humidifier.BedrockAgentCore.EvaluatorTypes.PromptCachingConfiguration();

        return promptCachingConfigurationResult;
    }

} // End Of Class

public static class InnerEvaluatorPromptCachingConfigurationFactoryExtensions
{
}
