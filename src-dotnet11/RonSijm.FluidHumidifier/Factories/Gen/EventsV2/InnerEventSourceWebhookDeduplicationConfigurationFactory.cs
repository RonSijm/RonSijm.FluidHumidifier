// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.EventsV2;

public class InnerEventSourceWebhookDeduplicationConfigurationFactory(Action<Humidifier.EventsV2.EventSourceTypes.WebhookDeduplicationConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.EventsV2.EventSourceTypes.WebhookDeduplicationConfiguration>
{

    protected override Humidifier.EventsV2.EventSourceTypes.WebhookDeduplicationConfiguration Create()
    {
        var webhookDeduplicationConfigurationResult = CreateWebhookDeduplicationConfiguration();
        factoryAction?.Invoke(webhookDeduplicationConfigurationResult);

        return webhookDeduplicationConfigurationResult;
    }

    private Humidifier.EventsV2.EventSourceTypes.WebhookDeduplicationConfiguration CreateWebhookDeduplicationConfiguration()
    {
        var webhookDeduplicationConfigurationResult = new Humidifier.EventsV2.EventSourceTypes.WebhookDeduplicationConfiguration();

        return webhookDeduplicationConfigurationResult;
    }

} // End Of Class

public static class InnerEventSourceWebhookDeduplicationConfigurationFactoryExtensions
{
}
