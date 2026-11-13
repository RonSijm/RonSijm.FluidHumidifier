// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.QuickSight;

public class InnerAnalysisVisualMessageConfigurationFactory(Action<Humidifier.QuickSight.AnalysisTypes.VisualMessageConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.QuickSight.AnalysisTypes.VisualMessageConfiguration>
{

    protected override Humidifier.QuickSight.AnalysisTypes.VisualMessageConfiguration Create()
    {
        var visualMessageConfigurationResult = CreateVisualMessageConfiguration();
        factoryAction?.Invoke(visualMessageConfigurationResult);

        return visualMessageConfigurationResult;
    }

    private Humidifier.QuickSight.AnalysisTypes.VisualMessageConfiguration CreateVisualMessageConfiguration()
    {
        var visualMessageConfigurationResult = new Humidifier.QuickSight.AnalysisTypes.VisualMessageConfiguration();

        return visualMessageConfigurationResult;
    }

} // End Of Class

public static class InnerAnalysisVisualMessageConfigurationFactoryExtensions
{
}
