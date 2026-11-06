// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CustomerProfiles;

public class InnerEventTriggerIntentFilterDefinitionFactory(Action<Humidifier.CustomerProfiles.EventTriggerTypes.IntentFilterDefinition> factoryAction = null) : SubResourceFactory<Humidifier.CustomerProfiles.EventTriggerTypes.IntentFilterDefinition>
{

    protected override Humidifier.CustomerProfiles.EventTriggerTypes.IntentFilterDefinition Create()
    {
        var intentFilterDefinitionResult = CreateIntentFilterDefinition();
        factoryAction?.Invoke(intentFilterDefinitionResult);

        return intentFilterDefinitionResult;
    }

    private Humidifier.CustomerProfiles.EventTriggerTypes.IntentFilterDefinition CreateIntentFilterDefinition()
    {
        var intentFilterDefinitionResult = new Humidifier.CustomerProfiles.EventTriggerTypes.IntentFilterDefinition();

        return intentFilterDefinitionResult;
    }

} // End Of Class

public static class InnerEventTriggerIntentFilterDefinitionFactoryExtensions
{
}
