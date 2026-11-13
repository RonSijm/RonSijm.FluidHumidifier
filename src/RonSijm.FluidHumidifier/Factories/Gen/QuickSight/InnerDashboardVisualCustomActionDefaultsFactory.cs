// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.QuickSight;

public class InnerDashboardVisualCustomActionDefaultsFactory(Action<Humidifier.QuickSight.DashboardTypes.VisualCustomActionDefaults> factoryAction = null) : SubResourceFactory<Humidifier.QuickSight.DashboardTypes.VisualCustomActionDefaults>
{

    internal InnerDashboardVisualHighlightOperationFactory HighlightOperationFactory { get; set; }

    protected override Humidifier.QuickSight.DashboardTypes.VisualCustomActionDefaults Create()
    {
        var visualCustomActionDefaultsResult = CreateVisualCustomActionDefaults();
        factoryAction?.Invoke(visualCustomActionDefaultsResult);

        return visualCustomActionDefaultsResult;
    }

    private Humidifier.QuickSight.DashboardTypes.VisualCustomActionDefaults CreateVisualCustomActionDefaults()
    {
        var visualCustomActionDefaultsResult = new Humidifier.QuickSight.DashboardTypes.VisualCustomActionDefaults();

        return visualCustomActionDefaultsResult;
    }
    public override void CreateChildren(Humidifier.QuickSight.DashboardTypes.VisualCustomActionDefaults result)
    {
        base.CreateChildren(result);

        result.HighlightOperation ??= HighlightOperationFactory?.Build();
    }

} // End Of Class

public static class InnerDashboardVisualCustomActionDefaultsFactoryExtensions
{
    public static CombinedResult<InnerDashboardVisualCustomActionDefaultsFactory, InnerDashboardVisualHighlightOperationFactory> WithHighlightOperation(this InnerDashboardVisualCustomActionDefaultsFactory parentFactory, Action<Humidifier.QuickSight.DashboardTypes.VisualHighlightOperation> subFactoryAction = null)
    {
        parentFactory.HighlightOperationFactory = new InnerDashboardVisualHighlightOperationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.HighlightOperationFactory);
    }

    public static CombinedResult<InnerDashboardVisualCustomActionDefaultsFactory, T1, InnerDashboardVisualHighlightOperationFactory> WithHighlightOperation<T1>(this CombinedResult<InnerDashboardVisualCustomActionDefaultsFactory, T1> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualHighlightOperation> subFactoryAction = null) => new (combinedResult, combinedResult, WithHighlightOperation(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerDashboardVisualCustomActionDefaultsFactory, InnerDashboardVisualHighlightOperationFactory> WithHighlightOperation<T1>(this CombinedResult<T1, InnerDashboardVisualCustomActionDefaultsFactory> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualHighlightOperation> subFactoryAction = null) => new (combinedResult, combinedResult, WithHighlightOperation(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerDashboardVisualCustomActionDefaultsFactory, T1, T2, InnerDashboardVisualHighlightOperationFactory> WithHighlightOperation<T1, T2>(this CombinedResult<InnerDashboardVisualCustomActionDefaultsFactory, T1, T2> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualHighlightOperation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithHighlightOperation(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerDashboardVisualCustomActionDefaultsFactory, T2, InnerDashboardVisualHighlightOperationFactory> WithHighlightOperation<T1, T2>(this CombinedResult<T1, InnerDashboardVisualCustomActionDefaultsFactory, T2> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualHighlightOperation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithHighlightOperation(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerDashboardVisualCustomActionDefaultsFactory, InnerDashboardVisualHighlightOperationFactory> WithHighlightOperation<T1, T2>(this CombinedResult<T1, T2, InnerDashboardVisualCustomActionDefaultsFactory> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualHighlightOperation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithHighlightOperation(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerDashboardVisualCustomActionDefaultsFactory, T1, T2, T3, InnerDashboardVisualHighlightOperationFactory> WithHighlightOperation<T1, T2, T3>(this CombinedResult<InnerDashboardVisualCustomActionDefaultsFactory, T1, T2, T3> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualHighlightOperation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithHighlightOperation(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerDashboardVisualCustomActionDefaultsFactory, T2, T3, InnerDashboardVisualHighlightOperationFactory> WithHighlightOperation<T1, T2, T3>(this CombinedResult<T1, InnerDashboardVisualCustomActionDefaultsFactory, T2, T3> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualHighlightOperation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithHighlightOperation(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerDashboardVisualCustomActionDefaultsFactory, T3, InnerDashboardVisualHighlightOperationFactory> WithHighlightOperation<T1, T2, T3>(this CombinedResult<T1, T2, InnerDashboardVisualCustomActionDefaultsFactory, T3> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualHighlightOperation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithHighlightOperation(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerDashboardVisualCustomActionDefaultsFactory, InnerDashboardVisualHighlightOperationFactory> WithHighlightOperation<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerDashboardVisualCustomActionDefaultsFactory> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualHighlightOperation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithHighlightOperation(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerDashboardVisualCustomActionDefaultsFactory, T1, T2, T3, T4, InnerDashboardVisualHighlightOperationFactory> WithHighlightOperation<T1, T2, T3, T4>(this CombinedResult<InnerDashboardVisualCustomActionDefaultsFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualHighlightOperation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithHighlightOperation(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerDashboardVisualCustomActionDefaultsFactory, T2, T3, T4, InnerDashboardVisualHighlightOperationFactory> WithHighlightOperation<T1, T2, T3, T4>(this CombinedResult<T1, InnerDashboardVisualCustomActionDefaultsFactory, T2, T3, T4> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualHighlightOperation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithHighlightOperation(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerDashboardVisualCustomActionDefaultsFactory, T3, T4, InnerDashboardVisualHighlightOperationFactory> WithHighlightOperation<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerDashboardVisualCustomActionDefaultsFactory, T3, T4> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualHighlightOperation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithHighlightOperation(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerDashboardVisualCustomActionDefaultsFactory, T4, InnerDashboardVisualHighlightOperationFactory> WithHighlightOperation<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerDashboardVisualCustomActionDefaultsFactory, T4> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualHighlightOperation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithHighlightOperation(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerDashboardVisualCustomActionDefaultsFactory, InnerDashboardVisualHighlightOperationFactory> WithHighlightOperation<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerDashboardVisualCustomActionDefaultsFactory> combinedResult, Action<Humidifier.QuickSight.DashboardTypes.VisualHighlightOperation> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithHighlightOperation(combinedResult.T5, subFactoryAction).T2);
}
