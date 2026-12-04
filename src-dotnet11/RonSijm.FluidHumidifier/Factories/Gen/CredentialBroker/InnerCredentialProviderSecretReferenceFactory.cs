// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CredentialBroker;

public class InnerCredentialProviderSecretReferenceFactory(Action<Humidifier.CredentialBroker.CredentialProviderTypes.SecretReference> factoryAction = null) : SubResourceFactory<Humidifier.CredentialBroker.CredentialProviderTypes.SecretReference>
{

    protected override Humidifier.CredentialBroker.CredentialProviderTypes.SecretReference Create()
    {
        var secretReferenceResult = CreateSecretReference();
        factoryAction?.Invoke(secretReferenceResult);

        return secretReferenceResult;
    }

    private Humidifier.CredentialBroker.CredentialProviderTypes.SecretReference CreateSecretReference()
    {
        var secretReferenceResult = new Humidifier.CredentialBroker.CredentialProviderTypes.SecretReference();

        return secretReferenceResult;
    }

} // End Of Class

public static class InnerCredentialProviderSecretReferenceFactoryExtensions
{
}
