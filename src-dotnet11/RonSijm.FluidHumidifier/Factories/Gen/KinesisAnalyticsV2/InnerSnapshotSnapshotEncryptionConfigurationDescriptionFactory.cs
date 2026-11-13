// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.KinesisAnalyticsV2;

public class InnerSnapshotSnapshotEncryptionConfigurationDescriptionFactory(Action<Humidifier.KinesisAnalyticsV2.SnapshotTypes.SnapshotEncryptionConfigurationDescription> factoryAction = null) : SubResourceFactory<Humidifier.KinesisAnalyticsV2.SnapshotTypes.SnapshotEncryptionConfigurationDescription>
{

    protected override Humidifier.KinesisAnalyticsV2.SnapshotTypes.SnapshotEncryptionConfigurationDescription Create()
    {
        var snapshotEncryptionConfigurationDescriptionResult = CreateSnapshotEncryptionConfigurationDescription();
        factoryAction?.Invoke(snapshotEncryptionConfigurationDescriptionResult);

        return snapshotEncryptionConfigurationDescriptionResult;
    }

    private Humidifier.KinesisAnalyticsV2.SnapshotTypes.SnapshotEncryptionConfigurationDescription CreateSnapshotEncryptionConfigurationDescription()
    {
        var snapshotEncryptionConfigurationDescriptionResult = new Humidifier.KinesisAnalyticsV2.SnapshotTypes.SnapshotEncryptionConfigurationDescription();

        return snapshotEncryptionConfigurationDescriptionResult;
    }

} // End Of Class

public static class InnerSnapshotSnapshotEncryptionConfigurationDescriptionFactoryExtensions
{
}
