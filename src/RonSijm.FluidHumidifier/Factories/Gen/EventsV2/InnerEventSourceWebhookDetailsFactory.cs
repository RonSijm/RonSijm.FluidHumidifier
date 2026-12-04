// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.EventsV2;

public class InnerEventSourceWebhookDetailsFactory(Action<Humidifier.EventsV2.EventSourceTypes.WebhookDetails> factoryAction = null) : SubResourceFactory<Humidifier.EventsV2.EventSourceTypes.WebhookDetails>
{

    protected override Humidifier.EventsV2.EventSourceTypes.WebhookDetails Create()
    {
        var webhookDetailsResult = CreateWebhookDetails();
        factoryAction?.Invoke(webhookDetailsResult);

        return webhookDetailsResult;
    }

    private Humidifier.EventsV2.EventSourceTypes.WebhookDetails CreateWebhookDetails()
    {
        var webhookDetailsResult = new Humidifier.EventsV2.EventSourceTypes.WebhookDetails();

        return webhookDetailsResult;
    }

} // End Of Class

public static class InnerEventSourceWebhookDetailsFactoryExtensions
{
}
