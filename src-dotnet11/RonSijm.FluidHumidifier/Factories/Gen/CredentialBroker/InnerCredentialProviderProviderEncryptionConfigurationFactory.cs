// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CredentialBroker;

public class InnerCredentialProviderProviderEncryptionConfigurationFactory(Action<Humidifier.CredentialBroker.CredentialProviderTypes.ProviderEncryptionConfiguration> factoryAction = null) : SubResourceFactory<Humidifier.CredentialBroker.CredentialProviderTypes.ProviderEncryptionConfiguration>
{

    internal InnerCredentialProviderCustomerManagedEncryptionFactory CustomerManagedFactory { get; set; }

    protected override Humidifier.CredentialBroker.CredentialProviderTypes.ProviderEncryptionConfiguration Create()
    {
        var providerEncryptionConfigurationResult = CreateProviderEncryptionConfiguration();
        factoryAction?.Invoke(providerEncryptionConfigurationResult);

        return providerEncryptionConfigurationResult;
    }

    private Humidifier.CredentialBroker.CredentialProviderTypes.ProviderEncryptionConfiguration CreateProviderEncryptionConfiguration()
    {
        var providerEncryptionConfigurationResult = new Humidifier.CredentialBroker.CredentialProviderTypes.ProviderEncryptionConfiguration();

        return providerEncryptionConfigurationResult;
    }
    public override void CreateChildren(Humidifier.CredentialBroker.CredentialProviderTypes.ProviderEncryptionConfiguration result)
    {
        base.CreateChildren(result);

        result.CustomerManaged ??= CustomerManagedFactory?.Build();
    }

} // End Of Class

public static class InnerCredentialProviderProviderEncryptionConfigurationFactoryExtensions
{
    public static CombinedResult<InnerCredentialProviderProviderEncryptionConfigurationFactory, InnerCredentialProviderCustomerManagedEncryptionFactory> WithCustomerManaged(this InnerCredentialProviderProviderEncryptionConfigurationFactory parentFactory, Action<Humidifier.CredentialBroker.CredentialProviderTypes.CustomerManagedEncryption> subFactoryAction = null)
    {
        parentFactory.CustomerManagedFactory = new InnerCredentialProviderCustomerManagedEncryptionFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.CustomerManagedFactory);
    }

    public static CombinedResult<InnerCredentialProviderProviderEncryptionConfigurationFactory, T1, InnerCredentialProviderCustomerManagedEncryptionFactory> WithCustomerManaged<T1>(this CombinedResult<InnerCredentialProviderProviderEncryptionConfigurationFactory, T1> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.CustomerManagedEncryption> subFactoryAction = null) => new (combinedResult, combinedResult, WithCustomerManaged(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCredentialProviderProviderEncryptionConfigurationFactory, InnerCredentialProviderCustomerManagedEncryptionFactory> WithCustomerManaged<T1>(this CombinedResult<T1, InnerCredentialProviderProviderEncryptionConfigurationFactory> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.CustomerManagedEncryption> subFactoryAction = null) => new (combinedResult, combinedResult, WithCustomerManaged(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerCredentialProviderProviderEncryptionConfigurationFactory, T1, T2, InnerCredentialProviderCustomerManagedEncryptionFactory> WithCustomerManaged<T1, T2>(this CombinedResult<InnerCredentialProviderProviderEncryptionConfigurationFactory, T1, T2> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.CustomerManagedEncryption> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCustomerManaged(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCredentialProviderProviderEncryptionConfigurationFactory, T2, InnerCredentialProviderCustomerManagedEncryptionFactory> WithCustomerManaged<T1, T2>(this CombinedResult<T1, InnerCredentialProviderProviderEncryptionConfigurationFactory, T2> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.CustomerManagedEncryption> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCustomerManaged(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCredentialProviderProviderEncryptionConfigurationFactory, InnerCredentialProviderCustomerManagedEncryptionFactory> WithCustomerManaged<T1, T2>(this CombinedResult<T1, T2, InnerCredentialProviderProviderEncryptionConfigurationFactory> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.CustomerManagedEncryption> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithCustomerManaged(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerCredentialProviderProviderEncryptionConfigurationFactory, T1, T2, T3, InnerCredentialProviderCustomerManagedEncryptionFactory> WithCustomerManaged<T1, T2, T3>(this CombinedResult<InnerCredentialProviderProviderEncryptionConfigurationFactory, T1, T2, T3> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.CustomerManagedEncryption> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCustomerManaged(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCredentialProviderProviderEncryptionConfigurationFactory, T2, T3, InnerCredentialProviderCustomerManagedEncryptionFactory> WithCustomerManaged<T1, T2, T3>(this CombinedResult<T1, InnerCredentialProviderProviderEncryptionConfigurationFactory, T2, T3> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.CustomerManagedEncryption> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCustomerManaged(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCredentialProviderProviderEncryptionConfigurationFactory, T3, InnerCredentialProviderCustomerManagedEncryptionFactory> WithCustomerManaged<T1, T2, T3>(this CombinedResult<T1, T2, InnerCredentialProviderProviderEncryptionConfigurationFactory, T3> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.CustomerManagedEncryption> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCustomerManaged(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerCredentialProviderProviderEncryptionConfigurationFactory, InnerCredentialProviderCustomerManagedEncryptionFactory> WithCustomerManaged<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerCredentialProviderProviderEncryptionConfigurationFactory> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.CustomerManagedEncryption> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithCustomerManaged(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerCredentialProviderProviderEncryptionConfigurationFactory, T1, T2, T3, T4, InnerCredentialProviderCustomerManagedEncryptionFactory> WithCustomerManaged<T1, T2, T3, T4>(this CombinedResult<InnerCredentialProviderProviderEncryptionConfigurationFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.CustomerManagedEncryption> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCustomerManaged(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCredentialProviderProviderEncryptionConfigurationFactory, T2, T3, T4, InnerCredentialProviderCustomerManagedEncryptionFactory> WithCustomerManaged<T1, T2, T3, T4>(this CombinedResult<T1, InnerCredentialProviderProviderEncryptionConfigurationFactory, T2, T3, T4> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.CustomerManagedEncryption> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCustomerManaged(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCredentialProviderProviderEncryptionConfigurationFactory, T3, T4, InnerCredentialProviderCustomerManagedEncryptionFactory> WithCustomerManaged<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerCredentialProviderProviderEncryptionConfigurationFactory, T3, T4> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.CustomerManagedEncryption> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCustomerManaged(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerCredentialProviderProviderEncryptionConfigurationFactory, T4, InnerCredentialProviderCustomerManagedEncryptionFactory> WithCustomerManaged<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerCredentialProviderProviderEncryptionConfigurationFactory, T4> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.CustomerManagedEncryption> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCustomerManaged(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerCredentialProviderProviderEncryptionConfigurationFactory, InnerCredentialProviderCustomerManagedEncryptionFactory> WithCustomerManaged<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerCredentialProviderProviderEncryptionConfigurationFactory> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.CustomerManagedEncryption> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithCustomerManaged(combinedResult.T5, subFactoryAction).T2);
}
