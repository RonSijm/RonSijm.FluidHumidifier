// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ODB;

public class InnerAutonomousDatabaseResourcePoolSummaryFactory(Action<Humidifier.ODB.AutonomousDatabaseTypes.ResourcePoolSummary> factoryAction = null) : SubResourceFactory<Humidifier.ODB.AutonomousDatabaseTypes.ResourcePoolSummary>
{

    protected override Humidifier.ODB.AutonomousDatabaseTypes.ResourcePoolSummary Create()
    {
        var resourcePoolSummaryResult = CreateResourcePoolSummary();
        factoryAction?.Invoke(resourcePoolSummaryResult);

        return resourcePoolSummaryResult;
    }

    private Humidifier.ODB.AutonomousDatabaseTypes.ResourcePoolSummary CreateResourcePoolSummary()
    {
        var resourcePoolSummaryResult = new Humidifier.ODB.AutonomousDatabaseTypes.ResourcePoolSummary();

        return resourcePoolSummaryResult;
    }

} // End Of Class

public static class InnerAutonomousDatabaseResourcePoolSummaryFactoryExtensions
{
}
