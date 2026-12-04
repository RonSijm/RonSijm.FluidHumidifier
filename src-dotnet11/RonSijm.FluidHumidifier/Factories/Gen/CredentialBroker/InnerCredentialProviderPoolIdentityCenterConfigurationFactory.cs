// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CredentialBroker;

public class InnerCredentialProviderPoolIdentityCenterConfigurationFactory(Action<Humidifier.CredentialBroker.CredentialProviderPoolTypes.IdentityCenterConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.CredentialBroker.CredentialProviderPoolTypes.IdentityCenterConfiguration>
{

    protected override Humidifier.CredentialBroker.CredentialProviderPoolTypes.IdentityCenterConfiguration Create()
    {
        var identityCenterConfigurationResult = CreateIdentityCenterConfiguration();
        factoryAction?.Invoke(identityCenterConfigurationResult);

        return identityCenterConfigurationResult;
    }

    private Humidifier.CredentialBroker.CredentialProviderPoolTypes.IdentityCenterConfiguration CreateIdentityCenterConfiguration()
    {
        var identityCenterConfigurationResult = new Humidifier.CredentialBroker.CredentialProviderPoolTypes.IdentityCenterConfiguration();

        return identityCenterConfigurationResult;
    }

} // End Of Class

public static class InnerCredentialProviderPoolIdentityCenterConfigurationFactoryExtensions
{
}
