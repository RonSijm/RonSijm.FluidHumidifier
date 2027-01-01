// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ODB;

public class InnerAutonomousDatabaseAdminPasswordSourceConfigurationFactory(Action<Humidifier.ODB.AutonomousDatabaseTypes.AdminPasswordSourceConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.ODB.AutonomousDatabaseTypes.AdminPasswordSourceConfiguration>
{

    protected override Humidifier.ODB.AutonomousDatabaseTypes.AdminPasswordSourceConfiguration Create()
    {
        var adminPasswordSourceConfigurationResult = CreateAdminPasswordSourceConfiguration();
        factoryAction?.Invoke(adminPasswordSourceConfigurationResult);

        return adminPasswordSourceConfigurationResult;
    }

    private Humidifier.ODB.AutonomousDatabaseTypes.AdminPasswordSourceConfiguration CreateAdminPasswordSourceConfiguration()
    {
        var adminPasswordSourceConfigurationResult = new Humidifier.ODB.AutonomousDatabaseTypes.AdminPasswordSourceConfiguration();

        return adminPasswordSourceConfigurationResult;
    }

} // End Of Class

public static class InnerAutonomousDatabaseAdminPasswordSourceConfigurationFactoryExtensions
{
}
