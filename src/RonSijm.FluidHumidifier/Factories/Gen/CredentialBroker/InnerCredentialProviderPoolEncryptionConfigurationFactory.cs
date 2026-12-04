// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CredentialBroker;

public class InnerCredentialProviderPoolEncryptionConfigurationFactory(Action<Humidifier.CredentialBroker.CredentialProviderPoolTypes.EncryptionConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.CredentialBroker.CredentialProviderPoolTypes.EncryptionConfiguration>
{

    internal InnerCredentialProviderPoolCustomerManagedEncryptionFactory CustomerManagedFactory { get; set; }

    protected override Humidifier.CredentialBroker.CredentialProviderPoolTypes.EncryptionConfiguration Create()
    {
        var encryptionConfigurationResult = CreateEncryptionConfiguration();
        factoryAction?.Invoke(encryptionConfigurationResult);

        return encryptionConfigurationResult;
    }

    private Humidifier.CredentialBroker.CredentialProviderPoolTypes.EncryptionConfiguration CreateEncryptionConfiguration()
    {
        var encryptionConfigurationResult = new Humidifier.CredentialBroker.CredentialProviderPoolTypes.EncryptionConfiguration();

        return encryptionConfigurationResult;
    }
    public override void CreateChildren(Humidifier.CredentialBroker.CredentialProviderPoolTypes.EncryptionConfiguration result)
    {
        base.CreateChildren(result);

        result.CustomerManaged ??= CustomerManagedFactory?.Build();
    }

} // End Of Class

public static class InnerCredentialProviderPoolEncryptionConfigurationFactoryExtensions
{
    public static CombinedResult<InnerCredentialProviderPoolEncryptionConfigurationFactory, InnerCredentialProviderPoolCustomerManagedEncryptionFactory> WithCustomerManaged(this InnerCredentialProviderPoolEncryptionConfigurationFactory parentFactory, Action<Humidifier.CredentialBroker.CredentialProviderPoolTypes.CustomerManagedEncryption> subFactoryAction = null)
    {
        parentFactory.CustomerManagedFactory = new InnerCredentialProviderPoolCustomerManagedEncryptionFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.CustomerManagedFactory);
    }

    public static CombinedResult<InnerCredentialProviderPoolEncryptionConfigurationFactory, T1, InnerCredentialProviderPoolCustomerManagedEncryptionFactory> WithCustomerManaged<T1>(this CombinedResult<InnerCredentialProviderPoolEncryptionConfigurationFactory, T1> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderPoolTypes.CustomerManagedEncryption> subFactoryAction = null) => new (combinedResult, combinedResult, WithCustomerManaged(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCredentialProviderPoolEncryptionConfigurationFactory, InnerCredentialProviderPoolCustomerManagedEncryptionFactory> WithCustomerManaged<T1>(this CombinedResult<T1, InnerCredentialProviderPoolEncryptionConfigurationFactory> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderPoolTypes.CustomerManagedEncryption> subFactoryAction = null) => new (combinedResult, combinedResult, WithCustomerManaged(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerCredentialProviderPoolEncryptionConfigurationFactory, T1, T2, InnerCredentialProviderPoolCustomerManagedEncryptionFactory> WithCustomerManaged<T1, T2>(this CombinedResult<InnerCredentialProviderPoolEncryptionConfigurationFactory, T1, T2> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderPoolTypes.CustomerManagedEncryption> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCustomerManaged(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCredentialProviderPoolEncryptionConfigurationFactory, T2, InnerCredentialProviderPoolCustomerManagedEncryptionFactory> WithCustomerManaged<T1, T2>(this CombinedResult<T1, InnerCredentialProviderPoolEncryptionConfigurationFactory, T2> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderPoolTypes.CustomerManagedEncryption> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCustomerManaged(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCredentialProviderPoolEncryptionConfigurationFactory, InnerCredentialProviderPoolCustomerManagedEncryptionFactory> WithCustomerManaged<T1, T2>(this CombinedResult<T1, T2, InnerCredentialProviderPoolEncryptionConfigurationFactory> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderPoolTypes.CustomerManagedEncryption> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCustomerManaged(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerCredentialProviderPoolEncryptionConfigurationFactory, T1, T2, T3, InnerCredentialProviderPoolCustomerManagedEncryptionFactory> WithCustomerManaged<T1, T2, T3>(this CombinedResult<InnerCredentialProviderPoolEncryptionConfigurationFactory, T1, T2, T3> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderPoolTypes.CustomerManagedEncryption> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCustomerManaged(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCredentialProviderPoolEncryptionConfigurationFactory, T2, T3, InnerCredentialProviderPoolCustomerManagedEncryptionFactory> WithCustomerManaged<T1, T2, T3>(this CombinedResult<T1, InnerCredentialProviderPoolEncryptionConfigurationFactory, T2, T3> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderPoolTypes.CustomerManagedEncryption> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCustomerManaged(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCredentialProviderPoolEncryptionConfigurationFactory, T3, InnerCredentialProviderPoolCustomerManagedEncryptionFactory> WithCustomerManaged<T1, T2, T3>(this CombinedResult<T1, T2, InnerCredentialProviderPoolEncryptionConfigurationFactory, T3> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderPoolTypes.CustomerManagedEncryption> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCustomerManaged(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerCredentialProviderPoolEncryptionConfigurationFactory, InnerCredentialProviderPoolCustomerManagedEncryptionFactory> WithCustomerManaged<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerCredentialProviderPoolEncryptionConfigurationFactory> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderPoolTypes.CustomerManagedEncryption> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCustomerManaged(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerCredentialProviderPoolEncryptionConfigurationFactory, T1, T2, T3, T4, InnerCredentialProviderPoolCustomerManagedEncryptionFactory> WithCustomerManaged<T1, T2, T3, T4>(this CombinedResult<InnerCredentialProviderPoolEncryptionConfigurationFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderPoolTypes.CustomerManagedEncryption> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCustomerManaged(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCredentialProviderPoolEncryptionConfigurationFactory, T2, T3, T4, InnerCredentialProviderPoolCustomerManagedEncryptionFactory> WithCustomerManaged<T1, T2, T3, T4>(this CombinedResult<T1, InnerCredentialProviderPoolEncryptionConfigurationFactory, T2, T3, T4> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderPoolTypes.CustomerManagedEncryption> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCustomerManaged(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCredentialProviderPoolEncryptionConfigurationFactory, T3, T4, InnerCredentialProviderPoolCustomerManagedEncryptionFactory> WithCustomerManaged<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerCredentialProviderPoolEncryptionConfigurationFactory, T3, T4> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderPoolTypes.CustomerManagedEncryption> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCustomerManaged(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerCredentialProviderPoolEncryptionConfigurationFactory, T4, InnerCredentialProviderPoolCustomerManagedEncryptionFactory> WithCustomerManaged<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerCredentialProviderPoolEncryptionConfigurationFactory, T4> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderPoolTypes.CustomerManagedEncryption> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCustomerManaged(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerCredentialProviderPoolEncryptionConfigurationFactory, InnerCredentialProviderPoolCustomerManagedEncryptionFactory> WithCustomerManaged<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerCredentialProviderPoolEncryptionConfigurationFactory> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderPoolTypes.CustomerManagedEncryption> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCustomerManaged(combinedResult.T5, subFactoryAction).T2);
}
