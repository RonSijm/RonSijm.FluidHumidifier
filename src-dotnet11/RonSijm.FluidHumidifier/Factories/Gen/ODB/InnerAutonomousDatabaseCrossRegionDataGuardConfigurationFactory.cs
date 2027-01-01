// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ODB;

public class InnerAutonomousDatabaseCrossRegionDataGuardConfigurationFactory(Action<Humidifier.ODB.AutonomousDatabaseTypes.CrossRegionDataGuardConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.ODB.AutonomousDatabaseTypes.CrossRegionDataGuardConfiguration>
{

    protected override Humidifier.ODB.AutonomousDatabaseTypes.CrossRegionDataGuardConfiguration Create()
    {
        var crossRegionDataGuardConfigurationResult = CreateCrossRegionDataGuardConfiguration();
        factoryAction?.Invoke(crossRegionDataGuardConfigurationResult);

        return crossRegionDataGuardConfigurationResult;
    }

    private Humidifier.ODB.AutonomousDatabaseTypes.CrossRegionDataGuardConfiguration CreateCrossRegionDataGuardConfiguration()
    {
        var crossRegionDataGuardConfigurationResult = new Humidifier.ODB.AutonomousDatabaseTypes.CrossRegionDataGuardConfiguration();

        return crossRegionDataGuardConfigurationResult;
    }

} // End Of Class

public static class InnerAutonomousDatabaseCrossRegionDataGuardConfigurationFactoryExtensions
{
}
