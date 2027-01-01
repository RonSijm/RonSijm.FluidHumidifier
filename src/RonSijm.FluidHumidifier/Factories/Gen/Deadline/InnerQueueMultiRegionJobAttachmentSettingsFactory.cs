// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Deadline;

public class InnerQueueMultiRegionJobAttachmentSettingsFactory(Action<Humidifier.Deadline.QueueTypes.MultiRegionJobAttachmentSettings> factoryAction = null) : SubResourceFactory<Humidifier.Deadline.QueueTypes.MultiRegionJobAttachmentSettings>
{

    protected override Humidifier.Deadline.QueueTypes.MultiRegionJobAttachmentSettings Create()
    {
        var multiRegionJobAttachmentSettingsResult = CreateMultiRegionJobAttachmentSettings();
        factoryAction?.Invoke(multiRegionJobAttachmentSettingsResult);

        return multiRegionJobAttachmentSettingsResult;
    }

    private Humidifier.Deadline.QueueTypes.MultiRegionJobAttachmentSettings CreateMultiRegionJobAttachmentSettings()
    {
        var multiRegionJobAttachmentSettingsResult = new Humidifier.Deadline.QueueTypes.MultiRegionJobAttachmentSettings();

        return multiRegionJobAttachmentSettingsResult;
    }

} // End Of Class

public static class InnerQueueMultiRegionJobAttachmentSettingsFactoryExtensions
{
}
