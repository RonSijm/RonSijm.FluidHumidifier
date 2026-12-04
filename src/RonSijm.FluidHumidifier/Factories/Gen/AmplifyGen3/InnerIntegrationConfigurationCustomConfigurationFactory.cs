// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AmplifyGen3;

public class InnerIntegrationConfigurationCustomConfigurationFactory(Action<Humidifier.AmplifyGen3.IntegrationConfigurationTypes.CustomConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.AmplifyGen3.IntegrationConfigurationTypes.CustomConfiguration>
{

    protected override Humidifier.AmplifyGen3.IntegrationConfigurationTypes.CustomConfiguration Create()
    {
        var customConfigurationResult = CreateCustomConfiguration();
        factoryAction?.Invoke(customConfigurationResult);

        return customConfigurationResult;
    }

    private Humidifier.AmplifyGen3.IntegrationConfigurationTypes.CustomConfiguration CreateCustomConfiguration()
    {
        var customConfigurationResult = new Humidifier.AmplifyGen3.IntegrationConfigurationTypes.CustomConfiguration();

        return customConfigurationResult;
    }

} // End Of Class

public static class InnerIntegrationConfigurationCustomConfigurationFactoryExtensions
{
}
