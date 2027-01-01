// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.SES;

public class InnerConfigurationSetListManagementOptionsFactory(Action<Humidifier.SES.ConfigurationSetTypes.ListManagementOptions> factoryAction = null) : SubResourceFactory<Humidifier.SES.ConfigurationSetTypes.ListManagementOptions>
{

    protected override Humidifier.SES.ConfigurationSetTypes.ListManagementOptions Create()
    {
        var listManagementOptionsResult = CreateListManagementOptions();
        factoryAction?.Invoke(listManagementOptionsResult);

        return listManagementOptionsResult;
    }

    private Humidifier.SES.ConfigurationSetTypes.ListManagementOptions CreateListManagementOptions()
    {
        var listManagementOptionsResult = new Humidifier.SES.ConfigurationSetTypes.ListManagementOptions();

        return listManagementOptionsResult;
    }

} // End Of Class

public static class InnerConfigurationSetListManagementOptionsFactoryExtensions
{
}
