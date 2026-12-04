// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AmplifyGen3;

public class InnerIntegrationConfigurationEnvironmentVariableFactory(Action<Humidifier.AmplifyGen3.IntegrationConfigurationTypes.EnvironmentVariable> factoryAction = null) : SubResourceFactory<Humidifier.AmplifyGen3.IntegrationConfigurationTypes.EnvironmentVariable>
{

    protected override Humidifier.AmplifyGen3.IntegrationConfigurationTypes.EnvironmentVariable Create()
    {
        var environmentVariableResult = CreateEnvironmentVariable();
        factoryAction?.Invoke(environmentVariableResult);

        return environmentVariableResult;
    }

    private Humidifier.AmplifyGen3.IntegrationConfigurationTypes.EnvironmentVariable CreateEnvironmentVariable()
    {
        var environmentVariableResult = new Humidifier.AmplifyGen3.IntegrationConfigurationTypes.EnvironmentVariable();

        return environmentVariableResult;
    }

} // End Of Class

public static class InnerIntegrationConfigurationEnvironmentVariableFactoryExtensions
{
}
