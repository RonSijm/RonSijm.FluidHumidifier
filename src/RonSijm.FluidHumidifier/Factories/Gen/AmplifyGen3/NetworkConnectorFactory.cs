// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AmplifyGen3;

public class NetworkConnectorFactory(string resourceName = null, Action<Humidifier.AmplifyGen3.NetworkConnector> factoryAction = null) : ResourceFactory<Humidifier.AmplifyGen3.NetworkConnector>(resourceName)
{

    protected override Humidifier.AmplifyGen3.NetworkConnector Create()
    {
        var networkConnectorResult = CreateNetworkConnector();
        factoryAction?.Invoke(networkConnectorResult);

        return networkConnectorResult;
    }

    private Humidifier.AmplifyGen3.NetworkConnector CreateNetworkConnector()
    {
        var networkConnectorResult = new Humidifier.AmplifyGen3.NetworkConnector
        {
            GivenName = InputResourceName,
        };

        return networkConnectorResult;
    }

} // End Of Class

public static class NetworkConnectorFactoryExtensions
{
}
