// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.KinesisAnalyticsV2;

public class SnapshotFactory(string resourceName = null, Action<Humidifier.KinesisAnalyticsV2.Snapshot> factoryAction = null) : ResourceFactory<Humidifier.KinesisAnalyticsV2.Snapshot>(resourceName)
{

    internal InnerSnapshotImportSourceConfigurationFactory ImportSourceConfigurationFactory { get; set; }

    internal InnerSnapshotSnapshotEncryptionConfigurationDescriptionFactory SnapshotEncryptionConfigurationDescriptionFactory { get; set; }

    protected override Humidifier.KinesisAnalyticsV2.Snapshot Create()
    {
        var snapshotResult = CreateSnapshot();
        factoryAction?.Invoke(snapshotResult);

        return snapshotResult;
    }

    private Humidifier.KinesisAnalyticsV2.Snapshot CreateSnapshot()
    {
        var snapshotResult = new Humidifier.KinesisAnalyticsV2.Snapshot
        {
            GivenName = InputResourceName,
        };

        return snapshotResult;
    }
    public override void CreateChildren(Humidifier.KinesisAnalyticsV2.Snapshot result)
    {
        base.CreateChildren(result);

        result.ImportSourceConfiguration ??= ImportSourceConfigurationFactory?.Build();
        result.SnapshotEncryptionConfigurationDescription ??= SnapshotEncryptionConfigurationDescriptionFactory?.Build();
    }

} // End Of Class

public static class SnapshotFactoryExtensions
{
    public static CombinedResult<SnapshotFactory, InnerSnapshotImportSourceConfigurationFactory> WithImportSourceConfiguration(this SnapshotFactory parentFactory, Action<Humidifier.KinesisAnalyticsV2.SnapshotTypes.ImportSourceConfiguration> subFactoryAction = null)
    {
        parentFactory.ImportSourceConfigurationFactory = new InnerSnapshotImportSourceConfigurationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.ImportSourceConfigurationFactory);
    }

    public static CombinedResult<SnapshotFactory, InnerSnapshotSnapshotEncryptionConfigurationDescriptionFactory> WithSnapshotEncryptionConfigurationDescription(this SnapshotFactory parentFactory, Action<Humidifier.KinesisAnalyticsV2.SnapshotTypes.SnapshotEncryptionConfigurationDescription> subFactoryAction = null)
    {
        parentFactory.SnapshotEncryptionConfigurationDescriptionFactory = new InnerSnapshotSnapshotEncryptionConfigurationDescriptionFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.SnapshotEncryptionConfigurationDescriptionFactory);
    }

    public static CombinedResult<SnapshotFactory, T1, InnerSnapshotImportSourceConfigurationFactory> WithImportSourceConfiguration<T1>(this CombinedResult<SnapshotFactory, T1> combinedResult, Action<Humidifier.KinesisAnalyticsV2.SnapshotTypes.ImportSourceConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithImportSourceConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, SnapshotFactory, InnerSnapshotImportSourceConfigurationFactory> WithImportSourceConfiguration<T1>(this CombinedResult<T1, SnapshotFactory> combinedResult, Action<Humidifier.KinesisAnalyticsV2.SnapshotTypes.ImportSourceConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithImportSourceConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<SnapshotFactory, T1, T2, InnerSnapshotImportSourceConfigurationFactory> WithImportSourceConfiguration<T1, T2>(this CombinedResult<SnapshotFactory, T1, T2> combinedResult, Action<Humidifier.KinesisAnalyticsV2.SnapshotTypes.ImportSourceConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithImportSourceConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, SnapshotFactory, T2, InnerSnapshotImportSourceConfigurationFactory> WithImportSourceConfiguration<T1, T2>(this CombinedResult<T1, SnapshotFactory, T2> combinedResult, Action<Humidifier.KinesisAnalyticsV2.SnapshotTypes.ImportSourceConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithImportSourceConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, SnapshotFactory, InnerSnapshotImportSourceConfigurationFactory> WithImportSourceConfiguration<T1, T2>(this CombinedResult<T1, T2, SnapshotFactory> combinedResult, Action<Humidifier.KinesisAnalyticsV2.SnapshotTypes.ImportSourceConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithImportSourceConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<SnapshotFactory, T1, T2, T3, InnerSnapshotImportSourceConfigurationFactory> WithImportSourceConfiguration<T1, T2, T3>(this CombinedResult<SnapshotFactory, T1, T2, T3> combinedResult, Action<Humidifier.KinesisAnalyticsV2.SnapshotTypes.ImportSourceConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithImportSourceConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, SnapshotFactory, T2, T3, InnerSnapshotImportSourceConfigurationFactory> WithImportSourceConfiguration<T1, T2, T3>(this CombinedResult<T1, SnapshotFactory, T2, T3> combinedResult, Action<Humidifier.KinesisAnalyticsV2.SnapshotTypes.ImportSourceConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithImportSourceConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, SnapshotFactory, T3, InnerSnapshotImportSourceConfigurationFactory> WithImportSourceConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, SnapshotFactory, T3> combinedResult, Action<Humidifier.KinesisAnalyticsV2.SnapshotTypes.ImportSourceConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithImportSourceConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, SnapshotFactory, InnerSnapshotImportSourceConfigurationFactory> WithImportSourceConfiguration<T1, T2, T3>(this CombinedResult<T1, T2, T3, SnapshotFactory> combinedResult, Action<Humidifier.KinesisAnalyticsV2.SnapshotTypes.ImportSourceConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithImportSourceConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<SnapshotFactory, T1, T2, T3, T4, InnerSnapshotImportSourceConfigurationFactory> WithImportSourceConfiguration<T1, T2, T3, T4>(this CombinedResult<SnapshotFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.KinesisAnalyticsV2.SnapshotTypes.ImportSourceConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithImportSourceConfiguration(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, SnapshotFactory, T2, T3, T4, InnerSnapshotImportSourceConfigurationFactory> WithImportSourceConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, SnapshotFactory, T2, T3, T4> combinedResult, Action<Humidifier.KinesisAnalyticsV2.SnapshotTypes.ImportSourceConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithImportSourceConfiguration(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, SnapshotFactory, T3, T4, InnerSnapshotImportSourceConfigurationFactory> WithImportSourceConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, SnapshotFactory, T3, T4> combinedResult, Action<Humidifier.KinesisAnalyticsV2.SnapshotTypes.ImportSourceConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithImportSourceConfiguration(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, SnapshotFactory, T4, InnerSnapshotImportSourceConfigurationFactory> WithImportSourceConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, SnapshotFactory, T4> combinedResult, Action<Humidifier.KinesisAnalyticsV2.SnapshotTypes.ImportSourceConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithImportSourceConfiguration(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, SnapshotFactory, InnerSnapshotImportSourceConfigurationFactory> WithImportSourceConfiguration<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, SnapshotFactory> combinedResult, Action<Humidifier.KinesisAnalyticsV2.SnapshotTypes.ImportSourceConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithImportSourceConfiguration(combinedResult.T5, subFactoryAction).T2);
    public static CombinedResult<SnapshotFactory, T1, InnerSnapshotSnapshotEncryptionConfigurationDescriptionFactory> WithSnapshotEncryptionConfigurationDescription<T1>(this CombinedResult<SnapshotFactory, T1> combinedResult, Action<Humidifier.KinesisAnalyticsV2.SnapshotTypes.SnapshotEncryptionConfigurationDescription> subFactoryAction = null) => new (combinedResult, combinedResult, WithSnapshotEncryptionConfigurationDescription(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, SnapshotFactory, InnerSnapshotSnapshotEncryptionConfigurationDescriptionFactory> WithSnapshotEncryptionConfigurationDescription<T1>(this CombinedResult<T1, SnapshotFactory> combinedResult, Action<Humidifier.KinesisAnalyticsV2.SnapshotTypes.SnapshotEncryptionConfigurationDescription> subFactoryAction = null) => new (combinedResult, combinedResult, WithSnapshotEncryptionConfigurationDescription(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<SnapshotFactory, T1, T2, InnerSnapshotSnapshotEncryptionConfigurationDescriptionFactory> WithSnapshotEncryptionConfigurationDescription<T1, T2>(this CombinedResult<SnapshotFactory, T1, T2> combinedResult, Action<Humidifier.KinesisAnalyticsV2.SnapshotTypes.SnapshotEncryptionConfigurationDescription> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithSnapshotEncryptionConfigurationDescription(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, SnapshotFactory, T2, InnerSnapshotSnapshotEncryptionConfigurationDescriptionFactory> WithSnapshotEncryptionConfigurationDescription<T1, T2>(this CombinedResult<T1, SnapshotFactory, T2> combinedResult, Action<Humidifier.KinesisAnalyticsV2.SnapshotTypes.SnapshotEncryptionConfigurationDescription> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithSnapshotEncryptionConfigurationDescription(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, SnapshotFactory, InnerSnapshotSnapshotEncryptionConfigurationDescriptionFactory> WithSnapshotEncryptionConfigurationDescription<T1, T2>(this CombinedResult<T1, T2, SnapshotFactory> combinedResult, Action<Humidifier.KinesisAnalyticsV2.SnapshotTypes.SnapshotEncryptionConfigurationDescription> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithSnapshotEncryptionConfigurationDescription(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<SnapshotFactory, T1, T2, T3, InnerSnapshotSnapshotEncryptionConfigurationDescriptionFactory> WithSnapshotEncryptionConfigurationDescription<T1, T2, T3>(this CombinedResult<SnapshotFactory, T1, T2, T3> combinedResult, Action<Humidifier.KinesisAnalyticsV2.SnapshotTypes.SnapshotEncryptionConfigurationDescription> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSnapshotEncryptionConfigurationDescription(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, SnapshotFactory, T2, T3, InnerSnapshotSnapshotEncryptionConfigurationDescriptionFactory> WithSnapshotEncryptionConfigurationDescription<T1, T2, T3>(this CombinedResult<T1, SnapshotFactory, T2, T3> combinedResult, Action<Humidifier.KinesisAnalyticsV2.SnapshotTypes.SnapshotEncryptionConfigurationDescription> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSnapshotEncryptionConfigurationDescription(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, SnapshotFactory, T3, InnerSnapshotSnapshotEncryptionConfigurationDescriptionFactory> WithSnapshotEncryptionConfigurationDescription<T1, T2, T3>(this CombinedResult<T1, T2, SnapshotFactory, T3> combinedResult, Action<Humidifier.KinesisAnalyticsV2.SnapshotTypes.SnapshotEncryptionConfigurationDescription> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSnapshotEncryptionConfigurationDescription(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, SnapshotFactory, InnerSnapshotSnapshotEncryptionConfigurationDescriptionFactory> WithSnapshotEncryptionConfigurationDescription<T1, T2, T3>(this CombinedResult<T1, T2, T3, SnapshotFactory> combinedResult, Action<Humidifier.KinesisAnalyticsV2.SnapshotTypes.SnapshotEncryptionConfigurationDescription> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithSnapshotEncryptionConfigurationDescription(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<SnapshotFactory, T1, T2, T3, T4, InnerSnapshotSnapshotEncryptionConfigurationDescriptionFactory> WithSnapshotEncryptionConfigurationDescription<T1, T2, T3, T4>(this CombinedResult<SnapshotFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.KinesisAnalyticsV2.SnapshotTypes.SnapshotEncryptionConfigurationDescription> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSnapshotEncryptionConfigurationDescription(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, SnapshotFactory, T2, T3, T4, InnerSnapshotSnapshotEncryptionConfigurationDescriptionFactory> WithSnapshotEncryptionConfigurationDescription<T1, T2, T3, T4>(this CombinedResult<T1, SnapshotFactory, T2, T3, T4> combinedResult, Action<Humidifier.KinesisAnalyticsV2.SnapshotTypes.SnapshotEncryptionConfigurationDescription> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSnapshotEncryptionConfigurationDescription(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, SnapshotFactory, T3, T4, InnerSnapshotSnapshotEncryptionConfigurationDescriptionFactory> WithSnapshotEncryptionConfigurationDescription<T1, T2, T3, T4>(this CombinedResult<T1, T2, SnapshotFactory, T3, T4> combinedResult, Action<Humidifier.KinesisAnalyticsV2.SnapshotTypes.SnapshotEncryptionConfigurationDescription> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSnapshotEncryptionConfigurationDescription(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, SnapshotFactory, T4, InnerSnapshotSnapshotEncryptionConfigurationDescriptionFactory> WithSnapshotEncryptionConfigurationDescription<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, SnapshotFactory, T4> combinedResult, Action<Humidifier.KinesisAnalyticsV2.SnapshotTypes.SnapshotEncryptionConfigurationDescription> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSnapshotEncryptionConfigurationDescription(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, SnapshotFactory, InnerSnapshotSnapshotEncryptionConfigurationDescriptionFactory> WithSnapshotEncryptionConfigurationDescription<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, SnapshotFactory> combinedResult, Action<Humidifier.KinesisAnalyticsV2.SnapshotTypes.SnapshotEncryptionConfigurationDescription> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithSnapshotEncryptionConfigurationDescription(combinedResult.T5, subFactoryAction).T2);
}
