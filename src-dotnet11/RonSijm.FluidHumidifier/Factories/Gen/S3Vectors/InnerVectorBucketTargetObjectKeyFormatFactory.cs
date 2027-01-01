// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.S3Vectors;

public class InnerVectorBucketTargetObjectKeyFormatFactory(Action<Humidifier.S3Vectors.VectorBucketTypes.TargetObjectKeyFormat> factoryAction = null) : SubResourceFactory<Humidifier.S3Vectors.VectorBucketTypes.TargetObjectKeyFormat>
{

    internal InnerVectorBucketPartitionedPrefixFactory PartitionedPrefixFactory { get; set; }

    protected override Humidifier.S3Vectors.VectorBucketTypes.TargetObjectKeyFormat Create()
    {
        var targetObjectKeyFormatResult = CreateTargetObjectKeyFormat();
        factoryAction?.Invoke(targetObjectKeyFormatResult);

        return targetObjectKeyFormatResult;
    }

    private Humidifier.S3Vectors.VectorBucketTypes.TargetObjectKeyFormat CreateTargetObjectKeyFormat()
    {
        var targetObjectKeyFormatResult = new Humidifier.S3Vectors.VectorBucketTypes.TargetObjectKeyFormat();

        return targetObjectKeyFormatResult;
    }
    public override void CreateChildren(Humidifier.S3Vectors.VectorBucketTypes.TargetObjectKeyFormat result)
    {
        base.CreateChildren(result);

        result.PartitionedPrefix ??= PartitionedPrefixFactory?.Build();
    }

} // End Of Class

public static class InnerVectorBucketTargetObjectKeyFormatFactoryExtensions
{
    public static CombinedResult<InnerVectorBucketTargetObjectKeyFormatFactory, InnerVectorBucketPartitionedPrefixFactory> WithPartitionedPrefix(this InnerVectorBucketTargetObjectKeyFormatFactory parentFactory, Action<Humidifier.S3Vectors.VectorBucketTypes.PartitionedPrefix> subFactoryAction = null)
    {
        parentFactory.PartitionedPrefixFactory = new InnerVectorBucketPartitionedPrefixFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.PartitionedPrefixFactory);
    }

    public static CombinedResult<InnerVectorBucketTargetObjectKeyFormatFactory, T1, InnerVectorBucketPartitionedPrefixFactory> WithPartitionedPrefix<T1>(this CombinedResult<InnerVectorBucketTargetObjectKeyFormatFactory, T1> combinedResult, Action<Humidifier.S3Vectors.VectorBucketTypes.PartitionedPrefix> subFactoryAction = null) => new (combinedResult, combinedResult, WithPartitionedPrefix(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerVectorBucketTargetObjectKeyFormatFactory, InnerVectorBucketPartitionedPrefixFactory> WithPartitionedPrefix<T1>(this CombinedResult<T1, InnerVectorBucketTargetObjectKeyFormatFactory> combinedResult, Action<Humidifier.S3Vectors.VectorBucketTypes.PartitionedPrefix> subFactoryAction = null) => new (combinedResult, combinedResult, WithPartitionedPrefix(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerVectorBucketTargetObjectKeyFormatFactory, T1, T2, InnerVectorBucketPartitionedPrefixFactory> WithPartitionedPrefix<T1, T2>(this CombinedResult<InnerVectorBucketTargetObjectKeyFormatFactory, T1, T2> combinedResult, Action<Humidifier.S3Vectors.VectorBucketTypes.PartitionedPrefix> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithPartitionedPrefix(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerVectorBucketTargetObjectKeyFormatFactory, T2, InnerVectorBucketPartitionedPrefixFactory> WithPartitionedPrefix<T1, T2>(this CombinedResult<T1, InnerVectorBucketTargetObjectKeyFormatFactory, T2> combinedResult, Action<Humidifier.S3Vectors.VectorBucketTypes.PartitionedPrefix> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithPartitionedPrefix(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerVectorBucketTargetObjectKeyFormatFactory, InnerVectorBucketPartitionedPrefixFactory> WithPartitionedPrefix<T1, T2>(this CombinedResult<T1, T2, InnerVectorBucketTargetObjectKeyFormatFactory> combinedResult, Action<Humidifier.S3Vectors.VectorBucketTypes.PartitionedPrefix> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithPartitionedPrefix(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerVectorBucketTargetObjectKeyFormatFactory, T1, T2, T3, InnerVectorBucketPartitionedPrefixFactory> WithPartitionedPrefix<T1, T2, T3>(this CombinedResult<InnerVectorBucketTargetObjectKeyFormatFactory, T1, T2, T3> combinedResult, Action<Humidifier.S3Vectors.VectorBucketTypes.PartitionedPrefix> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithPartitionedPrefix(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerVectorBucketTargetObjectKeyFormatFactory, T2, T3, InnerVectorBucketPartitionedPrefixFactory> WithPartitionedPrefix<T1, T2, T3>(this CombinedResult<T1, InnerVectorBucketTargetObjectKeyFormatFactory, T2, T3> combinedResult, Action<Humidifier.S3Vectors.VectorBucketTypes.PartitionedPrefix> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithPartitionedPrefix(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerVectorBucketTargetObjectKeyFormatFactory, T3, InnerVectorBucketPartitionedPrefixFactory> WithPartitionedPrefix<T1, T2, T3>(this CombinedResult<T1, T2, InnerVectorBucketTargetObjectKeyFormatFactory, T3> combinedResult, Action<Humidifier.S3Vectors.VectorBucketTypes.PartitionedPrefix> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithPartitionedPrefix(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerVectorBucketTargetObjectKeyFormatFactory, InnerVectorBucketPartitionedPrefixFactory> WithPartitionedPrefix<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerVectorBucketTargetObjectKeyFormatFactory> combinedResult, Action<Humidifier.S3Vectors.VectorBucketTypes.PartitionedPrefix> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithPartitionedPrefix(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerVectorBucketTargetObjectKeyFormatFactory, T1, T2, T3, T4, InnerVectorBucketPartitionedPrefixFactory> WithPartitionedPrefix<T1, T2, T3, T4>(this CombinedResult<InnerVectorBucketTargetObjectKeyFormatFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.S3Vectors.VectorBucketTypes.PartitionedPrefix> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPartitionedPrefix(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerVectorBucketTargetObjectKeyFormatFactory, T2, T3, T4, InnerVectorBucketPartitionedPrefixFactory> WithPartitionedPrefix<T1, T2, T3, T4>(this CombinedResult<T1, InnerVectorBucketTargetObjectKeyFormatFactory, T2, T3, T4> combinedResult, Action<Humidifier.S3Vectors.VectorBucketTypes.PartitionedPrefix> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPartitionedPrefix(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerVectorBucketTargetObjectKeyFormatFactory, T3, T4, InnerVectorBucketPartitionedPrefixFactory> WithPartitionedPrefix<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerVectorBucketTargetObjectKeyFormatFactory, T3, T4> combinedResult, Action<Humidifier.S3Vectors.VectorBucketTypes.PartitionedPrefix> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPartitionedPrefix(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerVectorBucketTargetObjectKeyFormatFactory, T4, InnerVectorBucketPartitionedPrefixFactory> WithPartitionedPrefix<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerVectorBucketTargetObjectKeyFormatFactory, T4> combinedResult, Action<Humidifier.S3Vectors.VectorBucketTypes.PartitionedPrefix> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPartitionedPrefix(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerVectorBucketTargetObjectKeyFormatFactory, InnerVectorBucketPartitionedPrefixFactory> WithPartitionedPrefix<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerVectorBucketTargetObjectKeyFormatFactory> combinedResult, Action<Humidifier.S3Vectors.VectorBucketTypes.PartitionedPrefix> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPartitionedPrefix(combinedResult.T5, subFactoryAction).T2);
}
