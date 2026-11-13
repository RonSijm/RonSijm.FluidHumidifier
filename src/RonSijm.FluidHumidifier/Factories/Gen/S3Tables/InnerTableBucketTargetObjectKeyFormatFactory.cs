// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.S3Tables;

public class InnerTableBucketTargetObjectKeyFormatFactory(Action<Humidifier.S3Tables.TableBucketTypes.TargetObjectKeyFormat> factoryAction = null) : SubResourceFactory<Humidifier.S3Tables.TableBucketTypes.TargetObjectKeyFormat>
{

    internal InnerTableBucketPartitionedPrefixFactory PartitionedPrefixFactory { get; set; }

    protected override Humidifier.S3Tables.TableBucketTypes.TargetObjectKeyFormat Create()
    {
        var targetObjectKeyFormatResult = CreateTargetObjectKeyFormat();
        factoryAction?.Invoke(targetObjectKeyFormatResult);

        return targetObjectKeyFormatResult;
    }

    private Humidifier.S3Tables.TableBucketTypes.TargetObjectKeyFormat CreateTargetObjectKeyFormat()
    {
        var targetObjectKeyFormatResult = new Humidifier.S3Tables.TableBucketTypes.TargetObjectKeyFormat();

        return targetObjectKeyFormatResult;
    }
    public override void CreateChildren(Humidifier.S3Tables.TableBucketTypes.TargetObjectKeyFormat result)
    {
        base.CreateChildren(result);

        result.PartitionedPrefix ??= PartitionedPrefixFactory?.Build();
    }

} // End Of Class

public static class InnerTableBucketTargetObjectKeyFormatFactoryExtensions
{
    public static CombinedResult<InnerTableBucketTargetObjectKeyFormatFactory, InnerTableBucketPartitionedPrefixFactory> WithPartitionedPrefix(this InnerTableBucketTargetObjectKeyFormatFactory parentFactory, Action<Humidifier.S3Tables.TableBucketTypes.PartitionedPrefix> subFactoryAction = null)
    {
        parentFactory.PartitionedPrefixFactory = new InnerTableBucketPartitionedPrefixFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.PartitionedPrefixFactory);
    }

    public static CombinedResult<InnerTableBucketTargetObjectKeyFormatFactory, T1, InnerTableBucketPartitionedPrefixFactory> WithPartitionedPrefix<T1>(this CombinedResult<InnerTableBucketTargetObjectKeyFormatFactory, T1> combinedResult, Action<Humidifier.S3Tables.TableBucketTypes.PartitionedPrefix> subFactoryAction = null) => new (combinedResult, combinedResult, WithPartitionedPrefix(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerTableBucketTargetObjectKeyFormatFactory, InnerTableBucketPartitionedPrefixFactory> WithPartitionedPrefix<T1>(this CombinedResult<T1, InnerTableBucketTargetObjectKeyFormatFactory> combinedResult, Action<Humidifier.S3Tables.TableBucketTypes.PartitionedPrefix> subFactoryAction = null) => new (combinedResult, combinedResult, WithPartitionedPrefix(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerTableBucketTargetObjectKeyFormatFactory, T1, T2, InnerTableBucketPartitionedPrefixFactory> WithPartitionedPrefix<T1, T2>(this CombinedResult<InnerTableBucketTargetObjectKeyFormatFactory, T1, T2> combinedResult, Action<Humidifier.S3Tables.TableBucketTypes.PartitionedPrefix> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithPartitionedPrefix(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerTableBucketTargetObjectKeyFormatFactory, T2, InnerTableBucketPartitionedPrefixFactory> WithPartitionedPrefix<T1, T2>(this CombinedResult<T1, InnerTableBucketTargetObjectKeyFormatFactory, T2> combinedResult, Action<Humidifier.S3Tables.TableBucketTypes.PartitionedPrefix> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithPartitionedPrefix(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerTableBucketTargetObjectKeyFormatFactory, InnerTableBucketPartitionedPrefixFactory> WithPartitionedPrefix<T1, T2>(this CombinedResult<T1, T2, InnerTableBucketTargetObjectKeyFormatFactory> combinedResult, Action<Humidifier.S3Tables.TableBucketTypes.PartitionedPrefix> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithPartitionedPrefix(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerTableBucketTargetObjectKeyFormatFactory, T1, T2, T3, InnerTableBucketPartitionedPrefixFactory> WithPartitionedPrefix<T1, T2, T3>(this CombinedResult<InnerTableBucketTargetObjectKeyFormatFactory, T1, T2, T3> combinedResult, Action<Humidifier.S3Tables.TableBucketTypes.PartitionedPrefix> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithPartitionedPrefix(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerTableBucketTargetObjectKeyFormatFactory, T2, T3, InnerTableBucketPartitionedPrefixFactory> WithPartitionedPrefix<T1, T2, T3>(this CombinedResult<T1, InnerTableBucketTargetObjectKeyFormatFactory, T2, T3> combinedResult, Action<Humidifier.S3Tables.TableBucketTypes.PartitionedPrefix> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithPartitionedPrefix(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerTableBucketTargetObjectKeyFormatFactory, T3, InnerTableBucketPartitionedPrefixFactory> WithPartitionedPrefix<T1, T2, T3>(this CombinedResult<T1, T2, InnerTableBucketTargetObjectKeyFormatFactory, T3> combinedResult, Action<Humidifier.S3Tables.TableBucketTypes.PartitionedPrefix> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithPartitionedPrefix(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerTableBucketTargetObjectKeyFormatFactory, InnerTableBucketPartitionedPrefixFactory> WithPartitionedPrefix<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerTableBucketTargetObjectKeyFormatFactory> combinedResult, Action<Humidifier.S3Tables.TableBucketTypes.PartitionedPrefix> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithPartitionedPrefix(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerTableBucketTargetObjectKeyFormatFactory, T1, T2, T3, T4, InnerTableBucketPartitionedPrefixFactory> WithPartitionedPrefix<T1, T2, T3, T4>(this CombinedResult<InnerTableBucketTargetObjectKeyFormatFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.S3Tables.TableBucketTypes.PartitionedPrefix> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPartitionedPrefix(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerTableBucketTargetObjectKeyFormatFactory, T2, T3, T4, InnerTableBucketPartitionedPrefixFactory> WithPartitionedPrefix<T1, T2, T3, T4>(this CombinedResult<T1, InnerTableBucketTargetObjectKeyFormatFactory, T2, T3, T4> combinedResult, Action<Humidifier.S3Tables.TableBucketTypes.PartitionedPrefix> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPartitionedPrefix(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerTableBucketTargetObjectKeyFormatFactory, T3, T4, InnerTableBucketPartitionedPrefixFactory> WithPartitionedPrefix<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerTableBucketTargetObjectKeyFormatFactory, T3, T4> combinedResult, Action<Humidifier.S3Tables.TableBucketTypes.PartitionedPrefix> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPartitionedPrefix(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerTableBucketTargetObjectKeyFormatFactory, T4, InnerTableBucketPartitionedPrefixFactory> WithPartitionedPrefix<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerTableBucketTargetObjectKeyFormatFactory, T4> combinedResult, Action<Humidifier.S3Tables.TableBucketTypes.PartitionedPrefix> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPartitionedPrefix(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerTableBucketTargetObjectKeyFormatFactory, InnerTableBucketPartitionedPrefixFactory> WithPartitionedPrefix<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerTableBucketTargetObjectKeyFormatFactory> combinedResult, Action<Humidifier.S3Tables.TableBucketTypes.PartitionedPrefix> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithPartitionedPrefix(combinedResult.T5, subFactoryAction).T2);
}
