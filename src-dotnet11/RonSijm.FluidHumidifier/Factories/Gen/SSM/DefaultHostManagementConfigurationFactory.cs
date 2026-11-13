// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.SSM;

public class DefaultHostManagementConfigurationFactory(string resourceName = null, Action<Humidifier.SSM.DefaultHostManagementConfiguration> factoryAction = null) : ResourceFactory<Humidifier.SSM.DefaultHostManagementConfiguration>(resourceName)
{

    protected override Humidifier.SSM.DefaultHostManagementConfiguration Create()
    {
        var defaultHostManagementConfigurationResult = CreateDefaultHostManagementConfiguration();
        factoryAction?.Invoke(defaultHostManagementConfigurationResult);

        return defaultHostManagementConfigurationResult;
    }

    private Humidifier.SSM.DefaultHostManagementConfiguration CreateDefaultHostManagementConfiguration()
    {
        var defaultHostManagementConfigurationResult = new Humidifier.SSM.DefaultHostManagementConfiguration
        {
            GivenName = InputResourceName,
        };

        return defaultHostManagementConfigurationResult;
    }

} // End Of Class

public static class DefaultHostManagementConfigurationFactoryExtensions
{
}
