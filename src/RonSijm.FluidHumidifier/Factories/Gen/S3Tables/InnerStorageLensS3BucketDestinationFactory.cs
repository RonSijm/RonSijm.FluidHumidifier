// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.S3Tables;

public class InnerStorageLensS3BucketDestinationFactory(Action<Humidifier.S3Tables.StorageLensTypes.S3BucketDestination> factoryAction = null) : SubResourceFactory<Humidifier.S3Tables.StorageLensTypes.S3BucketDestination>
{

    internal InnerStorageLensEncryptionConfigurationFactory EncryptionFactory { get; set; }

    protected override Humidifier.S3Tables.StorageLensTypes.S3BucketDestination Create()
    {
        var s3BucketDestinationResult = CreateS3BucketDestination();
        factoryAction?.Invoke(s3BucketDestinationResult);

        return s3BucketDestinationResult;
    }

    private Humidifier.S3Tables.StorageLensTypes.S3BucketDestination CreateS3BucketDestination()
    {
        var s3BucketDestinationResult = new Humidifier.S3Tables.StorageLensTypes.S3BucketDestination();

        return s3BucketDestinationResult;
    }
    public override void CreateChildren(Humidifier.S3Tables.StorageLensTypes.S3BucketDestination result)
    {
        base.CreateChildren(result);

        result.Encryption ??= EncryptionFactory?.Build();
    }

} // End Of Class

public static class InnerStorageLensS3BucketDestinationFactoryExtensions
{
    public static CombinedResult<InnerStorageLensS3BucketDestinationFactory, InnerStorageLensEncryptionConfigurationFactory> WithEncryption(this InnerStorageLensS3BucketDestinationFactory parentFactory, Action<Humidifier.S3Tables.StorageLensTypes.EncryptionConfiguration> subFactoryAction = null)
    {
        parentFactory.EncryptionFactory = new InnerStorageLensEncryptionConfigurationFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.EncryptionFactory);
    }

    public static CombinedResult<InnerStorageLensS3BucketDestinationFactory, T1, InnerStorageLensEncryptionConfigurationFactory> WithEncryption<T1>(this CombinedResult<InnerStorageLensS3BucketDestinationFactory, T1> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.EncryptionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithEncryption(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerStorageLensS3BucketDestinationFactory, InnerStorageLensEncryptionConfigurationFactory> WithEncryption<T1>(this CombinedResult<T1, InnerStorageLensS3BucketDestinationFactory> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.EncryptionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, WithEncryption(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerStorageLensS3BucketDestinationFactory, T1, T2, InnerStorageLensEncryptionConfigurationFactory> WithEncryption<T1, T2>(this CombinedResult<InnerStorageLensS3BucketDestinationFactory, T1, T2> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.EncryptionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithEncryption(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerStorageLensS3BucketDestinationFactory, T2, InnerStorageLensEncryptionConfigurationFactory> WithEncryption<T1, T2>(this CombinedResult<T1, InnerStorageLensS3BucketDestinationFactory, T2> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.EncryptionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithEncryption(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerStorageLensS3BucketDestinationFactory, InnerStorageLensEncryptionConfigurationFactory> WithEncryption<T1, T2>(this CombinedResult<T1, T2, InnerStorageLensS3BucketDestinationFactory> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.EncryptionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithEncryption(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerStorageLensS3BucketDestinationFactory, T1, T2, T3, InnerStorageLensEncryptionConfigurationFactory> WithEncryption<T1, T2, T3>(this CombinedResult<InnerStorageLensS3BucketDestinationFactory, T1, T2, T3> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.EncryptionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithEncryption(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerStorageLensS3BucketDestinationFactory, T2, T3, InnerStorageLensEncryptionConfigurationFactory> WithEncryption<T1, T2, T3>(this CombinedResult<T1, InnerStorageLensS3BucketDestinationFactory, T2, T3> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.EncryptionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithEncryption(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerStorageLensS3BucketDestinationFactory, T3, InnerStorageLensEncryptionConfigurationFactory> WithEncryption<T1, T2, T3>(this CombinedResult<T1, T2, InnerStorageLensS3BucketDestinationFactory, T3> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.EncryptionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithEncryption(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerStorageLensS3BucketDestinationFactory, InnerStorageLensEncryptionConfigurationFactory> WithEncryption<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerStorageLensS3BucketDestinationFactory> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.EncryptionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithEncryption(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerStorageLensS3BucketDestinationFactory, T1, T2, T3, T4, InnerStorageLensEncryptionConfigurationFactory> WithEncryption<T1, T2, T3, T4>(this CombinedResult<InnerStorageLensS3BucketDestinationFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.EncryptionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithEncryption(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerStorageLensS3BucketDestinationFactory, T2, T3, T4, InnerStorageLensEncryptionConfigurationFactory> WithEncryption<T1, T2, T3, T4>(this CombinedResult<T1, InnerStorageLensS3BucketDestinationFactory, T2, T3, T4> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.EncryptionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithEncryption(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerStorageLensS3BucketDestinationFactory, T3, T4, InnerStorageLensEncryptionConfigurationFactory> WithEncryption<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerStorageLensS3BucketDestinationFactory, T3, T4> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.EncryptionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithEncryption(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerStorageLensS3BucketDestinationFactory, T4, InnerStorageLensEncryptionConfigurationFactory> WithEncryption<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerStorageLensS3BucketDestinationFactory, T4> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.EncryptionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithEncryption(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerStorageLensS3BucketDestinationFactory, InnerStorageLensEncryptionConfigurationFactory> WithEncryption<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerStorageLensS3BucketDestinationFactory> combinedResult, Action<Humidifier.S3Tables.StorageLensTypes.EncryptionConfiguration> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithEncryption(combinedResult.T5, subFactoryAction).T2);
}
