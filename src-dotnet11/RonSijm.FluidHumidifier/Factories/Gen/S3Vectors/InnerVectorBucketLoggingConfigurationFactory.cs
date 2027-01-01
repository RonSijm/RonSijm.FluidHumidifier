// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.S3Vectors;

public class InnerVectorBucketLoggingConfigurationFactory(Action<Humidifier.S3Vectors.VectorBucketTypes.LoggingConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.S3Vectors.VectorBucketTypes.LoggingConfiguration>
{

    internal InnerVectorBucketTargetObjectKeyFormatFactory TargetObjectKeyFormatFactory { get; set; }

    protected override Humidifier.S3Vectors.VectorBucketTypes.LoggingConfiguration Create()
    {
        var loggingConfigurationResult = CreateLoggingConfiguration();
        factoryAction?.Invoke(loggingConfigurationResult);

        return loggingConfigurationResult;
    }

    private Humidifier.S3Vectors.VectorBucketTypes.LoggingConfiguration CreateLoggingConfiguration()
    {
        var loggingConfigurationResult = new Humidifier.S3Vectors.VectorBucketTypes.LoggingConfiguration();

        return loggingConfigurationResult;
    }
    public override void CreateChildren(Humidifier.S3Vectors.VectorBucketTypes.LoggingConfiguration result)
    {
        base.CreateChildren(result);

        result.TargetObjectKeyFormat ??= TargetObjectKeyFormatFactory?.Build();
    }

} // End Of Class

public static class InnerVectorBucketLoggingConfigurationFactoryExtensions
{
    public static CombinedResult<InnerVectorBucketLoggingConfigurationFactory, InnerVectorBucketTargetObjectKeyFormatFactory> WithTargetObjectKeyFormat(this InnerVectorBucketLoggingConfigurationFactory parentFactory, Action<Humidifier.S3Vectors.VectorBucketTypes.TargetObjectKeyFormat> subFactoryAction = null)
    {
        parentFactory.TargetObjectKeyFormatFactory = new InnerVectorBucketTargetObjectKeyFormatFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.TargetObjectKeyFormatFactory);
    }

    public static CombinedResult<InnerVectorBucketLoggingConfigurationFactory, T1, InnerVectorBucketTargetObjectKeyFormatFactory> WithTargetObjectKeyFormat<T1>(this CombinedResult<InnerVectorBucketLoggingConfigurationFactory, T1> combinedResult, Action<Humidifier.S3Vectors.VectorBucketTypes.TargetObjectKeyFormat> subFactoryAction = null) => new (combinedResult, combinedResult, WithTargetObjectKeyFormat(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerVectorBucketLoggingConfigurationFactory, InnerVectorBucketTargetObjectKeyFormatFactory> WithTargetObjectKeyFormat<T1>(this CombinedResult<T1, InnerVectorBucketLoggingConfigurationFactory> combinedResult, Action<Humidifier.S3Vectors.VectorBucketTypes.TargetObjectKeyFormat> subFactoryAction = null) => new (combinedResult, combinedResult, WithTargetObjectKeyFormat(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerVectorBucketLoggingConfigurationFactory, T1, T2, InnerVectorBucketTargetObjectKeyFormatFactory> WithTargetObjectKeyFormat<T1, T2>(this CombinedResult<InnerVectorBucketLoggingConfigurationFactory, T1, T2> combinedResult, Action<Humidifier.S3Vectors.VectorBucketTypes.TargetObjectKeyFormat> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTargetObjectKeyFormat(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerVectorBucketLoggingConfigurationFactory, T2, InnerVectorBucketTargetObjectKeyFormatFactory> WithTargetObjectKeyFormat<T1, T2>(this CombinedResult<T1, InnerVectorBucketLoggingConfigurationFactory, T2> combinedResult, Action<Humidifier.S3Vectors.VectorBucketTypes.TargetObjectKeyFormat> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTargetObjectKeyFormat(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerVectorBucketLoggingConfigurationFactory, InnerVectorBucketTargetObjectKeyFormatFactory> WithTargetObjectKeyFormat<T1, T2>(this CombinedResult<T1, T2, InnerVectorBucketLoggingConfigurationFactory> combinedResult, Action<Humidifier.S3Vectors.VectorBucketTypes.TargetObjectKeyFormat> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTargetObjectKeyFormat(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerVectorBucketLoggingConfigurationFactory, T1, T2, T3, InnerVectorBucketTargetObjectKeyFormatFactory> WithTargetObjectKeyFormat<T1, T2, T3>(this CombinedResult<InnerVectorBucketLoggingConfigurationFactory, T1, T2, T3> combinedResult, Action<Humidifier.S3Vectors.VectorBucketTypes.TargetObjectKeyFormat> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTargetObjectKeyFormat(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerVectorBucketLoggingConfigurationFactory, T2, T3, InnerVectorBucketTargetObjectKeyFormatFactory> WithTargetObjectKeyFormat<T1, T2, T3>(this CombinedResult<T1, InnerVectorBucketLoggingConfigurationFactory, T2, T3> combinedResult, Action<Humidifier.S3Vectors.VectorBucketTypes.TargetObjectKeyFormat> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTargetObjectKeyFormat(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerVectorBucketLoggingConfigurationFactory, T3, InnerVectorBucketTargetObjectKeyFormatFactory> WithTargetObjectKeyFormat<T1, T2, T3>(this CombinedResult<T1, T2, InnerVectorBucketLoggingConfigurationFactory, T3> combinedResult, Action<Humidifier.S3Vectors.VectorBucketTypes.TargetObjectKeyFormat> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTargetObjectKeyFormat(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerVectorBucketLoggingConfigurationFactory, InnerVectorBucketTargetObjectKeyFormatFactory> WithTargetObjectKeyFormat<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerVectorBucketLoggingConfigurationFactory> combinedResult, Action<Humidifier.S3Vectors.VectorBucketTypes.TargetObjectKeyFormat> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTargetObjectKeyFormat(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerVectorBucketLoggingConfigurationFactory, T1, T2, T3, T4, InnerVectorBucketTargetObjectKeyFormatFactory> WithTargetObjectKeyFormat<T1, T2, T3, T4>(this CombinedResult<InnerVectorBucketLoggingConfigurationFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.S3Vectors.VectorBucketTypes.TargetObjectKeyFormat> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTargetObjectKeyFormat(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerVectorBucketLoggingConfigurationFactory, T2, T3, T4, InnerVectorBucketTargetObjectKeyFormatFactory> WithTargetObjectKeyFormat<T1, T2, T3, T4>(this CombinedResult<T1, InnerVectorBucketLoggingConfigurationFactory, T2, T3, T4> combinedResult, Action<Humidifier.S3Vectors.VectorBucketTypes.TargetObjectKeyFormat> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTargetObjectKeyFormat(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerVectorBucketLoggingConfigurationFactory, T3, T4, InnerVectorBucketTargetObjectKeyFormatFactory> WithTargetObjectKeyFormat<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerVectorBucketLoggingConfigurationFactory, T3, T4> combinedResult, Action<Humidifier.S3Vectors.VectorBucketTypes.TargetObjectKeyFormat> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTargetObjectKeyFormat(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerVectorBucketLoggingConfigurationFactory, T4, InnerVectorBucketTargetObjectKeyFormatFactory> WithTargetObjectKeyFormat<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerVectorBucketLoggingConfigurationFactory, T4> combinedResult, Action<Humidifier.S3Vectors.VectorBucketTypes.TargetObjectKeyFormat> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTargetObjectKeyFormat(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerVectorBucketLoggingConfigurationFactory, InnerVectorBucketTargetObjectKeyFormatFactory> WithTargetObjectKeyFormat<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerVectorBucketLoggingConfigurationFactory> combinedResult, Action<Humidifier.S3Vectors.VectorBucketTypes.TargetObjectKeyFormat> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTargetObjectKeyFormat(combinedResult.T5, subFactoryAction).T2);
}
