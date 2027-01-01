// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ODB;

public class InnerAutonomousDatabaseDatabaseToolFactory(Action<Humidifier.ODB.AutonomousDatabaseTypes.DatabaseTool> factoryAction = null) : SubResourceFactory<Humidifier.ODB.AutonomousDatabaseTypes.DatabaseTool>
{

    protected override Humidifier.ODB.AutonomousDatabaseTypes.DatabaseTool Create()
    {
        var databaseToolResult = CreateDatabaseTool();
        factoryAction?.Invoke(databaseToolResult);

        return databaseToolResult;
    }

    private Humidifier.ODB.AutonomousDatabaseTypes.DatabaseTool CreateDatabaseTool()
    {
        var databaseToolResult = new Humidifier.ODB.AutonomousDatabaseTypes.DatabaseTool();

        return databaseToolResult;
    }

} // End Of Class

public static class InnerAutonomousDatabaseDatabaseToolFactoryExtensions
{
}
