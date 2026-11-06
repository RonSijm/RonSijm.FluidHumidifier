// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.EMR;

public class InnerClusterCloudWatchLogConfigurationFactory(Action<Humidifier.EMR.ClusterTypes.CloudWatchLogConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.EMR.ClusterTypes.CloudWatchLogConfiguration>
{

    protected override Humidifier.EMR.ClusterTypes.CloudWatchLogConfiguration Create()
    {
        var cloudWatchLogConfigurationResult = CreateCloudWatchLogConfiguration();
        factoryAction?.Invoke(cloudWatchLogConfigurationResult);

        return cloudWatchLogConfigurationResult;
    }

    private Humidifier.EMR.ClusterTypes.CloudWatchLogConfiguration CreateCloudWatchLogConfiguration()
    {
        var cloudWatchLogConfigurationResult = new Humidifier.EMR.ClusterTypes.CloudWatchLogConfiguration();

        return cloudWatchLogConfigurationResult;
    }

} // End Of Class

public static class InnerClusterCloudWatchLogConfigurationFactoryExtensions
{
}
