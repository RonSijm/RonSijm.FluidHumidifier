// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.QuickSight;

public class InnerAnalysisVisualHighlightOperationFactory(Action<Humidifier.QuickSight.AnalysisTypes.VisualHighlightOperation> factoryAction = null) : SubResourceFactory<Humidifier.QuickSight.AnalysisTypes.VisualHighlightOperation>
{

    protected override Humidifier.QuickSight.AnalysisTypes.VisualHighlightOperation Create()
    {
        var visualHighlightOperationResult = CreateVisualHighlightOperation();
        factoryAction?.Invoke(visualHighlightOperationResult);

        return visualHighlightOperationResult;
    }

    private Humidifier.QuickSight.AnalysisTypes.VisualHighlightOperation CreateVisualHighlightOperation()
    {
        var visualHighlightOperationResult = new Humidifier.QuickSight.AnalysisTypes.VisualHighlightOperation();

        return visualHighlightOperationResult;
    }

} // End Of Class

public static class InnerAnalysisVisualHighlightOperationFactoryExtensions
{
}
