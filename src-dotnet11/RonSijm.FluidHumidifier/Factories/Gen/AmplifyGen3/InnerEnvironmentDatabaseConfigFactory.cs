// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AmplifyGen3;

public class InnerEnvironmentDatabaseConfigFactory(Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseConfig> factoryAction = null) : SubResourceFactory<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseConfig>
{

    protected override Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseConfig Create()
    {
        var databaseConfigResult = CreateDatabaseConfig();
        factoryAction?.Invoke(databaseConfigResult);

        return databaseConfigResult;
    }

    private Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseConfig CreateDatabaseConfig()
    {
        var databaseConfigResult = new Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseConfig();

        return databaseConfigResult;
    }

} // End Of Class

public static class InnerEnvironmentDatabaseConfigFactoryExtensions
{
}
