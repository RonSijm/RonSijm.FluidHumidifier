// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.APIPortal;

public class InnerPortalCognitoConfigFactory(Action<Humidifier.APIPortal.PortalTypes.CognitoConfig> factoryAction = null) : SubResourceFactory<Humidifier.APIPortal.PortalTypes.CognitoConfig>
{

    protected override Humidifier.APIPortal.PortalTypes.CognitoConfig Create()
    {
        var cognitoConfigResult = CreateCognitoConfig();
        factoryAction?.Invoke(cognitoConfigResult);

        return cognitoConfigResult;
    }

    private Humidifier.APIPortal.PortalTypes.CognitoConfig CreateCognitoConfig()
    {
        var cognitoConfigResult = new Humidifier.APIPortal.PortalTypes.CognitoConfig();

        return cognitoConfigResult;
    }

} // End Of Class

public static class InnerPortalCognitoConfigFactoryExtensions
{
}
