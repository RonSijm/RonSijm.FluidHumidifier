// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.ApiGateway;

public class InnerAuthorizerJwtConfigurationFactory(Action<Humidifier.ApiGateway.AuthorizerTypes.JwtConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.ApiGateway.AuthorizerTypes.JwtConfiguration>
{

    protected override Humidifier.ApiGateway.AuthorizerTypes.JwtConfiguration Create()
    {
        var jwtConfigurationResult = CreateJwtConfiguration();
        factoryAction?.Invoke(jwtConfigurationResult);

        return jwtConfigurationResult;
    }

    private Humidifier.ApiGateway.AuthorizerTypes.JwtConfiguration CreateJwtConfiguration()
    {
        var jwtConfigurationResult = new Humidifier.ApiGateway.AuthorizerTypes.JwtConfiguration();

        return jwtConfigurationResult;
    }

} // End Of Class

public static class InnerAuthorizerJwtConfigurationFactoryExtensions
{
}
