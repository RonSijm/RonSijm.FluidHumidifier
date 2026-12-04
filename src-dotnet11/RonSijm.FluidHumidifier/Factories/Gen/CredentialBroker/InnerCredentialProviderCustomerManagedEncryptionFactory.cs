// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CredentialBroker;

public class InnerCredentialProviderCustomerManagedEncryptionFactory(Action<Humidifier.CredentialBroker.CredentialProviderTypes.CustomerManagedEncryption> factoryAction = null) : SubResourceFactory<Humidifier.CredentialBroker.CredentialProviderTypes.CustomerManagedEncryption>
{

    protected override Humidifier.CredentialBroker.CredentialProviderTypes.CustomerManagedEncryption Create()
    {
        var customerManagedEncryptionResult = CreateCustomerManagedEncryption();
        factoryAction?.Invoke(customerManagedEncryptionResult);

        return customerManagedEncryptionResult;
    }

    private Humidifier.CredentialBroker.CredentialProviderTypes.CustomerManagedEncryption CreateCustomerManagedEncryption()
    {
        var customerManagedEncryptionResult = new Humidifier.CredentialBroker.CredentialProviderTypes.CustomerManagedEncryption();

        return customerManagedEncryptionResult;
    }

} // End Of Class

public static class InnerCredentialProviderCustomerManagedEncryptionFactoryExtensions
{
}
