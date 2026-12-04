// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
// ReSharper disable RedundantNameQualifier

namespace RonSijm.FluidHumidifier.Factories.CredentialBroker;

public class InnerCredentialProviderClientSecretInputFactory(Action<Humidifier.CredentialBroker.CredentialProviderTypes.ClientSecretInput> factoryAction = null) : SubResourceFactory<Humidifier.CredentialBroker.CredentialProviderTypes.ClientSecretInput>
{

    internal InnerCredentialProviderSecretReferenceFactory ClientSecretReferenceFactory { get; set; }

    protected override Humidifier.CredentialBroker.CredentialProviderTypes.ClientSecretInput Create()
    {
        var clientSecretInputResult = CreateClientSecretInput();
        factoryAction?.Invoke(clientSecretInputResult);

        return clientSecretInputResult;
    }

    private Humidifier.CredentialBroker.CredentialProviderTypes.ClientSecretInput CreateClientSecretInput()
    {
        var clientSecretInputResult = new Humidifier.CredentialBroker.CredentialProviderTypes.ClientSecretInput();

        return clientSecretInputResult;
    }
    public override void CreateChildren(Humidifier.CredentialBroker.CredentialProviderTypes.ClientSecretInput result)
    {
        base.CreateChildren(result);

        result.ClientSecretReference ??= ClientSecretReferenceFactory?.Build();
    }

} // End Of Class

public static class InnerCredentialProviderClientSecretInputFactoryExtensions
{
    public static CombinedResult<InnerCredentialProviderClientSecretInputFactory, InnerCredentialProviderSecretReferenceFactory> WithClientSecretReference(this InnerCredentialProviderClientSecretInputFactory parentFactory, Action<Humidifier.CredentialBroker.CredentialProviderTypes.SecretReference> subFactoryAction = null)
    {
        parentFactory.ClientSecretReferenceFactory = new InnerCredentialProviderSecretReferenceFactory(subFactoryAction);
        return CombinedResultFactory.Create(parentFactory, parentFactory.ClientSecretReferenceFactory);
    }

    public static CombinedResult<InnerCredentialProviderClientSecretInputFactory, T1, InnerCredentialProviderSecretReferenceFactory> WithClientSecretReference<T1>(this CombinedResult<InnerCredentialProviderClientSecretInputFactory, T1> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, WithClientSecretReference(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCredentialProviderClientSecretInputFactory, InnerCredentialProviderSecretReferenceFactory> WithClientSecretReference<T1>(this CombinedResult<T1, InnerCredentialProviderClientSecretInputFactory> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, WithClientSecretReference(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<InnerCredentialProviderClientSecretInputFactory, T1, T2, InnerCredentialProviderSecretReferenceFactory> WithClientSecretReference<T1, T2>(this CombinedResult<InnerCredentialProviderClientSecretInputFactory, T1, T2> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithClientSecretReference(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCredentialProviderClientSecretInputFactory, T2, InnerCredentialProviderSecretReferenceFactory> WithClientSecretReference<T1, T2>(this CombinedResult<T1, InnerCredentialProviderClientSecretInputFactory, T2> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithClientSecretReference(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCredentialProviderClientSecretInputFactory, InnerCredentialProviderSecretReferenceFactory> WithClientSecretReference<T1, T2>(this CombinedResult<T1, T2, InnerCredentialProviderClientSecretInputFactory> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, WithClientSecretReference(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<InnerCredentialProviderClientSecretInputFactory, T1, T2, T3, InnerCredentialProviderSecretReferenceFactory> WithClientSecretReference<T1, T2, T3>(this CombinedResult<InnerCredentialProviderClientSecretInputFactory, T1, T2, T3> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithClientSecretReference(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCredentialProviderClientSecretInputFactory, T2, T3, InnerCredentialProviderSecretReferenceFactory> WithClientSecretReference<T1, T2, T3>(this CombinedResult<T1, InnerCredentialProviderClientSecretInputFactory, T2, T3> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithClientSecretReference(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCredentialProviderClientSecretInputFactory, T3, InnerCredentialProviderSecretReferenceFactory> WithClientSecretReference<T1, T2, T3>(this CombinedResult<T1, T2, InnerCredentialProviderClientSecretInputFactory, T3> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithClientSecretReference(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerCredentialProviderClientSecretInputFactory, InnerCredentialProviderSecretReferenceFactory> WithClientSecretReference<T1, T2, T3>(this CombinedResult<T1, T2, T3, InnerCredentialProviderClientSecretInputFactory> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, WithClientSecretReference(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<InnerCredentialProviderClientSecretInputFactory, T1, T2, T3, T4, InnerCredentialProviderSecretReferenceFactory> WithClientSecretReference<T1, T2, T3, T4>(this CombinedResult<InnerCredentialProviderClientSecretInputFactory, T1, T2, T3, T4> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithClientSecretReference(combinedResult.T1, subFactoryAction).T2);
    public static CombinedResult<T1, InnerCredentialProviderClientSecretInputFactory, T2, T3, T4, InnerCredentialProviderSecretReferenceFactory> WithClientSecretReference<T1, T2, T3, T4>(this CombinedResult<T1, InnerCredentialProviderClientSecretInputFactory, T2, T3, T4> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithClientSecretReference(combinedResult.T2, subFactoryAction).T2);
    public static CombinedResult<T1, T2, InnerCredentialProviderClientSecretInputFactory, T3, T4, InnerCredentialProviderSecretReferenceFactory> WithClientSecretReference<T1, T2, T3, T4>(this CombinedResult<T1, T2, InnerCredentialProviderClientSecretInputFactory, T3, T4> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithClientSecretReference(combinedResult.T3, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, InnerCredentialProviderClientSecretInputFactory, T4, InnerCredentialProviderSecretReferenceFactory> WithClientSecretReference<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, InnerCredentialProviderClientSecretInputFactory, T4> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithClientSecretReference(combinedResult.T4, subFactoryAction).T2);
    public static CombinedResult<T1, T2, T3, T4, InnerCredentialProviderClientSecretInputFactory, InnerCredentialProviderSecretReferenceFactory> WithClientSecretReference<T1, T2, T3, T4>(this CombinedResult<T1, T2, T3, T4, InnerCredentialProviderClientSecretInputFactory> combinedResult, Action<Humidifier.CredentialBroker.CredentialProviderTypes.SecretReference> subFactoryAction = null) => new (combinedResult, combinedResult, combinedResult, combinedResult, combinedResult, WithClientSecretReference(combinedResult.T5, subFactoryAction).T2);
}
