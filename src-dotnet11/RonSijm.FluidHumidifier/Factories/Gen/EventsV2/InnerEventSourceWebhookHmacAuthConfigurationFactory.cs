// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.EventsV2;

public class InnerEventSourceWebhookHmacAuthConfigurationFactory(Action<Humidifier.EventsV2.EventSourceTypes.WebhookHmacAuthConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.EventsV2.EventSourceTypes.WebhookHmacAuthConfiguration>
{

    protected override Humidifier.EventsV2.EventSourceTypes.WebhookHmacAuthConfiguration Create()
    {
        var webhookHmacAuthConfigurationResult = CreateWebhookHmacAuthConfiguration();
        factoryAction?.Invoke(webhookHmacAuthConfigurationResult);

        return webhookHmacAuthConfigurationResult;
    }

    private Humidifier.EventsV2.EventSourceTypes.WebhookHmacAuthConfiguration CreateWebhookHmacAuthConfiguration()
    {
        var webhookHmacAuthConfigurationResult = new Humidifier.EventsV2.EventSourceTypes.WebhookHmacAuthConfiguration();

        return webhookHmacAuthConfigurationResult;
    }

} // End Of Class

public static class InnerEventSourceWebhookHmacAuthConfigurationFactoryExtensions
{
}
