// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AmplifyGen3;

public class InnerAppDatabaseConfigFactory(Action<Humidifier.AmplifyGen3.AppTypes.DatabaseConfig> factoryAction = null) : SubResourceFactory<Humidifier.AmplifyGen3.AppTypes.DatabaseConfig>
{

    protected override Humidifier.AmplifyGen3.AppTypes.DatabaseConfig Create()
    {
        var databaseConfigResult = CreateDatabaseConfig();
        factoryAction?.Invoke(databaseConfigResult);

        return databaseConfigResult;
    }

    private Humidifier.AmplifyGen3.AppTypes.DatabaseConfig CreateDatabaseConfig()
    {
        var databaseConfigResult = new Humidifier.AmplifyGen3.AppTypes.DatabaseConfig();

        return databaseConfigResult;
    }

} // End Of Class

public static class InnerAppDatabaseConfigFactoryExtensions
{
}
