// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AgentRegistry;

public class PublisherFactory(string resourceName = null, Action<Humidifier.AgentRegistry.Publisher> factoryAction = null) : ResourceFactory<Humidifier.AgentRegistry.Publisher>(resourceName)
{

    internal InnerPublisherIdentifierFactory ValueFactory { get; set; }

    protected override Humidifier.AgentRegistry.Publisher Create()
    {
        var publisherResult = CreatePublisher();
        factoryAction?.Invoke(publisherResult);

        return publisherResult;
    }

    private Humidifier.AgentRegistry.Publisher CreatePublisher()
    {
        var publisherResult = new Humidifier.AgentRegistry.Publisher
        {
            GivenName = InputResourceName,
        };

        return publisherResult;
    }
    public override void CreateChildren(Humidifier.AgentRegistry.Publisher result)
    {
        base.CreateChildren(result);

        result.Value ??= ValueFactory?.Build();
    }

} // End Of Class

public static class PublisherFactoryExtensions
{
    public static CombinedResult<PublisherFactory, InnerPublisherIdentifierFactory> WithValue(this PublisherFactory parentFactory, Action<Humidifier.AgentRegistry.PublisherTypes.Identifier> subFactoryAction = null)
    {
        parentFactory.ValueFactory = new InnerPublisherIdentifierFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.ValueFactory);
    }

    public static CombinedResult<PublisherFactory, T1, InnerPublisherIdentifierFactory> WithValue<T1>(this CombinedResult<PublisherFactory, T1> combinedResult, Action<Humidifier.AgentRegistry.PublisherTypes.Identifier> subFactoryAction = null) => new (combinedResult, combinedResult, WithValue(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, PublisherFactory, InnerPublisherIdentifierFactory> WithValue<T1>(this CombinedResult<T1, PublisherFactory> combinedResult, Action<Humidifier.AgentRegistry.PublisherTypes.Identifier> subFactoryAction = null) => new (combinedResult, combinedResult, WithValue(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<PublisherFactory, T1, T2, InnerPublisherIdentifierFactory> WithValue<T1, T2>(this CombinedResult<PublisherFactory, T1, T2> combinedResult, Action<Humidifier.AgentRegistry.PublisherTypes.Identifier> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithValue(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, PublisherFactory, T2, InnerPublisherIdentifierFactory> WithValue<T1, T2>(this CombinedResult<T1, PublisherFactory, T2> combinedResult, Action<Humidifier.AgentRegistry.PublisherTypes.Identifier> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithValue(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, PublisherFactory, InnerPublisherIdentifierFactory> WithValue<T1, T2>(this CombinedResult<T1, T2, PublisherFactory> combinedResult, Action<Humidifier.AgentRegistry.PublisherTypes.Identifier> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithValue(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<PublisherFactory, T1, T2, T3, InnerPublisherIdentifierFactory> WithValue<T1, T2, T3>(this CombinedResult<PublisherFactory, T1, T2, T3> combinedResult, Action<Humidifier.AgentRegistry.PublisherTypes.Identifier> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithValue(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, PublisherFactory, T2, T3, InnerPublisherIdentifierFactory> WithValue<T1, T2, T3>(this CombinedResult<T1, PublisherFactory, T2, T3> combinedResult, Action<Humidifier.AgentRegistry.PublisherTypes.Identifier> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithValue(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, PublisherFactory, T3, InnerPublisherIdentifierFactory> WithValue<T1, T2, T3>(this CombinedResult<T1, T2, PublisherFactory, T3> combinedResult, Action<Humidifier.AgentRegistry.PublisherTypes.Identifier> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithValue(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, PublisherFactory, InnerPublisherIdentifierFactory> WithValue<T1, T2, T3>(this CombinedResult<T1, T2, T3, PublisherFactory> combinedResult, Action<Humidifier.AgentRegistry.PublisherTypes.Identifier> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithValue(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<PublisherFactory, T1, T2, T3, T4, InnerPublisherIdentifierFactory> WithValue<T1, T2, T3, T4>(this CombinedResult<PublisherFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.AgentRegistry.PublisherTypes.Identifier> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithValue(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, PublisherFactory, T2, T3, T4, InnerPublisherIdentifierFactory> WithValue<T1, T2, T3, T4>(this CombinedResult<T1, PublisherFactory, T2, T3, T4> combinedResult, Action<Humidifier.AgentRegistry.PublisherTypes.Identifier> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithValue(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, PublisherFactory, T3, T4, InnerPublisherIdentifierFactory> WithValue<T1, T2, T3, T4>(this CombinedResult<T1, T2, PublisherFactory, T3, T4> combinedResult, Action<Humidifier.AgentRegistry.PublisherTypes.Identifier> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithValue(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, PublisherFactory, T4, InnerPublisherIdentifierFactory> WithValue<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, PublisherFactory, T4> combinedResult, Action<Humidifier.AgentRegistry.PublisherTypes.Identifier> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithValue(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, PublisherFactory, InnerPublisherIdentifierFactory> WithValue<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, PublisherFactory> combinedResult, Action<Humidifier.AgentRegistry.PublisherTypes.Identifier> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithValue(combinedResult.T5, subFactoryAction).T2);
}
