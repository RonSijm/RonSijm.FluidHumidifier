// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.Athena;

public class SystemTablesFactory(string resourceName = null, Action<Humidifier.Athena.SystemTables> factoryAction = null) : ResourceFactory<Humidifier.Athena.SystemTables>(resourceName)
{

    protected override Humidifier.Athena.SystemTables Create()
    {
        var systemTablesResult = CreateSystemTables();
        factoryAction?.Invoke(systemTablesResult);

        return systemTablesResult;
    }

    private Humidifier.Athena.SystemTables CreateSystemTables()
    {
        var systemTablesResult = new Humidifier.Athena.SystemTables
        {
            GivenName = InputResourceName,
        };

        return systemTablesResult;
    }

} // End Of Class

public static class SystemTablesFactoryExtensions
{
}
