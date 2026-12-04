// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.FSx;

public class InnerVolumeCloneConfigurationFactory(Action<Humidifier.FSx.VolumeTypes.CloneConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.FSx.VolumeTypes.CloneConfiguration>
{

    protected override Humidifier.FSx.VolumeTypes.CloneConfiguration Create()
    {
        var cloneConfigurationResult = CreateCloneConfiguration();
        factoryAction?.Invoke(cloneConfigurationResult);

        return cloneConfigurationResult;
    }

    private Humidifier.FSx.VolumeTypes.CloneConfiguration CreateCloneConfiguration()
    {
        var cloneConfigurationResult = new Humidifier.FSx.VolumeTypes.CloneConfiguration();

        return cloneConfigurationResult;
    }

} // End Of Class

public static class InnerVolumeCloneConfigurationFactoryExtensions
{
}
