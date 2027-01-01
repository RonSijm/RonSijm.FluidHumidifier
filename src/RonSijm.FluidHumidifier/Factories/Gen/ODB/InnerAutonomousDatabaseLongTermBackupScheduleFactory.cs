// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ODB;

public class InnerAutonomousDatabaseLongTermBackupScheduleFactory(Action<Humidifier.ODB.AutonomousDatabaseTypes.LongTermBackupSchedule> factoryAction = null) : SubResourceFactory<Humidifier.ODB.AutonomousDatabaseTypes.LongTermBackupSchedule>
{

    protected override Humidifier.ODB.AutonomousDatabaseTypes.LongTermBackupSchedule Create()
    {
        var longTermBackupScheduleResult = CreateLongTermBackupSchedule();
        factoryAction?.Invoke(longTermBackupScheduleResult);

        return longTermBackupScheduleResult;
    }

    private Humidifier.ODB.AutonomousDatabaseTypes.LongTermBackupSchedule CreateLongTermBackupSchedule()
    {
        var longTermBackupScheduleResult = new Humidifier.ODB.AutonomousDatabaseTypes.LongTermBackupSchedule();

        return longTermBackupScheduleResult;
    }

} // End Of Class

public static class InnerAutonomousDatabaseLongTermBackupScheduleFactoryExtensions
{
}
