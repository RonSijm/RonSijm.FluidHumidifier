// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.APIPortal;

public class InnerOrganizationDiscoveryConfigurationInclusionFiltersFactory(Action<Humidifier.APIPortal.OrganizationDiscoveryConfigurationTypes.InclusionFilters> factoryAction = null) : SubResourceFactory<Humidifier.APIPortal.OrganizationDiscoveryConfigurationTypes.InclusionFilters>
{

    protected override Humidifier.APIPortal.OrganizationDiscoveryConfigurationTypes.InclusionFilters Create()
    {
        var inclusionFiltersResult = CreateInclusionFilters();
        factoryAction?.Invoke(inclusionFiltersResult);

        return inclusionFiltersResult;
    }

    private Humidifier.APIPortal.OrganizationDiscoveryConfigurationTypes.InclusionFilters CreateInclusionFilters()
    {
        var inclusionFiltersResult = new Humidifier.APIPortal.OrganizationDiscoveryConfigurationTypes.InclusionFilters();

        return inclusionFiltersResult;
    }

} // End Of Class

public static class InnerOrganizationDiscoveryConfigurationInclusionFiltersFactoryExtensions
{
}
