// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.RedshiftServerless;

public class InnerExpressConfigurationS3TablePublishStatusFactory(Action<Humidifier.RedshiftServerless.ExpressConfigurationTypes.S3TablePublishStatus> factoryAction = null) : SubResourceFactory<Humidifier.RedshiftServerless.ExpressConfigurationTypes.S3TablePublishStatus>
{

    protected override Humidifier.RedshiftServerless.ExpressConfigurationTypes.S3TablePublishStatus Create()
    {
        var s3TablePublishStatusResult = CreateS3TablePublishStatus();
        factoryAction?.Invoke(s3TablePublishStatusResult);

        return s3TablePublishStatusResult;
    }

    private Humidifier.RedshiftServerless.ExpressConfigurationTypes.S3TablePublishStatus CreateS3TablePublishStatus()
    {
        var s3TablePublishStatusResult = new Humidifier.RedshiftServerless.ExpressConfigurationTypes.S3TablePublishStatus();

        return s3TablePublishStatusResult;
    }

} // End Of Class

public static class InnerExpressConfigurationS3TablePublishStatusFactoryExtensions
{
}
