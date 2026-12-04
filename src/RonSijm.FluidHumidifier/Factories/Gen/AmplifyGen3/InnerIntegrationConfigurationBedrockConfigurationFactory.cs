// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AmplifyGen3;

public class InnerIntegrationConfigurationBedrockConfigurationFactory(Action<Humidifier.AmplifyGen3.IntegrationConfigurationTypes.BedrockConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.AmplifyGen3.IntegrationConfigurationTypes.BedrockConfiguration>
{

    protected override Humidifier.AmplifyGen3.IntegrationConfigurationTypes.BedrockConfiguration Create()
    {
        var bedrockConfigurationResult = CreateBedrockConfiguration();
        factoryAction?.Invoke(bedrockConfigurationResult);

        return bedrockConfigurationResult;
    }

    private Humidifier.AmplifyGen3.IntegrationConfigurationTypes.BedrockConfiguration CreateBedrockConfiguration()
    {
        var bedrockConfigurationResult = new Humidifier.AmplifyGen3.IntegrationConfigurationTypes.BedrockConfiguration();

        return bedrockConfigurationResult;
    }

} // End Of Class

public static class InnerIntegrationConfigurationBedrockConfigurationFactoryExtensions
{
}
