// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.BedrockAgentCore;

public class InnerRuntimeS3BucketMountConfigurationFactory(Action<Humidifier.BedrockAgentCore.RuntimeTypes.S3BucketMountConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.BedrockAgentCore.RuntimeTypes.S3BucketMountConfiguration>
{

    protected override Humidifier.BedrockAgentCore.RuntimeTypes.S3BucketMountConfiguration Create()
    {
        var s3BucketMountConfigurationResult = CreateS3BucketMountConfiguration();
        factoryAction?.Invoke(s3BucketMountConfigurationResult);

        return s3BucketMountConfigurationResult;
    }

    private Humidifier.BedrockAgentCore.RuntimeTypes.S3BucketMountConfiguration CreateS3BucketMountConfiguration()
    {
        var s3BucketMountConfigurationResult = new Humidifier.BedrockAgentCore.RuntimeTypes.S3BucketMountConfiguration();

        return s3BucketMountConfigurationResult;
    }

} // End Of Class

public static class InnerRuntimeS3BucketMountConfigurationFactoryExtensions
{
}
