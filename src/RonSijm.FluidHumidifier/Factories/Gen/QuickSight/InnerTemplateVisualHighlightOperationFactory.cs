// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.QuickSight;

public class InnerTemplateVisualHighlightOperationFactory(Action<Humidifier.QuickSight.TemplateTypes.VisualHighlightOperation> factoryAction = null) : SubResourceFactory<Humidifier.QuickSight.TemplateTypes.VisualHighlightOperation>
{

    protected override Humidifier.QuickSight.TemplateTypes.VisualHighlightOperation Create()
    {
        var visualHighlightOperationResult = CreateVisualHighlightOperation();
        factoryAction?.Invoke(visualHighlightOperationResult);

        return visualHighlightOperationResult;
    }

    private Humidifier.QuickSight.TemplateTypes.VisualHighlightOperation CreateVisualHighlightOperation()
    {
        var visualHighlightOperationResult = new Humidifier.QuickSight.TemplateTypes.VisualHighlightOperation();

        return visualHighlightOperationResult;
    }

} // End Of Class

public static class InnerTemplateVisualHighlightOperationFactoryExtensions
{
}
