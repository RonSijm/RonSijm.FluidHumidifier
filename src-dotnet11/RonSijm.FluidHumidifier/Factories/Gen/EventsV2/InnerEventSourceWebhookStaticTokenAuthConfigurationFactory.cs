// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.EventsV2;

public class InnerEventSourceWebhookStaticTokenAuthConfigurationFactory(Action<Humidifier.EventsV2.EventSourceTypes.WebhookStaticTokenAuthConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.EventsV2.EventSourceTypes.WebhookStaticTokenAuthConfiguration>
{

    protected override Humidifier.EventsV2.EventSourceTypes.WebhookStaticTokenAuthConfiguration Create()
    {
        var webhookStaticTokenAuthConfigurationResult = CreateWebhookStaticTokenAuthConfiguration();
        factoryAction?.Invoke(webhookStaticTokenAuthConfigurationResult);

        return webhookStaticTokenAuthConfigurationResult;
    }

    private Humidifier.EventsV2.EventSourceTypes.WebhookStaticTokenAuthConfiguration CreateWebhookStaticTokenAuthConfiguration()
    {
        var webhookStaticTokenAuthConfigurationResult = new Humidifier.EventsV2.EventSourceTypes.WebhookStaticTokenAuthConfiguration();

        return webhookStaticTokenAuthConfigurationResult;
    }

} // End Of Class

public static class InnerEventSourceWebhookStaticTokenAuthConfigurationFactoryExtensions
{
}
