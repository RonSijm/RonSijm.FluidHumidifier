// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.QuickSight;

public class InnerTemplateVisualCustomActionDefaultsFactory(Action<Humidifier.QuickSight.TemplateTypes.VisualCustomActionDefaults> factoryAction = null) : SubResourceFactory<Humidifier.QuickSight.TemplateTypes.VisualCustomActionDefaults>
{

    internal InnerTemplateVisualHighlightOperationFactory HighlightOperationFactory { get; set; }

    protected override Humidifier.QuickSight.TemplateTypes.VisualCustomActionDefaults Create()
    {
        var visualCustomActionDefaultsResult = CreateVisualCustomActionDefaults();
        factoryAction?.Invoke(visualCustomActionDefaultsResult);

        return visualCustomActionDefaultsResult;
    }

    private Humidifier.QuickSight.TemplateTypes.VisualCustomActionDefaults CreateVisualCustomActionDefaults()
    {
        var visualCustomActionDefaultsResult = new Humidifier.QuickSight.TemplateTypes.VisualCustomActionDefaults();

        return visualCustomActionDefaultsResult;
    }
    public override void CreateChildren(Humidifier.QuickSight.TemplateTypes.VisualCustomActionDefaults result)
    {
        base.CreateChildren(result);

        result.HighlightOperation ??= HighlightOperationFactory?.Build();
    }

} // End Of Class

public static class InnerTemplateVisualCustomActionDefaultsFactoryExtensions
{
    public static CombinedResult<InnerTemplateVisualCustomActionDefaultsFactory, InnerTemplateVisualHighlightOperationFactory> WithHighlightOperation(this InnerTemplateVisualCustomActionDefaultsFactory parentFactory, Action<Humidifier.QuickSight.TemplateTypes.VisualHighlightOperation> subFactoryAction = null)
    {
        parentFactory.HighlightOperationFactory = new InnerTemplateVisualHighlightOperationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.HighlightOperationFactory);
    }

    public static CombinedResult<InnerTemplateVisualCustomActionDefaultsFactory, T1, InnerTemplateVisualHighlightOperationFactory> WithHighlightOperation<T1>(this CombinedResult<InnerTemplateVisualCustomActionDefaultsFactory, T1> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualHighlightOperation> subFactoryAction = null) => new (combinedResult, combinedResult, WithHighlightOperation(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerTemplateVisualCustomActionDefaultsFactory, InnerTemplateVisualHighlightOperationFactory> WithHighlightOperation<T1>(this CombinedResult<T1, InnerTemplateVisualCustomActionDefaultsFactory> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualHighlightOperation> subFactoryAction = null) => new (combinedResult, combinedResult, WithHighlightOperation(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerTemplateVisualCustomActionDefaultsFactory, T1, T2, InnerTemplateVisualHighlightOperationFactory> WithHighlightOperation<T1, T2>(this CombinedResult<InnerTemplateVisualCustomActionDefaultsFactory, T1, T2> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualHighlightOperation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithHighlightOperation(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerTemplateVisualCustomActionDefaultsFactory, T2, InnerTemplateVisualHighlightOperationFactory> WithHighlightOperation<T1, T2>(this CombinedResult<T1, InnerTemplateVisualCustomActionDefaultsFactory, T2> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualHighlightOperation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithHighlightOperation(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerTemplateVisualCustomActionDefaultsFactory, InnerTemplateVisualHighlightOperationFactory> WithHighlightOperation<T1, T2>(this CombinedResult<T1, T2, InnerTemplateVisualCustomActionDefaultsFactory> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualHighlightOperation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithHighlightOperation(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerTemplateVisualCustomActionDefaultsFactory, T1, T2, T3, InnerTemplateVisualHighlightOperationFactory> WithHighlightOperation<T1, T2, T3>(this CombinedResult<InnerTemplateVisualCustomActionDefaultsFactory, T1, T2, T3> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualHighlightOperation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithHighlightOperation(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerTemplateVisualCustomActionDefaultsFactory, T2, T3, InnerTemplateVisualHighlightOperationFactory> WithHighlightOperation<T1, T2, T3>(this CombinedResult<T1, InnerTemplateVisualCustomActionDefaultsFactory, T2, T3> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualHighlightOperation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithHighlightOperation(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerTemplateVisualCustomActionDefaultsFactory, T3, InnerTemplateVisualHighlightOperationFactory> WithHighlightOperation<T1, T2, T3>(this CombinedResult<T1, T2, InnerTemplateVisualCustomActionDefaultsFactory, T3> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualHighlightOperation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithHighlightOperation(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerTemplateVisualCustomActionDefaultsFactory, InnerTemplateVisualHighlightOperationFactory> WithHighlightOperation<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerTemplateVisualCustomActionDefaultsFactory> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualHighlightOperation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithHighlightOperation(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerTemplateVisualCustomActionDefaultsFactory, T1, T2, T3, T4, InnerTemplateVisualHighlightOperationFactory> WithHighlightOperation<T1, T2, T3, T4>(this CombinedResult<InnerTemplateVisualCustomActionDefaultsFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualHighlightOperation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithHighlightOperation(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerTemplateVisualCustomActionDefaultsFactory, T2, T3, T4, InnerTemplateVisualHighlightOperationFactory> WithHighlightOperation<T1, T2, T3, T4>(this CombinedResult<T1, InnerTemplateVisualCustomActionDefaultsFactory, T2, T3, T4> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualHighlightOperation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithHighlightOperation(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerTemplateVisualCustomActionDefaultsFactory, T3, T4, InnerTemplateVisualHighlightOperationFactory> WithHighlightOperation<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerTemplateVisualCustomActionDefaultsFactory, T3, T4> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualHighlightOperation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithHighlightOperation(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerTemplateVisualCustomActionDefaultsFactory, T4, InnerTemplateVisualHighlightOperationFactory> WithHighlightOperation<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerTemplateVisualCustomActionDefaultsFactory, T4> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualHighlightOperation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithHighlightOperation(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerTemplateVisualCustomActionDefaultsFactory, InnerTemplateVisualHighlightOperationFactory> WithHighlightOperation<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerTemplateVisualCustomActionDefaultsFactory> combinedResult, Action<Humidifier.QuickSight.TemplateTypes.VisualHighlightOperation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithHighlightOperation(combinedResult.T5, subFactoryAction).T2);
}
