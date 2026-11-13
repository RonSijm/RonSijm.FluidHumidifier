// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.QuickSight;

public class InnerTemplateVisualMessageConfigurationFactory(Action<Humidifier.QuickSight.TemplateTypes.VisualMessageConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.QuickSight.TemplateTypes.VisualMessageConfiguration>
{

    protected override Humidifier.QuickSight.TemplateTypes.VisualMessageConfiguration Create()
    {
        var visualMessageConfigurationResult = CreateVisualMessageConfiguration();
        factoryAction?.Invoke(visualMessageConfigurationResult);

        return visualMessageConfigurationResult;
    }

    private Humidifier.QuickSight.TemplateTypes.VisualMessageConfiguration CreateVisualMessageConfiguration()
    {
        var visualMessageConfigurationResult = new Humidifier.QuickSight.TemplateTypes.VisualMessageConfiguration();

        return visualMessageConfigurationResult;
    }

} // End Of Class

public static class InnerTemplateVisualMessageConfigurationFactoryExtensions
{
}
