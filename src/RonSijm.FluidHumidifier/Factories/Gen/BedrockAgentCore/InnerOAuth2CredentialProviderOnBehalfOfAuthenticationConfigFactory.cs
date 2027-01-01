// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.BedrockAgentCore;

public class InnerOAuth2CredentialProviderOnBehalfOfAuthenticationConfigFactory(Action<Humidifier.BedrockAgentCore.OAuth2CredentialProviderTypes.OnBehalfOfAuthenticationConfig> factoryAction = null) : SubResourceFactory<Humidifier.BedrockAgentCore.OAuth2CredentialProviderTypes.OnBehalfOfAuthenticationConfig>
{

    protected override Humidifier.BedrockAgentCore.OAuth2CredentialProviderTypes.OnBehalfOfAuthenticationConfig Create()
    {
        var onBehalfOfAuthenticationConfigResult = CreateOnBehalfOfAuthenticationConfig();
        factoryAction?.Invoke(onBehalfOfAuthenticationConfigResult);

        return onBehalfOfAuthenticationConfigResult;
    }

    private Humidifier.BedrockAgentCore.OAuth2CredentialProviderTypes.OnBehalfOfAuthenticationConfig CreateOnBehalfOfAuthenticationConfig()
    {
        var onBehalfOfAuthenticationConfigResult = new Humidifier.BedrockAgentCore.OAuth2CredentialProviderTypes.OnBehalfOfAuthenticationConfig();

        return onBehalfOfAuthenticationConfigResult;
    }

} // End Of Class

public static class InnerOAuth2CredentialProviderOnBehalfOfAuthenticationConfigFactoryExtensions
{
}
