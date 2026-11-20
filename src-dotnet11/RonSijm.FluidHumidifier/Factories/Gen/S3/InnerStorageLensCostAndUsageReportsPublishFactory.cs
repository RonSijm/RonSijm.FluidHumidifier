// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.S3;

public class InnerStorageLensCostAndUsageReportsPublishFactory(Action<Humidifier.S3.StorageLensTypes.CostAndUsageReportsPublish> factoryAction = null) : SubResourceFactory<Humidifier.S3.StorageLensTypes.CostAndUsageReportsPublish>
{

    internal InnerStorageLensCostAndUsageReportsPrefixLevelFactory PrefixLevelFactory { get; set; }

    protected override Humidifier.S3.StorageLensTypes.CostAndUsageReportsPublish Create()
    {
        var costAndUsageReportsPublishResult = CreateCostAndUsageReportsPublish();
        factoryAction?.Invoke(costAndUsageReportsPublishResult);

        return costAndUsageReportsPublishResult;
    }

    private Humidifier.S3.StorageLensTypes.CostAndUsageReportsPublish CreateCostAndUsageReportsPublish()
    {
        var costAndUsageReportsPublishResult = new Humidifier.S3.StorageLensTypes.CostAndUsageReportsPublish();

        return costAndUsageReportsPublishResult;
    }
    public override void CreateChildren(Humidifier.S3.StorageLensTypes.CostAndUsageReportsPublish result)
    {
        base.CreateChildren(result);

        result.PrefixLevel ??= PrefixLevelFactory?.Build();
    }

} // End Of Class

public static class InnerStorageLensCostAndUsageReportsPublishFactoryExtensions
{
    public static CombinedResult<InnerStorageLensCostAndUsageReportsPublishFactory, InnerStorageLensCostAndUsageReportsPrefixLevelFactory> WithPrefixLevel(this InnerStorageLensCostAndUsageReportsPublishFactory parentFactory, Action<Humidifier.S3.StorageLensTypes.CostAndUsageReportsPrefixLevel> subFactoryAction = null)
    {
        parentFactory.PrefixLevelFactory = new InnerStorageLensCostAndUsageReportsPrefixLevelFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.PrefixLevelFactory);
    }

    public static CombinedResult<InnerStorageLensCostAndUsageReportsPublishFactory, T1, InnerStorageLensCostAndUsageReportsPrefixLevelFactory> WithPrefixLevel<T1>(this CombinedResult<InnerStorageLensCostAndUsageReportsPublishFactory, T1> combinedResult, Action<Humidifier.S3.StorageLensTypes.CostAndUsageReportsPrefixLevel> subFactoryAction = null) => new (combinedResult, combinedResult, WithPrefixLevel(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerStorageLensCostAndUsageReportsPublishFactory, InnerStorageLensCostAndUsageReportsPrefixLevelFactory> WithPrefixLevel<T1>(this CombinedResult<T1, InnerStorageLensCostAndUsageReportsPublishFactory> combinedResult, Action<Humidifier.S3.StorageLensTypes.CostAndUsageReportsPrefixLevel> subFactoryAction = null) => new (combinedResult, combinedResult, WithPrefixLevel(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerStorageLensCostAndUsageReportsPublishFactory, T1, T2, InnerStorageLensCostAndUsageReportsPrefixLevelFactory> WithPrefixLevel<T1, T2>(this CombinedResult<InnerStorageLensCostAndUsageReportsPublishFactory, T1, T2> combinedResult, Action<Humidifier.S3.StorageLensTypes.CostAndUsageReportsPrefixLevel> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithPrefixLevel(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerStorageLensCostAndUsageReportsPublishFactory, T2, InnerStorageLensCostAndUsageReportsPrefixLevelFactory> WithPrefixLevel<T1, T2>(this CombinedResult<T1, InnerStorageLensCostAndUsageReportsPublishFactory, T2> combinedResult, Action<Humidifier.S3.StorageLensTypes.CostAndUsageReportsPrefixLevel> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithPrefixLevel(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerStorageLensCostAndUsageReportsPublishFactory, InnerStorageLensCostAndUsageReportsPrefixLevelFactory> WithPrefixLevel<T1, T2>(this CombinedResult<T1, T2, InnerStorageLensCostAndUsageReportsPublishFactory> combinedResult, Action<Humidifier.S3.StorageLensTypes.CostAndUsageReportsPrefixLevel> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithPrefixLevel(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerStorageLensCostAndUsageReportsPublishFactory, T1, T2, T3, InnerStorageLensCostAndUsageReportsPrefixLevelFactory> WithPrefixLevel<T1, T2, T3>(this CombinedResult<InnerStorageLensCostAndUsageReportsPublishFactory, T1, T2, T3> combinedResult, Action<Humidifier.S3.StorageLensTypes.CostAndUsageReportsPrefixLevel> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithPrefixLevel(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerStorageLensCostAndUsageReportsPublishFactory, T2, T3, InnerStorageLensCostAndUsageReportsPrefixLevelFactory> WithPrefixLevel<T1, T2, T3>(this CombinedResult<T1, InnerStorageLensCostAndUsageReportsPublishFactory, T2, T3> combinedResult, Action<Humidifier.S3.StorageLensTypes.CostAndUsageReportsPrefixLevel> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithPrefixLevel(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerStorageLensCostAndUsageReportsPublishFactory, T3, InnerStorageLensCostAndUsageReportsPrefixLevelFactory> WithPrefixLevel<T1, T2, T3>(this CombinedResult<T1, T2, InnerStorageLensCostAndUsageReportsPublishFactory, T3> combinedResult, Action<Humidifier.S3.StorageLensTypes.CostAndUsageReportsPrefixLevel> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithPrefixLevel(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerStorageLensCostAndUsageReportsPublishFactory, InnerStorageLensCostAndUsageReportsPrefixLevelFactory> WithPrefixLevel<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerStorageLensCostAndUsageReportsPublishFactory> combinedResult, Action<Humidifier.S3.StorageLensTypes.CostAndUsageReportsPrefixLevel> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithPrefixLevel(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerStorageLensCostAndUsageReportsPublishFactory, T1, T2, T3, T4, InnerStorageLensCostAndUsageReportsPrefixLevelFactory> WithPrefixLevel<T1, T2, T3, T4>(this CombinedResult<InnerStorageLensCostAndUsageReportsPublishFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.S3.StorageLensTypes.CostAndUsageReportsPrefixLevel> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPrefixLevel(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerStorageLensCostAndUsageReportsPublishFactory, T2, T3, T4, InnerStorageLensCostAndUsageReportsPrefixLevelFactory> WithPrefixLevel<T1, T2, T3, T4>(this CombinedResult<T1, InnerStorageLensCostAndUsageReportsPublishFactory, T2, T3, T4> combinedResult, Action<Humidifier.S3.StorageLensTypes.CostAndUsageReportsPrefixLevel> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPrefixLevel(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerStorageLensCostAndUsageReportsPublishFactory, T3, T4, InnerStorageLensCostAndUsageReportsPrefixLevelFactory> WithPrefixLevel<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerStorageLensCostAndUsageReportsPublishFactory, T3, T4> combinedResult, Action<Humidifier.S3.StorageLensTypes.CostAndUsageReportsPrefixLevel> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPrefixLevel(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerStorageLensCostAndUsageReportsPublishFactory, T4, InnerStorageLensCostAndUsageReportsPrefixLevelFactory> WithPrefixLevel<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerStorageLensCostAndUsageReportsPublishFactory, T4> combinedResult, Action<Humidifier.S3.StorageLensTypes.CostAndUsageReportsPrefixLevel> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPrefixLevel(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerStorageLensCostAndUsageReportsPublishFactory, InnerStorageLensCostAndUsageReportsPrefixLevelFactory> WithPrefixLevel<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerStorageLensCostAndUsageReportsPublishFactory> combinedResult, Action<Humidifier.S3.StorageLensTypes.CostAndUsageReportsPrefixLevel> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPrefixLevel(combinedResult.T5, subFactoryAction).T2);
}
