// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.EC2;

public class InnerVolumeMultiAvailabilityZoneConfigurationFactory(Action<Humidifier.EC2.VolumeTypes.MultiAvailabilityZoneConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.EC2.VolumeTypes.MultiAvailabilityZoneConfiguration>
{

    protected override Humidifier.EC2.VolumeTypes.MultiAvailabilityZoneConfiguration Create()
    {
        var multiAvailabilityZoneConfigurationResult = CreateMultiAvailabilityZoneConfiguration();
        factoryAction?.Invoke(multiAvailabilityZoneConfigurationResult);

        return multiAvailabilityZoneConfigurationResult;
    }

    private Humidifier.EC2.VolumeTypes.MultiAvailabilityZoneConfiguration CreateMultiAvailabilityZoneConfiguration()
    {
        var multiAvailabilityZoneConfigurationResult = new Humidifier.EC2.VolumeTypes.MultiAvailabilityZoneConfiguration();

        return multiAvailabilityZoneConfigurationResult;
    }

} // End Of Class

public static class InnerVolumeMultiAvailabilityZoneConfigurationFactoryExtensions
{
}
