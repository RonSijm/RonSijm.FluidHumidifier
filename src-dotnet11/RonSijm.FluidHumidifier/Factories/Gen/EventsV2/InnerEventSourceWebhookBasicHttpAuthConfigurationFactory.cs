// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.EventsV2;

public class InnerEventSourceWebhookBasicHttpAuthConfigurationFactory(Action<Humidifier.EventsV2.EventSourceTypes.WebhookBasicHttpAuthConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.EventsV2.EventSourceTypes.WebhookBasicHttpAuthConfiguration>
{

    protected override Humidifier.EventsV2.EventSourceTypes.WebhookBasicHttpAuthConfiguration Create()
    {
        var webhookBasicHttpAuthConfigurationResult = CreateWebhookBasicHttpAuthConfiguration();
        factoryAction?.Invoke(webhookBasicHttpAuthConfigurationResult);

        return webhookBasicHttpAuthConfigurationResult;
    }

    private Humidifier.EventsV2.EventSourceTypes.WebhookBasicHttpAuthConfiguration CreateWebhookBasicHttpAuthConfiguration()
    {
        var webhookBasicHttpAuthConfigurationResult = new Humidifier.EventsV2.EventSourceTypes.WebhookBasicHttpAuthConfiguration();

        return webhookBasicHttpAuthConfigurationResult;
    }

} // End Of Class

public static class InnerEventSourceWebhookBasicHttpAuthConfigurationFactoryExtensions
{
}
