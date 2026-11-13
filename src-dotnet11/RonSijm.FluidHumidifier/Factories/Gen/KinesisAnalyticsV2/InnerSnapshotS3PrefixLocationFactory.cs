// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.KinesisAnalyticsV2;

public class InnerSnapshotS3PrefixLocationFactory(Action<Humidifier.KinesisAnalyticsV2.SnapshotTypes.S3PrefixLocation> factoryAction = null) : SubResourceFactory<Humidifier.KinesisAnalyticsV2.SnapshotTypes.S3PrefixLocation>
{

    protected override Humidifier.KinesisAnalyticsV2.SnapshotTypes.S3PrefixLocation Create()
    {
        var s3PrefixLocationResult = CreateS3PrefixLocation();
        factoryAction?.Invoke(s3PrefixLocationResult);

        return s3PrefixLocationResult;
    }

    private Humidifier.KinesisAnalyticsV2.SnapshotTypes.S3PrefixLocation CreateS3PrefixLocation()
    {
        var s3PrefixLocationResult = new Humidifier.KinesisAnalyticsV2.SnapshotTypes.S3PrefixLocation();

        return s3PrefixLocationResult;
    }

} // End Of Class

public static class InnerSnapshotS3PrefixLocationFactoryExtensions
{
}
