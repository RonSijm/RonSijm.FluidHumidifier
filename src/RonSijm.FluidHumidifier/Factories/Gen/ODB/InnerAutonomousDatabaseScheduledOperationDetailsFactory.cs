// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ODB;

public class InnerAutonomousDatabaseScheduledOperationDetailsFactory(Action<Humidifier.ODB.AutonomousDatabaseTypes.ScheduledOperationDetails> factoryAction = null) : SubResourceFactory<Humidifier.ODB.AutonomousDatabaseTypes.ScheduledOperationDetails>
{

    protected override Humidifier.ODB.AutonomousDatabaseTypes.ScheduledOperationDetails Create()
    {
        var scheduledOperationDetailsResult = CreateScheduledOperationDetails();
        factoryAction?.Invoke(scheduledOperationDetailsResult);

        return scheduledOperationDetailsResult;
    }

    private Humidifier.ODB.AutonomousDatabaseTypes.ScheduledOperationDetails CreateScheduledOperationDetails()
    {
        var scheduledOperationDetailsResult = new Humidifier.ODB.AutonomousDatabaseTypes.ScheduledOperationDetails();

        return scheduledOperationDetailsResult;
    }

} // End Of Class

public static class InnerAutonomousDatabaseScheduledOperationDetailsFactoryExtensions
{
}
