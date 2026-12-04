// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AmplifyGen3;

public class InnerEnvironmentDatabaseS3ConfigFactory(Action<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseS3Config> factoryAction = null) : SubResourceFactory<Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseS3Config>
{

    protected override Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseS3Config Create()
    {
        var databaseS3ConfigResult = CreateDatabaseS3Config();
        factoryAction?.Invoke(databaseS3ConfigResult);

        return databaseS3ConfigResult;
    }

    private Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseS3Config CreateDatabaseS3Config()
    {
        var databaseS3ConfigResult = new Humidifier.AmplifyGen3.EnvironmentTypes.DatabaseS3Config();

        return databaseS3ConfigResult;
    }

} // End Of Class

public static class InnerEnvironmentDatabaseS3ConfigFactoryExtensions
{
}
