// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.APIPortal;

public class InnerOrganizationDiscoveryConfigurationExclusionFiltersFactory(Action<Humidifier.APIPortal.OrganizationDiscoveryConfigurationTypes.ExclusionFilters> factoryAction = null) : SubResourceFactory<Humidifier.APIPortal.OrganizationDiscoveryConfigurationTypes.ExclusionFilters>
{

    protected override Humidifier.APIPortal.OrganizationDiscoveryConfigurationTypes.ExclusionFilters Create()
    {
        var exclusionFiltersResult = CreateExclusionFilters();
        factoryAction?.Invoke(exclusionFiltersResult);

        return exclusionFiltersResult;
    }

    private Humidifier.APIPortal.OrganizationDiscoveryConfigurationTypes.ExclusionFilters CreateExclusionFilters()
    {
        var exclusionFiltersResult = new Humidifier.APIPortal.OrganizationDiscoveryConfigurationTypes.ExclusionFilters();

        return exclusionFiltersResult;
    }

} // End Of Class

public static class InnerOrganizationDiscoveryConfigurationExclusionFiltersFactoryExtensions
{
}
