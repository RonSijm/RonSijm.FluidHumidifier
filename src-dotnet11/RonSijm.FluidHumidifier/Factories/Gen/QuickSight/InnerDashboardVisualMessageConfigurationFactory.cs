// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.QuickSight;

public class InnerDashboardVisualMessageConfigurationFactory(Action<Humidifier.QuickSight.DashboardTypes.VisualMessageConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.QuickSight.DashboardTypes.VisualMessageConfiguration>
{

    protected override Humidifier.QuickSight.DashboardTypes.VisualMessageConfiguration Create()
    {
        var visualMessageConfigurationResult = CreateVisualMessageConfiguration();
        factoryAction?.Invoke(visualMessageConfigurationResult);

        return visualMessageConfigurationResult;
    }

    private Humidifier.QuickSight.DashboardTypes.VisualMessageConfiguration CreateVisualMessageConfiguration()
    {
        var visualMessageConfigurationResult = new Humidifier.QuickSight.DashboardTypes.VisualMessageConfiguration();

        return visualMessageConfigurationResult;
    }

} // End Of Class

public static class InnerDashboardVisualMessageConfigurationFactoryExtensions
{
}
