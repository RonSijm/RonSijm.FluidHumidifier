// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Deadline;

public class InnerQueueJobAttachmentSettingsFactory(Action<Humidifier.Deadline.QueueTypes.JobAttachmentSettings> factoryAction = null) : SubResourceFactory<Humidifier.Deadline.QueueTypes.JobAttachmentSettings>
{

    internal InnerQueueMultiRegionJobAttachmentSettingsFactory MultiRegionSettingsFactory { get; set; }

    protected override Humidifier.Deadline.QueueTypes.JobAttachmentSettings Create()
    {
        var jobAttachmentSettingsResult = CreateJobAttachmentSettings();
        factoryAction?.Invoke(jobAttachmentSettingsResult);

        return jobAttachmentSettingsResult;
    }

    private Humidifier.Deadline.QueueTypes.JobAttachmentSettings CreateJobAttachmentSettings()
    {
        var jobAttachmentSettingsResult = new Humidifier.Deadline.QueueTypes.JobAttachmentSettings();

        return jobAttachmentSettingsResult;
    }
    public override void CreateChildren(Humidifier.Deadline.QueueTypes.JobAttachmentSettings result)
    {
        base.CreateChildren(result);

        result.MultiRegionSettings ??= MultiRegionSettingsFactory?.Build();
    }

} // End Of Class

public static class InnerQueueJobAttachmentSettingsFactoryExtensions
{
    public static CombinedResult<InnerQueueJobAttachmentSettingsFactory, InnerQueueMultiRegionJobAttachmentSettingsFactory> WithMultiRegionSettings(this InnerQueueJobAttachmentSettingsFactory parentFactory, Action<Humidifier.Deadline.QueueTypes.MultiRegionJobAttachmentSettings> subFactoryAction = null)
    {
        parentFactory.MultiRegionSettingsFactory = new InnerQueueMultiRegionJobAttachmentSettingsFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.MultiRegionSettingsFactory);
    }

    public static CombinedResult<InnerQueueJobAttachmentSettingsFactory, T1, InnerQueueMultiRegionJobAttachmentSettingsFactory> WithMultiRegionSettings<T1>(this CombinedResult<InnerQueueJobAttachmentSettingsFactory, T1> combinedResult, Action<Humidifier.Deadline.QueueTypes.MultiRegionJobAttachmentSettings> subFactoryAction = null) => new (combinedResult, combinedResult, WithMultiRegionSettings(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerQueueJobAttachmentSettingsFactory, InnerQueueMultiRegionJobAttachmentSettingsFactory> WithMultiRegionSettings<T1>(this CombinedResult<T1, InnerQueueJobAttachmentSettingsFactory> combinedResult, Action<Humidifier.Deadline.QueueTypes.MultiRegionJobAttachmentSettings> subFactoryAction = null) => new (combinedResult, combinedResult, WithMultiRegionSettings(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerQueueJobAttachmentSettingsFactory, T1, T2, InnerQueueMultiRegionJobAttachmentSettingsFactory> WithMultiRegionSettings<T1, T2>(this CombinedResult<InnerQueueJobAttachmentSettingsFactory, T1, T2> combinedResult, Action<Humidifier.Deadline.QueueTypes.MultiRegionJobAttachmentSettings> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithMultiRegionSettings(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerQueueJobAttachmentSettingsFactory, T2, InnerQueueMultiRegionJobAttachmentSettingsFactory> WithMultiRegionSettings<T1, T2>(this CombinedResult<T1, InnerQueueJobAttachmentSettingsFactory, T2> combinedResult, Action<Humidifier.Deadline.QueueTypes.MultiRegionJobAttachmentSettings> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithMultiRegionSettings(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerQueueJobAttachmentSettingsFactory, InnerQueueMultiRegionJobAttachmentSettingsFactory> WithMultiRegionSettings<T1, T2>(this CombinedResult<T1, T2, InnerQueueJobAttachmentSettingsFactory> combinedResult, Action<Humidifier.Deadline.QueueTypes.MultiRegionJobAttachmentSettings> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithMultiRegionSettings(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerQueueJobAttachmentSettingsFactory, T1, T2, T3, InnerQueueMultiRegionJobAttachmentSettingsFactory> WithMultiRegionSettings<T1, T2, T3>(this CombinedResult<InnerQueueJobAttachmentSettingsFactory, T1, T2, T3> combinedResult, Action<Humidifier.Deadline.QueueTypes.MultiRegionJobAttachmentSettings> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithMultiRegionSettings(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerQueueJobAttachmentSettingsFactory, T2, T3, InnerQueueMultiRegionJobAttachmentSettingsFactory> WithMultiRegionSettings<T1, T2, T3>(this CombinedResult<T1, InnerQueueJobAttachmentSettingsFactory, T2, T3> combinedResult, Action<Humidifier.Deadline.QueueTypes.MultiRegionJobAttachmentSettings> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithMultiRegionSettings(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerQueueJobAttachmentSettingsFactory, T3, InnerQueueMultiRegionJobAttachmentSettingsFactory> WithMultiRegionSettings<T1, T2, T3>(this CombinedResult<T1, T2, InnerQueueJobAttachmentSettingsFactory, T3> combinedResult, Action<Humidifier.Deadline.QueueTypes.MultiRegionJobAttachmentSettings> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithMultiRegionSettings(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerQueueJobAttachmentSettingsFactory, InnerQueueMultiRegionJobAttachmentSettingsFactory> WithMultiRegionSettings<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerQueueJobAttachmentSettingsFactory> combinedResult, Action<Humidifier.Deadline.QueueTypes.MultiRegionJobAttachmentSettings> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithMultiRegionSettings(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerQueueJobAttachmentSettingsFactory, T1, T2, T3, T4, InnerQueueMultiRegionJobAttachmentSettingsFactory> WithMultiRegionSettings<T1, T2, T3, T4>(this CombinedResult<InnerQueueJobAttachmentSettingsFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.Deadline.QueueTypes.MultiRegionJobAttachmentSettings> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithMultiRegionSettings(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerQueueJobAttachmentSettingsFactory, T2, T3, T4, InnerQueueMultiRegionJobAttachmentSettingsFactory> WithMultiRegionSettings<T1, T2, T3, T4>(this CombinedResult<T1, InnerQueueJobAttachmentSettingsFactory, T2, T3, T4> combinedResult, Action<Humidifier.Deadline.QueueTypes.MultiRegionJobAttachmentSettings> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithMultiRegionSettings(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerQueueJobAttachmentSettingsFactory, T3, T4, InnerQueueMultiRegionJobAttachmentSettingsFactory> WithMultiRegionSettings<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerQueueJobAttachmentSettingsFactory, T3, T4> combinedResult, Action<Humidifier.Deadline.QueueTypes.MultiRegionJobAttachmentSettings> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithMultiRegionSettings(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerQueueJobAttachmentSettingsFactory, T4, InnerQueueMultiRegionJobAttachmentSettingsFactory> WithMultiRegionSettings<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerQueueJobAttachmentSettingsFactory, T4> combinedResult, Action<Humidifier.Deadline.QueueTypes.MultiRegionJobAttachmentSettings> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithMultiRegionSettings(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerQueueJobAttachmentSettingsFactory, InnerQueueMultiRegionJobAttachmentSettingsFactory> WithMultiRegionSettings<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerQueueJobAttachmentSettingsFactory> combinedResult, Action<Humidifier.Deadline.QueueTypes.MultiRegionJobAttachmentSettings> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithMultiRegionSettings(combinedResult.T5, subFactoryAction).T2);
}
