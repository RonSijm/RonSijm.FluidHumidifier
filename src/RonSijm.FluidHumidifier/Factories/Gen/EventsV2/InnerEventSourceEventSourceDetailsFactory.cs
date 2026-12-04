// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.EventsV2;

public class InnerEventSourceEventSourceDetailsFactory(Action<Humidifier.EventsV2.EventSourceTypes.EventSourceDetails> factoryAction = null) : SubResourceFactory<Humidifier.EventsV2.EventSourceTypes.EventSourceDetails>
{

    internal InnerEventSourceWebhookDetailsFactory WebhookDetailsFactory { get; set; }

    protected override Humidifier.EventsV2.EventSourceTypes.EventSourceDetails Create()
    {
        var eventSourceDetailsResult = CreateEventSourceDetails();
        factoryAction?.Invoke(eventSourceDetailsResult);

        return eventSourceDetailsResult;
    }

    private Humidifier.EventsV2.EventSourceTypes.EventSourceDetails CreateEventSourceDetails()
    {
        var eventSourceDetailsResult = new Humidifier.EventsV2.EventSourceTypes.EventSourceDetails();

        return eventSourceDetailsResult;
    }
    public override void CreateChildren(Humidifier.EventsV2.EventSourceTypes.EventSourceDetails result)
    {
        base.CreateChildren(result);

        result.WebhookDetails ??= WebhookDetailsFactory?.Build();
    }

} // End Of Class

public static class InnerEventSourceEventSourceDetailsFactoryExtensions
{
    public static CombinedResult<InnerEventSourceEventSourceDetailsFactory, InnerEventSourceWebhookDetailsFactory> WithWebhookDetails(this InnerEventSourceEventSourceDetailsFactory parentFactory, Action<Humidifier.EventsV2.EventSourceTypes.WebhookDetails> subFactoryAction = null)
    {
        parentFactory.WebhookDetailsFactory = new InnerEventSourceWebhookDetailsFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.WebhookDetailsFactory);
    }

    public static CombinedResult<InnerEventSourceEventSourceDetailsFactory, T1, InnerEventSourceWebhookDetailsFactory> WithWebhookDetails<T1>(this CombinedResult<InnerEventSourceEventSourceDetailsFactory, T1> combinedResult, Action<Humidifier.EventsV2.EventSourceTypes.WebhookDetails> subFactoryAction = null) => new (combinedResult, combinedResult, WithWebhookDetails(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerEventSourceEventSourceDetailsFactory, InnerEventSourceWebhookDetailsFactory> WithWebhookDetails<T1>(this CombinedResult<T1, InnerEventSourceEventSourceDetailsFactory> combinedResult, Action<Humidifier.EventsV2.EventSourceTypes.WebhookDetails> subFactoryAction = null) => new (combinedResult, combinedResult, WithWebhookDetails(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerEventSourceEventSourceDetailsFactory, T1, T2, InnerEventSourceWebhookDetailsFactory> WithWebhookDetails<T1, T2>(this CombinedResult<InnerEventSourceEventSourceDetailsFactory, T1, T2> combinedResult, Action<Humidifier.EventsV2.EventSourceTypes.WebhookDetails> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithWebhookDetails(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerEventSourceEventSourceDetailsFactory, T2, InnerEventSourceWebhookDetailsFactory> WithWebhookDetails<T1, T2>(this CombinedResult<T1, InnerEventSourceEventSourceDetailsFactory, T2> combinedResult, Action<Humidifier.EventsV2.EventSourceTypes.WebhookDetails> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithWebhookDetails(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerEventSourceEventSourceDetailsFactory, InnerEventSourceWebhookDetailsFactory> WithWebhookDetails<T1, T2>(this CombinedResult<T1, T2, InnerEventSourceEventSourceDetailsFactory> combinedResult, Action<Humidifier.EventsV2.EventSourceTypes.WebhookDetails> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithWebhookDetails(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerEventSourceEventSourceDetailsFactory, T1, T2, T3, InnerEventSourceWebhookDetailsFactory> WithWebhookDetails<T1, T2, T3>(this CombinedResult<InnerEventSourceEventSourceDetailsFactory, T1, T2, T3> combinedResult, Action<Humidifier.EventsV2.EventSourceTypes.WebhookDetails> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithWebhookDetails(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerEventSourceEventSourceDetailsFactory, T2, T3, InnerEventSourceWebhookDetailsFactory> WithWebhookDetails<T1, T2, T3>(this CombinedResult<T1, InnerEventSourceEventSourceDetailsFactory, T2, T3> combinedResult, Action<Humidifier.EventsV2.EventSourceTypes.WebhookDetails> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithWebhookDetails(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerEventSourceEventSourceDetailsFactory, T3, InnerEventSourceWebhookDetailsFactory> WithWebhookDetails<T1, T2, T3>(this CombinedResult<T1, T2, InnerEventSourceEventSourceDetailsFactory, T3> combinedResult, Action<Humidifier.EventsV2.EventSourceTypes.WebhookDetails> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithWebhookDetails(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerEventSourceEventSourceDetailsFactory, InnerEventSourceWebhookDetailsFactory> WithWebhookDetails<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerEventSourceEventSourceDetailsFactory> combinedResult, Action<Humidifier.EventsV2.EventSourceTypes.WebhookDetails> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithWebhookDetails(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerEventSourceEventSourceDetailsFactory, T1, T2, T3, T4, InnerEventSourceWebhookDetailsFactory> WithWebhookDetails<T1, T2, T3, T4>(this CombinedResult<InnerEventSourceEventSourceDetailsFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.EventsV2.EventSourceTypes.WebhookDetails> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithWebhookDetails(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerEventSourceEventSourceDetailsFactory, T2, T3, T4, InnerEventSourceWebhookDetailsFactory> WithWebhookDetails<T1, T2, T3, T4>(this CombinedResult<T1, InnerEventSourceEventSourceDetailsFactory, T2, T3, T4> combinedResult, Action<Humidifier.EventsV2.EventSourceTypes.WebhookDetails> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithWebhookDetails(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerEventSourceEventSourceDetailsFactory, T3, T4, InnerEventSourceWebhookDetailsFactory> WithWebhookDetails<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerEventSourceEventSourceDetailsFactory, T3, T4> combinedResult, Action<Humidifier.EventsV2.EventSourceTypes.WebhookDetails> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithWebhookDetails(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerEventSourceEventSourceDetailsFactory, T4, InnerEventSourceWebhookDetailsFactory> WithWebhookDetails<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerEventSourceEventSourceDetailsFactory, T4> combinedResult, Action<Humidifier.EventsV2.EventSourceTypes.WebhookDetails> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithWebhookDetails(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerEventSourceEventSourceDetailsFactory, InnerEventSourceWebhookDetailsFactory> WithWebhookDetails<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerEventSourceEventSourceDetailsFactory> combinedResult, Action<Humidifier.EventsV2.EventSourceTypes.WebhookDetails> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithWebhookDetails(combinedResult.T5, subFactoryAction).T2);
}
