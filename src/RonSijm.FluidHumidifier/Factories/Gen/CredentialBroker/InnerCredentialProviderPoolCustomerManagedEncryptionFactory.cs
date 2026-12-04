// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CredentialBroker;

public class InnerCredentialProviderPoolCustomerManagedEncryptionFactory(Action<Humidifier.CredentialBroker.CredentialProviderPoolTypes.CustomerManagedEncryption> factoryAction = null) : SubResourceFactory<Humidifier.CredentialBroker.CredentialProviderPoolTypes.CustomerManagedEncryption>
{

    protected override Humidifier.CredentialBroker.CredentialProviderPoolTypes.CustomerManagedEncryption Create()
    {
        var customerManagedEncryptionResult = CreateCustomerManagedEncryption();
        factoryAction?.Invoke(customerManagedEncryptionResult);

        return customerManagedEncryptionResult;
    }

    private Humidifier.CredentialBroker.CredentialProviderPoolTypes.CustomerManagedEncryption CreateCustomerManagedEncryption()
    {
        var customerManagedEncryptionResult = new Humidifier.CredentialBroker.CredentialProviderPoolTypes.CustomerManagedEncryption();

        return customerManagedEncryptionResult;
    }

} // End Of Class

public static class InnerCredentialProviderPoolCustomerManagedEncryptionFactoryExtensions
{
}
