// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.QuickSight;

public class InnerAnalysisVisualCustomActionDefaultsFactory(Action<Humidifier.QuickSight.AnalysisTypes.VisualCustomActionDefaults> factoryAction = null) : SubResourceFactory<Humidifier.QuickSight.AnalysisTypes.VisualCustomActionDefaults>
{

    internal InnerAnalysisVisualHighlightOperationFactory HighlightOperationFactory { get; set; }

    protected override Humidifier.QuickSight.AnalysisTypes.VisualCustomActionDefaults Create()
    {
        var visualCustomActionDefaultsResult = CreateVisualCustomActionDefaults();
        factoryAction?.Invoke(visualCustomActionDefaultsResult);

        return visualCustomActionDefaultsResult;
    }

    private Humidifier.QuickSight.AnalysisTypes.VisualCustomActionDefaults CreateVisualCustomActionDefaults()
    {
        var visualCustomActionDefaultsResult = new Humidifier.QuickSight.AnalysisTypes.VisualCustomActionDefaults();

        return visualCustomActionDefaultsResult;
    }
    public override void CreateChildren(Humidifier.QuickSight.AnalysisTypes.VisualCustomActionDefaults result)
    {
        base.CreateChildren(result);

        result.HighlightOperation ??= HighlightOperationFactory?.Build();
    }

} // End Of Class

public static class InnerAnalysisVisualCustomActionDefaultsFactoryExtensions
{
    public static CombinedResult<InnerAnalysisVisualCustomActionDefaultsFactory, InnerAnalysisVisualHighlightOperationFactory> WithHighlightOperation(this InnerAnalysisVisualCustomActionDefaultsFactory parentFactory, Action<Humidifier.QuickSight.AnalysisTypes.VisualHighlightOperation> subFactoryAction = null)
    {
        parentFactory.HighlightOperationFactory = new InnerAnalysisVisualHighlightOperationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.HighlightOperationFactory);
    }

    public static CombinedResult<InnerAnalysisVisualCustomActionDefaultsFactory, T1, InnerAnalysisVisualHighlightOperationFactory> WithHighlightOperation<T1>(this CombinedResult<InnerAnalysisVisualCustomActionDefaultsFactory, T1> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualHighlightOperation> subFactoryAction = null) => new (combinedResult, combinedResult, WithHighlightOperation(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAnalysisVisualCustomActionDefaultsFactory, InnerAnalysisVisualHighlightOperationFactory> WithHighlightOperation<T1>(this CombinedResult<T1, InnerAnalysisVisualCustomActionDefaultsFactory> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualHighlightOperation> subFactoryAction = null) => new (combinedResult, combinedResult, WithHighlightOperation(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerAnalysisVisualCustomActionDefaultsFactory, T1, T2, InnerAnalysisVisualHighlightOperationFactory> WithHighlightOperation<T1, T2>(this CombinedResult<InnerAnalysisVisualCustomActionDefaultsFactory, T1, T2> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualHighlightOperation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithHighlightOperation(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAnalysisVisualCustomActionDefaultsFactory, T2, InnerAnalysisVisualHighlightOperationFactory> WithHighlightOperation<T1, T2>(this CombinedResult<T1, InnerAnalysisVisualCustomActionDefaultsFactory, T2> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualHighlightOperation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithHighlightOperation(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAnalysisVisualCustomActionDefaultsFactory, InnerAnalysisVisualHighlightOperationFactory> WithHighlightOperation<T1, T2>(this CombinedResult<T1, T2, InnerAnalysisVisualCustomActionDefaultsFactory> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualHighlightOperation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithHighlightOperation(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerAnalysisVisualCustomActionDefaultsFactory, T1, T2, T3, InnerAnalysisVisualHighlightOperationFactory> WithHighlightOperation<T1, T2, T3>(this CombinedResult<InnerAnalysisVisualCustomActionDefaultsFactory, T1, T2, T3> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualHighlightOperation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithHighlightOperation(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAnalysisVisualCustomActionDefaultsFactory, T2, T3, InnerAnalysisVisualHighlightOperationFactory> WithHighlightOperation<T1, T2, T3>(this CombinedResult<T1, InnerAnalysisVisualCustomActionDefaultsFactory, T2, T3> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualHighlightOperation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithHighlightOperation(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAnalysisVisualCustomActionDefaultsFactory, T3, InnerAnalysisVisualHighlightOperationFactory> WithHighlightOperation<T1, T2, T3>(this CombinedResult<T1, T2, InnerAnalysisVisualCustomActionDefaultsFactory, T3> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualHighlightOperation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithHighlightOperation(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAnalysisVisualCustomActionDefaultsFactory, InnerAnalysisVisualHighlightOperationFactory> WithHighlightOperation<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerAnalysisVisualCustomActionDefaultsFactory> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualHighlightOperation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithHighlightOperation(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerAnalysisVisualCustomActionDefaultsFactory, T1, T2, T3, T4, InnerAnalysisVisualHighlightOperationFactory> WithHighlightOperation<T1, T2, T3, T4>(this CombinedResult<InnerAnalysisVisualCustomActionDefaultsFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualHighlightOperation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithHighlightOperation(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerAnalysisVisualCustomActionDefaultsFactory, T2, T3, T4, InnerAnalysisVisualHighlightOperationFactory> WithHighlightOperation<T1, T2, T3, T4>(this CombinedResult<T1, InnerAnalysisVisualCustomActionDefaultsFactory, T2, T3, T4> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualHighlightOperation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithHighlightOperation(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerAnalysisVisualCustomActionDefaultsFactory, T3, T4, InnerAnalysisVisualHighlightOperationFactory> WithHighlightOperation<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerAnalysisVisualCustomActionDefaultsFactory, T3, T4> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualHighlightOperation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithHighlightOperation(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerAnalysisVisualCustomActionDefaultsFactory, T4, InnerAnalysisVisualHighlightOperationFactory> WithHighlightOperation<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerAnalysisVisualCustomActionDefaultsFactory, T4> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualHighlightOperation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithHighlightOperation(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerAnalysisVisualCustomActionDefaultsFactory, InnerAnalysisVisualHighlightOperationFactory> WithHighlightOperation<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerAnalysisVisualCustomActionDefaultsFactory> combinedResult, Action<Humidifier.QuickSight.AnalysisTypes.VisualHighlightOperation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithHighlightOperation(combinedResult.T5, subFactoryAction).T2);
}
