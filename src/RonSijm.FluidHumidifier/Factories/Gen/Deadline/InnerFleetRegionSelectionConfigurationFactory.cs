// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Deadline;

public class InnerFleetRegionSelectionConfigurationFactory(Action<Humidifier.Deadline.FleetTypes.RegionSelectionConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.Deadline.FleetTypes.RegionSelectionConfiguration>
{

    protected override Humidifier.Deadline.FleetTypes.RegionSelectionConfiguration Create()
    {
        var regionSelectionConfigurationResult = CreateRegionSelectionConfiguration();
        factoryAction?.Invoke(regionSelectionConfigurationResult);

        return regionSelectionConfigurationResult;
    }

    private Humidifier.Deadline.FleetTypes.RegionSelectionConfiguration CreateRegionSelectionConfiguration()
    {
        var regionSelectionConfigurationResult = new Humidifier.Deadline.FleetTypes.RegionSelectionConfiguration();

        return regionSelectionConfigurationResult;
    }

} // End Of Class

public static class InnerFleetRegionSelectionConfigurationFactoryExtensions
{
}
