// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.S3;

public class InnerStorageLensCostAndUsageReportsPrefixLevelFactory(Action<Humidifier.S3.StorageLensTypes.CostAndUsageReportsPrefixLevel> factoryAction = null) : SubResourceFactory<Humidifier.S3.StorageLensTypes.CostAndUsageReportsPrefixLevel>
{

    internal InnerStorageLensCostAndUsageReportsSelectionCriteriaFactory SelectionCriteriaFactory { get; set; }

    protected override Humidifier.S3.StorageLensTypes.CostAndUsageReportsPrefixLevel Create()
    {
        var costAndUsageReportsPrefixLevelResult = CreateCostAndUsageReportsPrefixLevel();
        factoryAction?.Invoke(costAndUsageReportsPrefixLevelResult);

        return costAndUsageReportsPrefixLevelResult;
    }

    private Humidifier.S3.StorageLensTypes.CostAndUsageReportsPrefixLevel CreateCostAndUsageReportsPrefixLevel()
    {
        var costAndUsageReportsPrefixLevelResult = new Humidifier.S3.StorageLensTypes.CostAndUsageReportsPrefixLevel();

        return costAndUsageReportsPrefixLevelResult;
    }
    public override void CreateChildren(Humidifier.S3.StorageLensTypes.CostAndUsageReportsPrefixLevel result)
    {
        base.CreateChildren(result);

        result.SelectionCriteria ??= SelectionCriteriaFactory?.Build();
    }

} // End Of Class

public static class InnerStorageLensCostAndUsageReportsPrefixLevelFactoryExtensions
{
    public static CombinedResult<InnerStorageLensCostAndUsageReportsPrefixLevelFactory, InnerStorageLensCostAndUsageReportsSelectionCriteriaFactory> WithSelectionCriteria(this InnerStorageLensCostAndUsageReportsPrefixLevelFactory parentFactory, Action<Humidifier.S3.StorageLensTypes.CostAndUsageReportsSelectionCriteria> subFactoryAction = null)
    {
        parentFactory.SelectionCriteriaFactory = new InnerStorageLensCostAndUsageReportsSelectionCriteriaFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.SelectionCriteriaFactory);
    }

    public static CombinedResult<InnerStorageLensCostAndUsageReportsPrefixLevelFactory, T1, InnerStorageLensCostAndUsageReportsSelectionCriteriaFactory> WithSelectionCriteria<T1>(this CombinedResult<InnerStorageLensCostAndUsageReportsPrefixLevelFactory, T1> combinedResult, Action<Humidifier.S3.StorageLensTypes.CostAndUsageReportsSelectionCriteria> subFactoryAction = null) => new (combinedResult, combinedResult, WithSelectionCriteria(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerStorageLensCostAndUsageReportsPrefixLevelFactory, InnerStorageLensCostAndUsageReportsSelectionCriteriaFactory> WithSelectionCriteria<T1>(this CombinedResult<T1, InnerStorageLensCostAndUsageReportsPrefixLevelFactory> combinedResult, Action<Humidifier.S3.StorageLensTypes.CostAndUsageReportsSelectionCriteria> subFactoryAction = null) => new (combinedResult, combinedResult, WithSelectionCriteria(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerStorageLensCostAndUsageReportsPrefixLevelFactory, T1, T2, InnerStorageLensCostAndUsageReportsSelectionCriteriaFactory> WithSelectionCriteria<T1, T2>(this CombinedResult<InnerStorageLensCostAndUsageReportsPrefixLevelFactory, T1, T2> combinedResult, Action<Humidifier.S3.StorageLensTypes.CostAndUsageReportsSelectionCriteria> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithSelectionCriteria(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerStorageLensCostAndUsageReportsPrefixLevelFactory, T2, InnerStorageLensCostAndUsageReportsSelectionCriteriaFactory> WithSelectionCriteria<T1, T2>(this CombinedResult<T1, InnerStorageLensCostAndUsageReportsPrefixLevelFactory, T2> combinedResult, Action<Humidifier.S3.StorageLensTypes.CostAndUsageReportsSelectionCriteria> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithSelectionCriteria(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerStorageLensCostAndUsageReportsPrefixLevelFactory, InnerStorageLensCostAndUsageReportsSelectionCriteriaFactory> WithSelectionCriteria<T1, T2>(this CombinedResult<T1, T2, InnerStorageLensCostAndUsageReportsPrefixLevelFactory> combinedResult, Action<Humidifier.S3.StorageLensTypes.CostAndUsageReportsSelectionCriteria> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithSelectionCriteria(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerStorageLensCostAndUsageReportsPrefixLevelFactory, T1, T2, T3, InnerStorageLensCostAndUsageReportsSelectionCriteriaFactory> WithSelectionCriteria<T1, T2, T3>(this CombinedResult<InnerStorageLensCostAndUsageReportsPrefixLevelFactory, T1, T2, T3> combinedResult, Action<Humidifier.S3.StorageLensTypes.CostAndUsageReportsSelectionCriteria> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSelectionCriteria(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerStorageLensCostAndUsageReportsPrefixLevelFactory, T2, T3, InnerStorageLensCostAndUsageReportsSelectionCriteriaFactory> WithSelectionCriteria<T1, T2, T3>(this CombinedResult<T1, InnerStorageLensCostAndUsageReportsPrefixLevelFactory, T2, T3> combinedResult, Action<Humidifier.S3.StorageLensTypes.CostAndUsageReportsSelectionCriteria> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSelectionCriteria(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerStorageLensCostAndUsageReportsPrefixLevelFactory, T3, InnerStorageLensCostAndUsageReportsSelectionCriteriaFactory> WithSelectionCriteria<T1, T2, T3>(this CombinedResult<T1, T2, InnerStorageLensCostAndUsageReportsPrefixLevelFactory, T3> combinedResult, Action<Humidifier.S3.StorageLensTypes.CostAndUsageReportsSelectionCriteria> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSelectionCriteria(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerStorageLensCostAndUsageReportsPrefixLevelFactory, InnerStorageLensCostAndUsageReportsSelectionCriteriaFactory> WithSelectionCriteria<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerStorageLensCostAndUsageReportsPrefixLevelFactory> combinedResult, Action<Humidifier.S3.StorageLensTypes.CostAndUsageReportsSelectionCriteria> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSelectionCriteria(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerStorageLensCostAndUsageReportsPrefixLevelFactory, T1, T2, T3, T4, InnerStorageLensCostAndUsageReportsSelectionCriteriaFactory> WithSelectionCriteria<T1, T2, T3, T4>(this CombinedResult<InnerStorageLensCostAndUsageReportsPrefixLevelFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.S3.StorageLensTypes.CostAndUsageReportsSelectionCriteria> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSelectionCriteria(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerStorageLensCostAndUsageReportsPrefixLevelFactory, T2, T3, T4, InnerStorageLensCostAndUsageReportsSelectionCriteriaFactory> WithSelectionCriteria<T1, T2, T3, T4>(this CombinedResult<T1, InnerStorageLensCostAndUsageReportsPrefixLevelFactory, T2, T3, T4> combinedResult, Action<Humidifier.S3.StorageLensTypes.CostAndUsageReportsSelectionCriteria> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSelectionCriteria(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerStorageLensCostAndUsageReportsPrefixLevelFactory, T3, T4, InnerStorageLensCostAndUsageReportsSelectionCriteriaFactory> WithSelectionCriteria<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerStorageLensCostAndUsageReportsPrefixLevelFactory, T3, T4> combinedResult, Action<Humidifier.S3.StorageLensTypes.CostAndUsageReportsSelectionCriteria> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSelectionCriteria(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerStorageLensCostAndUsageReportsPrefixLevelFactory, T4, InnerStorageLensCostAndUsageReportsSelectionCriteriaFactory> WithSelectionCriteria<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerStorageLensCostAndUsageReportsPrefixLevelFactory, T4> combinedResult, Action<Humidifier.S3.StorageLensTypes.CostAndUsageReportsSelectionCriteria> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSelectionCriteria(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerStorageLensCostAndUsageReportsPrefixLevelFactory, InnerStorageLensCostAndUsageReportsSelectionCriteriaFactory> WithSelectionCriteria<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerStorageLensCostAndUsageReportsPrefixLevelFactory> combinedResult, Action<Humidifier.S3.StorageLensTypes.CostAndUsageReportsSelectionCriteria> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSelectionCriteria(combinedResult.T5, subFactoryAction).T2);
}
