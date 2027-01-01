// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.S3Vectors;

public class InnerVectorBucketPartitionedPrefixFactory(Action<Humidifier.S3Vectors.VectorBucketTypes.PartitionedPrefix> factoryAction = null) : SubResourceFactory<Humidifier.S3Vectors.VectorBucketTypes.PartitionedPrefix>
{

    protected override Humidifier.S3Vectors.VectorBucketTypes.PartitionedPrefix Create()
    {
        var partitionedPrefixResult = CreatePartitionedPrefix();
        factoryAction?.Invoke(partitionedPrefixResult);

        return partitionedPrefixResult;
    }

    private Humidifier.S3Vectors.VectorBucketTypes.PartitionedPrefix CreatePartitionedPrefix()
    {
        var partitionedPrefixResult = new Humidifier.S3Vectors.VectorBucketTypes.PartitionedPrefix();

        return partitionedPrefixResult;
    }

} // End Of Class

public static class InnerVectorBucketPartitionedPrefixFactoryExtensions
{
}
