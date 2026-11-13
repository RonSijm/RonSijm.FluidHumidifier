// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.S3Tables;

public class InnerTableBucketLoggingConfigurationFactory(Action<Humidifier.S3Tables.TableBucketTypes.LoggingConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.S3Tables.TableBucketTypes.LoggingConfiguration>
{

    internal InnerTableBucketTargetObjectKeyFormatFactory TargetObjectKeyFormatFactory { get; set; }

    protected override Humidifier.S3Tables.TableBucketTypes.LoggingConfiguration Create()
    {
        var loggingConfigurationResult = CreateLoggingConfiguration();
        factoryAction?.Invoke(loggingConfigurationResult);

        return loggingConfigurationResult;
    }

    private Humidifier.S3Tables.TableBucketTypes.LoggingConfiguration CreateLoggingConfiguration()
    {
        var loggingConfigurationResult = new Humidifier.S3Tables.TableBucketTypes.LoggingConfiguration();

        return loggingConfigurationResult;
    }
    public override void CreateChildren(Humidifier.S3Tables.TableBucketTypes.LoggingConfiguration result)
    {
        base.CreateChildren(result);

        result.TargetObjectKeyFormat ??= TargetObjectKeyFormatFactory?.Build();
    }

} // End Of Class

public static class InnerTableBucketLoggingConfigurationFactoryExtensions
{
    public static CombinedResult<InnerTableBucketLoggingConfigurationFactory, InnerTableBucketTargetObjectKeyFormatFactory> WithTargetObjectKeyFormat(this InnerTableBucketLoggingConfigurationFactory parentFactory, Action<Humidifier.S3Tables.TableBucketTypes.TargetObjectKeyFormat> subFactoryAction = null)
    {
        parentFactory.TargetObjectKeyFormatFactory = new InnerTableBucketTargetObjectKeyFormatFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.TargetObjectKeyFormatFactory);
    }

    public static CombinedResult<InnerTableBucketLoggingConfigurationFactory, T1, InnerTableBucketTargetObjectKeyFormatFactory> WithTargetObjectKeyFormat<T1>(this CombinedResult<InnerTableBucketLoggingConfigurationFactory, T1> combinedResult, Action<Humidifier.S3Tables.TableBucketTypes.TargetObjectKeyFormat> subFactoryAction = null) => new (combinedResult, combinedResult, WithTargetObjectKeyFormat(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerTableBucketLoggingConfigurationFactory, InnerTableBucketTargetObjectKeyFormatFactory> WithTargetObjectKeyFormat<T1>(this CombinedResult<T1, InnerTableBucketLoggingConfigurationFactory> combinedResult, Action<Humidifier.S3Tables.TableBucketTypes.TargetObjectKeyFormat> subFactoryAction = null) => new (combinedResult, combinedResult, WithTargetObjectKeyFormat(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerTableBucketLoggingConfigurationFactory, T1, T2, InnerTableBucketTargetObjectKeyFormatFactory> WithTargetObjectKeyFormat<T1, T2>(this CombinedResult<InnerTableBucketLoggingConfigurationFactory, T1, T2> combinedResult, Action<Humidifier.S3Tables.TableBucketTypes.TargetObjectKeyFormat> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTargetObjectKeyFormat(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerTableBucketLoggingConfigurationFactory, T2, InnerTableBucketTargetObjectKeyFormatFactory> WithTargetObjectKeyFormat<T1, T2>(this CombinedResult<T1, InnerTableBucketLoggingConfigurationFactory, T2> combinedResult, Action<Humidifier.S3Tables.TableBucketTypes.TargetObjectKeyFormat> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTargetObjectKeyFormat(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerTableBucketLoggingConfigurationFactory, InnerTableBucketTargetObjectKeyFormatFactory> WithTargetObjectKeyFormat<T1, T2>(this CombinedResult<T1, T2, InnerTableBucketLoggingConfigurationFactory> combinedResult, Action<Humidifier.S3Tables.TableBucketTypes.TargetObjectKeyFormat> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithTargetObjectKeyFormat(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerTableBucketLoggingConfigurationFactory, T1, T2, T3, InnerTableBucketTargetObjectKeyFormatFactory> WithTargetObjectKeyFormat<T1, T2, T3>(this CombinedResult<InnerTableBucketLoggingConfigurationFactory, T1, T2, T3> combinedResult, Action<Humidifier.S3Tables.TableBucketTypes.TargetObjectKeyFormat> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTargetObjectKeyFormat(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerTableBucketLoggingConfigurationFactory, T2, T3, InnerTableBucketTargetObjectKeyFormatFactory> WithTargetObjectKeyFormat<T1, T2, T3>(this CombinedResult<T1, InnerTableBucketLoggingConfigurationFactory, T2, T3> combinedResult, Action<Humidifier.S3Tables.TableBucketTypes.TargetObjectKeyFormat> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTargetObjectKeyFormat(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerTableBucketLoggingConfigurationFactory, T3, InnerTableBucketTargetObjectKeyFormatFactory> WithTargetObjectKeyFormat<T1, T2, T3>(this CombinedResult<T1, T2, InnerTableBucketLoggingConfigurationFactory, T3> combinedResult, Action<Humidifier.S3Tables.TableBucketTypes.TargetObjectKeyFormat> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTargetObjectKeyFormat(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerTableBucketLoggingConfigurationFactory, InnerTableBucketTargetObjectKeyFormatFactory> WithTargetObjectKeyFormat<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerTableBucketLoggingConfigurationFactory> combinedResult, Action<Humidifier.S3Tables.TableBucketTypes.TargetObjectKeyFormat> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithTargetObjectKeyFormat(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerTableBucketLoggingConfigurationFactory, T1, T2, T3, T4, InnerTableBucketTargetObjectKeyFormatFactory> WithTargetObjectKeyFormat<T1, T2, T3, T4>(this CombinedResult<InnerTableBucketLoggingConfigurationFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.S3Tables.TableBucketTypes.TargetObjectKeyFormat> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTargetObjectKeyFormat(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerTableBucketLoggingConfigurationFactory, T2, T3, T4, InnerTableBucketTargetObjectKeyFormatFactory> WithTargetObjectKeyFormat<T1, T2, T3, T4>(this CombinedResult<T1, InnerTableBucketLoggingConfigurationFactory, T2, T3, T4> combinedResult, Action<Humidifier.S3Tables.TableBucketTypes.TargetObjectKeyFormat> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTargetObjectKeyFormat(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerTableBucketLoggingConfigurationFactory, T3, T4, InnerTableBucketTargetObjectKeyFormatFactory> WithTargetObjectKeyFormat<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerTableBucketLoggingConfigurationFactory, T3, T4> combinedResult, Action<Humidifier.S3Tables.TableBucketTypes.TargetObjectKeyFormat> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTargetObjectKeyFormat(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerTableBucketLoggingConfigurationFactory, T4, InnerTableBucketTargetObjectKeyFormatFactory> WithTargetObjectKeyFormat<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerTableBucketLoggingConfigurationFactory, T4> combinedResult, Action<Humidifier.S3Tables.TableBucketTypes.TargetObjectKeyFormat> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTargetObjectKeyFormat(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerTableBucketLoggingConfigurationFactory, InnerTableBucketTargetObjectKeyFormatFactory> WithTargetObjectKeyFormat<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerTableBucketLoggingConfigurationFactory> combinedResult, Action<Humidifier.S3Tables.TableBucketTypes.TargetObjectKeyFormat> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithTargetObjectKeyFormat(combinedResult.T5, subFactoryAction).T2);
}
