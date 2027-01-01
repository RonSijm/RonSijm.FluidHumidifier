// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.BedrockAgentCore;

public class InnerOAuth2CredentialProviderTokenRefreshConfigFactory(Action<Humidifier.BedrockAgentCore.OAuth2CredentialProviderTypes.TokenRefreshConfig> factoryAction = null) : SubResourceFactory<Humidifier.BedrockAgentCore.OAuth2CredentialProviderTypes.TokenRefreshConfig>
{

    protected override Humidifier.BedrockAgentCore.OAuth2CredentialProviderTypes.TokenRefreshConfig Create()
    {
        var tokenRefreshConfigResult = CreateTokenRefreshConfig();
        factoryAction?.Invoke(tokenRefreshConfigResult);

        return tokenRefreshConfigResult;
    }

    private Humidifier.BedrockAgentCore.OAuth2CredentialProviderTypes.TokenRefreshConfig CreateTokenRefreshConfig()
    {
        var tokenRefreshConfigResult = new Humidifier.BedrockAgentCore.OAuth2CredentialProviderTypes.TokenRefreshConfig();

        return tokenRefreshConfigResult;
    }

} // End Of Class

public static class InnerOAuth2CredentialProviderTokenRefreshConfigFactoryExtensions
{
}
