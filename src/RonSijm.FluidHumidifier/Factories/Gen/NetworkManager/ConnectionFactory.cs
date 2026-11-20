// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.NetworkManager;

public class ConnectionFactory(string resourceName = null, Action<Humidifier.NetworkManager.Connection> factoryAction = null) : ResourceFactory<Humidifier.NetworkManager.Connection>(resourceName)
{

    protected override Humidifier.NetworkManager.Connection Create()
    {
        var connectionResult = CreateConnection();
        factoryAction?.Invoke(connectionResult);

        return connectionResult;
    }

    private Humidifier.NetworkManager.Connection CreateConnection()
    {
        var connectionResult = new Humidifier.NetworkManager.Connection
        {
            GivenName = InputResourceName,
        };

        return connectionResult;
    }

} // End Of Class

public static class ConnectionFactoryExtensions
{
}
