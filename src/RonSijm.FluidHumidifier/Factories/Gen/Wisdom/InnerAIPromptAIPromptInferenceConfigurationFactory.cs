// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Wisdom;

public class InnerAIPromptAIPromptInferenceConfigurationFactory(Action<Humidifier.Wisdom.AIPromptTypes.AIPromptInferenceConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.Wisdom.AIPromptTypes.AIPromptInferenceConfiguration>
{

    protected override Humidifier.Wisdom.AIPromptTypes.AIPromptInferenceConfiguration Create()
    {
        var aIPromptInferenceConfigurationResult = CreateAIPromptInferenceConfiguration();
        factoryAction?.Invoke(aIPromptInferenceConfigurationResult);

        return aIPromptInferenceConfigurationResult;
    }

    private Humidifier.Wisdom.AIPromptTypes.AIPromptInferenceConfiguration CreateAIPromptInferenceConfiguration()
    {
        var aIPromptInferenceConfigurationResult = new Humidifier.Wisdom.AIPromptTypes.AIPromptInferenceConfiguration();

        return aIPromptInferenceConfigurationResult;
    }

} // End Of Class

public static class InnerAIPromptAIPromptInferenceConfigurationFactoryExtensions
{
}
