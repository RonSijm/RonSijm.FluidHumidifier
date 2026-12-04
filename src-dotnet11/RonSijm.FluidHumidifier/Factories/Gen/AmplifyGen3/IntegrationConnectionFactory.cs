// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AmplifyGen3;

public class IntegrationConnectionFactory(string resourceName = null, Action<Humidifier.AmplifyGen3.IntegrationConnection> factoryAction = null) : ResourceFactory<Humidifier.AmplifyGen3.IntegrationConnection>(resourceName)
{

    protected override Humidifier.AmplifyGen3.IntegrationConnection Create()
    {
        var integrationConnectionResult = CreateIntegrationConnection();
        factoryAction?.Invoke(integrationConnectionResult);

        return integrationConnectionResult;
    }

    private Humidifier.AmplifyGen3.IntegrationConnection CreateIntegrationConnection()
    {
        var integrationConnectionResult = new Humidifier.AmplifyGen3.IntegrationConnection
        {
            GivenName = InputResourceName,
        };

        return integrationConnectionResult;
    }

} // End Of Class

public static class IntegrationConnectionFactoryExtensions
{
}
