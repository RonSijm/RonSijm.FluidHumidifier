// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.S3Tables;

public class InnerStorageLensCloudWatchMetricsFactory(Action<Humidifier.S3Tables.StorageLensTypes.CloudWatchMetrics> factoryAction = null) : SubResourceFactory<Humidifier.S3Tables.StorageLensTypes.CloudWatchMetrics>
{

    protected override Humidifier.S3Tables.StorageLensTypes.CloudWatchMetrics Create()
    {
        var cloudWatchMetricsResult = CreateCloudWatchMetrics();
        factoryAction?.Invoke(cloudWatchMetricsResult);

        return cloudWatchMetricsResult;
    }

    private Humidifier.S3Tables.StorageLensTypes.CloudWatchMetrics CreateCloudWatchMetrics()
    {
        var cloudWatchMetricsResult = new Humidifier.S3Tables.StorageLensTypes.CloudWatchMetrics();

        return cloudWatchMetricsResult;
    }

} // End Of Class

public static class InnerStorageLensCloudWatchMetricsFactoryExtensions
{
}
