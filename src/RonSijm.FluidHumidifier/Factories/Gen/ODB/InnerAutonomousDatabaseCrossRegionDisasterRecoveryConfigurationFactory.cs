// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ODB;

public class InnerAutonomousDatabaseCrossRegionDisasterRecoveryConfigurationFactory(Action<Humidifier.ODB.AutonomousDatabaseTypes.CrossRegionDisasterRecoveryConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.ODB.AutonomousDatabaseTypes.CrossRegionDisasterRecoveryConfiguration>
{

    protected override Humidifier.ODB.AutonomousDatabaseTypes.CrossRegionDisasterRecoveryConfiguration Create()
    {
        var crossRegionDisasterRecoveryConfigurationResult = CreateCrossRegionDisasterRecoveryConfiguration();
        factoryAction?.Invoke(crossRegionDisasterRecoveryConfigurationResult);

        return crossRegionDisasterRecoveryConfigurationResult;
    }

    private Humidifier.ODB.AutonomousDatabaseTypes.CrossRegionDisasterRecoveryConfiguration CreateCrossRegionDisasterRecoveryConfiguration()
    {
        var crossRegionDisasterRecoveryConfigurationResult = new Humidifier.ODB.AutonomousDatabaseTypes.CrossRegionDisasterRecoveryConfiguration();

        return crossRegionDisasterRecoveryConfigurationResult;
    }

} // End Of Class

public static class InnerAutonomousDatabaseCrossRegionDisasterRecoveryConfigurationFactoryExtensions
{
}
