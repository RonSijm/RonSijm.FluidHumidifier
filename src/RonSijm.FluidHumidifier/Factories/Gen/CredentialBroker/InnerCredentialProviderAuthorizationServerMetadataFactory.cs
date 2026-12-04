// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CredentialBroker;

public class InnerCredentialProviderAuthorizationServerMetadataFactory(Action<Humidifier.CredentialBroker.CredentialProviderTypes.AuthorizationServerMetadata> factoryAction = null) : SubResourceFactory<Humidifier.CredentialBroker.CredentialProviderTypes.AuthorizationServerMetadata>
{

    protected override Humidifier.CredentialBroker.CredentialProviderTypes.AuthorizationServerMetadata Create()
    {
        var authorizationServerMetadataResult = CreateAuthorizationServerMetadata();
        factoryAction?.Invoke(authorizationServerMetadataResult);

        return authorizationServerMetadataResult;
    }

    private Humidifier.CredentialBroker.CredentialProviderTypes.AuthorizationServerMetadata CreateAuthorizationServerMetadata()
    {
        var authorizationServerMetadataResult = new Humidifier.CredentialBroker.CredentialProviderTypes.AuthorizationServerMetadata();

        return authorizationServerMetadataResult;
    }

} // End Of Class

public static class InnerCredentialProviderAuthorizationServerMetadataFactoryExtensions
{
}
