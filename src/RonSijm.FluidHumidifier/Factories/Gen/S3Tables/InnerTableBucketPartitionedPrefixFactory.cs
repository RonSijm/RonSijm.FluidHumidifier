// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.S3Tables;

public class InnerTableBucketPartitionedPrefixFactory(Action<Humidifier.S3Tables.TableBucketTypes.PartitionedPrefix> factoryAction = null) : SubResourceFactory<Humidifier.S3Tables.TableBucketTypes.PartitionedPrefix>
{

    protected override Humidifier.S3Tables.TableBucketTypes.PartitionedPrefix Create()
    {
        var partitionedPrefixResult = CreatePartitionedPrefix();
        factoryAction?.Invoke(partitionedPrefixResult);

        return partitionedPrefixResult;
    }

    private Humidifier.S3Tables.TableBucketTypes.PartitionedPrefix CreatePartitionedPrefix()
    {
        var partitionedPrefixResult = new Humidifier.S3Tables.TableBucketTypes.PartitionedPrefix();

        return partitionedPrefixResult;
    }

} // End Of Class

public static class InnerTableBucketPartitionedPrefixFactoryExtensions
{
}
