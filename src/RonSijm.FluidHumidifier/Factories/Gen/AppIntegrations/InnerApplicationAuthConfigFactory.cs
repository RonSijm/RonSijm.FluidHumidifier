// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.AppIntegrations;

public class InnerApplicationAuthConfigFactory(Action<Humidifier.AppIntegrations.ApplicationTypes.AuthConfig> factoryAction = null) : SubResourceFactory<Humidifier.AppIntegrations.ApplicationTypes.AuthConfig>
{

    protected override Humidifier.AppIntegrations.ApplicationTypes.AuthConfig Create()
    {
        var authConfigResult = CreateAuthConfig();
        factoryAction?.Invoke(authConfigResult);

        return authConfigResult;
    }

    private Humidifier.AppIntegrations.ApplicationTypes.AuthConfig CreateAuthConfig()
    {
        var authConfigResult = new Humidifier.AppIntegrations.ApplicationTypes.AuthConfig();

        return authConfigResult;
    }

} // End Of Class

public static class InnerApplicationAuthConfigFactoryExtensions
{
}
