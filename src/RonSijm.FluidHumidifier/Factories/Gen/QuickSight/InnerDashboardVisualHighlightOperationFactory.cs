// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.QuickSight;

public class InnerDashboardVisualHighlightOperationFactory(Action<Humidifier.QuickSight.DashboardTypes.VisualHighlightOperation> factoryAction = null) : SubResourceFactory<Humidifier.QuickSight.DashboardTypes.VisualHighlightOperation>
{

    protected override Humidifier.QuickSight.DashboardTypes.VisualHighlightOperation Create()
    {
        var visualHighlightOperationResult = CreateVisualHighlightOperation();
        factoryAction?.Invoke(visualHighlightOperationResult);

        return visualHighlightOperationResult;
    }

    private Humidifier.QuickSight.DashboardTypes.VisualHighlightOperation CreateVisualHighlightOperation()
    {
        var visualHighlightOperationResult = new Humidifier.QuickSight.DashboardTypes.VisualHighlightOperation();

        return visualHighlightOperationResult;
    }

} // End Of Class

public static class InnerDashboardVisualHighlightOperationFactoryExtensions
{
}
