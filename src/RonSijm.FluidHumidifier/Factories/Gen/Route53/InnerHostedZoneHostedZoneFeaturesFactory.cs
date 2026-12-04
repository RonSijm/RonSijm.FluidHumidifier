// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Route53;

public class InnerHostedZoneHostedZoneFeaturesFactory(Action<Humidifier.Route53.HostedZoneTypes.HostedZoneFeatures> factoryAction = null) : SubResourceFactory<Humidifier.Route53.HostedZoneTypes.HostedZoneFeatures>
{

    internal InnerHostedZoneChangeHistoryFactory ChangeHistoryFactory { get; set; }

    protected override Humidifier.Route53.HostedZoneTypes.HostedZoneFeatures Create()
    {
        var hostedZoneFeaturesResult = CreateHostedZoneFeatures();
        factoryAction?.Invoke(hostedZoneFeaturesResult);

        return hostedZoneFeaturesResult;
    }

    private Humidifier.Route53.HostedZoneTypes.HostedZoneFeatures CreateHostedZoneFeatures()
    {
        var hostedZoneFeaturesResult = new Humidifier.Route53.HostedZoneTypes.HostedZoneFeatures();

        return hostedZoneFeaturesResult;
    }
    public override void CreateChildren(Humidifier.Route53.HostedZoneTypes.HostedZoneFeatures result)
    {
        base.CreateChildren(result);

        result.ChangeHistory ??= ChangeHistoryFactory?.Build();
    }

} // End Of Class

public static class InnerHostedZoneHostedZoneFeaturesFactoryExtensions
{
    public static CombinedResult<InnerHostedZoneHostedZoneFeaturesFactory, InnerHostedZoneChangeHistoryFactory> WithChangeHistory(this InnerHostedZoneHostedZoneFeaturesFactory parentFactory, Action<Humidifier.Route53.HostedZoneTypes.ChangeHistory> subFactoryAction = null)
    {
        parentFactory.ChangeHistoryFactory = new InnerHostedZoneChangeHistoryFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.ChangeHistoryFactory);
    }

    public static CombinedResult<InnerHostedZoneHostedZoneFeaturesFactory, T1, InnerHostedZoneChangeHistoryFactory> WithChangeHistory<T1>(this CombinedResult<InnerHostedZoneHostedZoneFeaturesFactory, T1> combinedResult, Action<Humidifier.Route53.HostedZoneTypes.ChangeHistory> subFactoryAction = null) => new (combinedResult, combinedResult, WithChangeHistory(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerHostedZoneHostedZoneFeaturesFactory, InnerHostedZoneChangeHistoryFactory> WithChangeHistory<T1>(this CombinedResult<T1, InnerHostedZoneHostedZoneFeaturesFactory> combinedResult, Action<Humidifier.Route53.HostedZoneTypes.ChangeHistory> subFactoryAction = null) => new (combinedResult, combinedResult, WithChangeHistory(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerHostedZoneHostedZoneFeaturesFactory, T1, T2, InnerHostedZoneChangeHistoryFactory> WithChangeHistory<T1, T2>(this CombinedResult<InnerHostedZoneHostedZoneFeaturesFactory, T1, T2> combinedResult, Action<Humidifier.Route53.HostedZoneTypes.ChangeHistory> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithChangeHistory(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerHostedZoneHostedZoneFeaturesFactory, T2, InnerHostedZoneChangeHistoryFactory> WithChangeHistory<T1, T2>(this CombinedResult<T1, InnerHostedZoneHostedZoneFeaturesFactory, T2> combinedResult, Action<Humidifier.Route53.HostedZoneTypes.ChangeHistory> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithChangeHistory(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerHostedZoneHostedZoneFeaturesFactory, InnerHostedZoneChangeHistoryFactory> WithChangeHistory<T1, T2>(this CombinedResult<T1, T2, InnerHostedZoneHostedZoneFeaturesFactory> combinedResult, Action<Humidifier.Route53.HostedZoneTypes.ChangeHistory> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithChangeHistory(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerHostedZoneHostedZoneFeaturesFactory, T1, T2, T3, InnerHostedZoneChangeHistoryFactory> WithChangeHistory<T1, T2, T3>(this CombinedResult<InnerHostedZoneHostedZoneFeaturesFactory, T1, T2, T3> combinedResult, Action<Humidifier.Route53.HostedZoneTypes.ChangeHistory> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithChangeHistory(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerHostedZoneHostedZoneFeaturesFactory, T2, T3, InnerHostedZoneChangeHistoryFactory> WithChangeHistory<T1, T2, T3>(this CombinedResult<T1, InnerHostedZoneHostedZoneFeaturesFactory, T2, T3> combinedResult, Action<Humidifier.Route53.HostedZoneTypes.ChangeHistory> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithChangeHistory(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerHostedZoneHostedZoneFeaturesFactory, T3, InnerHostedZoneChangeHistoryFactory> WithChangeHistory<T1, T2, T3>(this CombinedResult<T1, T2, InnerHostedZoneHostedZoneFeaturesFactory, T3> combinedResult, Action<Humidifier.Route53.HostedZoneTypes.ChangeHistory> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithChangeHistory(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerHostedZoneHostedZoneFeaturesFactory, InnerHostedZoneChangeHistoryFactory> WithChangeHistory<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerHostedZoneHostedZoneFeaturesFactory> combinedResult, Action<Humidifier.Route53.HostedZoneTypes.ChangeHistory> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithChangeHistory(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerHostedZoneHostedZoneFeaturesFactory, T1, T2, T3, T4, InnerHostedZoneChangeHistoryFactory> WithChangeHistory<T1, T2, T3, T4>(this CombinedResult<InnerHostedZoneHostedZoneFeaturesFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.Route53.HostedZoneTypes.ChangeHistory> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithChangeHistory(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerHostedZoneHostedZoneFeaturesFactory, T2, T3, T4, InnerHostedZoneChangeHistoryFactory> WithChangeHistory<T1, T2, T3, T4>(this CombinedResult<T1, InnerHostedZoneHostedZoneFeaturesFactory, T2, T3, T4> combinedResult, Action<Humidifier.Route53.HostedZoneTypes.ChangeHistory> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithChangeHistory(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerHostedZoneHostedZoneFeaturesFactory, T3, T4, InnerHostedZoneChangeHistoryFactory> WithChangeHistory<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerHostedZoneHostedZoneFeaturesFactory, T3, T4> combinedResult, Action<Humidifier.Route53.HostedZoneTypes.ChangeHistory> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithChangeHistory(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerHostedZoneHostedZoneFeaturesFactory, T4, InnerHostedZoneChangeHistoryFactory> WithChangeHistory<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerHostedZoneHostedZoneFeaturesFactory, T4> combinedResult, Action<Humidifier.Route53.HostedZoneTypes.ChangeHistory> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithChangeHistory(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerHostedZoneHostedZoneFeaturesFactory, InnerHostedZoneChangeHistoryFactory> WithChangeHistory<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerHostedZoneHostedZoneFeaturesFactory> combinedResult, Action<Humidifier.Route53.HostedZoneTypes.ChangeHistory> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithChangeHistory(combinedResult.T5, subFactoryAction).T2);
}
