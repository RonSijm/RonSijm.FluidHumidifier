// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AmplifyGen3;

public class InnerIntegrationConfigurationS3ConfigurationFactory(Action<Humidifier.AmplifyGen3.IntegrationConfigurationTypes.S3Configuration> factoryAction = null) : SubResourceFactory<Humidifier.AmplifyGen3.IntegrationConfigurationTypes.S3Configuration>
{

    protected override Humidifier.AmplifyGen3.IntegrationConfigurationTypes.S3Configuration Create()
    {
        var s3ConfigurationResult = CreateS3Configuration();
        factoryAction?.Invoke(s3ConfigurationResult);

        return s3ConfigurationResult;
    }

    private Humidifier.AmplifyGen3.IntegrationConfigurationTypes.S3Configuration CreateS3Configuration()
    {
        var s3ConfigurationResult = new Humidifier.AmplifyGen3.IntegrationConfigurationTypes.S3Configuration();

        return s3ConfigurationResult;
    }

} // End Of Class

public static class InnerIntegrationConfigurationS3ConfigurationFactoryExtensions
{
}
