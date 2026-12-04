// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AgentRegistry;

public class InnerRegistryRecordS3SourceConfigurationFactory(Action<Humidifier.AgentRegistry.RegistryRecordTypes.S3SourceConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.AgentRegistry.RegistryRecordTypes.S3SourceConfiguration>
{

    protected override Humidifier.AgentRegistry.RegistryRecordTypes.S3SourceConfiguration Create()
    {
        var s3SourceConfigurationResult = CreateS3SourceConfiguration();
        factoryAction?.Invoke(s3SourceConfigurationResult);

        return s3SourceConfigurationResult;
    }

    private Humidifier.AgentRegistry.RegistryRecordTypes.S3SourceConfiguration CreateS3SourceConfiguration()
    {
        var s3SourceConfigurationResult = new Humidifier.AgentRegistry.RegistryRecordTypes.S3SourceConfiguration();

        return s3SourceConfigurationResult;
    }

} // End Of Class

public static class InnerRegistryRecordS3SourceConfigurationFactoryExtensions
{
}
