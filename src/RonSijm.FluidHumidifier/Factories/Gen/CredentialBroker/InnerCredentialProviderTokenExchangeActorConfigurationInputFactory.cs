// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CredentialBroker;

public class InnerCredentialProviderTokenExchangeActorConfigurationInputFactory(Action<Humidifier.CredentialBroker.CredentialProviderTypes.TokenExchangeActorConfigurationInput> factoryAction = null) : SubResourceFactory<Humidifier.CredentialBroker.CredentialProviderTypes.TokenExchangeActorConfigurationInput>
{

    protected override Humidifier.CredentialBroker.CredentialProviderTypes.TokenExchangeActorConfigurationInput Create()
    {
        var tokenExchangeActorConfigurationInputResult = CreateTokenExchangeActorConfigurationInput();
        factoryAction?.Invoke(tokenExchangeActorConfigurationInputResult);

        return tokenExchangeActorConfigurationInputResult;
    }

    private Humidifier.CredentialBroker.CredentialProviderTypes.TokenExchangeActorConfigurationInput CreateTokenExchangeActorConfigurationInput()
    {
        var tokenExchangeActorConfigurationInputResult = new Humidifier.CredentialBroker.CredentialProviderTypes.TokenExchangeActorConfigurationInput();

        return tokenExchangeActorConfigurationInputResult;
    }

} // End Of Class

public static class InnerCredentialProviderTokenExchangeActorConfigurationInputFactoryExtensions
{
}
