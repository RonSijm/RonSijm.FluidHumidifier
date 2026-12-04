// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.APIPortal;

public class InnerProductApiSelectionConfigurationFactory(Action<Humidifier.APIPortal.ProductTypes.ApiSelectionConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.APIPortal.ProductTypes.ApiSelectionConfiguration>
{

    protected override Humidifier.APIPortal.ProductTypes.ApiSelectionConfiguration Create()
    {
        var apiSelectionConfigurationResult = CreateApiSelectionConfiguration();
        factoryAction?.Invoke(apiSelectionConfigurationResult);

        return apiSelectionConfigurationResult;
    }

    private Humidifier.APIPortal.ProductTypes.ApiSelectionConfiguration CreateApiSelectionConfiguration()
    {
        var apiSelectionConfigurationResult = new Humidifier.APIPortal.ProductTypes.ApiSelectionConfiguration();

        return apiSelectionConfigurationResult;
    }

} // End Of Class

public static class InnerProductApiSelectionConfigurationFactoryExtensions
{
}
