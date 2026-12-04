// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AmplifyGen3;

public class InnerEnvironmentWafS3ConfigFactory(Action<Humidifier.AmplifyGen3.EnvironmentTypes.WafS3Config> factoryAction = null) : SubResourceFactory<Humidifier.AmplifyGen3.EnvironmentTypes.WafS3Config>
{

    protected override Humidifier.AmplifyGen3.EnvironmentTypes.WafS3Config Create()
    {
        var wafS3ConfigResult = CreateWafS3Config();
        factoryAction?.Invoke(wafS3ConfigResult);

        return wafS3ConfigResult;
    }

    private Humidifier.AmplifyGen3.EnvironmentTypes.WafS3Config CreateWafS3Config()
    {
        var wafS3ConfigResult = new Humidifier.AmplifyGen3.EnvironmentTypes.WafS3Config();

        return wafS3ConfigResult;
    }

} // End Of Class

public static class InnerEnvironmentWafS3ConfigFactoryExtensions
{
}
