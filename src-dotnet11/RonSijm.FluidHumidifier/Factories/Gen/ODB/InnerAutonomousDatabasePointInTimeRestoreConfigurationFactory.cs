// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ODB;

public class InnerAutonomousDatabasePointInTimeRestoreConfigurationFactory(Action<Humidifier.ODB.AutonomousDatabaseTypes.PointInTimeRestoreConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.ODB.AutonomousDatabaseTypes.PointInTimeRestoreConfiguration>
{

    protected override Humidifier.ODB.AutonomousDatabaseTypes.PointInTimeRestoreConfiguration Create()
    {
        var pointInTimeRestoreConfigurationResult = CreatePointInTimeRestoreConfiguration();
        factoryAction?.Invoke(pointInTimeRestoreConfigurationResult);

        return pointInTimeRestoreConfigurationResult;
    }

    private Humidifier.ODB.AutonomousDatabaseTypes.PointInTimeRestoreConfiguration CreatePointInTimeRestoreConfiguration()
    {
        var pointInTimeRestoreConfigurationResult = new Humidifier.ODB.AutonomousDatabaseTypes.PointInTimeRestoreConfiguration();

        return pointInTimeRestoreConfigurationResult;
    }

} // End Of Class

public static class InnerAutonomousDatabasePointInTimeRestoreConfigurationFactoryExtensions
{
}
