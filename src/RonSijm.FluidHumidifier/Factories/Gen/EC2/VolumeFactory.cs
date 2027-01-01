// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.EC2;

public class VolumeFactory(string resourceName = null, Action<Humidifier.EC2.Volume> factoryAction = null) : ResourceFactory<Humidifier.EC2.Volume>(resourceName)
{

    internal InnerVolumeMultiAvailabilityZoneConfigurationFactory MultiAvailabilityZoneConfigurationFactory { get; set; }

    protected override Humidifier.EC2.Volume Create()
    {
        var volumeResult = CreateVolume();
        factoryAction?.Invoke(volumeResult);

        return volumeResult;
    }

    private Humidifier.EC2.Volume CreateVolume()
    {
        var volumeResult = new Humidifier.EC2.Volume
        {
            GivenName = InputResourceName,
        };

        return volumeResult;
    }
    public override void CreateChildren(Humidifier.EC2.Volume result)
    {
        base.CreateChildren(result);

        result.MultiAvailabilityZoneConfiguration ??= MultiAvailabilityZoneConfigurationFactory?.Build();
    }

} // End Of Class

public static class VolumeFactoryExtensions
{
    public static CombinedResult<VolumeFactory, InnerVolumeMultiAvailabilityZoneConfigurationFactory> WithMultiAvailabilityZoneConfiguration(this VolumeFactory parentFactory, Action<Humidifier.EC2.VolumeTypes.MultiAvailabilityZoneConfiguration> subFactoryAction = null)
    {
        parentFactory.MultiAvailabilityZoneConfigurationFactory = new InnerVolumeMultiAvailabilityZoneConfigurationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.MultiAvailabilityZoneConfigurationFactory);
    }

    public static CombinedResult<VolumeFactory, T1, InnerVolumeMultiAvailabilityZoneConfigurationFactory> WithMultiAvailabilityZoneConfiguration<T1>(this CombinedResult<VolumeFactory, T1> combinedResult, Action<Humidifier.EC2.VolumeTypes.MultiAvailabilityZoneConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithMultiAvailabilityZoneConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, VolumeFactory, InnerVolumeMultiAvailabilityZoneConfigurationFactory> WithMultiAvailabilityZoneConfiguration<T1>(this CombinedResult<T1, VolumeFactory> combinedResult, Action<Humidifier.EC2.VolumeTypes.MultiAvailabilityZoneConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithMultiAvailabilityZoneConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<VolumeFactory, T1, T2, InnerVolumeMultiAvailabilityZoneConfigurationFactory> WithMultiAvailabilityZoneConfiguration<T1, T2>(this CombinedResult<VolumeFactory, T1, T2> combinedResult, Action<Humidifier.EC2.VolumeTypes.MultiAvailabilityZoneConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithMultiAvailabilityZoneConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, VolumeFactory, T2, InnerVolumeMultiAvailabilityZoneConfigurationFactory> WithMultiAvailabilityZoneConfiguration<T1, T2>(this CombinedResult<T1, VolumeFactory, T2> combinedResult, Action<Humidifier.EC2.VolumeTypes.MultiAvailabilityZoneConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithMultiAvailabilityZoneConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, VolumeFactory, InnerVolumeMultiAvailabilityZoneConfigurationFactory> WithMultiAvailabilityZoneConfiguration<T1, T2>(this CombinedResult<T1, T2, VolumeFactory> combinedResult, Action<Humidifier.EC2.VolumeTypes.MultiAvailabilityZoneConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithMultiAvailabilityZoneConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<VolumeFactory, T1, T2, T3, InnerVolumeMultiAvailabilityZoneConfigurationFactory> WithMultiAvailabilityZoneConfiguration<T1, T2, T3>(this CombinedResult<VolumeFactory, T1, T2, T3> combinedResult, Action<Humidifier.EC2.VolumeTypes.MultiAvailabilityZoneConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithMultiAvailabilityZoneConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, VolumeFactory, T2, T3, InnerVolumeMultiAvailabilityZoneConfigurationFactory> WithMultiAvailabilityZoneConfiguration<T1, T2, T3>(this CombinedResult<T1, VolumeFactory, T2, T3> combinedResult, Action<Humidifier.EC2.VolumeTypes.MultiAvailabilityZoneConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithMultiAvailabilityZoneConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, VolumeFactory, T3, InnerVolumeMultiAvailabilityZoneConfigurationFactory> WithMultiAvailabilityZoneConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, VolumeFactory, T3> combinedResult, Action<Humidifier.EC2.VolumeTypes.MultiAvailabilityZoneConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithMultiAvailabilityZoneConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, VolumeFactory, InnerVolumeMultiAvailabilityZoneConfigurationFactory> WithMultiAvailabilityZoneConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, T3, VolumeFactory> combinedResult, Action<Humidifier.EC2.VolumeTypes.MultiAvailabilityZoneConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithMultiAvailabilityZoneConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<VolumeFactory, T1, T2, T3, T4, InnerVolumeMultiAvailabilityZoneConfigurationFactory> WithMultiAvailabilityZoneConfiguration<T1, T2, T3, T4>(this CombinedResult<VolumeFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.EC2.VolumeTypes.MultiAvailabilityZoneConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithMultiAvailabilityZoneConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, VolumeFactory, T2, T3, T4, InnerVolumeMultiAvailabilityZoneConfigurationFactory> WithMultiAvailabilityZoneConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, VolumeFactory, T2, T3, T4> combinedResult, Action<Humidifier.EC2.VolumeTypes.MultiAvailabilityZoneConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithMultiAvailabilityZoneConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, VolumeFactory, T3, T4, InnerVolumeMultiAvailabilityZoneConfigurationFactory> WithMultiAvailabilityZoneConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, VolumeFactory, T3, T4> combinedResult, Action<Humidifier.EC2.VolumeTypes.MultiAvailabilityZoneConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithMultiAvailabilityZoneConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, VolumeFactory, T4, InnerVolumeMultiAvailabilityZoneConfigurationFactory> WithMultiAvailabilityZoneConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, VolumeFactory, T4> combinedResult, Action<Humidifier.EC2.VolumeTypes.MultiAvailabilityZoneConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithMultiAvailabilityZoneConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, VolumeFactory, InnerVolumeMultiAvailabilityZoneConfigurationFactory> WithMultiAvailabilityZoneConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, VolumeFactory> combinedResult, Action<Humidifier.EC2.VolumeTypes.MultiAvailabilityZoneConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithMultiAvailabilityZoneConfiguration(combinedResult.T5, subFactoryAction).T2);
}
