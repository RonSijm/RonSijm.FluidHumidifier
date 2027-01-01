// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.SES;

public class InnerConfigurationSetTrackingOptionsFactory(Action<Humidifier.SES.ConfigurationSetTypes.TrackingOptions> factoryAction = null) : SubResourceFactory<Humidifier.SES.ConfigurationSetTypes.TrackingOptions>
{

    internal InnerConfigurationSetMessageThreadingFactory MessageThreadingFactory { get; set; }

    protected override Humidifier.SES.ConfigurationSetTypes.TrackingOptions Create()
    {
        var trackingOptionsResult = CreateTrackingOptions();
        factoryAction?.Invoke(trackingOptionsResult);

        return trackingOptionsResult;
    }

    private Humidifier.SES.ConfigurationSetTypes.TrackingOptions CreateTrackingOptions()
    {
        var trackingOptionsResult = new Humidifier.SES.ConfigurationSetTypes.TrackingOptions();

        return trackingOptionsResult;
    }
    public override void CreateChildren(Humidifier.SES.ConfigurationSetTypes.TrackingOptions result)
    {
        base.CreateChildren(result);

        result.MessageThreading ??= MessageThreadingFactory?.Build();
    }

} // End Of Class

public static class InnerConfigurationSetTrackingOptionsFactoryExtensions
{
    public static CombinedResult<InnerConfigurationSetTrackingOptionsFactory, InnerConfigurationSetMessageThreadingFactory> WithMessageThreading(this InnerConfigurationSetTrackingOptionsFactory parentFactory, Action<Humidifier.SES.ConfigurationSetTypes.MessageThreading> subFactoryAction = null)
    {
        parentFactory.MessageThreadingFactory = new InnerConfigurationSetMessageThreadingFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.MessageThreadingFactory);
    }

    public static CombinedResult<InnerConfigurationSetTrackingOptionsFactory, T1, InnerConfigurationSetMessageThreadingFactory> WithMessageThreading<T1>(this CombinedResult<InnerConfigurationSetTrackingOptionsFactory, T1> combinedResult, Action<Humidifier.SES.ConfigurationSetTypes.MessageThreading> subFactoryAction = null) => new (combinedResult, combinedResult, WithMessageThreading(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerConfigurationSetTrackingOptionsFactory, InnerConfigurationSetMessageThreadingFactory> WithMessageThreading<T1>(this CombinedResult<T1, InnerConfigurationSetTrackingOptionsFactory> combinedResult, Action<Humidifier.SES.ConfigurationSetTypes.MessageThreading> subFactoryAction = null) => new (combinedResult, combinedResult, WithMessageThreading(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerConfigurationSetTrackingOptionsFactory, T1, T2, InnerConfigurationSetMessageThreadingFactory> WithMessageThreading<T1, T2>(this CombinedResult<InnerConfigurationSetTrackingOptionsFactory, T1, T2> combinedResult, Action<Humidifier.SES.ConfigurationSetTypes.MessageThreading> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithMessageThreading(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerConfigurationSetTrackingOptionsFactory, T2, InnerConfigurationSetMessageThreadingFactory> WithMessageThreading<T1, T2>(this CombinedResult<T1, InnerConfigurationSetTrackingOptionsFactory, T2> combinedResult, Action<Humidifier.SES.ConfigurationSetTypes.MessageThreading> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithMessageThreading(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerConfigurationSetTrackingOptionsFactory, InnerConfigurationSetMessageThreadingFactory> WithMessageThreading<T1, T2>(this CombinedResult<T1, T2, InnerConfigurationSetTrackingOptionsFactory> combinedResult, Action<Humidifier.SES.ConfigurationSetTypes.MessageThreading> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithMessageThreading(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerConfigurationSetTrackingOptionsFactory, T1, T2, T3, InnerConfigurationSetMessageThreadingFactory> WithMessageThreading<T1, T2, T3>(this CombinedResult<InnerConfigurationSetTrackingOptionsFactory, T1, T2, T3> combinedResult, Action<Humidifier.SES.ConfigurationSetTypes.MessageThreading> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithMessageThreading(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerConfigurationSetTrackingOptionsFactory, T2, T3, InnerConfigurationSetMessageThreadingFactory> WithMessageThreading<T1, T2, T3>(this CombinedResult<T1, InnerConfigurationSetTrackingOptionsFactory, T2, T3> combinedResult, Action<Humidifier.SES.ConfigurationSetTypes.MessageThreading> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithMessageThreading(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerConfigurationSetTrackingOptionsFactory, T3, InnerConfigurationSetMessageThreadingFactory> WithMessageThreading<T1, T2, T3>(this CombinedResult<T1, T2, InnerConfigurationSetTrackingOptionsFactory, T3> combinedResult, Action<Humidifier.SES.ConfigurationSetTypes.MessageThreading> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithMessageThreading(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerConfigurationSetTrackingOptionsFactory, InnerConfigurationSetMessageThreadingFactory> WithMessageThreading<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerConfigurationSetTrackingOptionsFactory> combinedResult, Action<Humidifier.SES.ConfigurationSetTypes.MessageThreading> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithMessageThreading(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerConfigurationSetTrackingOptionsFactory, T1, T2, T3, T4, InnerConfigurationSetMessageThreadingFactory> WithMessageThreading<T1, T2, T3, T4>(this CombinedResult<InnerConfigurationSetTrackingOptionsFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.SES.ConfigurationSetTypes.MessageThreading> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithMessageThreading(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerConfigurationSetTrackingOptionsFactory, T2, T3, T4, InnerConfigurationSetMessageThreadingFactory> WithMessageThreading<T1, T2, T3, T4>(this CombinedResult<T1, InnerConfigurationSetTrackingOptionsFactory, T2, T3, T4> combinedResult, Action<Humidifier.SES.ConfigurationSetTypes.MessageThreading> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithMessageThreading(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerConfigurationSetTrackingOptionsFactory, T3, T4, InnerConfigurationSetMessageThreadingFactory> WithMessageThreading<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerConfigurationSetTrackingOptionsFactory, T3, T4> combinedResult, Action<Humidifier.SES.ConfigurationSetTypes.MessageThreading> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithMessageThreading(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerConfigurationSetTrackingOptionsFactory, T4, InnerConfigurationSetMessageThreadingFactory> WithMessageThreading<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerConfigurationSetTrackingOptionsFactory, T4> combinedResult, Action<Humidifier.SES.ConfigurationSetTypes.MessageThreading> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithMessageThreading(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerConfigurationSetTrackingOptionsFactory, InnerConfigurationSetMessageThreadingFactory> WithMessageThreading<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerConfigurationSetTrackingOptionsFactory> combinedResult, Action<Humidifier.SES.ConfigurationSetTypes.MessageThreading> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithMessageThreading(combinedResult.T5, subFactoryAction).T2);
}
