// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AmplifyGen3;

public class InnerAppAccessLogS3ConfigFactory(Action<Humidifier.AmplifyGen3.AppTypes.AccessLogS3Config> factoryAction = null) : SubResourceFactory<Humidifier.AmplifyGen3.AppTypes.AccessLogS3Config>
{

    protected override Humidifier.AmplifyGen3.AppTypes.AccessLogS3Config Create()
    {
        var accessLogS3ConfigResult = CreateAccessLogS3Config();
        factoryAction?.Invoke(accessLogS3ConfigResult);

        return accessLogS3ConfigResult;
    }

    private Humidifier.AmplifyGen3.AppTypes.AccessLogS3Config CreateAccessLogS3Config()
    {
        var accessLogS3ConfigResult = new Humidifier.AmplifyGen3.AppTypes.AccessLogS3Config();

        return accessLogS3ConfigResult;
    }

} // End Of Class

public static class InnerAppAccessLogS3ConfigFactoryExtensions
{
}
